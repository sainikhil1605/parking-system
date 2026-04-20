import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth, useRequireRole } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

export default function AdminPage() {
  useRequireRole('Admin')
  const { token } = useAuth()
  const [roles, setRoles] = useState([])
  const [users, setUsers] = useState([])
  const [timeSlots, setTimeSlots] = useState([])
  const [error, setError] = useState('')

  const load = async () => {
    const [rolesData, usersData, timeSlotsData] = await Promise.all([
      apiRequest('/api/admin/roles', { token }),
      apiRequest('/api/admin/users', { token }),
      apiRequest('/api/admin/time-slots', { token }),
    ])

    setRoles(rolesData)
    setUsers(usersData)
    setTimeSlots(timeSlotsData)
  }

  useEffect(() => {
    load().catch((err) => setError(err.message))
  }, [token])

  return (
    <div className="page-grid admin-grid">
      {error ? <p className="error-text">{error}</p> : null}

      <SectionCard title="Roles" subtitle="Authorization master data">
        <div className="list-grid">
          {roles.map((role) => (
            <article key={role.roleId} className="data-tile">
              <h4>{role.roleName}</h4>
              <p>{role.description || 'No description'}</p>
              <small>{role.userCount} users</small>
            </article>
          ))}
        </div>
      </SectionCard>

      <SectionCard title="Users" subtitle="System accounts and assigned roles">
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Role</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.userId}>
                  <td>{user.fullName}</td>
                  <td>{user.email}</td>
                  <td>{user.roleName}</td>
                  <td>{user.isActive ? 'Active' : 'Inactive'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </SectionCard>

      <SectionCard title="Time Slots" subtitle="Reusable booking windows">
        <div className="list-grid">
          {timeSlots.map((slot) => (
            <article key={slot.timeSlotId} className="data-tile">
              <h4>{slot.name}</h4>
              <p>
                {slot.startTime} - {slot.endTime}
              </p>
            </article>
          ))}
        </div>
      </SectionCard>
    </div>
  )
}
