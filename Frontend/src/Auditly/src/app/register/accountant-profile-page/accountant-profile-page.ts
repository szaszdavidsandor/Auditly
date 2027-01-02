import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthBackground } from '../../shared/auth-background/auth-background';
import { InputField } from '../../shared/input-field/input-field';
import { LoginButton } from '../../shared/login-button/login-button';
import { Icon } from '../../shared/icon/icon';
import { SelectField } from '../components/select-field/select-field';
import { HOME_ROUTE, SPECIALIZATION_OPTIONS } from '../models/registration.models';
import { RegistrationApi, RegistrationError } from '../services/registration-api.service';
import { RegistrationState } from '../services/registration-state.service';
import { required, validateRegistrationNumber } from '../validators/registration.validators';

type Field = 'office' | 'registration' | 'specialization';

const FIELD_ORDER: readonly Field[] = ['office', 'registration', 'specialization'];

@Component({
  selector: 'app-accountant-profile-page',
  imports: [RouterLink, Icon, AuthBackground, InputField, SelectField, LoginButton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './accountant-profile-page.html',
  styleUrls: [
    '../../login/components/login-card/login-card.css',
    '../register-page/register-page.component.css',
    '../registration-step.css',
    './accountant-profile-page.css',
  ],
})
export class AccountantProfilePage {
  private readonly document = inject(DOCUMENT);
  private readonly router = inject(Router);
  private readonly api = inject(RegistrationApi);
  private readonly registration = inject(RegistrationState);

  protected readonly profile = this.registration.accountant;
  protected readonly specializationOptions = SPECIALIZATION_OPTIONS;
  protected readonly saving = signal(false);
  protected readonly saveError = signal<string | null>(null);

  private readonly submitted = signal(false);
  private readonly touched = signal(new Set<Field>());

  private readonly errors = computed<Record<Field, string | null>>(() => ({
    office: required(this.profile.officeName(), 'Add meg az iroda vagy a könyvelő cég nevét.'),
    registration: validateRegistrationNumber(this.profile.registrationNumber()),
    specialization:
      this.specializationOptions.length && !this.profile.specialization()
        ? 'Válassz szakterületet.'
        : null,
  }));

  protected error(field: Field): string | null {
    return this.submitted() || this.touched().has(field) ? this.errors()[field] : null;
  }

  protected touch(field: Field): void {
    this.touched.update((fields) => new Set(fields).add(field));
  }

  protected async onSubmit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    this.submitted.set(true);
    this.saveError.set(null);

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`accountant-${invalid}`)?.focus();
      return;
    }

    const account = this.registration.account();
    if (account?.role !== 'accountant') {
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
        accountant: {
          companyName: this.profile.officeName().trim(),
          registrationNumber: this.profile.registrationNumber().trim(),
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
