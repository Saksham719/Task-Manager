import { useQuery, useQueryClient } from '@tanstack/react-query'
import { listTasks, toggleTask, deleteTask } from '../api/tasks'
import { useState } from 'react'
import FilterBar from '../components/FilterBar'
import TaskRow from '../components/TaskRow'
import toast from 'react-hot-toast'

export default function Home() {
  const [params, setParams] = useState({})
  const qc = useQueryClient()
  const { data = [], isLoading } = useQuery({
    queryKey: ['tasks', params],
    queryFn: () => listTasks(params)
  })

  const onToggle = async (id) => {
    await toggleTask(id); toast.success('Status updated'); qc.invalidateQueries({ queryKey: ['tasks'] })
  }
  const onDelete = async (id) => {
    if (!confirm('Delete this task?')) return
    await deleteTask(id); toast.success('Deleted'); qc.invalidateQueries({ queryKey: ['tasks'] })
  }

  return (
    <div className="card">
      <FilterBar onChange={setParams} />

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Title</th><th>Category</th><th>Priority</th><th>Status</th><th>Due</th><th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr><td colSpan="6" className="empty">Loading…</td></tr>
            ) : data.length ? (
              data.map(t => <TaskRow key={t.id} t={t} onToggle={onToggle} onDelete={onDelete} />)
            ) : (
              <tr><td colSpan="6" className="empty">No tasks found. Try clearing filters or create a new task.</td></tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}
