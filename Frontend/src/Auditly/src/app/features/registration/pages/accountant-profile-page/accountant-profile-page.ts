import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthBackground } from '../../../auth/components/auth-background/auth-background';
import { InputField } from '../../../auth/components/input-field/input-field';
import { LoginButton } from '../../../auth/components/login-button/login-button';
import { Icon } from '../../../../shared/icon/icon';
import { SelectField } from '../../components/select-field/select-field';
import { SAVE_UNAVAILABLE_MESSAGE, SPECIALIZATION_OPTIONS } from '../../models/registration.models';
import { RegistrationState } from '../../services/registration-state.service';
import { required, validatePhone } from '../../validators/registration.validators';

type Field = 'office' | 'registration' | 'phone' | 'specialization';

const FIELD_ORDER: readonly Field[] = ['office', 'registration', 'phone', 'specialization'];

@Component({
  selector: 'app-accountant-profile-page',
  imports: [RouterLink, Icon, AuthBackground, InputField, SelectField, LoginButton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './accountant-profile-page.html',
  styleUrls: [
    '../../../auth/components/login-card/login-card.css',
    '../../../../register/register-page.component.css',
    '../../registration-step.css',
    './accountant-profile-page.css',
  ],
})
export class AccountantProfilePage {
  private readonly document = inject(DOCUMENT);

  protected readonly profile = inject(RegistrationState).accountant;
  protected readonly specializationOptions = SPECIALIZATION_OPTIONS;
  protected readonly notice = signal<string | null>(null);

  private readonly submitted = signal(false);
  private readonly touched = signal(new Set<Field>());

  private readonly errors = computed<Record<Field, string | null>>(() => ({
    office: required(this.profile.officeName(), 'Add meg az iroda vagy a könyvelő cég nevét.'),
    registration: required(this.profile.registrationNumber(), 'Add meg a kamarai / regisztrációs számot.'),
    phone: validatePhone(this.profile.phone()),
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

  protected onSubmit(event: Event): void {
    event.preventDefault();
    this.submitted.set(true);
    this.notice.set(null);

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`accountant-${invalid}`)?.focus();
      return;
    }

    this.notice.set(SAVE_UNAVAILABLE_MESSAGE);
  }
}
