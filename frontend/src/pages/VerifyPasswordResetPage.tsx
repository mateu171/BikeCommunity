import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import axios from 'axios'

import { authService } from '../services/authService'
import type { ApiErrorResponse, VerifyPasswordResetCodeResponse } from '../types/auth'

function VerifyPasswordResetPage() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const email = searchParams.get('email') ?? ''
  const [code, setCode] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')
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
        setError(error.response?.data.message ?? 'Неправильний або прострочений код.')
      } else {
        setError('Сталася непередбачена помилка')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <main>
      <h1>Перевірка коду відновлення</h1>
      <p>Введіть код, надісланий на {email}</p>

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
        {error && <p role="alert">{error}</p>}
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Перевірка...' : 'Підтвердити код'}
        </button>
      </form>
    </main>
  )
}

export default VerifyPasswordResetPage
