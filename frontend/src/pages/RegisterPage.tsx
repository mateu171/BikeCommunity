import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService } from '../services/authService'
import type { ApiErrorResponse } from '../types/auth'

function RegisterPage() {
  const navigate = useNavigate()

  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')

  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')
    setIsSubmitting(true)

    try {
      await authService.register({
        displayName,
        email,
        password,
        confirmPassword,
      })

      navigate(`/verify-email?email=${encodeURIComponent(email)}`)
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        const errors = error.response?.data.errors

        if (errors) {
          setError(Object.values(errors).flat().join(' '))
        } else {
          setError(error.response?.data.message ?? 'Не вдалося створити обліковий запис.')
        }
      } else {
        setError('Сталася непередбачення помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <main>
      <h1>Реєстрація</h1>

      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="displayName">Ім'я</label>
          <input
            type="text"
            id="displayName"
            value={displayName}
            onChange={(event) => setDisplayName(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="email">Електронна пошта</label>
          <input
            type="email"
            id="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="password">Пароль</label>
          <input
            type="password"
            id="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="confirmPassword">Підтвердіть пароль</label>
          <input
            type="password"
            id="confirmPassword"
            value={confirmPassword}
            onChange={(event) => setConfirmPassword(event.target.value)}
            required
          />
        </div>

        {error && <p role="alert">{error}</p>}

        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Реєстрація...' : 'Зареєструватися'}
        </button>
      </form>
    </main>
  )
}

export default RegisterPage
