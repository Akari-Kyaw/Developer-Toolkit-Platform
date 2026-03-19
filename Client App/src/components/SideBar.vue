<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const authUser = ref(localStorage.getItem('authUser') || '')

const isAuthenticated = computed(() => !!authUser.value)

const syncAuthUser = () => {
  authUser.value = localStorage.getItem('authUser') || ''
}

window.addEventListener('storage', syncAuthUser)

const handleLogout = () => {
  localStorage.removeItem('authUser')
  localStorage.removeItem('token')
  localStorage.removeItem('authToken')
  syncAuthUser()
  router.push('/json-format')
}

const goToLogin = () => {
  router.push('/login')
}

const goToRegister = () => {
  router.push('/register')
}
</script>

<template>
  <div class="w-70 h-screen bg-slate-500 text-white p-4 flex flex-col gap-6">
    <h2 class="text-2xl font-bold mb-4">Dev Tools</h2>
    <template v-if="isAuthenticated">
      <p class="px-3 py-1 text-sm text-slate-100">Hi, {{ authUser }}</p>
      <button
        type="button"
        @click="handleLogout"
        class="px-3 py-2 rounded w-full text-left hover:bg-slate-600"
      >
        LogOut
      </button>
    </template>
    <template v-else>
      <button
        type="button"
        @click="goToLogin"
        class="px-3 py-2 rounded w-full text-left hover:bg-slate-600"
      >
        Login
      </button>
      <button
        type="button"
        @click="goToRegister"
        class="px-3 py-2 rounded w-full text-left hover:bg-slate-600"
      >
        Register
      </button>
    </template>

    <router-link
      to="/json-format"
      class="px-3 py-2 rounded w-full hover:bg-slate-600"
      >JSON Formatter</router-link
    >
    <router-link
      to="/stringify"
      class="px-3 py-2 rounded w-full hover:bg-slate-600"
      >Stringify</router-link
    >
     <router-link
      to="/markdown"
      class="px-3 py-2 rounded w-full hover:bg-slate-600"
      >Markdown</router-link
    >
     <router-link
      to="/different-checker"
      class="px-3 py-2 rounded w-full hover:bg-slate-600"
      >Different Checker</router-link
    >
    

    
  </div>
</template>
