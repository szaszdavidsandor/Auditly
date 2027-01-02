import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthBackground } from '../../shared/auth-background/auth-background';
import { InputField } from '../../shared/input-field/input-field';
import { LoginButton } from '../../shared/login-button/login-button';
import { PasswordField } from '../../shared/password-field/password-field';
import { RememberMe } from '../../shared/remember-me/remember-me';
import { RoleSelector } from '../../shared/role-selector/role-selector';
import { RegisterRequest, UserRole } from '../../login/models/auth.models';
import { validateEmail, validatePassword } from '../../login/validators/login.validators';
import { REGISTRATION_STEP_ROUTES } from '../models/registration.models';
import { RegistrationState } from '../services/registration-state.service';
import { validatePhone } from '../validators/registration.validators';
import { Icon } from '../../shared/icon/icon';

type Field = 'name' | 'email' | 'phone' | 'password' | 'confirm' | 'terms';

const FIELD_ORDER: readonly Field[] = ['name', 'email', 'phone', 'password', 'confirm', 'terms'];

@Component({
  selector: 'app-register-page',
  imports: [
    RouterLink,
    Icon,
    AuthBackground,
    RoleSelector,
    InputField,
    PasswordField,
    RememberMe,
    LoginButton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './register-page.component.html',
  styleUrls: [
    '../../login/components/login-card/login-card.css',
    './register-page.component.css',
  ],
})
export class RegisterPageComponent {
  private readonly document = inject(DOCUMENT);
  private readonly router = inject(Router);
  private readonly registration = inject(RegistrationState);
  private readonly saved = this.registration.account();

  protected readonly role = signal<UserRole>(this.saved?.role ?? 'accountant');
  protected readonly name = signal(this.saved?.name ?? '');
  protected readonly email = signal(this.saved?.email ?? '');
  protected readonly phone = signal(this.saved?.phone ?? '');
  protected readonly password = signal(this.saved?.password ?? '');
  protected readonly passwordConfirm = signal(this.saved?.password ?? '');
  protected readonly termsAccepted = signal(this.saved?.termsAccepted ?? false);

  private readonly submitted = signal(false);
  private readonly touched = signal(new Set<Field>());

  private readonly errors = computed<Record<Field, string | null>>(() => ({
    name: this.name().trim() ? null : 'Add meg a neved vagy a cégneved.',
    email: validateEmail(this.email()),
    phone: validatePhone(this.phone()),
    password: validatePassword(this.password()),
    confirm: !this.passwordConfirm()
      ? 'Erősítsd meg a jelszavad.'
      : this.passwordConfirm() !== this.password()
        ? 'A két jelszó nem egyezik.'
        : null,
    terms: this.termsAccepted() ? null : 'A regisztrációhoz fogadd el az ÁSZF-et.',
  }));

  readonly request = computed<RegisterRequest>(() => ({
    role: this.role(),
    name: this.name().trim(),
    email: this.email().trim(),
    phone: this.phone().trim(),
    password: this.password(),
    termsAccepted: this.termsAccepted(),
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

    const invalid = FIELD_ORDER.find((field) => this.errors()[field]);
    if (invalid) {
      this.document.getElementById(`register-${invalid}`)?.focus();
      return;
    }

    this.registration.setAccount(this.request());
    this.router.navigateByUrl(REGISTRATION_STEP_ROUTES[this.role()]);
  }
}
