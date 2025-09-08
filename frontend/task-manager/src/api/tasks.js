import axios from "axios";

// CHANGE the port to the one shown by `dotnet run` (e.g., 5087)
const api = axios.create({ baseURL: "http://localhost:5232/api" });

export const listTasks   = (params={}) => api.get("/tasks", { params }).then(r=>r.data);
export const getTask     = (id) => api.get(`/tasks/${id}`).then(r=>r.data);
export const createTask  = (data) => api.post("/tasks", data).then(r=>r.data);
export const updateTask  = (id, data) => api.put(`/tasks/${id}`, data);
export const deleteTask  = (id) => api.delete(`/tasks/${id}`);
export const toggleTask  = (id) => api.post(`/tasks/${id}/toggle`).then(r=>r.data);

