import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../login/services/auth.service';
import { RegistrationRequest, RegistrationResponse } from '../models/registration.models';

const CONFLICT_MESSAGES: readonly [string, string][] = [
  ['email', 'Ezzel az email címmel már van regisztrált fiók.'],
  ['tax number', 'Ezzel az adószámmal már van regisztrált cég.'],
  ['registration number', 'Ezzel a regisztrációs számmal már van regisztrált könyvelő.'],
  ['company name', 'Ezzel a cégnévvel már van regisztrált könyvelőiroda.'],
];

export class RegistrationError extends Error {
  constructor(message: string) {
    super(message);
    this.name = 'RegistrationError';
  }
}

@Injectable({ providedIn: 'root' })
export class RegistrationApi {
  private readonly http = inject(HttpClient);
  private readonly userController = `${inject(API_BASE_URL)}/User`;

  async register(request: RegistrationRequest): Promise<RegistrationResponse> {
    try {
      return await firstValueFrom(
        this.http.post<RegistrationResponse>(`${this.userController}/Registration`, request),
      );
    } catch (error) {
      throw this.toError(error);
    }
  }

  private toError(error: unknown): RegistrationError {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0 || error.status === 502 || error.status === 504) {
        return new RegistrationError('Nem sikerült kapcsolódni a szerverhez. Próbáld újra később.');
      }
      const message = String(error.error?.message ?? '').toLowerCase();
      const conflict = CONFLICT_MESSAGES.find(([key]) => message.includes(key));
      if (conflict) return new RegistrationError(conflict[1]);
      if (error.status === 400) {
        return new RegistrationError('A szerver érvénytelennek találta a megadott adatokat.');
      }
    }
    return new RegistrationError('Váratlan szerverhiba történt. Próbáld újra később.');
  }
}
