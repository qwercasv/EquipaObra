import { Link, useNavigate } from 'react-router-dom'
import { useCotizacion } from '../contexto'

export default function Cotizacion() {
  const { lineas, cambiar, quitar } = useCotizacion()
  const navegar = useNavigate()
  const subtotal = lineas.reduce((s, l) => {
    const bruto = l.cantidad * l.dias * l.equipo.tarifaDiaria
    return s + bruto - (l.dias > 14 ? bruto * .10 : 0)
  }, 0)
  const garantia = lineas.reduce((s, l) => s + l.cantidad * l.equipo.garantia, 0)
  return <main className="container section-space">
    <div className="page-intro"><span className="eyebrow dark">TU PROYECTO</span><h1>Mi cotización</h1><p>Ajusta las cantidades y los días. Los importes se calculan automáticamente.</p></div>
    {!lineas.length ? <div className="empty-state"><i className="bi bi-clipboard2-x" /><h2>Tu cotización está vacía</h2><p>Agrega equipos desde el catálogo para comenzar.</p><Link to="/catalogo" className="btn btn-primary">Explorar equipos</Link></div> :
    <div className="row g-4 align-items-start">
      <div className="col-lg-8">
        <div className="table-responsive quote-table"><table className="table align-middle">
          <thead><tr><th>Equipo</th><th>Cantidad</th><th>Días</th><th>Subtotal</th><th /></tr></thead>
          <tbody>{lineas.map(l => {
            const bruto = l.cantidad * l.dias * l.equipo.tarifaDiaria
            const descuento = l.dias > 14 ? bruto * .10 : 0
            return <tr key={l.equipo.id}>
              <td><strong>{l.equipo.nombre}</strong><small className="d-block text-secondary">{l.equipo.marca} · S/ {l.equipo.tarifaDiaria.toFixed(2)}/día</small>{descuento > 0 && <span className="badge text-bg-success mt-1">10% descuento aplicado</span>}</td>
              <td><input className="form-control form-control-sm quantity-input" type="number" min="1" max={Math.min(10,l.equipo.unidadesDisponibles)} value={l.cantidad} onChange={e => cambiar(l.equipo.id,{cantidad:Math.max(1,Math.min(Number(e.target.value),10,l.equipo.unidadesDisponibles))})} /></td>
              <td><input className="form-control form-control-sm quantity-input" type="number" min="1" max="30" value={l.dias} onChange={e => cambiar(l.equipo.id,{dias:Math.max(1,Math.min(30,Number(e.target.value)))})} /></td>
              <td className="fw-bold">S/ {(bruto-descuento).toFixed(2)}</td>
              <td><button className="btn btn-sm btn-outline-danger" onClick={() => quitar(l.equipo.id)} aria-label="Quitar equipo"><i className="bi bi-trash" /></button></td>
            </tr>
          })}</tbody>
        </table></div>
        <p className="small text-secondary"><i className="bi bi-info-circle me-1" />El descuento del 10% se aplica a cada línea cuyo alquiler supera los 14 días.</p>
      </div>
      <aside className="col-lg-4"><div className="summary-card">
        <h2 className="h5">Resumen de cotización</h2>
        <div className="summary-row"><span>Subtotal con descuentos</span><strong>S/ {subtotal.toFixed(2)}</strong></div>
        <div className="summary-row"><span>Garantía total</span><strong>S/ {garantia.toFixed(2)}</strong></div>
        <div className="summary-row total"><span>Total estimado</span><strong>S/ {(subtotal+garantia).toFixed(2)}</strong></div>
        <p className="small text-secondary mt-3">La garantía se calcula como cantidad × garantía por unidad. La API recalculará todos los importes al registrar el alquiler.</p>
        <button className="btn btn-warning w-100 mt-2" onClick={() => navegar('/confirmacion')}>Continuar con los datos <i className="bi bi-arrow-right ms-2" /></button>
      </div></aside>
    </div>}
  </main>
}
