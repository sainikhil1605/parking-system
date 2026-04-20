import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

const initialForm = {
  slotId: 1,
  timeSlotId: 1,
  bookingDate: '2026-04-20',
  vehicleType: 'Car',
}

export default function BookingsPage() {
  const { token, user } = useAuth()
  const [bookings, setBookings] = useState([])
  const [form, setForm] = useState(initialForm)
  const [error, setError] = useState('')

  const isCustomer = user.role === 'Customer'

  const load = async () => {
    const path = isCustomer ? '/api/bookings/me' : '/api/bookings'
    const data = await apiRequest(path, { token })
    setBookings(data)
  }

  useEffect(() => {
    load().catch((err) => setError(err.message))
  }, [token, isCustomer])

  const createBooking = async (event) => {
    event.preventDefault()
    try {
      await apiRequest('/api/bookings', {
        method: 'POST',
        token,
        body: {
          ...form,
          slotId: Number(form.slotId),
          timeSlotId: Number(form.timeSlotId),
        },
      })
      await load()
      setError('')
    } catch (err) {
      setError(err.message)
    }
  }

  const cancelBooking = async (bookingId) => {
    const path = isCustomer
      ? `/api/bookings/${bookingId}/cancel`
      : `/api/bookings/${bookingId}/admin-cancel`

    try {
      await apiRequest(path, { method: 'POST', token })
      await load()
      setError('')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="page-grid">
      <SectionCard title="Bookings" subtitle="Reservation lifecycle and control">
        {error ? <p className="error-text">{error}</p> : null}
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Ref</th>
                <th>Location</th>
                <th>Slot</th>
                <th>Date</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {bookings.map((booking) => (
                <tr key={booking.bookingId}>
                  <td>{booking.referenceCode}</td>
                  <td>{booking.locationName}</td>
                  <td>{booking.slotNumber}</td>
                  <td>{booking.bookingDate}</td>
                  <td>
                    <span
                      className={`status-pill status-${String(booking.status).toLowerCase()}`}
                    >
                      {booking.status}
                    </span>
                  </td>
                  <td>
                    {['PendingPayment', 'Confirmed'].includes(booking.status) ? (
                      <button
                        className="ghost-button compact"
                        onClick={() => cancelBooking(booking.bookingId)}
                      >
                        Cancel
                      </button>
                    ) : null}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </SectionCard>

      {(isCustomer || user.role === 'Admin') ? (
        <SectionCard title="Create Booking" subtitle="Manual reservation entry">
          <form className="stack-form" onSubmit={createBooking}>
            <input
              type="number"
              min="1"
              placeholder="Slot ID"
              value={form.slotId}
              onChange={(e) => setForm({ ...form, slotId: e.target.value })}
            />
            <input
              type="number"
              min="1"
              placeholder="Time Slot ID"
              value={form.timeSlotId}
              onChange={(e) => setForm({ ...form, timeSlotId: e.target.value })}
            />
            <input
              type="date"
              value={form.bookingDate}
              onChange={(e) => setForm({ ...form, bookingDate: e.target.value })}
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
            <button className="primary-button">Create Booking</button>
          </form>
        </SectionCard>
      ) : null}
    </div>
  )
}
