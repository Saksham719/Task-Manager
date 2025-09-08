import { useState } from 'react'
import { createTask } from '../api/tasks'
import { useNavigate } from 'react-router-dom'
import toast from 'react-hot-toast'

export default function NewTask() {
  const nav = useNavigate()
  const [form, setForm] = useState({ title:"", description:"", category:"", priority:"", dueDate:"", status:"Todo" })

  const submit = async (e) => {
    e.preventDefault()
    if (!form.title.trim()) return toast.error('Title is required')
    const payload = { ...form, dueDate: form.dueDate || null }
    await createTask(payload); toast.success('Created'); nav('/')
  }

  return (
    <div className="card">
      <h3 style={{marginTop:0}}>Create Task</h3>
      <form onSubmit={submit} style={{display:"grid", gap:12, gridTemplateColumns:"1fr 1fr"}}>
        <label style={{gridColumn:"1 / -1"}}>
          <div>Title *</div>
          <input className="input" value={form.title} onChange={e=>setForm({...form,title:e.target.value})} placeholder="e.g., Plan UI" />
        </label>
        <label>
          <div>Category</div>
          <input className="input" value={form.category} onChange={e=>setForm({...form,category:e.target.value})} placeholder="Design / Backend…" />
        </label>
        <label>
          <div>Priority</div>
          <select className="select" value={form.priority} onChange={e=>setForm({...form,priority:e.target.value})}>
            <option value="">Select</option><option>Low</option><option>Medium</option><option>High</option>
          </select>
        </label>
        <label>
          <div>Due date</div>
          <input className="input" type="date" value={form.dueDate} onChange={e=>setForm({...form,dueDate:e.target.value})} />
        </label>
        <label>
          <div>Status</div>
          <select className="select" value={form.status} onChange={e=>setForm({...form,status:e.target.value})}>
            <option>Todo</option><option>InProgress</option><option>Done</option>
          </select>
        </label>
        <label style={{gridColumn:"1 / -1"}}>
          <div>Description</div>
          <textarea className="input" rows={4} value={form.description} onChange={e=>setForm({...form,description:e.target.value})} placeholder="Optional details…" />
        </label>
        <div style={{gridColumn:"1 / -1", display:'flex', gap:10, justifyContent:'flex-end'}}>
          <button type="button" className="btn btn-small" onClick={()=>nav('/')}>Cancel</button>
          <button type="submit" className="btn btn-primary btn-small">Create</button>
        </div>
      </form>
    </div>
  )
}
