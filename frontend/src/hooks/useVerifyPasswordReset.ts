import { authService } from '@/services/authService'
import type { VerifyPasswordResetCodeResponse, ApiErrorResponse } from '@/types/auth'
import axios from 'axios'
import type { ChangeEvent, FormEvent } from 'react'
import { useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'

function useVerifyPasswordReset() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const email = searchParams.get('email') ?? ''
  const [code, setCode] = useState('')
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleCodeChange = (event: ChangeEvent<HTMLInputElement>) => {
    setCode(event.target.value)
    setServerError('')
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setServerError('')
    setIsSubmitting(true)

    try {
      const response: VerifyPasswordResetCodeResponse = await authService.verifyPasswordResetCode({
        email,
        code,
      })

      navigate('/reset-password', {
        state: {
          email,
          token: response.token,
        },
      })
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setServerError(error.response?.data.message ?? 'Неправильний або прострочений код.')
      } else {
        setServerError('Сталася непередбачена помилка')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    email,
    code,
    serverError,
    isSubmitting,
    handleCodeChange,
    handleSubmit,
  }
}

export default useVerifyPasswordReset
