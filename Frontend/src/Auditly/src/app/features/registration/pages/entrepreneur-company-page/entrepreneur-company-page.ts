import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthBackground } from '../../../auth/components/auth-background/auth-background';
import { InputField } from '../../../auth/components/input-field/input-field';
import { LoginButton } from '../../../auth/components/login-button/login-button';
import { Icon } from '../../../../shared/icon/icon';
import { SelectField } from '../../components/select-field/select-field';
import { HOME_ROUTE, SAVE_UNAVAILABLE_MESSAGE, TAX_FORM_OPTIONS } from '../../models/registration.models';
import { RegistrationState } from '../../services/registration-state.service';
import {
  formatTaxNumber,
  required,
  validateAddress,
  validatePhone,
  validateTaxNumber,
} from '../../validators/registration.validators';

type Field = 'tax' | 'name' | 'phone' | 'address';

const FIELD_ORDER: readonly Field[] = ['tax', 'name', 'phone', 'address'];

@Component({
  selector: 'app-entrepreneur-company-page',
  imports: [RouterLink, Icon, AuthBackground, InputField, SelectField, LoginButton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './entrepreneur-company-page.html',
  styleUrls: [
    '../../../auth/components/login-card/login-card.css',
    '../../../../register/register-page.component.css',
    '../../registration-step.css',
    './entrepreneur-company-page.css',
  ],
})
export class EntrepreneurCompanyPage {
  private readonly document = inject(DOCUMENT);

  protected readonly company = inject(RegistrationState).company;
  protected readonly taxFormOptions = TAX_FORM_OPTIONS;
  protected readonly homeRoute = HOME_ROUTE;
  protected readonly notice = signal<string | null>(null);

  private readonly submitted = signal(false);
  private readonly touched = signal(new Set<Field>());

  private readonly errors = computed<Record<Field, string | null>>(() => ({
    tax: validateTaxNumber(this.company.taxNumber()),
    name: required(this.company.name(), 'Add meg a cégnevet vagy a vállalkozó nevét.'),
    phone: validatePhone(this.company.phone()),
    address: validateAddress(this.company.address()),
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
    this.notice.set(null);

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`company-${invalid}`)?.focus();
      return;
    }

    this.notice.set(SAVE_UNAVAILABLE_MESSAGE);
  }
}
