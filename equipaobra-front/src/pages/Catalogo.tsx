import { useEffect, useState } from 'react'
import { api } from '../services/api'
import type { Categoria, Equipo, Marca } from '../types'
import TarjetaEquipo from '../components/TarjetaEquipo'

export default function Catalogo() {
  const [categorias, setCategorias] = useState<Categoria[]>([])
  const [marcas, setMarcas] = useState<Marca[]>([])
  const [equipos, setEquipos] = useState<Equipo[]>([])
  const [categoria, setCategoria] = useState('')
  const [marca, setMarca] = useState('')
  const [error, setError] = useState('')
  useEffect(() => {
    Promise.all([api.categorias(), api.marcas()]).then(([c, m]) => { setCategorias(c); setMarcas(m) }).catch(e => setError(e.message))
  }, [])
  useEffect(() => {
    api.equipos(categoria ? Number(categoria) : undefined, marca ? Number(marca) : undefined)
      .then(setEquipos).catch(e => setError(e.message))
  }, [categoria, marca])
  return <main className="container section-space">
    <div className="page-intro"><span className="eyebrow dark">CATÁLOGO</span><h1>Encuentra el equipo adecuado</h1><p>Filtra por categoría o marca y arma tu cotización en minutos. Las fotografías son referenciales.</p></div>
    <div className="filter-panel row g-3 align-items-end mb-4">
      <div className="col-sm-6 col-lg-4"><label className="form-label">Categoría</label><select className="form-select" value={categoria} onChange={e => setCategoria(e.target.value)}><option value="">Todas las categorías</option>{categorias.map(c => <option value={c.id} key={c.id}>{c.nombre}</option>)}</select></div>
      <div className="col-sm-6 col-lg-4"><label className="form-label">Marca</label><select className="form-select" value={marca} onChange={e => setMarca(e.target.value)}><option value="">Todas las marcas</option>{marcas.map(m => <option value={m.id} key={m.id}>{m.nombre}</option>)}</select></div>
      <div className="col-lg-4 text-lg-end"><span className="text-secondary small">{equipos.length} equipos encontrados</span></div>
    </div>
    {error && <div className="alert alert-danger">{error}</div>}
    <div className="row g-4">{equipos.map(e => <div className="col-sm-6 col-xl-4" key={e.id}><TarjetaEquipo equipo={e} /></div>)}</div>
    {!equipos.length && !error && <div className="empty-state"><i className="bi bi-search" /><h2>No encontramos equipos</h2><p>Prueba quitando alguno de los filtros.</p></div>}
  </main>
}
