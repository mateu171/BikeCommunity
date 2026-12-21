import { useLocation } from 'react-router-dom'
import { LockKeyhole, KeyRound, Mail, ArrowLeft, Eye, EyeOff } from 'lucide-react'
import { Link } from 'react-router-dom'

import FormInput from '@/components/ui/FormInput'
import useResetPassword from '@/hooks/useResetPassword'

interface ResetPasswordLocationState {
  email: string
  token: string
}

function ResetPasswordPage() {
  const location = useLocation()
  const state = location.state as ResetPasswordLocationState | null

  const email = state?.email ?? ''
  const token = state?.token ?? ''

  const {
    newPassword,
    confirmPassword,
    errors,
    serverError,
    isSubmitting,
    showPassword,
    showConfirmPassword,
    handlePasswordChange,
    handleConfirmPasswordChange,
    togglePasswordVisibility,
    toggleConfirmPasswordVisibility,
    handleSubmit,
  } = useResetPassword(email, token)

  if (!email || !token) {
    return (
      <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4">
        <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-7 text-center shadow-xl shadow-green-950/5 sm:px-8">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-xl bg-red-100 text-red-600">
            <LockKeyhole size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Посилання недійсне</h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Посилання на відновлення пароля недійсне або застаріло. Почніть процедуру заново.
          </p>

          <Link
            to="/forgot-password"
            className="mt-5 inline-flex items-center gap-2 text-sm font-medium text-green-700 transition-colors hover:text-green-800"
          >
            <ArrowLeft size={16} />
            Відновити пароль
          </Link>
        </div>
      </main>
    )
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4 py-3">
      <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-7 shadow-xl shadow-green-950/5 sm:px-8">
        <div className="mb-6 text-center">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-xl bg-green-100 text-green-700">
            <KeyRound size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Новий пароль</h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Створіть новий пароль для свого облікового запису.
          </p>

          <div className="mt-3 flex items-center justify-center gap-2 text-sm text-gray-500">
            <Mail size={16} />
            <span>{email}</span>
          </div>
        </div>

        <form onSubmit={handleSubmit} noValidate className="space-y-4">
          <FormInput
            id="newPassword"
            name="newPassword"
            label="Новий пароль"
            type={showPassword ? 'text' : 'password'}
            placeholder="Введіть новий пароль"
            value={newPassword}
            onChange={handlePasswordChange}
            icon={<LockKeyhole size={18} />}
            autoComplete="new-password"
            error={errors.newPassword}
            rightElement={
              <button
                type="button"
                onClick={togglePasswordVisibility}
                className="flex items-center justify-center text-gray-400 transition-colors hover:text-gray-600"
                aria-label={showPassword ? 'Приховати пароль' : 'Показати пароль'}
              >
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            }
          />

          <FormInput
            id="confirmPassword"
            name="confirmPassword"
            label="Повторіть новий пароль"
            type={showConfirmPassword ? 'text' : 'password'}
            placeholder="Повторіть новий пароль"
            value={confirmPassword}
            onChange={handleConfirmPasswordChange}
            icon={<LockKeyhole size={18} />}
            autoComplete="new-password"
            error={errors.confirmPassword}
            rightElement={
              <button
                type="button"
                onClick={toggleConfirmPasswordVisibility}
                className="flex items-center justify-center text-gray-400 transition-colors hover:text-gray-600"
                aria-label={showConfirmPassword ? 'Приховати пароль' : 'Показати пароль'}
              >
                {showConfirmPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            }
          />

          {serverError && (
            <div
              role="alert"
              className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700"
            >
              {serverError}
            </div>
          )}

          <button
            type="submit"
            disabled={isSubmitting}
            className="flex w-full items-center justify-center rounded-xl bg-green-700 px-4 py-3 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-green-800 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isSubmitting ? 'Збереження...' : 'Змінити пароль'}
          </button>
        </form>

        <div className="mt-5 border-t border-gray-100 pt-5 text-center">
          <Link
            to="/login"
            className="inline-flex items-center gap-2 text-sm font-medium text-green-700 transition-colors hover:text-green-800"
          >
            <ArrowLeft size={16} />
            Повернутися до входу
          </Link>
        </div>
      </div>
    </main>
  )
}

export default ResetPasswordPage
