import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService } from '@/services/authService'
import type { ApiErrorResponse } from '@/types/auth'
import { validateEmail } from '@/utils/validation/loginValidation'

function useForgotPassword() {
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [emailError, setEmailError] = useState('')
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleEmailChange = (event: ChangeEvent<HTMLInputElement>) => {
    setEmail(event.target.value)
    setEmailError('')
    setServerError('')
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setEmailError('')
    setServerError('')

    const normalizedEmail = email.trim()
    const validationError = validateEmail(normalizedEmail)

    if (validationError) {
      setEmailError(validationError)
      return
    }

    setIsSubmitting(true)

    try {
      await authService.forgotPassword({ email: normalizedEmail })

      navigate(`/reset-password/verify?email=${encodeURIComponent(normalizedEmail)}`)
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setServerError(
          error.response?.data.message ?? 'Не вдалося надіслати код для відновлення пароля.',
        )
      } else {
        setServerError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    email,
    emailError,
    serverError,
    isSubmitting,
    handleEmailChange,
    handleSubmit,
  }
}

export default useForgotPassword
