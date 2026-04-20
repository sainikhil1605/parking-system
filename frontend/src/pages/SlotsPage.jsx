import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

const initialForm = { locationId: 1, slotNumber: '', vehicleType: 'Car' }

export default function SlotsPage() {
  const { token, user } = useAuth()
  const [slots, setSlots] = useState([])
  const [form, setForm] = useState(initialForm)
  const [error, setError] = useState('')

  const canManage = user.role === 'Admin'

  const load = async () => {
    const data = await apiRequest('/api/slots', { token })
    setSlots(data)
  }

  useEffect(() => {
    load().catch((err) => setError(err.message))
  }, [token])

  const createSlot = async (event) => {
    event.preventDefault()
    try {
      await apiRequest('/api/slots', {
        method: 'POST',
        token,
        body: { ...form, locationId: Number(form.locationId) },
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
      <SectionCard title="Parking Slots" subtitle="Inventory by operational state">
        {error ? <p className="error-text">{error}</p> : null}
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Slot</th>
                <th>Location</th>
                <th>Vehicle</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {slots.map((slot) => (
                <tr key={slot.slotId}>
                  <td>{slot.slotId}</td>
                  <td>{slot.slotNumber}</td>
                  <td>{slot.locationName}</td>
                  <td>{slot.vehicleType}</td>
                  <td>
                    <span
                      className={`status-pill status-${String(slot.status).toLowerCase()}`}
                    >
                      {slot.status}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </SectionCard>

      {canManage ? (
        <SectionCard title="Create Slot" subtitle="Attach new inventory to a location">
          <form className="stack-form" onSubmit={createSlot}>
            <input
              type="number"
              min="1"
              placeholder="Location ID"
              value={form.locationId}
              onChange={(e) => setForm({ ...form, locationId: e.target.value })}
              required
            />
            <input
              placeholder="Slot number"
              value={form.slotNumber}
              onChange={(e) => setForm({ ...form, slotNumber: e.target.value })}
              required
            />
            <select
              value={form.vehicleType}
              onChange={(e) => setForm({ ...form, vehicleType: e.target.value })}
            >
              <option>Car</option>
              <option>Bike</option>
              <option>EV</option>
              <option>SUV</option>
            </select>
            <button className="primary-button">Create Slot</button>
          </form>
        </SectionCard>
      ) : null}
    </div>
  )
}
