import { createRouter, createWebHistory } from 'vue-router'
import Jsonformat from '../components/Json/Jsonformat.vue'

const routes = [
  {
    path: '/json-format',
    name: 'JsonFormat',
    component: Jsonformat
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router