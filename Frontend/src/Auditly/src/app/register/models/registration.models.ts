import { UserRole } from '../../login/models/auth.models';

export interface SelectOption {
  value: string;
  label: string;
}

export const TAX_FORM_OPTIONS: readonly SelectOption[] = [];
export const SPECIALIZATION_OPTIONS: readonly SelectOption[] = [];

export const REGISTRATION_STEP_ROUTES: Record<UserRole, string> = {
  entrepreneur: '/register/company',
  accountant: '/register/accountant',
};

export const HOME_ROUTE = '/home';

export const SAVE_UNAVAILABLE_MESSAGE =
  'A mentés még nem érhető el: a regisztráció backend végpontja nincs bekötve, ezért az adatok nem kerültek mentésre.';
