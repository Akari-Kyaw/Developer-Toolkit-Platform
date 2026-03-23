<template>
  <div class="w-full max-w-420 min-h-[50%] mx-auto p-5 bg-white rounded-2xl shadow-sm font-sans items-center">

    <div class="text-center mb-5">
      <h1 class="text-3xl text-slate-800 font-semibold">Text/JSON to String Converter</h1>
    </div>

    <div class="flex flex-col gap-5 md:flex-row mt-5">

      <!-- Input -->
      <div class="flex-1 bg-white rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span>Input (Text or JSON)</span>
          <button
            @click="clearAll"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>

        <textarea
          v-model="input"
          placeholder='Paste text or JSON here...'
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-black outline-none"
        ></textarea>
      </div>

      <!-- Output -->
      <div class="flex-1 bg-white rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span>Output (Escaped String)</span>
          <button
            v-if="output"
            @click="copyJson"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Copy
          </button>
        </div>

        <div class="min-h-75 p-2.5 text-black">
          <pre v-if="output" class="whitespace-pre-wrap">{{ output }}</pre>

         
          <div v-else-if="error" class="text-red-600">{{ error }}</div>

          <!-- Placeholder -->
          <div v-else class="text-slate-500">
            Escaped string will appear here...
          </div>
        </div>
      </div>

    </div>

    <div class="mt-4 flex flex-wrap items-center gap-3">
      <button
        @click="handleSaveClick"
        class="bg-violet-600 border-none px-3 py-2 cursor-pointer text-white rounded text-sm hover:bg-violet-700"
      >
        {{ isLoggedIn ? 'Save Result' : 'Login to Save' }}
      </button>
      <span v-if="saveStatus" class="text-sm text-slate-600">{{ saveStatus }}</span>
    </div>

    <div class="mt-4 rounded-md border border-slate-300 bg-slate-50 p-3">
      <div class="flex items-center justify-between">
        <h3 class="font-medium text-slate-800">Saved Results</h3>
        <!-- <button
          @click="loadHistory"
          class="bg-slate-200 border-none px-3 py-1.5 cursor-pointer text-slate-800 rounded text-sm hover:bg-slate-300"
        >
          Refresh
        </button> -->
      </div>

      <p v-if="!savedResults.length" class="mt-3 text-sm text-slate-500">
        {{ isLoggedIn ? 'No saved stringify results yet.' : 'Login to view and save your stringify results.' }}
      </p>

      <div v-else class="mt-3 space-y-3">
        <div
          v-for="item in savedResults"
          :key="item.id"
          class="rounded-md border border-slate-200 bg-white p-3"
        >
          <div class="text-xs text-slate-500 mb-2">{{ formatDate(item.createdAt) }}</div>
          <pre class="max-h-32 overflow-auto whitespace-pre-wrap text-sm text-slate-800">{{ item.convertedString }}</pre>
          <!-- <button
            @click="applySaved(item)"
            class="mt-2 bg-emerald-600 border-none px-3 py-1.5 cursor-pointer text-white rounded text-sm hover:bg-emerald-700"
          >
            Load
          </button> -->
        </div>
      </div>
    </div>

  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const input = ref('')
const error = ref('')
const saveStatus = ref('')
const isLoggedIn = ref(false)
const savedResults = ref([])
const router = useRouter()

// Convert either JSON or plain text to an escaped string.
const output = computed(() => {
  if (!input.value.trim()) {
    error.value = ''
    return ''
  }

  try {
    const parsed = JSON.parse(input.value)
    const json = JSON.stringify(parsed)
    const escaped = JSON.stringify(json)

    error.value = ''
    return escaped
  } catch {
    error.value = ''
    return JSON.stringify(input.value)
  }
})

// Clear
const clearAll = () => {
  input.value = ''
  error.value = ''
}

// Copy
const copyJson = async () => {
  if (!output.value) return

  await navigator.clipboard.writeText(output.value)
}

const getAuthUser = () => {
  const value = localStorage.getItem('authUser')
  return value && value.trim() ? value.trim() : null
}

const syncAuthState = () => {
  isLoggedIn.value = !!getAuthUser()
}

const handleSaveClick = () => {
  if (!isLoggedIn.value) {
    saveStatus.value = 'Please login to save results.'
    router.push('/login')
    return
  }

  saveResult()
}

const saveResult = async () => {
  const authUser = getAuthUser()
  if (!authUser) {
    saveStatus.value = 'Please login to save results.'
    router.push('/login')
    return
  }

  if (!output.value.trim()) {
    saveStatus.value = 'No result to save. Enter text or JSON first.'
    return
  }

  saveStatus.value = 'Saving...'

  try {
    const res = await fetch('http://localhost:5292/api/Stringify/save', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        username: authUser,
        jsonInput: input.value,
        convertedString: output.value
      })
    })

    if (!res.ok) {
      throw new Error('Save failed')
    }

    saveStatus.value = 'Saved successfully.'
    await loadHistory()
  } catch {
    saveStatus.value = 'Save failed. Please ensure API is running.'
  }
}

const loadHistory = async () => {
  const authUser = getAuthUser()
  if (!authUser) {
    savedResults.value = []
    return
  }

  try {
    const res = await fetch(`http://localhost:5292/api/Stringify/history/${encodeURIComponent(authUser)}`)
    if (!res.ok) {
      throw new Error('Load failed')
    }

    savedResults.value = await res.json()
  } catch {
    savedResults.value = []
  }
}

const applySaved = (item) => {
  input.value = item.jsonInput || ''
}

const formatDate = (value) => {
  return new Date(value).toLocaleString()
}

onMounted(() => {
  syncAuthState()
  loadHistory()
})
</script>
