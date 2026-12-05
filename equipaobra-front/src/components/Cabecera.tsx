import { Link, NavLink } from 'react-router-dom'
import { useCotizacion } from '../contexto'

export default function Cabecera() {
  const { lineas } = useCotizacion()
  const cantidad = lineas.reduce((suma, linea) => suma + linea.cantidad, 0)
  return <header className="site-header">
    <nav className="navbar navbar-expand-lg navbar-dark">
      <div className="container">
        <Link className="navbar-brand fw-bold" to="/"><i className="bi bi-cone-striped me-2" />EQUIPA<span>OBRA</span></Link>
        <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#menuPrincipal" aria-controls="menuPrincipal" aria-expanded="false" aria-label="Abrir menú">
          <span className="navbar-toggler-icon" />
        </button>
        <div className="collapse navbar-collapse" id="menuPrincipal">
          <div className="navbar-nav ms-auto align-items-lg-center gap-lg-2">
            <NavLink className="nav-link" to="/">Inicio</NavLink>
            <NavLink className="nav-link" to="/catalogo">Equipos</NavLink>
            <Link className="btn btn-warning ms-lg-3 position-relative" to="/cotizacion">
              <i className="bi bi-clipboard-check me-2" />Mi cotización
              <span className="badge text-bg-dark ms-2">{cantidad}</span>
            </Link>
          </div>
        </div>
      </div>
    </nav>
  </header>
}
