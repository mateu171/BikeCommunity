import { Link } from 'react-router-dom'
import { ArrowLeft, MailCheck, ShieldCheck } from 'lucide-react'

import FormInput from '@/components/ui/FormInput'
import useVerifyEmail from '@/hooks/useVerifyEmail'

function VerifyEmailPage() {
  const {
    email,
    code,
    message,
    error,
    isSubmitting,
    isResending,
    handleCodeChange,
    handleSubmit,
    handleResendCode,
  } = useVerifyEmail()

  if (!email) {
    return (
      <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4">
        <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-7 text-center shadow-xl shadow-green-950/5 sm:px-8">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-xl bg-red-100 text-red-600">
            <MailCheck size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">
            Неможливо підтвердити пошту
          </h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Адреса електронної пошти відсутня. Будь ласка, почніть реєстрацію заново.
          </p>

          <Link
            to="/register"
            className="mt-5 inline-flex items-center gap-2 text-sm font-medium text-green-700 transition-colors hover:text-green-800"
          >
            <ArrowLeft size={16} />
            Повернутися до реєстрації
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
            <ShieldCheck size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Підтвердження пошти</h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Ми надіслали шестизначний код підтвердження на вашу електронну пошту.
          </p>

          <div className="mt-3 flex items-center justify-center gap-2 text-sm text-gray-500">
            <MailCheck size={16} />
            <span>{email}</span>
          </div>
        </div>

        <form onSubmit={handleSubmit} noValidate className="space-y-4">
          <FormInput
            id="code"
            name="code"
            label="Код підтвердження"
            type="text"
            placeholder="000000"
            value={code}
            onChange={handleCodeChange}
            icon={<ShieldCheck size={18} />}
            inputMode="numeric"
            autoComplete="one-time-code"
            maxLength={6}
            required
            className="text-center font-semibold tracking-[0.35em]"
          />

          {message && (
            <div
              role="status"
              className="rounded-lg border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-700"
            >
              {message}
            </div>
          )}

          {error && (
            <div
              role="alert"
              className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700"
            >
              {error}
            </div>
          )}

          <button
            type="submit"
            disabled={isSubmitting || code.length !== 6}
            className="flex w-full items-center justify-center rounded-xl bg-green-700 px-4 py-3 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-green-800 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isSubmitting ? 'Перевірка...' : 'Підтвердити пошту'}
          </button>
        </form>

        <div className="mt-5 text-center">
          <p className="text-sm text-gray-500">Не отримали код?</p>

          <button
            type="button"
            onClick={handleResendCode}
            disabled={isResending || isSubmitting}
            className="mt-2 text-sm font-semibold text-green-700 transition-colors hover:text-green-800 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isResending ? 'Надсилання...' : 'Надіслати код повторно'}
          </button>
        </div>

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

export default VerifyEmailPage
