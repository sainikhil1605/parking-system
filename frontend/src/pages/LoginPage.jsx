import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../state/AuthContext.jsx'

export default function LoginPage() {
  const navigate = useNavigate()
  const { login, register } = useAuth()
  const [mode, setMode] = useState('login')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [form, setForm] = useState({
    fullName: '',
    email: 'admin@smartparking.local',
    phoneNumber: '',
    password: 'Admin@123',
    roleName: 'Customer',
  })

  const submit = async (event) => {
    event.preventDefault()
    setBusy(true)
    setError('')
    try {
      if (mode === 'login') {
        await login(form.email, form.password)
      } else {
        await register(form)
      }
      navigate('/')
    } catch (err) {
      setError(err.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="auth-shell">
      <div className="auth-hero">
        <p className="eyebrow">Urban Operations Suite</p>
        <h1>Smart Parking, without spreadsheet chaos.</h1>
        <p className="hero-copy">
          Manage locations, slots, bookings, access control, and entry-exit
          workflows from one interface.
        </p>
        <div className="hero-grid">
          <div className="hero-stat">
            <strong>4</strong>
            <span>Operational roles</span>
          </div>
          <div className="hero-stat">
            <strong>8</strong>
            <span>Core modules</span>
          </div>
          <div className="hero-stat">
            <strong>1</strong>
            <span>Shared control plane</span>
          </div>
        </div>
      </div>

      <form className="auth-card" onSubmit={submit}>
        <div className="toggle-row">
          <button
            type="button"
            className={mode === 'login' ? 'toggle active' : 'toggle'}
            onClick={() => setMode('login')}
          >
            Login
          </button>
          <button
            type="button"
            className={mode === 'register' ? 'toggle active' : 'toggle'}
            onClick={() => setMode('register')}
          >
            Register
          </button>
        </div>

        {mode === 'register' ? (
          <>
            <label>
              Full name
              <input
                value={form.fullName}
                onChange={(e) => setForm({ ...form, fullName: e.target.value })}
                required
              />
            </label>
            <label>
              Phone number
              <input
                value={form.phoneNumber}
                onChange={(e) =>
                  setForm({ ...form, phoneNumber: e.target.value })
                }
                required
              />
            </label>
            <label>
              Role
              <select
                value={form.roleName}
                onChange={(e) => setForm({ ...form, roleName: e.target.value })}
              >
                <option>Customer</option>
              </select>
            </label>
          </>
        ) : null}

        <label>
          Email
          <input
            type="email"
            value={form.email}
            onChange={(e) => setForm({ ...form, email: e.target.value })}
            required
          />
        </label>

        <label>
          Password
          <input
            type="password"
            value={form.password}
            onChange={(e) => setForm({ ...form, password: e.target.value })}
            required
          />
        </label>

        {error ? <p className="error-text">{error}</p> : null}

        <button className="primary-button" disabled={busy}>
          {busy ? 'Working...' : mode === 'login' ? 'Enter Workspace' : 'Create Account'}
        </button>

        <div className="hint-box">
          <p>Seeded admin login</p>
          <strong>admin@smartparking.local / Admin@123</strong>
        </div>
      </form>
    </div>
  )
}
