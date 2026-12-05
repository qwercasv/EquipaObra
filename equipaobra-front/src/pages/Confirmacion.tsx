import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useCotizacion } from '../contexto'
import { api, ApiError } from '../services/api'

const manana = () => { const d = new Date(); d.setDate(d.getDate()+1); return `${d.getFullYear()}-${String(d.getMonth()+1).padStart(2,'0')}-${String(d.getDate()).padStart(2,'0')}` }

export default function Confirmacion() {
  const { lineas, limpiar } = useCotizacion()
  const navegar = useNavigate()
  const [error,setError] = useState('')
  const [errores, setErrores] = useState<Record<string, string[]>>({})
  const [enviando,setEnviando] = useState(false)
  const [datos,setDatos] = useState({clienteRuc:'',razonSocial:'',correo:'',telefono:'',direccionObra:'',fechaInicio:manana()})
  const actualizar = (campo: keyof typeof datos, valor: string) => setDatos(actual => ({...actual,[campo]:valor}))
  async function enviar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (!lineas.length) { setError('Agrega al menos un equipo a la cotización.'); return }
    if (enviando) return
    setErrores({})
    setEnviando(true); setError('')
    try {
      const alquiler = await api.crearAlquiler({
        ...datos,
        fechaInicio: new Date(`${datos.fechaInicio}T12:00:00`).toISOString(),
        alquilerDetalles: lineas.map(l => ({idEquipo:l.equipo.id,cantidad:l.cantidad,dias:l.dias}))
      })
      limpiar()
      navegar(`/alquiler/${alquiler.id}`, { replace: true })
    } catch (err) { if (err instanceof ApiError) setErrores(err.errors); setError(err instanceof Error ? err.message : 'No se pudo registrar el alquiler.') }
    finally { setEnviando(false) }
  }
  if (!lineas.length) return <main className="container section-space"><div className="alert alert-info">Primero agrega equipos a tu cotización.</div><Link to="/catalogo">Ir al catálogo</Link></main>
  return <main className="container section-space">
    <div className="page-intro"><span className="eyebrow dark">ÚLTIMO PASO</span><h1>Datos de la empresa y de la obra</h1><p>Completa los datos para registrar tu alquiler y recibir tu comprobante.</p></div>
    <div className="row g-4">
      <div className="col-lg-8"><form className="form-panel" onSubmit={enviar}>
        <div className="row g-3">
          <div className="col-md-6"><label className="form-label">RUC *</label><input className="form-control" required pattern="(10|20)[0-9]{9}" maxLength={11} minLength={11} value={datos.clienteRuc} onChange={e=>actualizar('clienteRuc',e.target.value)} placeholder="20123456789" />{errores["ClienteRuc"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
          <div className="col-md-6"><label className="form-label">Razón social *</label><input className="form-control" required maxLength={150} value={datos.razonSocial} onChange={e=>actualizar('razonSocial',e.target.value)} />{errores["RazonSocial"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
          <div className="col-md-6"><label className="form-label">Correo *</label><input className="form-control" type="email" required maxLength={100} value={datos.correo} onChange={e=>actualizar('correo',e.target.value)} />{errores["Correo"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
          <div className="col-md-6"><label className="form-label">Teléfono *</label><input className="form-control" required maxLength={20} value={datos.telefono} onChange={e=>actualizar('telefono',e.target.value)} />{errores["Telefono"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
          <div className="col-12"><label className="form-label">Dirección de la obra *</label><input className="form-control" required maxLength={200} value={datos.direccionObra} onChange={e=>actualizar('direccionObra',e.target.value)} placeholder="Dirección, distrito, provincia" />{errores["DireccionObra"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
          <div className="col-md-6"><label className="form-label">Fecha de inicio *</label><input className="form-control" type="date" required min={manana()} value={datos.fechaInicio} onChange={e=>actualizar('fechaInicio',e.target.value)} />{errores["FechaInicio"]?.map(m => <div className="text-danger small" key={m}>{m}</div>)}</div>
        </div>
        {error && <div className="alert alert-danger mt-3">{error}</div>}
        <div className="d-flex flex-wrap gap-2 mt-4"><button className="btn btn-warning btn-lg" disabled={enviando}>{enviando ? 'Registrando...' : 'Confirmar alquiler'} <i className="bi bi-check2-circle ms-2" /></button><Link to="/cotizacion" className="btn btn-outline-secondary btn-lg">Volver</Link></div>
      </form></div>
      <aside className="col-lg-4"><div className="summary-card"><h2 className="h5">Equipos solicitados</h2>{lineas.map(l=><div className="summary-row" key={l.equipo.id}><span>{l.equipo.nombre} ({l.cantidad} × {l.dias} días)</span><strong>S/ {(l.cantidad*l.dias*l.equipo.tarifaDiaria*(l.dias > 14 ? 0.9 : 1)).toFixed(2)}</strong></div>)}<p className="small text-secondary mt-3">El total definitivo y la disponibilidad se confirman al registrar el alquiler.</p></div></aside>
    </div>
  </main>
}
