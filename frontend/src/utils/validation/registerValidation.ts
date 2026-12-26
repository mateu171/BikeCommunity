export interface RegisterFormErrors {
  displayName?: string
  email?: string
  password?: string
  confirmPassword?: string
}

export function validateDisplayName(displayName: string): string | undefined {
  const value = displayName.trim()

  if (!value) {
    return "Введіть своє ім'я."
  }

  if (value.length < 2) {
    return "Ім'я повинно містити щонайменше 2 символи."
  }

  if (value.length > 50) {
    return "Ім'я повинно містити не більше 50 символів."
  }

  return undefined
}

export function validateEmail(email: string): string | undefined {
  if (!email.trim()) {
    return 'Введіть електронну пошту.'
  }

  const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

  if (!emailPattern.test(email.trim())) {
    return 'Введіть коректну електронну адресу.'
  }

  return undefined
}

export function validatePassword(password: string): string | undefined {
  if (password.length < 8) {
    return 'Пароль повинен містити щонайменше 8 символів.'
  }

  if (!/[0-9]/.test(password)) {
    return 'Пароль повинен містити хоча б одну цифру.'
  }

  if (!/[a-z]/.test(password)) {
    return 'Пароль повинен містити хоча б одну малу літеру.'
  }

  if (!/[A-Z]/.test(password)) {
    return 'Пароль повинен містити хоча б одну велику літеру.'
  }

  return undefined
}

export function validateConfirmPassword(
  password: string,
  confirmPassword: string,
): string | undefined {
  if (!confirmPassword) {
    return 'Підтвердіть пароль.'
  }

  if (password !== confirmPassword) {
    return 'Паролі не збігаються.'
  }

  return undefined
}
