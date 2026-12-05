import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { ProveedorCotizacion } from './contexto'
import Cabecera from './components/Cabecera'
import Inicio from './pages/Inicio'
import Catalogo from './pages/Catalogo'
import DetalleEquipo from './pages/DetalleEquipo'
import Cotizacion from './pages/Cotizacion'
import Confirmacion from './pages/Confirmacion'
import AlquilerRegistrado from './pages/AlquilerRegistrado'

function PiePagina() {
  return <footer className="site-footer"><div className="container d-flex flex-column flex-md-row justify-content-between gap-2"><span>© 2026 EquipaObra · Alquiler de maquinaria y equipos</span><a className="text-reset" href="/fotos/creditos.html">Créditos de fotografías</a></div></footer>
}
export default function App() {
  return <BrowserRouter><ProveedorCotizacion><div className="app-shell"><Cabecera /><Routes>
    <Route path="/" element={<Inicio />} />
    <Route path="/catalogo" element={<Catalogo />} />
    <Route path="/equipo/:id" element={<DetalleEquipo />} />
    <Route path="/cotizacion" element={<Cotizacion />} />
    <Route path="/confirmacion" element={<Confirmacion />} />
    <Route path="/alquiler/:id" element={<AlquilerRegistrado />} />
    <Route path="*" element={<main className="container section-space"><h1>Página no encontrada</h1></main>} />
  </Routes><PiePagina /></div></ProveedorCotizacion></BrowserRouter>
}
