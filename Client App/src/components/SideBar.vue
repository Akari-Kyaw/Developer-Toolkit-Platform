<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const handleLogout = () => {
  localStorage.removeItem('authUser')
  localStorage.removeItem('token')
  localStorage.removeItem('authToken')
  router.push('/login')
}
</script>

<template>
  <div class="w-70 h-screen bg-slate-500 text-white p-4 flex flex-col gap-6">
    <h2 class="text-2xl font-bold mb-4">Dev Tools</h2>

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
    <button
      type="button"
      @click="handleLogout"
      class="px-3 py-2 rounded w-full text-left hover:bg-slate-600"
    >
      LogOut
    </button>
  </div>
</template>
