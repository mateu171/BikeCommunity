import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'

interface AppLayoutProps {
  children: React.ReactNode
}

function AppLayout({ children }: AppLayoutProps) {
  const { user, isAuthenticated, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <div className="min-h-screen bg-gray-50 text-gray-900">
      <header className="border-b border-gray-200 bg-white">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
          <Link to="/" className="text-2xl font-bold text-green-700">
            BikeCommunity
          </Link>

          <nav className="flex items-center gap-6">
            <Link to="/routes" className="hover:text-green-700">
              Маршрути
            </Link>

            <Link to="/rides" className="hover:text-green-700">
              Заїзди
            </Link>

            <Link to="/clubs" className="hover:text-green-700">
              Клуби
            </Link>

            <Link to="/activities" className="hover:text-green-700">
              Активності
            </Link>

            {isAuthenticated ? (
              <>
                <Link to="/profile" className="hover:text-green-700">
                  {user?.displayName}
                </Link>

                <button
                  onClick={handleLogout}
                  className="rounded-lg bg-green-700 px-4 py-2 text-white hover:bg-green-800"
                >
                  Вийти
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="hover:text-green-700">
                  Вхід
                </Link>

                <Link
                  to="/register"
                  className="rounded-lg bg-green-700 px-4 py-2 text-white hover:bg-green-800"
                >
                  Реєстрація
                </Link>
              </>
            )}
          </nav>
        </div>
      </header>

      <div className="mx-auto max-w-7xl px-6 py-8">{children}</div>
    </div>
  )
}

export default AppLayout
