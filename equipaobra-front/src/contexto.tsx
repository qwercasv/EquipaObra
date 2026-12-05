import { createContext, useContext, useMemo, useState, useEffect, type ReactNode } from 'react'
import type { Equipo, LineaCotizacion } from './types'

interface CotizacionContexto {
  lineas: LineaCotizacion[]
  agregar: (equipo: Equipo) => void
  cambiar: (idEquipo: number, cambios: Partial<Pick<LineaCotizacion, 'cantidad' | 'dias'>>) => void
  quitar: (idEquipo: number) => void
  limpiar: () => void
}
const Contexto = createContext<CotizacionContexto | null>(null)

export function ProveedorCotizacion({ children }: { children: ReactNode }) {
  const [lineas, setLineas] = useState<LineaCotizacion[]>(() => {
    try {
      const saved = JSON.parse(localStorage.getItem('equipaobra-cotizacion') || '[]')
      return Array.isArray(saved) ? saved.filter(l => l?.equipo?.id && Number.isInteger(l.cantidad) && l.cantidad >= 1 && l.cantidad <= 10 && Number.isInteger(l.dias) && l.dias >= 1 && l.dias <= 30) : []
    } catch { return [] }
  })
  useEffect(() => { localStorage.setItem('equipaobra-cotizacion', JSON.stringify(lineas)) }, [lineas])
  const valor = useMemo(() => ({
    lineas,
    agregar: (equipo: Equipo) => setLineas(actual => {
      const existente = actual.find(l => l.equipo.id === equipo.id)
      if (existente) return actual.map(l => l.equipo.id === equipo.id
        ? { ...l, cantidad: Math.min(l.cantidad + 1, Math.min(10, equipo.unidadesDisponibles)) } : l)
      return [...actual, { equipo, cantidad: 1, dias: 1 }]
    }),
    cambiar: (idEquipo: number, cambios: Partial<Pick<LineaCotizacion, 'cantidad' | 'dias'>>) =>
      setLineas(actual => actual.map(l => l.equipo.id === idEquipo ? { ...l, ...cambios } : l)),
    quitar: (idEquipo: number) => setLineas(actual => actual.filter(l => l.equipo.id !== idEquipo)),
    limpiar: () => setLineas([]),
  }), [lineas])
  return <Contexto.Provider value={valor}>{children}</Contexto.Provider>
}
export function useCotizacion() {
  const contexto = useContext(Contexto)
  if (!contexto) throw new Error('useCotizacion debe usarse dentro de ProveedorCotizacion')
  return contexto
}
