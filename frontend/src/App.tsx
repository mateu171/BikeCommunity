import { BrowserRouter, Routes, Route } from 'react-router-dom'

import HomePage from './pages/HomePage'
import RoutesPage from './pages/RoutesPage'
import RidesPage from './pages/RidesPage'
import ClubsPage from './pages/ClubsPage'
import ActivitiesPage from './pages/ActivitiesPage'
import AnalyticsPage from './pages/AnalyticsPage'
import ProfilePage from './pages/ProfilePage'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/routes" element={<RoutesPage />} />
        <Route path="/rides" element={<RidesPage />} />
        <Route path="/clubs" element={<ClubsPage />} />
        <Route path="/activities" element={<ActivitiesPage />} />
        <Route path="/analytics" element={<AnalyticsPage />} />
        <Route path="/profile" element={<ProfilePage />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
