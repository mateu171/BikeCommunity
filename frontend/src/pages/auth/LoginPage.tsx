import { Link } from 'react-router-dom'
import { Eye, EyeOff, Mail, ArrowRight, AlertCircle, LockKeyhole } from 'lucide-react'

import FormInput from '@/components/ui/FormInput'
import useLoginForm from '@/hooks/useLoginForm'

function LoginPage() {
  const {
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
  } = useLoginForm()

  return (
    <div>
      <div className="mb-8">
        <h2 className="text-2xl font-bold tracking-tight text-gray-900">З поверненням!</h2>

        <p className="mt-2 text-sm text-gray-500">
          Увійдіть до свого облікового запису BikeCommunity.
        </p>
      </div>

      <form onSubmit={handleSubmit} noValidate className="space-y-5">
        <FormInput
          id="email"
          name="email"
          label="Електронна пошта"
          type="email"
          placeholder="name@example.com"
          value={email}
          onChange={handleEmailChange}
          error={errors.email}
          icon={<Mail size={18} />}
          autoComplete="email"
        />

        <div>
          <div className="mb-2 flex items-center justify-between">
            <label htmlFor="password" className="text-sm font-medium text-gray-700">
              Пароль
            </label>

            <Link
              to="/forgot-password"
              className="text-sm font-medium text-green-700 transition hover:text-green-800"
            >
              Забули пароль?
            </Link>
          </div>

          <div className="relative">
            <FormInput
              id="password"
              name="password"
              type={showPassword ? 'text' : 'password'}
              placeholder="Ваш пароль"
              value={password}
              onChange={handlePasswordChange}
              error={errors.password}
              icon={<LockKeyhole size={18} />}
              autoComplete="current-password"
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
        </div>

        {serverError && (
          <div
            role="alert"
            className="flex items-start gap-2 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
          >
            <AlertCircle size={18} className="mt-0.5 shrink-0" />
            {serverError}
          </div>
        )}

        {requiresEmailVerification && (
          <button
            type="button"
            onClick={handleVerifyEmail}
            className="w-full rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm font-semibold text-green-700 transition hover:bg-green-100"
          >
            Підтвердити пошту
          </button>
        )}

        <button
          type="submit"
          disabled={isSubmitting}
          className="flex w-full items-center justify-center gap-2 rounded-xl bg-green-700 px-4 py-3 text-sm font-semibold text-white transition hover:bg-green-800 focus:ring-2 focus:ring-green-600 focus:ring-offset-2 focus:outline-none disabled:cursor-not-allowed disabled:opacity-60"
        >
          {isSubmitting ? 'Виконується вхід...' : 'Увійти'}

          {!isSubmitting && <ArrowRight size={18} />}
        </button>
      </form>

      <div className="mt-7 border-t border-gray-100 pt-6 text-center">
        <p className="text-sm text-gray-600">
          Ще не маєте облікового запису?{' '}
          <Link
            to="/register"
            className="font-semibold text-green-700 transition hover:text-green-800"
          >
            Зареєструватися
          </Link>
        </p>
      </div>
    </div>
  )
}

export default LoginPage
