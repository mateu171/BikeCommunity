import { useState } from 'react'
import type { FormEvent } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import axios from 'axios'

import { authService } from '../services/authService'
import type { ApiErrorResponse } from '../types/auth'

interface ResetPasswordLocationState {
  email: string
  token: string
}

function ResetPasswordPage() {
  const location = useLocation()
  const navigate = useNavigate()

  const state = location.state as ResetPasswordLocationState | null

  const email = state?.email ?? ''
  const token = state?.token ?? ''

  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  if (!email || !token) {
    return <p>Посилання на відновлення недійсне. Почніть процедуру заново.</p>
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    setError('')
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

  return (
    <main>
      <h1>Новий пароль</h1>

      <p>Для облікового запису {email}</p>

      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="newPassword">Новий пароль</label>
          <input
            id="newPassword"
            type="password"
            value={newPassword}
            onChange={(event) => setNewPassword(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="confirmPassword">Повторіть новий пароль</label>
          <input
            id="confirmPassword"
            type="password"
            value={confirmPassword}
            onChange={(event) => setConfirmPassword(event.target.value)}
            required
          />
        </div>

        {error && <p role="alert">{error}</p>}

        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Збереження...' : 'Змінити пароль'}
        </button>
      </form>
    </main>
  )
}

export default ResetPasswordPage
