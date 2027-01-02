const TAX_NUMBER_PATTERN = /^(\d{8})-?([1-5])-?(\d{2})$/;
const TAX_CHECK_WEIGHTS = [9, 7, 3, 1, 9, 7, 3];
const ZIP_CODE_PATTERN = /^\d{4}$/;
const REGISTRATION_NUMBER_PATTERN = /^\d{1,14}$/;
const PHONE_PATTERN = /^\+?[\d\s/-]+$/;

export function required(value: string, message: string): string | null {
  return value.trim() ? null : message;
}

export function validateTaxNumber(value: string): string | null {
  const trimmed = value.trim();
  if (!trimmed) return 'Add meg az adószámot.';

  const match = TAX_NUMBER_PATTERN.exec(trimmed);
  if (!match) return 'Érvénytelen adószám formátum (pl. 12345678-1-42).';

  const digits = [...match[1]].map(Number);
  const sum = TAX_CHECK_WEIGHTS.reduce((acc, weight, i) => acc + weight * digits[i], 0);
  return (10 - (sum % 10)) % 10 === digits[7] ? null : 'Az adószám ellenőrző számjegye hibás.';
}

export function formatTaxNumber(value: string): string {
  const match = TAX_NUMBER_PATTERN.exec(value.trim());
  return match ? `${match[1]}-${match[2]}-${match[3]}` : value.trim();
}

export function validateZipCode(value: string): string | null {
  if (!value.trim()) return 'Add meg az irányítószámot.';
  return ZIP_CODE_PATTERN.test(value.trim()) ? null : 'Az irányítószám 4 számjegyből áll (pl. 7621).';
}

export function validateRegistrationNumber(value: string): string | null {
  if (!value.trim()) return 'Add meg a kamarai / regisztrációs számot.';
  return REGISTRATION_NUMBER_PATTERN.test(value.trim())
    ? null
    : 'A regisztrációs szám csak számjegyekből állhat (legfeljebb 14).';
}

export function validatePhone(value: string): string | null {
  const trimmed = value.trim();
  if (!trimmed) return 'Add meg a telefonszámot.';
  const digitCount = trimmed.replace(/\D/g, '').length;
  return PHONE_PATTERN.test(trimmed) && digitCount >= 9 && digitCount <= 15
    ? null
    : 'Érvénytelen telefonszám (pl. +36 30 123 4567).';
}
