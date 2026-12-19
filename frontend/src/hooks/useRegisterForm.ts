import { authService, type ApiErrorResponse } from '@/services/authService'
import {
  validateConfirmPassword,
  validateDisplayName,
  validateEmail,
  validatePassword,
  type RegisterFormErrors,
} from '@/utils/validation/registerValidation'
import axios from 'axios'
import { useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'

function useRegisterForm() {
  const navigate = useNavigate()

  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')

  const [errors, setErrors] = useState<RegisterFormErrors>({})
  const [serverError, setServerError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleDisplayNameChange = (event: ChangeEvent<HTMLInputElement>) => {
    setDisplayName(event.target.value)
    setErrors((prev) => ({ ...prev, displayName: undefined }))
    setServerError('')
  }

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

  const handleConfirmPasswordChange = (event: ChangeEvent<HTMLInputElement>) => {
    setConfirmPassword(event.target.value)
    setErrors((prev) => ({ ...prev, confirmPassword: undefined }))
    setServerError('')
  }

  const validateForm = () => {
    const newErrors: RegisterFormErrors = {
      displayName: validateDisplayName(displayName),
      email: validateEmail(email),
      password: validatePassword(password),
      confirmPassword: validateConfirmPassword(password, confirmPassword),
    }

    if (!newErrors.displayName) {
      delete newErrors.displayName
    }

    if (!newErrors.email) {
      delete newErrors.email
    }

    if (!newErrors.password) {
      delete newErrors.password
    }

    if (!newErrors.confirmPassword) {
      delete newErrors.confirmPassword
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
      await authService.register({
        displayName: displayName.trim(),
        email: email.trim(),
        password,
        confirmPassword,
      })
      navigate(`/verify-email?email=${encodeURIComponent(email)}`)
    } catch (error) {
      if (axios.isAxiosError<ApiErrorResponse>(error)) {
        const errors = error.response?.data.errors

        if (errors) {
          setServerError(Object.values(errors).flat().join(' '))
        } else {
          setServerError(error.response?.data.message ?? 'Не вдалося створити обліковий запис.')
        }
      } else {
        setServerError('Сталася непередбачення помилка.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return {
    displayName,
    email,
    password,
    confirmPassword,
    errors,
    serverError,
    isSubmitting,
    handleDisplayNameChange,
    handleEmailChange,
    handlePasswordChange,
    handleConfirmPasswordChange,
    handleSubmit,
  }
}

export default useRegisterForm
