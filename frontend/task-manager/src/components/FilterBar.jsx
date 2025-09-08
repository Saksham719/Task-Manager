import { useState, useEffect } from 'react'
import { FiX } from 'react-icons/fi'

export default function FilterBar({ onChange }) {
  const [status, setStatus] = useState('')
  const [category, setCategory] = useState('')
  const [q, setQ] = useState('')
  const [sort, setSort] = useState('createdAt') // newest

  // small debounce for search
  useEffect(()=>{ const t=setTimeout(()=>onChange({status,category,q,sort}), 200); return ()=>clearTimeout(t) }, [status,category,q,sort])

  const clear = () => { setStatus(''); setCategory(''); setQ(''); setSort('createdAt'); onChange({}) }

  return (
    <div className="filters">
      <select className="select" value={status} onChange={e=>setStatus(e.target.value)}>
        <option value="">All Status</option>
        <option>Todo</option>
        <option>InProgress</option>
        <option>Done</option>
      </select>
      <input className="input" placeholder="Category" value={category} onChange={e=>setCategory(e.target.value)} />
      <input className="input" placeholder="Search title…" value={q} onChange={e=>setQ(e.target.value)} />
      <select className="select" value={sort} onChange={e=>setSort(e.target.value)}>
        <option value="createdAt">Newest</option>
        <option value="dueDate">Due date</option>
        <option value="priority">Priority</option>
      </select>
      <button className="btn btn-small" onClick={clear}><FiX/> Clear</button>
    </div>
  )
}
