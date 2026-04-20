import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

const initialForm = { name: '', address: '', city: '' }

export default function LocationsPage() {
  const { token, user } = useAuth()
  const [locations, setLocations] = useState([])
  const [form, setForm] = useState(initialForm)
  const [error, setError] = useState('')

  const canManage = user.role === 'Admin'

  const load = async () => {
    const data = await apiRequest('/api/locations')
    setLocations(data)
  }

  useEffect(() => {
    load().catch((err) => setError(err.message))
  }, [])

  const createLocation = async (event) => {
    event.preventDefault()
    try {
      await apiRequest('/api/locations', {
        method: 'POST',
        token,
        body: form,
      })
      setForm(initialForm)
      await load()
      setError('')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="page-grid">
      <SectionCard
        title="Parking Locations"
        subtitle="Browse active sites and available capacity"
      >
        {error ? <p className="error-text">{error}</p> : null}
        <div className="list-grid">
          {locations.map((location) => (
            <article key={location.locationId} className="data-tile tall">
              <h4>{location.name}</h4>
              <p>{location.address}</p>
              <small>{location.city}</small>
              <div className="tile-footer">
                <span className="pill">{location.isActive ? 'Active' : 'Inactive'}</span>
                <span>{location.availableSlots}/{location.totalSlots} available</span>
              </div>
            </article>
          ))}
        </div>
      </SectionCard>

      {canManage ? (
        <SectionCard title="Create Location" subtitle="Admin and manager only">
          <form className="stack-form" onSubmit={createLocation}>
            <input
              placeholder="Location name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
            <input
              placeholder="Address"
              value={form.address}
              onChange={(e) => setForm({ ...form, address: e.target.value })}
              required
            />
            <input
              placeholder="City"
              value={form.city}
              onChange={(e) => setForm({ ...form, city: e.target.value })}
              required
            />
            <button className="primary-button">Create Location</button>
          </form>
        </SectionCard>
      ) : null}
    </div>
  )
}
