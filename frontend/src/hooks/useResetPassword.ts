import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService, type ApiErrorResponse } from '@/services/authService'
import {
  validateNewPassword,
  validateConfirmPassword,
  type ResetPasswordFormErrors,
} from '@/utils/validation/resetPasswordValidation'

function useResetPassword(email: string, token: string) {
  const navigate = useNavigate()

  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')

  const [errors, setErrors] = useState<ResetPasswordFormErrors>({})
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const [showPassword, setShowPassword] = useState(false)
  const [showConfirmPassword, setShowConfirmPassword] = useState(false)

  const handlePasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setNewPassword(event.target.value)
    setErrors((prev) => ({ ...prev, newPassword: undefined }))
    setServerError('')
  }

  const handleConfirmPasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setConfirmPassword(event.target.value)
    setErrors((prev) => ({ ...prev, confirmPassword: undefined }))
    setServerError('')
  }

  const togglePasswordVisibility = () => {
    setShowPassword((prev) => !prev)
  }

  const toggleConfirmPasswordVisibility = () => {
    setShowConfirmPassword((prev) => !prev)
  }

  const validateForm = () => {
    const validationErrors: ResetPasswordFormErrors = {
      newPassword: validateNewPassword(newPassword),
      confirmPassword: validateConfirmPassword(newPassword, confirmPassword),
    }

    setErrors(validationErrors)

    return !validationErrors.newPassword && !validationErrors.confirmPassword
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setServerError('')

    if (!validateForm()) {
      return
    }

    setIsSubmitting(true)

    try {
      await authService.resetPassword({
        email,
        token,
        newPassword,
        confirmPassword,
      })

      navigate('/login', {
        state: {
          message: 'Пароль успішно змінено. Увійдіть з новим паролем.',
        },
      })
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        const apiErrors = error.response?.data.errors

        if (apiErrors) {
          const fieldErrors: ResetPasswordFormErrors = {}
          const generalErrors: string[] = []

          Object.entries(apiErrors).forEach(([field, messages]) => {
            const message = messages.join(' ')

            if (field.toLowerCase().includes('confirm')) {
              fieldErrors.confirmPassword = message
            } else if (field.toLowerCase().includes('password')) {
              fieldErrors.newPassword = fieldErrors.newPassword
                ? `${fieldErrors.newPassword} ${message}`
                : message
            } else {
              generalErrors.push(message)
            }
          })

          setErrors(fieldErrors)

          if (generalErrors.length > 0) {
            setServerError(generalErrors.join(' '))
          }
        } else {
          setServerError(error.response?.data.message ?? 'Не вдалося змінити пароль.')
        }
      } else {
        setServerError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    newPassword,
    confirmPassword,
    errors,
    serverError,
    isSubmitting,
    showPassword,
    showConfirmPassword,
    handlePasswordChange,
    handleConfirmPasswordChange,
    togglePasswordVisibility,
    toggleConfirmPasswordVisibility,
    handleSubmit,
  }
}

export default useResetPassword
