export interface LoginFormErrors {
  email?: string
  password?: string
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
  if (!password.trim()) {
    return 'Введіть пароль.'
  }

  return undefined
}
