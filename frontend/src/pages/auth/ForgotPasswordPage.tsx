import { Mail, KeyRound, ArrowLeft } from 'lucide-react'
import { Link } from 'react-router-dom'

import FormInput from '@/components/ui/FormInput'
import useForgotPassword from '@/hooks/useForgotPassword'

function ForgotPasswordPage() {
  const { email, emailError, serverError, isSubmitting, handleEmailChange, handleSubmit } =
    useForgotPassword()
  return (
    <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4 py-3">
      <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-7 shadow-xl shadow-green-950/5 sm:px-8">
        <div className="mb-6 text-center">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-xl bg-green-100 text-green-700">
            <KeyRound size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Відновлення пароля</h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Забули пароль? Не хвилюйтеся. Введіть свою електронну пошту, і ми надішлемо код для
            відновлення доступу.
          </p>
        </div>

        <form onSubmit={handleSubmit} noValidate className="space-y-4">
          <FormInput
            id="email"
            name="email"
            label="Електронна пошта"
            type="email"
            placeholder="name@example.com"
            value={email}
            onChange={handleEmailChange}
            icon={<Mail size={18} />}
            autoComplete="email"
            error={emailError}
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
            {isSubmitting ? 'Надсилання коду...' : 'Надіслати код'}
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

export default ForgotPasswordPage
