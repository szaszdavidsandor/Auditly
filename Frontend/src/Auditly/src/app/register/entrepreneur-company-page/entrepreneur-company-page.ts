import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthBackground } from '../../shared/auth-background/auth-background';
import { Icon } from '../../shared/icon/icon';
import { InputField } from '../../shared/input-field/input-field';
import { LoginButton } from '../../shared/login-button/login-button';
import { SelectField } from '../components/select-field/select-field';
import { HOME_ROUTE, TAX_FORM_OPTIONS } from '../models/registration.models';
import { RegistrationApi, RegistrationError } from '../services/registration-api.service';
import { RegistrationState } from '../services/registration-state.service';
import {
  formatTaxNumber,
  required,
  validateTaxNumber,
  validateZipCode,
} from '../validators/registration.validators';

type Field = 'tax' | 'name' | 'zip' | 'city' | 'address';

const FIELD_ORDER: readonly Field[] = ['tax', 'name', 'zip', 'city', 'address'];

@Component({
  selector: 'app-entrepreneur-company-page',
  imports: [RouterLink, Icon, AuthBackground, InputField, SelectField, LoginButton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './entrepreneur-company-page.html',
  styleUrls: [
    '../../login/components/login-card/login-card.css',
    '../register-page/register-page.component.css',
    '../registration-step.css',
    './entrepreneur-company-page.css',
  ],
})
export class EntrepreneurCompanyPage {
  private readonly document = inject(DOCUMENT);
  private readonly router = inject(Router);
  private readonly api = inject(RegistrationApi);
  private readonly registration = inject(RegistrationState);

  protected readonly company = this.registration.company;
  protected readonly taxFormOptions = TAX_FORM_OPTIONS;
  protected readonly homeRoute = HOME_ROUTE;
  protected readonly saving = signal(false);
  protected readonly saveError = signal<string | null>(null);

  private readonly submitted = signal(false);
  private readonly touched = signal(new Set<Field>());

  private readonly errors = computed<Record<Field, string | null>>(() => ({
    tax: validateTaxNumber(this.company.taxNumber()),
    name: required(this.company.name(), 'Add meg a cégnevet vagy a vállalkozó nevét.'),
    zip: validateZipCode(this.company.zipCode()),
    city: required(this.company.city(), 'Add meg a települést.'),
    address: required(this.company.address(), 'Add meg az utcát és a házszámot.'),
  }));

  protected error(field: Field): string | null {
    return this.submitted() || this.touched().has(field) ? this.errors()[field] : null;
  }

  protected touch(field: Field): void {
    this.touched.update((fields) => new Set(fields).add(field));
    if (field === 'tax') this.company.taxNumber.update(formatTaxNumber);
  }

  protected async onSubmit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    this.submitted.set(true);
    this.saveError.set(null);

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`company-${invalid}`)?.focus();
      return;
    }

    const account = this.registration.account();
    if (account?.role !== 'entrepreneur') {
      this.router.navigateByUrl('/register');
      return;
    }

    this.saving.set(true);
    try {
      await this.api.register({
        user: {
          fullName: account.name,
          email: account.email,
          password: account.password,
          phone: account.phone,
        },
        location: {
          zipCode: this.company.zipCode().trim(),
          city: this.company.city().trim(),
          address: this.company.address().trim(),
        },
        entrepreneur: {
          companyName: this.company.name().trim(),
          taxNumber: formatTaxNumber(this.company.taxNumber()),
        },
      });
      this.router.navigateByUrl(HOME_ROUTE);
    } catch (error) {
      this.saveError.set(error instanceof RegistrationError ? error.message : 'Váratlan hiba történt.');
    } finally {
      this.saving.set(false);
    }
  }
}
