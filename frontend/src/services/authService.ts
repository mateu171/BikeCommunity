import api from './api'

import type {
  RegisterRequest,
  VerifyEmailRequest,
  ResendVerificationRequest,
  LoginRequest,
  LoginResponse,
  User,
  ForgotPasswordRequest,
  VerifyPasswordResetCodeRequest,
  VerifyPasswordResetCodeResponse,
  ResetPasswordRequest,
  ApiErrorResponse,
} from '../types/auth'

interface MessageResponse {
  message: string
}

interface RegisterResponse extends MessageResponse {
  email: string
}

export const authService = {
  register: async (data: RegisterRequest): Promise<RegisterResponse> => {
    const response = await api.post<RegisterResponse>('/Auth/register', data)
    return response.data
  },

  verifyEmail: async (data: VerifyEmailRequest): Promise<MessageResponse> => {
    const response = await api.post<MessageResponse>('/Auth/verify-email', data)
    return response.data
  },

  resendVerification: async (data: ResendVerificationRequest): Promise<MessageResponse> => {
    const response = await api.post<MessageResponse>('/Auth/resend-verification', data)
    return response.data
  },

  login: async (data: LoginRequest): Promise<LoginResponse> => {
    const response = await api.post<LoginResponse>('/Auth/login', data)
    return response.data
  },

  getCurrentUser: async (): Promise<User> => {
    const response = await api.get<User>('/Auth/me')
    return response.data
  },

  forgotPassword: async (data: ForgotPasswordRequest): Promise<MessageResponse> => {
    const response = await api.post<MessageResponse>('/Auth/forgot-password', data)
    return response.data
  },

  verifyPasswordResetCode: async (
    data: VerifyPasswordResetCodeRequest,
  ): Promise<VerifyPasswordResetCodeResponse> => {
    const response = await api.post<VerifyPasswordResetCodeResponse>(
      '/Auth/verify-password-reset-code',
      data,
    )
    return response.data
  },

  resetPassword: async (data: ResetPasswordRequest): Promise<MessageResponse> => {
    const response = await api.post<MessageResponse>('/Auth/reset-password', data)
    return response.data
  },
}

export type { ApiErrorResponse }
