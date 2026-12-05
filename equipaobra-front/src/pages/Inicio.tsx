import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../services/api'
import type { Equipo } from '../types'
import TarjetaEquipo from '../components/TarjetaEquipo'

export default function Inicio() {
  const [equipos, setEquipos] = useState<Equipo[]>([])
  const [error, setError] = useState('')
  useEffect(() => { api.equipos(undefined, undefined, true).then(setEquipos).catch(e => setError(e.message)) }, [])
  return <>
    <section className="hero">
      <div className="container hero-content">
        <span className="eyebrow"><i className="bi bi-shield-check me-2" />Equipos confiables para construir</span>
        <h1>Tu obra avanza.<br /><span>Nosotros ponemos el equipo.</span></h1>
        <p>Alquila maquinaria y equipos livianos con tarifas claras, garantía transparente y disponibilidad actualizada.</p>
        <Link className="btn btn-warning btn-lg" to="/catalogo">Explorar equipos <i className="bi bi-arrow-right ms-2" /></Link>
      </div>
      <div className="hero-stats container">
        <div><strong>01</strong><span>Elige tu equipo</span></div><div><strong>02</strong><span>Define días y cantidad</span></div><div><strong>03</strong><span>Recibe tu cotización</span></div>
      </div>
    </section>
    <section className="container section-space">
      <div className="section-heading"><div><span className="eyebrow dark">SELECCIÓN EQUIPAOBRA</span><h2>Equipos destacados</h2></div><Link to="/catalogo" className="text-link">Ver catálogo <i className="bi bi-arrow-up-right" /></Link></div>
      {error && <div className="alert alert-warning">{error}. Verifica que la API esté ejecutándose.</div>}
      <div className="row g-4">{equipos.slice(0,3).map(e => <div className="col-md-6 col-xl-4" key={e.id}><TarjetaEquipo equipo={e} /></div>)}</div>
      {!equipos.length && !error && <p className="text-secondary">Cargando equipos destacados...</p>}
    </section>
  </>
}
