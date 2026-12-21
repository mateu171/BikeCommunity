export interface ResetPasswordFormErrors {
  newPassword?: string
  confirmPassword?: string
}

export function validateNewPassword(password: string): string | undefined {
  if (!password) {
    return 'Введіть новий пароль.'
  }

  if (password.length < 8) {
    return 'Пароль повинен містити щонайменше 8 символів.'
  }

  if (!/\d/.test(password)) {
    return 'Пароль повинен містити хоча б одну цифру.'
  }

  if (!/[a-z]/.test(password)) {
    return 'Пароль повинен містити хоча б одну малу латинську літеру.'
  }

  if (!/[A-Z]/.test(password)) {
    return 'Пароль повинен містити хоча б одну велику латинську літеру.'
  }

  return undefined
}

export function validateConfirmPassword(
  password: string,
  confirmPassword: string,
): string | undefined {
  if (!confirmPassword) {
    return 'Повторіть новий пароль.'
  }

  if (password !== confirmPassword) {
    return 'Паролі не збігаються.'
  }

  return undefined
}
