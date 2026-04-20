import { createContext, useContext, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { apiRequest } from '../utils/api.js'

const AuthContext = createContext(null)
const storageKey = 'smartparking-auth'

function parseJwt(token) {
  try {
    const payload = token.split('.')[1]
    return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')))
  } catch {
    return null
  }
}

function mapUser(authResponse) {
  const payload = parseJwt(authResponse.token)
  return {
    userId: authResponse.userId,
    fullName: authResponse.fullName,
    email: authResponse.email,
    role: authResponse.role,
    roleClaim:
      payload?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
      authResponse.role,
  }
}

export function AuthProvider({ children }) {
  const [token, setToken] = useState(null)
  const [user, setUser] = useState(null)
  const [initializing, setInitializing] = useState(true)

  useEffect(() => {
    const raw = localStorage.getItem(storageKey)
    if (raw) {
      const saved = JSON.parse(raw)
      setToken(saved.token)
      setUser(saved.user)
    }
    setInitializing(false)
  }, [])

  const login = async (email, password) => {
    const response = await apiRequest('/api/auth/login', {
      method: 'POST',
      body: { email, password },
    })

    const mappedUser = mapUser(response)
    setToken(response.token)
    setUser(mappedUser)
    localStorage.setItem(
      storageKey,
      JSON.stringify({ token: response.token, user: mappedUser }),
    )
  }

  const register = async (payload) => {
    const response = await apiRequest('/api/auth/register', {
      method: 'POST',
      body: payload,
    })

    const mappedUser = mapUser(response)
    setToken(response.token)
    setUser(mappedUser)
    localStorage.setItem(
      storageKey,
      JSON.stringify({ token: response.token, user: mappedUser }),
    )
  }

  const logout = () => {
    setToken(null)
    setUser(null)
    localStorage.removeItem(storageKey)
  }

  return (
    <AuthContext.Provider
      value={{ token, user, initializing, login, register, logout }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const value = useContext(AuthContext)
  if (!value) {
    throw new Error('useAuth must be used within AuthProvider')
  }
  return value
}

export function useRequireRole(...roles) {
  const navigate = useNavigate()
  const { user } = useAuth()

  useEffect(() => {
    if (user && roles.length > 0 && !roles.includes(user.role)) {
      navigate('/', { replace: true })
    }
  }, [navigate, roles, user])
}
