import { fotografiaEquipo } from '../fotografias'
import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../services/api'
import { useCotizacion } from '../contexto'
import type { Equipo } from '../types'

export default function DetalleEquipo() {
  const { id } = useParams()
  const [equipo, setEquipo] = useState<Equipo | null>(null)
  const [error, setError] = useState('')
  const { agregar } = useCotizacion()
  useEffect(() => { if (id) api.equipo(Number(id)).then(setEquipo).catch(e => setError(e.message)) }, [id])
  if (error) return <main className="container section-space"><div className="alert alert-danger">{error}</div><Link to="/catalogo">Volver al catálogo</Link></main>
  if (!equipo) return <main className="container section-space">Cargando ficha del equipo...</main>
  return <main className="container section-space">
    <nav aria-label="breadcrumb"><ol className="breadcrumb"><li className="breadcrumb-item"><Link to="/catalogo">Catálogo</Link></li><li className="breadcrumb-item active">{equipo.nombre}</li></ol></nav>
    <article className="row g-5 align-items-center detail-layout">
      <div className="col-lg-6"><img className="detail-image" src={fotografiaEquipo(equipo)} alt={equipo.nombre} /><p className="small text-secondary mt-2">Fotografía referencial del tipo de equipo. <a href="/fotos/creditos.html">Fuente y créditos</a></p></div>
      <div className="col-lg-6">
        <span className="eyebrow dark">{equipo.categoria} · {equipo.marca}</span><h1 className="display-5 fw-bold mt-2">{equipo.nombre}</h1>
        <p className="text-secondary">{equipo.descripcion || 'Equipo para trabajos de construcción.'}</p>
        <div className="detail-price">S/ {equipo.tarifaDiaria.toFixed(2)} <small>/ día</small></div>
        <div className="spec-grid">
          <div><small>Garantía por unidad</small><strong>S/ {equipo.garantia.toFixed(2)}</strong></div>
          <div><small>Disponibilidad</small><strong>{equipo.unidadesDisponibles} unidades</strong></div>
          <div><small>Código</small><strong>{equipo.codigo}</strong></div>
          <div><small>Operador</small><strong>{equipo.requiereOperador ? 'Requerido' : 'No requerido'}</strong></div>
        </div>
        {equipo.requiereOperador && <div className="alert alert-info"><i className="bi bi-info-circle me-2" />Este equipo requiere operador.</div>}
        <button className="btn btn-primary btn-lg" disabled={!equipo.unidadesDisponibles} onClick={() => agregar(equipo)}>Agregar a mi cotización <i className="bi bi-plus-circle ms-2" /></button>
        <Link to="/catalogo" className="btn btn-link ms-3">Volver</Link>
      </div>
    </article>
  </main>
}
