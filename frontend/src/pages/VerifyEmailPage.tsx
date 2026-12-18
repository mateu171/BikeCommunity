import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import axios from 'axios'

import { authService } from '../services/authService'
import type { ApiErrorResponse } from '../types/auth'

function VerifyEmailPage() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const email = searchParams.get('email') ?? ''

  const [code, setCode] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')
    setMessage('')
    setIsSubmitting(true)

    try {
      const response = await authService.verifyEmail({ email, code })

      setMessage(response.message)

      navigate('/login', { state: { message: response.message } })
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setError(error.response?.data.message ?? 'Не вдалося підтвердити електронну пошту.')
      } else {
        setError('Сталася непередбачена помилка')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  const handleResendCode = async () => {
    setMessage('')
    setError('')

    try {
      const response = await authService.resendVerification({ email })
      setMessage(response.message)
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setError(error.response?.data.message ?? 'Не вдалося повторно надіслати код підтвердження.')
      } else {
        setError('Сталася непередбачена помилка')
      }
    }
  }

  return (
    <main>
      <h1>Підтвердження електронної пошти</h1>

      <p>Ми надіслали код підтвердження на {email}</p>

      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="code">Код підтвердження:</label>
          <input
            id="code"
            type="text"
            value={code}
            onChange={(e) => setCode(e.target.value)}
            maxLength={6}
            minLength={6}
            required
          />
        </div>

        {message && <p>{message}</p>}
        {error && <p role="alert">{error}</p>}

        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Перевірка...' : 'Підтвердити'}
        </button>
      </form>

      <button type="button" onClick={handleResendCode}>
        Надіслати код повторно
      </button>
    </main>
  )
}

export default VerifyEmailPage
