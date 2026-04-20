<script setup>
import { ref, onMounted, computed, watch } from 'vue'
import { getProjects, createProject, updateProject, deleteProject, searchEmployeesByName, querySearchProject } from '../api/projects'
import { getEmployees } from '../api/employees'
import { useFiles } from '../composables/useFiles'
import { useUtils } from '../composables/useUtils'

const projects = ref([])
const loading = ref(false)
const error = ref(null)
const filters = ref({ startDateFrom: "", startDateTo: "", priorityMin: null, priorityMax: null })
const sort = ref({ field: 'id', direction: 'asc' })

const form = ref({
  name: '', customerCompany: '', contractorCompany: '',
  managerId: null, employeeIds: [],
  startDate: '', endDate: '', priority: 1,
})
const selectedEmployees = ref([])

const employeeSearch = ref('')
const employeeResults = ref([])

const step = ref(1)
const editingId = ref(null)
const modalTitle = ref('Новый проект')
watch(editingId, (newId) => {
  modalTitle.value = newId ? 'Редактировать проект' : 'Новый проект'
})

const isNextDisabled = computed(() => {
  if (step.value === 1) {
    const nameEmpty = !form.value.name
    const datesInvalid = !form.value.startDate || !form.value.endDate || (new Date(form.value.startDate) >= new Date(form.value.endDate))
    const priorityInvalid = form.value.priority <= 0
    return nameEmpty || datesInvalid || priorityInvalid
  }
  if (step.value === 2) {
    return !form.value.customerCompany || !form.value.contractorCompany
  }
  if (step.value === 3) {
    return !form.value.managerId
  }
  return false
})

async function fetchProjects() {
  loading.value = true
  error.value = null
  try {
    const { data } = await getProjects()
    projects.value = data
  } catch (err) {
    error.value = err.response?.data?.message || err.message || 'Ошибка при загрузке проектов'
  } finally {
    loading.value = false
  }
}

// refreshes main table with filters + sort
async function refreshData() {
  const params = {}
  if (filters.value.startDateFrom) params.startDateFrom = filters.value.startDateFrom
  if (filters.value.startDateTo)   params.startDateTo = filters.value.startDateTo
  if (filters.value.priorityMin != null) params.priorityMin = filters.value.priorityMin
  if (filters.value.priorityMax != null) params.priorityMax = filters.value.priorityMax
  params.sortField = sort.value.field
  params.sortDirection = sort.value.direction
  loading.value = true
  try {
    const { data } = await querySearchProject(params)
    projects.value = data
  } catch (err) {
    error.value = err.response?.data?.message || err.message || 'Ошибка фильтрации'
  } finally {
    loading.value = false
  }
}

function setSort(field) {
  if (sort.value.field === field) {
    sort.value.direction = (sort.value.direction === 'asc') ? 'desc' : 'asc'
  } else {
    sort.value.field = field
    sort.value.direction = 'asc'
  }
  refreshData()
}

// fetch Employees for step 3/4
async function fetchEmployees() {
  loading.value = true
  error.value = null
  try {
    const { data } = await getEmployees()
    employeeResults.value = data
  } catch (err) {
    error.value = err.response?.data?.message || err.message || 'Ошибка при загрузке сотрудников'
  } finally {
    loading.value = false
  }
}

// employee's name search with debounce
let searchTimeout = null
watch(employeeSearch, (newValue) => {
  if (searchTimeout) clearTimeout(searchTimeout)
  searchTimeout = setTimeout(async () => {
    if (!newValue) {
      await fetchEmployees()
      return
    }
    loading.value = true
    try {
      const { data } = await searchEmployeesByName(newValue)
      employeeResults.value = data
    } catch (err) {
      employeeResults.value = []
      error.value = err.response?.data?.message || err.message || 'Ошибка поиска'
    } finally {
      loading.value = false
    }
  }, 300)
})

function selectManager(e) {
  form.value.managerId = e.id
  employeeSearch.value = e.firstName
  employeeResults.value = [e]
}

const managerName = computed(() => {
  const m = employeeResults.value.find(e => e.id === form.value.managerId)
  return m ? m.firstName : ''
})

// toggle for step 4
function toggleEmployee(e) {
  const id = e.id
  if (!form.value.employeeIds.includes(id)) {
    form.value.employeeIds.push(id)
    selectedEmployees.value.push(e)
  } else {
    form.value.employeeIds = form.value.employeeIds.filter(x => x !== id)
    selectedEmployees.value = selectedEmployees.value.filter(x => x.id !== id)
  }
}

