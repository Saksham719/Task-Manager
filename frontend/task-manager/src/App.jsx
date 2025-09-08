import { Routes, Route, Link } from 'react-router-dom'
import { FiHome, FiPlus } from 'react-icons/fi'
import Home from './pages/Home.jsx'
import NewTask from './pages/NewTask.jsx'
import EditTask from './pages/EditTask.jsx'

export default function App() {
  return (
    <div className="container">
      <header className="appbar">
        <div className="brand">
          <span className="badge-dot" />
          <h1>Task Manager</h1>
        </div>
        <nav style={{display:'flex', gap:10}}>
          <Link className="btn btn-ghost btn-small" to="/"><FiHome/> Home</Link>
          <Link className="btn btn-primary btn-small" to="/new"><FiPlus/> New Task</Link>
        </nav>
      </header>

      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/new" element={<NewTask />} />
        <Route path="/edit/:id" element={<EditTask />} />
      </Routes>
    </div>
  )
}
