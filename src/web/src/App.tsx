import { NavLink, Outlet } from 'react-router-dom'

export default function App() {
  return (
    <div className="app-shell">
      <header><strong>Tobacco POS</strong><nav><NavLink to="/products">Products</NavLink></nav></header>
      <main><Outlet /></main>
    </div>
  )
}