// open wizard create/edit
async function openEdit(project) {
  editingId.value = project.id
  step.value = 1
  form.value = {
    name: project.name,
    customerCompany: project.customerCompany,
    contractorCompany: project.contractorCompany,
    managerId: project.managerId,
    employeeIds: [...project.employeeIds],
    startDate: formatDateForInput(project.startDate),
    endDate:   formatDateForInput(project.endDate),
    priority: project.priority
  }
  await fetchEmployees()
  selectedEmployees.value = employeeResults.value.filter(e => project.employeeIds.includes(e.id))
}

function wipeForm() {
  form.value = {
    name: '', customerCompany: '', contractorCompany: '',
    managerId: null, employeeIds: [],
    startDate: '', endDate: '', priority: 1
  }
  selectedEmployees.value = []
  editingId.value = null
  step.value = 1
}

// create/update
async function handleSubmit() {
  try {
    if (editingId.value) {
      await updateProject(editingId.value, form.value)
    } else {
      console.log(form.value)
      await createProject(form.value)
    }
    await fetchProjects()
    wipeForm()
  } catch (err) {
    error.value = err.response?.data?.message || err.message || 'Ошибка при сохранении'
  }
}

async function handleDelete(id) {
  try {
    await deleteProject(id)
    await fetchProjects()
  } catch (err) {
    error.value = err.response?.data?.message || err.message || 'Ошибка при удалении'
  }
}

// fetch employees for manager and workers menu
watch(step, async (newStep) => {
  if (newStep === 3 || newStep === 4) {
    await fetchEmployees()
  }
})

const fileInput = ref(null)
const {
  files,
  handleDrop,
  triggerFileInput,
  handleFileSelect,
  removeFile
} = useFiles(fileInput)

const {
  formatDateDisplay,
  formatDateForInput
} = useUtils()

onMounted(async () => {
  await fetchProjects()
})

