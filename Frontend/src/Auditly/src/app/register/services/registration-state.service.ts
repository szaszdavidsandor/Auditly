import { Injectable, signal } from '@angular/core';
import { RegisterRequest } from '../../login/models/auth.models';

@Injectable({ providedIn: 'root' })
export class RegistrationState {
  private readonly accountState = signal<RegisterRequest | null>(null);
  readonly account = this.accountState.asReadonly();

  readonly company = {
    taxNumber: signal(''),
    name: signal(''),
    taxForm: signal(''),
    zipCode: signal(''),
    city: signal(''),
    address: signal(''),
  };

  readonly accountant = {
    officeName: signal(''),
    registrationNumber: signal(''),
    specialization: signal(''),
  };

  setAccount(account: RegisterRequest): void {
    this.accountState.set(account);
  }
}
