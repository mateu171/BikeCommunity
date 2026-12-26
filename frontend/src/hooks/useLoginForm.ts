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
  const [requiresEmailVerification, setRequiresEmailVerification] = useState(false)

  const handleEmailChange = (event: ChangeEvent<HTMLInputElement>) => {
    setEmail(event.target.value)
    setErrors((prev) => ({ ...prev, email: undefined }))
    setServerError('')
    setRequiresEmailVerification(false)
  }

  const handlePasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setPassword(event.target.value)
    setErrors((prev) => ({ ...prev, password: undefined }))
    setServerError('')
    setRequiresEmailVerification(false)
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

  const handleVerifyEmail = () => {
    navigate(`/verify-email?email=${encodeURIComponent(email.trim())}`)
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setServerError('')
    setRequiresEmailVerification(false)

    if (!validateForm()) {
      return
    }

    setIsSubmitting(true)

    try {
      await login({ email: email.trim(), password })
      navigate('/profile')
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        const message = error.response?.data.message ?? 'Не вдалося увійти. Перевірте введені дані.'

        if (message.toLowerCase().includes('підтвердіть')) {
          setRequiresEmailVerification(true)
        }

        setServerError(message)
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
    requiresEmailVerification,
    setShowPassword,
    handleEmailChange,
    handlePasswordChange,
    handleSubmit,
    handleVerifyEmail,
  }
}

export default useLoginForm