</script>
<template>
  <div v-if="error" class="alert alert-error">{{ error }}</div>
  <!-- filters -->
  <div class="row mb-3">
    <div class="col">
      <label for="filter-from" class="form-label">Начало (с)</label>
      <input id="filter-from" type="date" v-model="filters.startDateFrom" class="form-control">
    </div>
    <div class="col">
      <label for="filter-to" class="form-label">До</label>
      <input id="filter-to" type="date" v-model="filters.startDateTo" class="form-control">
    </div>
    <div class="col">
      <label for="priority-min" class="form-label">Приоритет мин.</label>
      <input id="priority-min" type="number" v-model.number="filters.priorityMin" class="form-control">
    </div>
    <div class="col">
      <label for="priority-max" class="form-label">Приоритет макс.</label>
      <input id="priority-max" type="number" v-model.number="filters.priorityMax" class="form-control">
    </div>
    <div class="col align-self-end">
      <button @click="refreshData" class="btn btn-primary">Применить</button>
    </div>
  </div>

  <!-- main table -->
  <div class="table-responsive">
    <table class="table table-hover table-striped align-middle">
      <thead class="table-light">
        <tr>
          <th style="cursor: pointer" @click="setSort('id')">ID</th>
          <th style="cursor: pointer" @click="setSort('name')">Название</th>
          <th style="cursor: pointer" @click="setSort('customerCompany')">Заказчик</th>
          <th style="cursor: pointer" @click="setSort('contractorCompany')">Подрядчик</th>
          <th style="cursor: pointer" @click="setSort('managerId')">Менеджер</th>
          <th style="cursor: pointer" @click="setSort('priority')">Приоритет</th>
          <th style="cursor: pointer" @click="setSort('startDate')">Начало</th>
          <th style="cursor: pointer" @click="setSort('endDate')">Окончание</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="project in projects" :key="project.id">
          <td class="fw-bold">{{ project.id }}</td>
          <td>{{ project.name }}</td>
          <td>{{ project.customerCompany }}</td>
          <td>{{ project.contractorCompany }}</td>
          <td>{{ project.managerId }}</td>
          <td>{{ project.priority }}</td>
          <td>{{ formatDateDisplay(project.startDate) }}</td>
          <td>{{ formatDateDisplay(project.endDate) }}</td>
          <td>
            <div class="d-flex justify-content-center gap-2">
              <button class="btn btn-outline-primary btn-sm"
                      data-bs-toggle="modal" data-bs-target="#exampleModal"
                      @click="openEdit(project)">
                Редактировать
              </button>
              <button class="btn btn-outline-danger btn-sm"
                      @click="handleDelete(project.id)">
                Удалить
              </button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <!-- open model wizard -->
  <button type="button"
          class="btn btn-primary m-2 float-end"
          data-bs-toggle="modal"
          data-bs-target="#exampleModal"
          @click="wipeForm">
    Добавить проект
  </button>

  <!-- wizard -->
  <div class="modal fade" id="exampleModal" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-lg modal-dialog-centered">
      <div class="modal-content">
        <!--modal header-->>
        <div class="modal-header">
          <h5 class="modal-title">{{ modalTitle }} (Шаг {{ step }} из 5)</h5>
          <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Закрыть"></button>
        </div>
        <!--model body-->
        <div class="modal-body">
          <!-- step 1 -->
          <div v-if="step === 1">
            <div class="row mb-3">
              <div class="col-md-6">
                <label for="proj-name" class="form-label">Название проекта *</label>
                <input id="proj-name" v-model="form.name" type="text" class="form-control" placeholder="Название">
              </div>
              <div class="col-md-6">
                <label for="proj-priority" class="form-label">Приоритет *</label>
                <input id="proj-priority" v-model.number="form.priority" type="number" class="form-control" min="1" placeholder="Приоритет">
              </div>
            </div>
            <div class="row mb-3">
              <div class="col-md-6">
                <label for="start-date" class="form-label">Дата начала *</label>
                <input id="start-date" v-model="form.startDate" type="date" class="form-control">
              </div>
              <div class="col-md-6">
                <label for="end-date" class="form-label">Дата окончания *</label>
                <input id="end-date" v-model="form.endDate" type="date" class="form-control">
              </div>
            </div>
          </div>
          <!-- step 2 -->
          <div v-if="step === 2">
            <div class="row mb-3">
              <div class="col-md-6">
                <label for="customer-company" class="form-label">Компания заказчика *</label>
                <input id="customer-company" v-model="form.customerCompany" type="text" class="form-control" placeholder="Заказчик">
              </div>
              <div class="col-md-6">
                <label for="contractor-company" class="form-label">Компания подрядчика *</label>
                <input id="contractor-company" v-model="form.contractorCompany" type="text" class="form-control" placeholder="Подрядчик">
              </div>
            </div>
          </div>
          <!-- step 3 -->
          <div v-if="step === 3">
            <label for="search-manager" class="form-label">Менеджер</label>
            <input id="search-manager" v-model="employeeSearch" type="text" class="form-control mb-2" placeholder="Поиск менеджера">
            <ul class="list-group">
              <li v-for="e in employeeResults" :key="e.id"
                  class="list-group-item list-group-item-action"
                  @click="selectManager(e)">
                {{ e.firstName }}
              </li>
            </ul>
            <div v-if="form.managerId" class="mt-3">
              <strong>Выбранный менеджер:</strong> {{ managerName }}
            </div>
          </div>
          <!-- step 4 -->
          <div v-if="step === 4">
            <label for="search-employee" class="form-label">Сотрудники</label>
            <input id="search-employee" v-model="employeeSearch" type="text" class="form-control mb-2" placeholder="Поиск сотрудника">
            <ul class="list-group mb-2">
              <li v-for="e in employeeResults" :key="e.id"
                  class="list-group-item list-group-item-action"
                  @click="toggleEmployee(e)">
                {{ e.firstName }}
              </li>
            </ul>
            <div>
              <strong>Выбраны:</strong>
              <span v-for="e in selectedEmployees" :key="e.id" @click="toggleEmployee(e)" class="badge bg-primary m-1" style="cursor: pointer">
                {{ e.firstName }}
              </span>
            </div>
          </div>
          <!-- step 5 -->
          <div v-if="step === 5">
            <div class="border border-2 p-4 text-center"
                 style="border-style:dashed; cursor:pointer"
                 @dragover.prevent @drop.prevent="handleDrop"
                 @click="triggerFileInput">
              <p>Перетащите файлы сюда или нажмите для загрузки</p>
              <input type="file" multiple ref="fileInput" style="display:none" @change="handleFileSelect">
            </div>
            <ul class="mt-3 list-group">
              <li class="list-group-item" v-for="(f, index) in files" :key="index">
                {{ f.name }} ({{ Math.round(f.size/1024) }} KB)
                <button class="btn btn-sm btn-danger float-end" @click="removeFile(index)">Удалить</button>
              </li>
            </ul>
          </div>
        </div>
        <!-- modal footer -->
        <div class="modal-footer d-flex justify-content-between">
          <button class="btn btn-secondary" :disabled="step === 1" @click="step--">Назад</button>
          <button v-if="step < 5" class="btn btn-primary" :disabled="isNextDisabled" @click="step++">Далее</button>
          <button v-else class="btn btn-success" data-bs-dismiss="modal" @click="handleSubmit">Сохранить</button>
        </div>
      </div>
    </div>
  </div>
</template>
