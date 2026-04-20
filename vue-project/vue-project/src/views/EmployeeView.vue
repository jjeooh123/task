<script setup>
import { ref, onMounted, handleError, computed } from 'vue'
import { getEmployees, createEmployee, updateEmployee, deleteEmployee } from '../api/employees'

const employees = ref([])
const loading = ref(false)
const error = ref(null)
const showForm = ref(false)
const editingId = ref(null)

const form = ref({
  firstName: '',
  lastName: '',
  middleName: '',
  email: ''
})

async function fetchEmployees() {
  loading.value = true
  error.value = null
  try {
    const { data } = await getEmployees()
    employees.value = data
  } catch (err) {
    handleApiError(err)
  } finally {
    loading.value = false
  }
}

const isFormInvalid = computed (() => {
  return !form.value.firstName.trim() || 
         !form.value.lastName.trim() || 
         !form.value.email.trim()
})

function handleApiError(err) {
  error.value = err.response?.data?.error || err.response?.data?.message || err.message || 'An error occurred'
  console.log('1: ',err.response?.data?.error)
  console.log('2: ',err.response?.data?.message)
  console.log('3: ',err.message)
}

async function handleSubmit() {
  if (!form.value.firstName || !form.value.lastName || !form.value.email) {
    error.value = 'First name, last name, and email are required'
    return
  }

  try {
    if (editingId.value) {
      await updateEmployee(editingId.value, form.value)
    }
    else {
      await createEmployee(form.value)
    }
    showForm.value = false
    editingId.value = null
    form.value = { firstName: '', lastName: '', middleName: '', email: '' }
    fetchEmployees()
  }
  catch(err) {
    handleApiError(err)
  }
}

async function handleDelete(id) {
  try {
    await deleteEmployee(id)
    fetchEmployees()
  }
  catch(err) {
    handleApiError(err)
  }
}

function openEdit(employee) {
  editingId.value = employee.id
  form.value = {
    firstName: employee.firstName,
    lastName: employee.lastName,
    middleName: employee.middleName || '',
    email: employee.email
  }
  showForm.value = true
}

function cancelEdit() {
  showForm.value = false
  editingId.value = null
  form.value = { firstName: '', lastName: '', middleName: '', email: '' }
}

async function handleCreate(form) {
  try {
    await createEmployee(form)
  }
  catch(err) {
    handleApiError(err)
  }
}

onMounted(() => {
  fetchEmployees()
})
</script>

<template>
  <div v-if="error" class="alert alert-error">{{ error }}</div>

  <div class="table-responsive">
  <table class="table table-hover table-striped align-middle">
    <thead class="table-light">
      <tr>
        <th>ID</th>
        <th>Имя</th>
        <th>Фамилия</th>
        <th>Отчество</th>
        <th>Почта</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="employee in employees" :key="employee.id">
        <td class="fw-bold">{{ employee.id }}</td>
        <td>{{ employee.firstName }}</td>
        <td>{{ employee.lastName }}</td>
        <td>{{ employee.middleName || '-' }}</td>
        <td>{{ employee.email }}</td>
        <td>
        <div class="d-flex justify-content-center gap-2">
          <button class="btn btn-outline-primary btn-sm"
            data-bs-toggle="modal"
            data-bs-target="#exampleModal" @click="openEdit(employee)">Редактировать</button>
          <button class="btn btn-outline-danger btn-sm"  @click="handleDelete(employee.id)">Удалить</button>
        </div>
        </td>
      </tr>
    </tbody>
  </table>
  </div>
  

  <button type="button"
    class="btn btn-primary m-2 float-end"
    data-bs-toggle="modal"
    data-bs-target="#exampleModal">
        Добавить Сотрудника
  </button>
  <div class="modal fade" id="exampleModal" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-lg modal-dialog-centered">
    <div class="modal-content">
      <div class="modal-header">
        <h1 class="modal-title fs-5" id="exampleModalLabel">Добавить Сотрудника</h1>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Закрыть"></button>
      </div>
      
      <div class="modal-body">
        <form @submit.prevent>
          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="form-label">Имя *</label>
              <input v-model="form.firstName" type="text" class="form-control" placeholder="Имя">
            </div>
            
            <div class="col-md-6 mb-3">
              <label class="form-label">Фамилия *</label>
              <input v-model="form.lastName" type="text" class="form-control" placeholder="Фамилия">
            </div>
          </div>

          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="form-label">Отчество</label>
              <input v-model="form.middleName" type="text" class="form-control" placeholder="Отчество">
            </div>
            
            <div class="col-md-6 mb-3">
              <label class="form-label">Почта *</label>
              <input v-model="form.email" type="email" class="form-control" placeholder="example@mail.com">
            </div>
          </div>
        </form>
      </div>

      <div class="modal-footer">
        <button 
          type="button" 
          class="btn btn-primary" 
          :disabled="isFormInvalid"
          :class="{ 'opacity-10': isFormInvalid }"
          @click="handleSubmit">
          Сохранить
        </button>
      </div>
    </div>
  </div>
  </div>
</template>

<style>

</style>