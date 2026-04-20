import { createRouter, createWebHistory } from 'vue-router';
import EmployeesView from './views/EmployeeView.vue';
import ProjectsView from './views/ProjectView.vue';

const routes=[
    {path:'/',component:EmployeesView},
    {path:'/employee',component:EmployeesView},
    {path:'/project',component:ProjectsView}
]

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;