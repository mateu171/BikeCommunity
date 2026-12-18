import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService } from '../services/authService'
import type { ApiErrorResponse } from '../types/auth'

function ForgorPassworPage() {
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setIsSubmitting(true)
    setError('')

    try {
      await authService.forgotPassword({ email })

      navigate(`/reset-password/verify?email=${encodeURIComponent(email)}`)
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setError(
          error.response?.data.message ?? 'Не вдалося надіслати лист для відновлення пароля.',
        )
      } else {
        setError('Сталась непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <main>
      <h1>Відновлення пароля</h1>

      <p>
        Введіть електронну пошту, яку використовували під час реєстрації. Ми надішлемо код для
        відновлення пароля.
      </p>

      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="email">Електронна пошта</label>
          <input
            id="email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </div>

        {error && <p role="alert">{error}</p>}

        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Надсилання...' : 'Надіслати код'}
        </button>
      </form>
    </main>
  )
}

export default ForgorPassworPage
