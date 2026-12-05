export interface Equipo {
  id: number
  idCategoria: number
  idMarca: number
  codigo: string
  nombre: string
  descripcion?: string | null
  tarifaDiaria: number
  garantia: number
  unidadesDisponibles: number
  requiereOperador: boolean
  url?: string | null
  destacado: boolean
  activo: boolean
  categoria: string
  marca: string
}
export interface Categoria { id: number; nombre: string }
export interface Marca { id: number; nombre: string; paisOrigen?: string | null }
export interface LineaCotizacion { equipo: Equipo; cantidad: number; dias: number }
export interface Alquiler {
  id: number; fecha: string; clienteRuc: string; razonSocial: string; correo: string;
  telefono: string; direccionObra: string; fechaInicio: string; subtotal: number;
  garantiaTotal: number; total: number; estado: string;
  alquilerDetalles: Array<{ id: number; idEquipo: number; nombreEquipo: string; cantidad: number; dias: number; tarifaDiaria: number; descuento: number; subtotal: number }>
}
