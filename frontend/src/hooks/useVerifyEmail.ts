import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import axios from 'axios'

import { authService } from '@/services/authService'
import type { ApiErrorResponse } from '@/types/auth'

function useVerifyEmail() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const [email, setEmail] = useState(searchParams.get('email') ?? '')
  const [code, setCode] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [isResending, setIsResending] = useState(false)

  const handleEmailChange = (event: ChangeEvent<HTMLInputElement>) => {
    setEmail(event.target.value)
    setError('')
    setMessage('')
  }

  const handleCodeChange = (event: ChangeEvent<HTMLInputElement>) => {
    const value = event.target.value.replace(/\D/g, '').slice(0, 6)

    setCode(value)
    setError('')
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')
    setMessage('')

    const normalizedEmail = email.trim()

    if (!normalizedEmail) {
      setError('Введіть електронну пошту.')
      return
    }

    if (code.length !== 6) {
      setError('Введіть шестизначний код підтвердження.')
      return
    }

    setIsSubmitting(true)

    try {
      const response = await authService.verifyEmail({
        email: normalizedEmail,
        code,
      })

      navigate('/login', {
        state: { message: response.message },
      })
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setError(error.response?.data.message ?? 'Не вдалося підтвердити електронну пошту.')
      } else {
        setError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  const handleResendCode = async () => {
    setError('')
    setMessage('')

    const normalizedEmail = email.trim()

    if (!normalizedEmail) {
      setError('Введіть електронну пошту.')
      return
    }

    setIsResending(true)

    try {
      const response = await authService.resendVerification({
        email: normalizedEmail,
      })

      setMessage(response.message)
      setCode('')
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setError(error.response?.data.message ?? 'Не вдалося повторно надіслати код підтвердження.')
      } else {
        setError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsResending(false)
    }
  }

  return {
    email,
    code,
    message,
    error,
    isSubmitting,
    isResending,
    handleEmailChange,
    handleCodeChange,
    handleSubmit,
    handleResendCode,
  }
}

export default useVerifyEmail
