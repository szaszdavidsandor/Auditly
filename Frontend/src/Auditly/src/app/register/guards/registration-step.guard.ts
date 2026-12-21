import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserRole } from '../../login/models/auth.models';
import { RegistrationState } from '../services/registration-state.service';

export function registrationStepGuard(role: UserRole): CanActivateFn {
  return () =>
    inject(RegistrationState).account()?.role === role || inject(Router).createUrlTree(['/register']);
}
