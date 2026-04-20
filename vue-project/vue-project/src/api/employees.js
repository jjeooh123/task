import axios from 'axios'

const API_BASE_URL = 'http://localhost:5076'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

export const getEmployees = () => api.get('/employees')
export const createEmployee = (employee) => api.post('/employees', employee)
export const updateEmployee = (id, employee) => api.put(`/employees/${id}`, employee)
export const deleteEmployee = (id) => api.delete(`/employees/${id}`)

export default api