import { Link } from 'react-router-dom'
import { ArrowLeft, KeyRound, ShieldCheck } from 'lucide-react'

import FormInput from '@/components/ui/FormInput'
import useVerifyPasswordReset from '@/hooks/useVerifyPasswordReset'

function VerifyPasswordResetPage() {
  const { email, code, serverError, isSubmitting, handleCodeChange, handleSubmit } =
    useVerifyPasswordReset()

  return (
    <main className="flex min-h-screen items-center justify-center bg-[#f4f7f4] px-4 py-3">
      <div className="w-full max-w-[420px] rounded-2xl border border-gray-100 bg-white px-6 py-7 shadow-xl shadow-green-950/5 sm:px-8">
        <div className="mb-6 text-center">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-xl bg-green-100 text-green-700">
            <ShieldCheck size={25} />
          </div>

          <h1 className="text-xl font-bold tracking-tight text-gray-900">Перевірка коду</h1>

          <p className="mt-2 text-sm leading-relaxed text-gray-500">
            Введіть шестизначний код, який ми надіслали на вашу електронну пошту.
          </p>

          <div className="mt-3 flex items-center justify-center gap-2 text-sm text-gray-500">
            <KeyRound size={16} />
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
            icon={<KeyRound size={18} />}
            inputMode="numeric"
            autoComplete="one-time-code"
            maxLength={6}
            required
            className="text-center font-semibold tracking-[0.35em]"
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
            disabled={isSubmitting || code.length !== 6}
            className="flex w-full items-center justify-center rounded-xl bg-green-700 px-4 py-3 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-green-800 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isSubmitting ? 'Перевірка...' : 'Підтвердити код'}
          </button>
        </form>

        <div className="mt-5 border-t border-gray-100 pt-5 text-center">
          <Link
            to="/forgot-password"
            className="inline-flex items-center gap-2 text-sm font-medium text-green-700 transition-colors hover:text-green-800"
          >
            <ArrowLeft size={16} />
            Повернутися назад
          </Link>
        </div>
      </div>
    </main>
  )
}

export default VerifyPasswordResetPage
