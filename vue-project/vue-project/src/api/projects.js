import axios from 'axios'

const API_BASE_URL = 'http://localhost:5076'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

export const getProjects = () => api.get('/projects')
export const createProject = (project) => api.post('/projects', project)
export const updateProject = (id, project) => api.put(`/projects/${id}`, project)
export const deleteProject = (id) => api.delete(`/projects/${id}`)

export const searchEmployeesByName = (name) => api.get(`/employees/search?name=${name}`)

export const querySearchProject = (params) => api.get('/projects', {
  params : params
})