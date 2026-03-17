import { createRouter, createWebHistory } from 'vue-router'
import Jsonformat from '../components/Json/Jsonformat.vue'
import String from '../components/String/Stringify.vue'
import Login from '../components/Auth/Login.vue'
import Register from '../components/Auth/Register.vue'
import Markdown from '../components/Markdown/Markdown.vue'

const routes = [
  {
    path: '/',
    redirect: '/json-format',
    meta: { requiresAuth: true }
  },
  {
    path: '/json-format',
    name: 'JsonFormat',
    component: Jsonformat,
    meta: { requiresAuth: true }
  },
  {
    path: '/stringify',
    name: 'Stringify',
    component: String,
    meta: { requiresAuth: true }
  },
  {
    path: '/markdown',
    name: 'Markdown',
    component: Markdown,
    meta: { requiresAuth: true }
  },
  {
    path: '/login',
    name: 'Login',
    component: Login,
    meta: { guestOnly: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: Register,
    meta: { guestOnly: true }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  const isAuthenticated = !!localStorage.getItem('authUser')

  if (to.meta.requiresAuth && !isAuthenticated) {
    return '/login'
  }

  if (to.meta.guestOnly && isAuthenticated) {
    return '/json-format'
  }

  return true
})

export default router