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

export interface CreateUserRequest {
  fullName: string;
  email: string;
  password: string;
  phone: string;
}

export interface CreateLocationRequest {
  city: string;
  zipCode: string;
  address: string;
}

export interface CreateEntrepreneurRequest {
  companyName: string;
  taxNumber: string;
}

export interface CreateAccountantRequest {
  companyName: string;
  registrationNumber: string;
}

export interface RegistrationRequest {
  user: CreateUserRequest;
  location?: CreateLocationRequest;
  entrepreneur?: CreateEntrepreneurRequest;
  accountant?: CreateAccountantRequest;
}

export interface RegistrationResponse {
  user: { id: number; fullName: string | null; email: string | null };
}
