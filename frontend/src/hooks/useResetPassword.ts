import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService } from '@/services/authService'
import type { ApiErrorResponse } from '@/types/auth'

function useResetPassword(email: string, token: string) {
  const navigate = useNavigate()

  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const [showPassword, setShowPassword] = useState(false)
  const [showConfirmPassword, setShowConfirmPassword] = useState(false)

  const handlePasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setNewPassword(event.target.value)
    setError('')
  }

  const handleConfirmPasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setConfirmPassword(event.target.value)
    setError('')
  }

  const togglePasswordVisibility = () => {
    setShowPassword((previous) => !previous)
  }

  const toggleConfirmPasswordVisibility = () => {
    setShowConfirmPassword((previous) => !previous)
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')

    if (!newPassword || !confirmPassword) {
      setError('Заповніть усі поля.')
      return
    }

    if (newPassword !== confirmPassword) {
      setError('Паролі не збігаються.')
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
        const errors = error.response?.data.errors

        if (errors) {
          setError(Object.values(errors).flat().join(' '))
        } else {
          setError(error.response?.data.message ?? 'Не вдалося змінити пароль.')
        }
      } else {
        setError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    newPassword,
    confirmPassword,
    error,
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
