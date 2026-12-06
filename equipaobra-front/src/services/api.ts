import type { Categoria, Equipo, Marca, Alquiler } from '../types'

const API_URL = (import.meta.env.VITE_API_URL || (import.meta.env.PROD ? '/api' : 'http://localhost:5067/api')).replace(/\/$/, '')

export class ApiError extends Error {
  errors: Record<string, string[]>
  constructor(message: string, errors: Record<string, string[]> = {}) { super(message); this.errors = errors }
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...options.headers },
  })
  if (!response.ok) {
    let message = `Error HTTP ${response.status}`
    let errors: Record<string, string[]> = {}
    try {
      const body = await response.json()
      message = body.detail || body.title || body.message || message
      if (body.errors) { errors = body.errors; message = Object.values(body.errors).flat().join(' ') }
    } catch { /* La respuesta puede no contener JSON. */ }
    throw new ApiError(message, errors)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export const api = {
  categorias: () => request<Categoria[]>('/Categorias'),
  marcas: () => request<Marca[]>('/Marcas'),
  equipos: (categoria?: number, marca?: number, destacados = false) => {
    const params = new URLSearchParams()
    if (categoria) params.set('idCategoria', String(categoria))
    if (marca) params.set('idMarca', String(marca))
    if (destacados) params.set('soloDestacados', 'true')
    const query = params.toString()
    return request<Equipo[]>(`/Equipos${query ? `?${query}` : ''}`)
  },
  equipo: (id: number) => request<Equipo>(`/Equipos/${id}`),
  crearAlquiler: (body: unknown) => request<Alquiler>('/Alquileres', { method: 'POST', body: JSON.stringify(body) }),
  anular: (id: number) => request<void>(`/Alquileres/${id}`, { method: "DELETE" }),
  devolver: (id: number) => request<void>(`/Alquileres/${id}/devolucion`, { method: "PATCH" }),
  alquiler: (id: number) => request<Alquiler>(`/Alquileres/${id}`),
}
