import { useAuth } from '../contexts/AuthContext'
import { useNavigate } from 'react-router-dom'

function ProfilePage() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  if (!user) {
    return null
  }

  return (
    <main>
      <h1>Мій профіль</h1>

      <p>Ім'я: {user.displayName}</p>
      <p>Email: {user.email}</p>

      <button onClick={handleLogout}>Вийти</button>
    </main>
  )
}

export default ProfilePage
