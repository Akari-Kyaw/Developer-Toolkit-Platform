<template>
  <div class="w-full max-w-420 min-h-[50%] mx-auto p-5 bg-white rounded-2xl shadow-sm font-sans items-center">

    <div class="text-center mb-5">
      <h1 class="text-3xl text-slate-800 font-semibold">JSON to String Converter</h1>
    </div>

    <div class="flex flex-col gap-5 md:flex-row mt-5">

      <!-- Input -->
      <div class="flex-1 bg-white rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span>Input (JSON)</span>
          <button
            @click="clearAll"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>

        <textarea
          v-model="input"
          placeholder='Paste JSON here...'
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-black outline-none"
        ></textarea>
      </div>

      <!-- Output -->
      <div class="flex-1 bg-white rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span>Output (String)</span>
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

  </div>
</template>

<script setup>
import { ref, computed } from 'vue'

const input = ref('')
const error = ref('')

// Convert JSON -> escaped JSON string, e.g. {"name":"Laptop"}
const output = computed(() => {
  if (!input.value.trim()) {
    error.value = ''
    return ''
  }

  try {
    const parsed = JSON.parse(input.value)
    const json = JSON.stringify(parsed)
    const escaped = `"${json.replace(/"/g, '\\"')}"`

    error.value = ''
    return escaped
  } catch {
    error.value = 'Invalid JSON'
    return ''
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
</script>
