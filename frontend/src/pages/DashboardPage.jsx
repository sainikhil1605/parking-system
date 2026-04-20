import { useEffect, useState } from 'react'
import SectionCard from '../components/SectionCard.jsx'
import { useAuth } from '../state/AuthContext.jsx'
import { apiRequest } from '../utils/api.js'

export default function DashboardPage() {
  const { token, user } = useAuth()
  const [locations, setLocations] = useState([])
  const [bookings, setBookings] = useState([])

  useEffect(() => {
    apiRequest('/api/locations').then(setLocations).catch(() => {})
    const bookingPath =
      user.role === 'Customer' ? '/api/bookings/me' : '/api/bookings'
    apiRequest(bookingPath, { token }).then(setBookings).catch(() => {})
  }, [token, user.role])

  const statCards = [
    { label: 'Locations', value: locations.length },
    {
      label: 'Available Slots',
      value: locations.reduce((sum, item) => sum + item.availableSlots, 0),
    },
    { label: user.role === 'Customer' ? 'My Bookings' : 'Visible Bookings', value: bookings.length },
  ]

  return (
    <div className="page-grid">
      <section className="hero-banner">
        <p className="eyebrow">Operations Snapshot</p>
        <h2>One live surface for parking inventory and booking control.</h2>
        <p>
          This interface sits on top of your ASP.NET Core API and exposes the
          current modules without requiring direct HTTP file usage.
        </p>
      </section>

      <div className="stats-grid">
        {statCards.map((card) => (
          <div key={card.label} className="metric-card">
            <span>{card.label}</span>
            <strong>{card.value}</strong>
          </div>
        ))}
      </div>

      <SectionCard title="Recent Locations" subtitle="Active parking sites">
        <div className="list-grid">
          {locations.map((location) => (
            <article key={location.locationId} className="data-tile">
              <h4>{location.name}</h4>
              <p>{location.city}</p>
              <small>
                {location.availableSlots} available / {location.totalSlots} total
              </small>
            </article>
          ))}
        </div>
      </SectionCard>

      <SectionCard title="Recent Bookings" subtitle="Latest visible reservations">
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Ref</th>
                <th>Location</th>
                <th>Slot</th>
                <th>Date</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {bookings.slice(0, 8).map((booking) => (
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
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </SectionCard>
    </div>
  )
}
