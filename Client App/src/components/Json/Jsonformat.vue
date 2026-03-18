<template>
  <div class="w-full max-w-425 min-h-[80%] mx-auto p-5 bg-white rounded-2xl shadow-sm">
    <div class="mb-5 text-center">
      <h1 class="text-3xl text-slate-800 mb-5">JSON Formatter & Validator</h1>
     
    </div>


    <div class="grid grid-cols-1 md:grid-cols-2 gap-6 w-full max-w-425 mx-auto mb-4">
      <div class="flex flex-col justify-center text-black">
        <div class="flex items-center justify-between px-3 py-2 bg-slate-800 text-white rounded-t-md font-medium">
          <span>Input JSON</span>
          <button
            @click="clearAll"
            class="px-3 py-1 bg-sky-500 text-white border-none rounded cursor-pointer text-xs hover:bg-sky-600"
          >
            Clear
          </button>
        </div>
        <textarea
          v-model="input"
          class="flex-1 min-h-115 p-3 border border-slate-300 border-t-0 rounded-b-md font-mono text-sm resize-y"
          placeholder="Paste your JSON here..."
          @input="onInputChange"
        ></textarea>
      </div>

      <div class="flex flex-col justify-center text-black">
        <div class="flex items-center justify-between px-3 py-2 bg-slate-800 text-white rounded-t-md font-medium">
          <span>Output</span>
          <div class="flex items-center gap-2" v-if="output">
            <span v-if="copyStatus" class="text-xs text-slate-100">{{ copyStatus }}</span>
            <button
              @click="copyOutput"
              class="px-3 py-1 bg-sky-500 text-white border-none rounded cursor-pointer text-xs hover:bg-sky-600"
            >
              Copy
            </button>
          </div>
        </div>
        <div
          class="flex-1 min-h-115 p-3 border border-slate-300 rounded-md overflow-auto"
          :class="error ? 'bg-red-50' : 'bg-slate-50'"
        >
          <pre v-if="output" class="m-0 font-mono text-sm whitespace-pre-wrap wrap-break-word text-black">{{ output }}</pre>
          <div v-else-if="error" class="flex items-start gap-2.5 text-red-600">
            <span class="text-lg font-bold">✕</span>
            <div class="flex flex-col gap-1">
              <strong>Error:</strong> {{ error }}
              <span v-if="errorLine" class="text-xs text-slate-500">
                (Line {{ errorLine }}, Position {{ errorPosition }})
              </span>
            </div>
          </div>
          <div v-else class="text-slate-500 italic">Output will appear here...</div>
        </div>
      </div>
    </div>

    <div class="flex gap-2.5 mb-4 flex-wrap">
      <button
        @click="formatJson"
        class="px-5 py-2.5 border border-slate-300 rounded-xl cursor-pointer text-sm transition-all text-black flex items-center mx-auto"
        :class="activeAction === 'format' ? 'bg-sky-500 text-white border-sky-500' : 'bg-cyan-100 hover:bg-cyan-500/80'"
      >
        Process
      </button>
    </div>

    <div v-if="stats" class="flex gap-5 p-3 bg-green-50 rounded-md mb-4 flex-wrap">
      <div class="flex gap-1.5" v-if="stats.elementCount !== undefined">
        <span class="text-slate-500">Elements:</span>
        <span class="font-semibold text-green-700">{{ stats.elementCount }}</span>
      </div>
      <div class="flex gap-1.5" v-if="stats.size !== undefined">
        <span class="text-slate-500">Original Size:</span>
        <span class="font-semibold text-green-700">{{ formatSize(stats.size) }}</span>
      </div>
      <div class="flex gap-1.5" v-if="stats.formattedSize !== undefined">
        <span class="text-slate-500">Formatted Size:</span>
        <span class="font-semibold text-green-700">{{ formatSize(stats.formattedSize) }}</span>
      </div>
      <div class="flex gap-1.5" v-if="stats.minifiedSize !== undefined">
        <span class="text-slate-500">Minified Size:</span>
        <span class="font-semibold text-green-700">{{ formatSize(stats.minifiedSize) }}</span>
      </div>
      <div class="flex gap-1.5" v-if="stats.savings !== undefined">
        <span class="text-slate-500">Savings:</span>
        <span class="font-semibold text-green-700">{{ formatSize(stats.savings) }} ({{ stats.savingsPercent }}%)</span>
      </div>
    </div>

    <div v-if="isValid" class="inline-block px-4 py-2 bg-green-500 text-white rounded-full font-medium">
      ✓ Valid JSON
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import axios from 'axios'

const input = ref('')
const output = ref('')
const error = ref('')
const errorLine = ref(null)
const errorPosition = ref(null)
const stats = ref(null)
const isValid = ref(false)
const activeAction = ref('')
const copyStatus = ref('')

const options = reactive({
  indentSize: 2,
  allowTrailingCommas: false
})

const onInputChange = () => {
  output.value = ''
  error.value = ''
  errorLine.value = null
  errorPosition.value = null
  stats.value = null
  isValid.value = false
  activeAction.value = ''
}

const clearAll = () => {
  input.value = ''
  onInputChange()
}

const copyOutput = async () => {
  if (!output.value) return

  try {
    if (navigator.clipboard && window.isSecureContext) {
      await navigator.clipboard.writeText(output.value)
    } else {
      const textArea = document.createElement('textarea')
      textArea.value = output.value
      textArea.style.position = 'fixed'
      textArea.style.opacity = '0'
      document.body.appendChild(textArea)
      textArea.focus()
      textArea.select()
      document.execCommand('copy')
      document.body.removeChild(textArea)
    }

    copyStatus.value = 'Copied'
  } catch {
    copyStatus.value = 'Copy failed'
  }

  setTimeout(() => {
    copyStatus.value = ''
  }, 1500)
}

const formatJson = async () => {
  activeAction.value = 'format'
  if (!input.value.trim()) {
    error.value = 'Please enter JSON'
    output.value = ''
    stats.value = null
    isValid.value = false
    return
  }
  output.value = ''
  error.value = ''
  errorLine.value = null
  errorPosition.value = null
  try {
const res = await axios.post('http://localhost:5292/api/JsonFormatter/format', {
  Json: input.value,
  IndentSize: options.indentSize,
  AllowTrailingCommas: options.allowTrailingCommas
}, {
  headers: { 'Content-Type': 'application/json' }
});
    output.value = res.data.formatted
    isValid.value = res.data.valid
    error.value = ''
  } catch (err) {
    if (err.response && err.response.data) {
      error.value = err.response.data.error || JSON.stringify(err.response.data)
      output.value = ''
      isValid.value = false
    } else if (err.request) {
      error.value = 'No response from server. Make sure the API is running.'
    } else {
      error.value = err.message || 'Unknown error occurred'
    }
  }
}

const formatSize = (bytes) => {
  if (bytes < 1024) return bytes + ' B'
  if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(2) + ' KB'
  return (bytes / (1024 * 1024)).toFixed(2) + ' MB'
}
</script>
