export interface RegisterRequest {
  displayName: string
  email: string
  password: string
  confirmPassword: string
}

export interface VerifyEmailRequest {
  email: string
  code: string
}

export interface ResendVerificationRequest {
  email: string
}

export interface LoginRequest {
  email: string
  password: string
}

export interface LoginResponse {
  accessToken: string
  expiresAtUtc: string
  tokenType: string
}

export interface User {
  id: string
  displayName: string
  email: string
  emailConfirmed: boolean
}

export interface ForgotPasswordRequest {
  email: string
}

export interface VerifyPasswordResetCodeRequest {
  email: string
  code: string
}

export interface VerifyPasswordResetCodeResponse {
  message: string
  token: string
}

export interface ResetPasswordRequest {
  email: string
  token: string
  newPassword: string
  confirmPassword: string
}

export interface ApiErrorResponse {
  message?: string
  errors?: Record<string, string[]>
}
