import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

export default function ProfilePage() {
  const { token } = useAuth()
  const [profile, setProfile] = useState(null)
  const [form, setForm] = useState({ fullName: '', phoneNumber: '' })
  const [passwordForm, setPasswordForm] = useState({
    currentPassword: '',
    newPassword: '',
  })
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')

  const load = async () => {
    const data = await apiRequest('/api/profile/me', { token })
    setProfile(data)
    setForm({ fullName: data.fullName, phoneNumber: data.phoneNumber })
  }

  useEffect(() => {
    load().catch((err) => setError(err.message))
  }, [token])

  const updateProfile = async (event) => {
    event.preventDefault()
    try {
      const data = await apiRequest('/api/profile/me', {
        method: 'PUT',
        token,
        body: form,
      })
      setProfile(data)
      setMessage('Profile updated.')
      setError('')
    } catch (err) {
      setError(err.message)
    }
  }

  const changePassword = async (event) => {
    event.preventDefault()
    try {
      await apiRequest('/api/profile/change-password', {
        method: 'POST',
        token,
        body: passwordForm,
      })
      setPasswordForm({ currentPassword: '', newPassword: '' })
      setMessage('Password changed.')
      setError('')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="page-grid profile-grid">
      {error ? <p className="error-text">{error}</p> : null}
      {message ? <p className="success-text">{message}</p> : null}

      <SectionCard title="Profile" subtitle="Self-service account information">
        {profile ? (
          <div className="profile-summary">
            <div>
              <span>Name</span>
              <strong>{profile.fullName}</strong>
            </div>
            <div>
              <span>Email</span>
              <strong>{profile.email}</strong>
            </div>
            <div>
              <span>Role</span>
              <strong>{profile.roleName}</strong>
            </div>
          </div>
        ) : null}
      </SectionCard>

      <SectionCard title="Update Profile">
        <form className="stack-form" onSubmit={updateProfile}>
          <input
            value={form.fullName}
            onChange={(e) => setForm({ ...form, fullName: e.target.value })}
          />
          <input
            value={form.phoneNumber}
            onChange={(e) => setForm({ ...form, phoneNumber: e.target.value })}
          />
          <button className="primary-button">Save Profile</button>
        </form>
      </SectionCard>

      <SectionCard title="Change Password">
        <form className="stack-form" onSubmit={changePassword}>
          <input
            type="password"
            placeholder="Current password"
            value={passwordForm.currentPassword}
            onChange={(e) =>
              setPasswordForm({ ...passwordForm, currentPassword: e.target.value })
            }
          />
          <input
            type="password"
            placeholder="New password"
            value={passwordForm.newPassword}
            onChange={(e) =>
              setPasswordForm({ ...passwordForm, newPassword: e.target.value })
            }
          />
          <button className="primary-button">Update Password</button>
        </form>
      </SectionCard>
    </div>
  )
}
