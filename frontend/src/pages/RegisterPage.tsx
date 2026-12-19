import { useState } from 'react'
import { Link } from 'react-router-dom'
import { UserRound, Mail, LockKeyhole, Eye, EyeOff, UserPlus } from 'lucide-react'

import FormInput from '@/components/ui/FormInput'
import useRegisterForm from '@/hooks/useRegisterForm'

function RegisterPage() {
  const {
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
  } = useRegisterForm()

  const [showPassword, setShowPassword] = useState(false)
  const [showConfirmPassword, setShowConfirmPassword] = useState(false)

  return (
    <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4 py-3">
      <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-6 shadow-xl shadow-green-950/5 sm:px-8">
        <div className="mb-5 text-center">
          <div className="mx-auto mb-3 flex h-11 w-11 items-center justify-center rounded-xl bg-green-100 text-green-700">
            <UserPlus size={23} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Створення акаунта</h1>

          <p className="mt-1 text-xs text-gray-500">Приєднуйтеся до спільноти велолюбителів</p>
        </div>

        <form onSubmit={handleSubmit} noValidate className="space-y-3">
          <FormInput
            id="displayName"
            name="displayName"
            label="Ім'я"
            type="text"
            placeholder="Ваше ім'я"
            value={displayName}
            onChange={handleDisplayNameChange}
            error={errors.displayName}
            icon={<UserRound size={17} />}
            autoComplete="name"
          />

          <FormInput
            id="email"
            name="email"
            label="Електронна пошта"
            type="email"
            placeholder="name@example.com"
            value={email}
            onChange={handleEmailChange}
            error={errors.email}
            icon={<Mail size={17} />}
            autoComplete="email"
          />

          <div className="relative">
            <FormInput
              id="password"
              name="password"
              label="Пароль"
              type={showPassword ? 'text' : 'password'}
              placeholder="Створіть пароль"
              value={password}
              onChange={handlePasswordChange}
              error={errors.password}
              icon={<LockKeyhole size={17} />}
              autoComplete="new-password"
              rightElement={
                <button
                  type="button"
                  onClick={() => setShowPassword((prev) => !prev)}
                  className="text-gray-400 transition-colors hover:text-gray-700"
                  aria-label={showPassword ? 'Приховати пароль' : 'Показати пароль'}
                >
                  {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
                </button>
              }
            />
          </div>

          <div className="relative">
            <FormInput
              id="confirmPassword"
              name="confirmPassword"
              label="Підтвердження пароля"
              type={showConfirmPassword ? 'text' : 'password'}
              placeholder="Повторіть пароль"
              value={confirmPassword}
              onChange={handleConfirmPasswordChange}
              error={errors.confirmPassword}
              icon={<LockKeyhole size={17} />}
              autoComplete="new-password"
              rightElement={
                <button
                  type="button"
                  onClick={() => setShowConfirmPassword((prev) => !prev)}
                  className="text-gray-400 transition-colors hover:text-gray-700"
                  aria-label={showConfirmPassword ? 'Приховати пароль' : 'Показати пароль'}
                >
                  {showConfirmPassword ? <EyeOff size={18} /> : <Eye size={18} />}
                </button>
              }
            />
          </div>

          <div className="rounded-lg bg-green-50 px-3 py-2">
            <p className="text-xs leading-relaxed text-green-800">
              Мінімум 8 символів, велика й мала літера та цифра.
            </p>
          </div>

          {serverError && (
            <div
              role="alert"
              className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-xs text-red-700"
            >
              {serverError}
            </div>
          )}

          <button
            type="submit"
            disabled={isSubmitting}
            className="flex w-full items-center justify-center rounded-xl bg-green-700 px-4 py-2.5 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-green-800 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isSubmitting ? 'Створення акаунта...' : 'Зареєструватися'}
          </button>
        </form>

        <div className="mt-4 border-t border-gray-100 pt-4 text-center">
          <p className="text-xs text-gray-500">
            Уже маєте обліковий запис?{' '}
            <Link
              to="/login"
              className="font-semibold text-green-700 transition-colors hover:text-green-800"
            >
              Увійти
            </Link>
          </p>
        </div>
      </div>
    </main>
  )
}

export default RegisterPage
