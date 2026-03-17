<script setup lang="ts">
import SideBar from './components/SideBar.vue'
import { RouterView, useRoute } from 'vue-router'

const route = useRoute()
const authPaths = ['/login', '/register']
</script>

<template>
  <div class="min-h-screen w-full flex">
    <SideBar v-if="!authPaths.includes(route.path)" />
    <main class="p-6 bg-slate-100 w-full min-h-screen">
      <RouterView />
    </main>
  </div>
</template>

<style scoped>


</style>
