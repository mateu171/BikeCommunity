import { Outlet } from 'react-router-dom'

function AuthLayout() {
  return (
    <main className="flex min-h-screen items-center justify-center bg-gray-50 px-4 py-10">
      <div className="w-full max-w-md">
        <div className="mb-8 text-center">
          <h1 className="text-3xl font-bold text-green-700">BikeCommunity</h1>

          <p className="mt-2 text-sm text-gray-500">Твоя велосипедна спільнота</p>
        </div>

        <div className="rounded-2xl border border-gray-200 bg-white p-8 shadow-sm">
          <Outlet />
        </div>

        <p className="mt-6 text-center text-xs text-gray-400">© 2026 BikeCommunity</p>
      </div>
    </main>
  )
}

export default AuthLayout
