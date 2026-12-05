import { fotografiaEquipo } from '../fotografias'
import { Link } from 'react-router-dom'
import type { Equipo } from '../types'
import { useCotizacion } from '../contexto'

export default function TarjetaEquipo({ equipo }: { equipo: Equipo }) {
  const { agregar } = useCotizacion()
  return <article className="card equipment-card h-100">
    <div className="equipment-image">
      <img loading="lazy" src={fotografiaEquipo(equipo)} alt={equipo.nombre} />
      {equipo.destacado && <span className="badge text-bg-warning image-badge">Destacado</span>}
    </div>
    <div className="card-body d-flex flex-column">
      <div className="small text-secondary mb-2">{equipo.categoria} · {equipo.marca}</div>
      <h2 className="h5 card-title">{equipo.nombre}</h2>
      <p className="text-secondary small flex-grow-1">{equipo.descripcion || 'Equipo disponible para proyectos de construcción.'}</p>
      <div className="d-flex justify-content-between align-items-end mb-3">
        <div><span className="price">S/ {equipo.tarifaDiaria.toFixed(2)}</span><small className="d-block text-secondary">por día</small></div>
        <span className={`stock ${equipo.unidadesDisponibles ? '' : 'out'}`}>{equipo.unidadesDisponibles} disp.</span>
      </div>
      <div className="d-flex gap-2">
        <Link className="btn btn-outline-dark flex-fill" to={`/equipo/${equipo.id}`}>Ver detalle</Link>
        <button className="btn btn-primary" disabled={!equipo.unidadesDisponibles} onClick={() => agregar(equipo)} aria-label="Agregar a cotización"><i className="bi bi-plus-lg" /></button>
      </div>
    </div>
  </article>
}
