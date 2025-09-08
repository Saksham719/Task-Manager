import { Link } from 'react-router-dom'
import { FiEdit2, FiRotateCw, FiTrash2 } from 'react-icons/fi'

const statusChip = (s) => {
  const v = (typeof s === 'string') ? s : ['Todo','InProgress','Done'][s]
  const cls = v === 'Todo' ? 'chip todo' : v === 'InProgress' ? 'chip inp' : 'chip done'
  return <span className={cls}>{v}</span>
}
const priorityChip = (p='') => {
  const cls = p === 'High' ? 'chip p-high' : p === 'Medium' ? 'chip p-med' : 'chip p-low'
  return <span className={cls}>{p||'-'}</span>
}

export default function TaskRow({ t, onToggle, onDelete }) {
  return (
    <tr>
      <td style={{fontWeight:600}}>{t.title}</td>
      <td>{t.category || '-'}</td>
      <td>{priorityChip(t.priority)}</td>
      <td>{statusChip(t.status)}</td>
      <td>{t.dueDate ? new Date(t.dueDate).toLocaleDateString() : '-'}</td>
      <td style={{display:'flex', gap:8}}>
        <button className="btn btn-success btn-small" onClick={()=>onToggle(t.id)} title="Toggle status"><FiRotateCw/> Toggle</button>
        <Link to={`/edit/${t.id}`} className="btn btn-small"><FiEdit2/> Edit</Link>
        <button className="btn btn-danger btn-small" onClick={()=>onDelete(t.id)} title="Delete"><FiTrash2/> Delete</button>
      </td>
    </tr>
  )
}
