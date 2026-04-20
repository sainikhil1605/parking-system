import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../state/AuthContext.jsx'

const navItems = [
  { to: '/', label: 'Overview', roles: ['Admin', 'Customer'] },
  { to: '/locations', label: 'Locations', roles: ['Admin', 'Customer'] },
  { to: '/slots', label: 'Slots', roles: ['Admin'] },
  { to: '/bookings', label: 'Bookings', roles: ['Admin', 'Customer'] },
  { to: '/admin', label: 'Admin', roles: ['Admin'] },
  { to: '/profile', label: 'Profile', roles: ['Admin', 'Customer'] },
]

export default function AppShell() {
  const { logout, user } = useAuth()
  const navigate = useNavigate()

  const visibleItems = navItems.filter((item) => item.roles.includes(user.role))

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand-block">
          <div className="brand-mark">P</div>
          <div>
            <p className="eyebrow">Smart Parking</p>
            <h1>Control Center</h1>
          </div>
        </div>
        <nav className="nav-list">
          {visibleItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.to === '/'}
              className={({ isActive }) =>
                `nav-item${isActive ? ' active' : ''}`
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
        <div className="sidebar-footer">
          <span className="pill">{user.role}</span>
          <button
            className="ghost-button"
            onClick={() => {
              logout()
              navigate('/login')
            }}
          >
            Sign out
          </button>
        </div>
      </aside>

      <main className="content">
        <header className="topbar">
          <div>
            <p className="eyebrow">Signed in as</p>
            <h2>{user.fullName}</h2>
          </div>
          <div className="topbar-card">
            <span>{user.email}</span>
          </div>
        </header>

        <Outlet />
      </main>
    </div>
  )
}
