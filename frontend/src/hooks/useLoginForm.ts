import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import axios from 'axios'

import { useAuth } from '../contexts/AuthContext'
import type { ApiErrorResponse } from '../types/auth'
import {
  validateEmail,
  validatePassword,
  type LoginFormErrors,
} from '../utils/validation/loginValidation'

function useLoginForm() {
  const navigate = useNavigate()
  const { login } = useAuth()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [errors, setErrors] = useState<LoginFormErrors>({})
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleEmailChange = (event: ChangeEvent<HTMLInputElement>) => {
    setEmail(event.target.value)
    setErrors((prev) => ({ ...prev, email: undefined }))
    setServerError('')
  }

  const handlePasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setPassword(event.target.value)
    setErrors((prev) => ({ ...prev, password: undefined }))
    setServerError('')
  }

  const validateForm = () => {
    const newErrors: LoginFormErrors = {
      email: validateEmail(email),
      password: validatePassword(password),
    }

    if (!newErrors.email) {
      delete newErrors.email
    }

    if (!newErrors.password) {
      delete newErrors.password
    }

    setErrors(newErrors)

    return Object.keys(newErrors).length === 0
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setServerError('')

    if (!validateForm()) {
      return
    }

    setIsSubmitting(true)

    try {
      await login({ email: email.trim(), password })
      navigate('/profile')
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        setServerError(error.response?.data.message ?? 'Не вдалося увійти. Перевірте введені дані.')
      } else {
        setServerError('Сталася непередбачена помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    email,
    password,
    showPassword,
    errors,
    serverError,
    isSubmitting,
    setShowPassword,
    handleEmailChange,
    handlePasswordChange,
    handleSubmit,
  }
}

export default useLoginForm
