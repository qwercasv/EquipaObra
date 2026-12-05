import type { Equipo } from './types'

const fotografiasPorNombre: Record<string, string> = {
  'Andamio tubular': 'andamio',
  'Andamio multidireccional': 'andamio-aluminio',
  'Andamio plegable': 'andamio-aluminio',
  'Torre móvil': 'torre-movil',
  'Mezcladora 9 pies': 'mezcladora',
  'Mezcladora 11 pies': 'mezcladora',
  'Mezcladora eléctrica': 'mezcladora-portatil',
  'Mezcladora portátil': 'mezcladora-portatil',
  'Plancha compactadora': 'compactadora',
  'Apisonador': 'apisonador',
  'Rodillo vibratorio': 'rodillo',
  'Compactadora reversible': 'compactadora-reversible',
  'Generador 3 kW': 'generador',
  'Generador 5 kW': 'generador',
  'Generador 8 kW': 'generador',
  'Generador diésel': 'generador',
  'Rotomartillo': 'rotomartillo',
  'Demoledor': 'demoledor',
  'Cortadora de concreto': 'cortadora',
  'Vibrador de concreto': 'vibrador',
  'Esmeril angular': 'esmeril',
  'Taladro percutor': 'taladro',
}

export function fotografiaEquipo(equipo: Equipo): string {
  if (equipo.url) return equipo.url
  const fotografia = fotografiasPorNombre[equipo.nombre]
  return fotografia ? `/fotos/${fotografia}.jpg` : `https://placehold.co/700x480/e8edf0/243746?text=${encodeURIComponent(equipo.nombre)}`
}
