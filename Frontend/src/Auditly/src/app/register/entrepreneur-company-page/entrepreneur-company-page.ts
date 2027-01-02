import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthBackground } from '../../shared/auth-background/auth-background';
import { InputField } from '../../shared/input-field/input-field';
import { LoginButton } from '../../shared/login-button/login-button';
import { SelectField } from '../components/select-field/select-field';
import { HOME_ROUTE, TAX_FORM_OPTIONS } from '../models/registration.models';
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
  imports: [RouterLink, AuthBackground, InputField, SelectField, LoginButton],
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

  protected readonly company = inject(RegistrationState).company;
  protected readonly taxFormOptions = TAX_FORM_OPTIONS;
  protected readonly homeRoute = HOME_ROUTE;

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

  protected onSubmit(event: Event): void {
    event.preventDefault();
    this.submitted.set(true);

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`company-${invalid}`)?.focus();
      return;
    }

    this.router.navigateByUrl(HOME_ROUTE);
  }
}
