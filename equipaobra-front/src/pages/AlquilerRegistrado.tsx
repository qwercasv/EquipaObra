import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../services/api'
import type { Alquiler } from '../types'

export default function AlquilerRegistrado() {
  const { id } = useParams()
  const [alquiler,setAlquiler] = useState<Alquiler | null>(null)
  const [error,setError] = useState('')
  const [procesando, setProcesando] = useState(false)
  const [accion, setAccion] = useState<'anular' | 'devolver' | null>(null)
  async function cerrar() {
    if (!alquiler || !accion || procesando) return
    setProcesando(true)
    try {
      await api[accion](alquiler.id)
      setAlquiler(await api.alquiler(alquiler.id))
      setAccion(null)
    } catch (e) { setError(e instanceof Error ? e.message : 'No se pudo actualizar.') }
    finally { setProcesando(false) }
  }
  useEffect(() => { if(id) api.alquiler(Number(id)).then(setAlquiler).catch(e=>setError(e.message)) },[id])
  if(error) return <main className="container section-space"><div className="alert alert-danger">{error}</div></main>
  if(!alquiler) return <main className="container section-space">Cargando comprobante...</main>
  return <main className="container section-space">
    <div className="success-panel"><div className="success-icon"><i className="bi bi-check-lg" /></div><span className="eyebrow dark">REGISTRO EXITOSO</span><h1>Alquiler {alquiler.estado.toLowerCase()}</h1><p>Tu solicitud quedó registrada. Guarda el número de operación para consultar su estado.</p><div className="rental-number">Alquiler N.º {alquiler.id}</div></div>
    <div className="row justify-content-center"><div className="col-lg-8"><div className="summary-card">
      <div className="d-flex justify-content-between"><h2 className="h5">Resumen del alquiler</h2><span className={alquiler.estado === "Activo" ? "badge text-bg-success" : "badge text-bg-secondary"}>{alquiler.estado}</span></div>
      <p className="text-secondary">{alquiler.razonSocial} · RUC {alquiler.clienteRuc}</p>
      {alquiler.alquilerDetalles.map(d=><div className="summary-row" key={d.id}><span>{d.nombreEquipo} · {d.cantidad} unidad(es) · {d.dias} días{d.descuento>0?' · descuento aplicado':''}</span><strong>S/ {d.subtotal.toFixed(2)}</strong></div>)}
      <div className="summary-row"><span>Subtotal</span><strong>S/ {alquiler.subtotal.toFixed(2)}</strong></div><div className="summary-row"><span>Garantía</span><strong>S/ {alquiler.garantiaTotal.toFixed(2)}</strong></div><div className="summary-row total"><span>Total</span><strong>S/ {alquiler.total.toFixed(2)}</strong></div>
       {alquiler.estado === 'Activo' && <div className="mt-4">
        {!accion ? <div className="d-flex gap-2"><button className="btn btn-outline-danger" onClick={() => setAccion('anular')}>Anular alquiler</button><button className="btn btn-outline-primary" onClick={() => setAccion('devolver')}>Registrar devolución</button></div> :
        <div role="alert"><p>¿Confirmas {accion === 'anular' ? 'la anulación' : 'la devolución'}? Se repondrán las unidades.</p><button className="btn btn-warning me-2" disabled={procesando} onClick={cerrar}>{procesando ? 'Procesando...' : 'Sí, confirmar'}</button><button className="btn btn-secondary" disabled={procesando} onClick={() => setAccion(null)}>Volver</button></div>}
      </div>}
      <Link className="btn btn-primary mt-4"  to="/catalogo">Volver al catálogo</Link>
    </div></div></div>
  </main>
}
