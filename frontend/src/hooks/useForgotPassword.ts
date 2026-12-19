import { authService } from '@/services/authService'
import type { ApiErrorResponse } from '@/types/auth'
import axios from 'axios'
import type { FormEvent, ChangeEvent } from 'react'
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'

function useForgotPassword() {
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleEmailChange = (event: ChangeEvent<HTMLInputElement>) => {
    setEmail(event.target.value)
    setServerError('')
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setServerError('')

    setIsSubmitting(true)

    try {
      await authService.forgotPassword({ email: email.trim() })

      navigate(`/reset-password/verify?email=${encodeURIComponent(email.trim())}`)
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

  return { email, serverError, isSubmitting, handleEmailChange, handleSubmit }
}

export default useForgotPassword
