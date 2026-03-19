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
          <div v-if="output" class="m-0 font-mono text-sm whitespace-pre-wrap wrap-break-word text-black">
            <div
              v-for="line in changedOutputLines"
              :key="`out-line-${line.index}`"
              class="px-1 rounded"
              :class="'bg-amber-100'"
            >
              {{ line.text }}
            </div>
            <div v-if="!changedOutputLines.length" class="text-slate-500 italic">
              No changed lines.
            </div>
          </div>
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
        Format
      </button>
      <button
        @click="validateJson"
        class="px-5 py-2.5 border border-slate-300 rounded-xl cursor-pointer text-sm transition-all text-black flex items-center mx-auto"
        :class="activeAction === 'validate' ? 'bg-emerald-600 text-white border-emerald-600' : 'bg-emerald-100 hover:bg-emerald-200'"
      >
        Validate
      </button>
      <button
        @click="handleSaveClick"
        class="px-5 py-2.5 border border-slate-300 rounded-xl cursor-pointer text-sm transition-all text-white flex items-center mx-auto bg-violet-600 hover:bg-violet-700"
      >
        {{ isLoggedIn ? 'Save Result' : 'Login to Save' }}
      </button>
    </div>

    <p v-if="saveStatus" class="mb-4 text-center text-sm text-slate-600">{{ saveStatus }}</p>
  <p v-if="validateStatus" class="mb-4 text-center text-sm text-emerald-700">{{ validateStatus }}</p>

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

    <div class="mt-6 rounded-lg border border-slate-200 bg-slate-50 p-4">
      <div class="flex items-center justify-between gap-2">
        <h3 class="font-semibold">Saved Results</h3>
        <!-- <button
          @click="loadHistory"
          class="px-3 py-1.5 text-sm rounded bg-slate-200 text-slate-800 hover:bg-slate-300"
        >
          Refresh
        </button> -->
      </div>

      <p v-if="!savedResults.length" class="mt-3 text-sm text-slate-500">
        {{ isLoggedIn ? 'No saved JSON results yet.' : 'Login to view and save your JSON results.' }}
      </p>

      <div v-else class="mt-3 space-y-3">
        <div
          v-for="item in savedResults"
          :key="item.id"
          class="rounded-md border border-slate-200 bg-white p-3"
        >
          <div class="mb-2 text-xs text-slate-500">{{ formatDate(item.createdAt) }}</div>
          <pre class="max-h-40 overflow-auto whitespace-pre-wrap text-sm text-slate-800">{{ item.output }}</pre>
          <!-- <button
            @click="applySaved(item)"
            class="mt-2 px-3 py-1.5 text-sm rounded bg-emerald-600 text-white hover:bg-emerald-700"
          >
            Load To Output
          </button> -->
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import axios from 'axios'
import { jsonrepair } from 'jsonrepair'

const input = ref('')
const output = ref('')
const error = ref('')
const errorLine = ref(null)
const errorPosition = ref(null)
const stats = ref(null)
const isValid = ref(false)
const activeAction = ref('')
const copyStatus = ref('')
const saveStatus = ref('')
const validateStatus = ref('')
const isLoggedIn = ref(false)
const savedResults = ref([])
const router = useRouter()

const options = reactive({
  indentSize: 2,
  allowTrailingCommas: false
})

const changedOutputLines = computed(() => {
  const outputLines = output.value.replace(/\r\n/g, '\n').split('\n')
  const inputLines = input.value.replace(/\r\n/g, '\n').split('\n')

  return outputLines
    .map((line, index) => ({
      index,
      text: line,
      isChanged: line !== (inputLines[index] ?? '')
    }))
    .filter((line) => line.isChanged)
})

const onInputChange = () => {
  output.value = ''
  error.value = ''
  errorLine.value = null
  errorPosition.value = null
  stats.value = null
  isValid.value = false
  activeAction.value = ''
  validateStatus.value = ''
}

const clearAll = () => {
  input.value = ''
  onInputChange()
}

const getAuthUser = () => {
  const value = localStorage.getItem('authUser')
  return value && value.trim() ? value.trim() : null
}

const syncAuthState = () => {
  isLoggedIn.value = !!getAuthUser()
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
  validateStatus.value = ''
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
  stats.value = null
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
    stats.value = null
  } catch (err) {
    if (err.response && err.response.data) {
      error.value = err.response.data.error || JSON.stringify(err.response.data)
      errorLine.value = err.response.data.line ?? null
      errorPosition.value = err.response.data.position ?? null
      output.value = ''
      isValid.value = false
      stats.value = null
    } else if (err.request) {
      error.value = 'No response from server. Make sure the API is running.'
    } else {
      error.value = err.message || 'Unknown error occurred'
    }
  }
}

const validateJson = async () => {
  activeAction.value = 'validate'
  validateStatus.value = ''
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
  stats.value = null

  try {
    const res = await axios.post('http://localhost:5292/api/JsonFormatter/validate', {
      Json: input.value,
      IndentSize: options.indentSize,
      AllowTrailingCommas: options.allowTrailingCommas
    }, {
      headers: { 'Content-Type': 'application/json' }
    })

    output.value = res.data.formatted
    isValid.value = res.data.valid
    stats.value = res.data.stats || null
    error.value = ''
    validateStatus.value = 'JSON is valid.'
  } catch (err) {
    try {
      // Try to recover common JSON mistakes (quotes, commas, trailing commas, etc.).
      const repairedJson = jsonrepair(input.value)
      const retry = await axios.post('http://localhost:5292/api/JsonFormatter/validate', {
        Json: repairedJson,
        IndentSize: options.indentSize,
        AllowTrailingCommas: options.allowTrailingCommas
      }, {
        headers: { 'Content-Type': 'application/json' }
      })

      output.value = retry.data.formatted
      isValid.value = true
      stats.value = retry.data.stats || null
      error.value = ''
      errorLine.value = null
      errorPosition.value = null
      validateStatus.value = 'Invalid JSON was repaired and formatted to valid JSON.'
    } catch {
      if (err.response && err.response.data) {
        error.value = err.response.data.error || JSON.stringify(err.response.data)
        errorLine.value = err.response.data.line ?? null
        errorPosition.value = err.response.data.position ?? null
        output.value = ''
        isValid.value = false
        stats.value = null
      } else if (err.request) {
        error.value = 'No response from server. Make sure the API is running.'
      } else {
        error.value = err.message || 'Unknown error occurred'
      }
    }
  }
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
    saveStatus.value = 'No formatted result to save.'
    return
  }

  saveStatus.value = 'Saving...'

  try {
    const res = await fetch('http://localhost:5292/api/JsonFormatter/save', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        username: authUser,
        input: input.value,
        output: output.value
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
    const res = await fetch(`http://localhost:5292/api/JsonFormatter/history/${encodeURIComponent(authUser)}`)
    if (!res.ok) {
      throw new Error('Load failed')
    }

    savedResults.value = await res.json()
  } catch {
    savedResults.value = []
  }
}

const applySaved = (item) => {
  input.value = item.input || ''
  output.value = item.output || ''
  error.value = ''
  isValid.value = true
}

const formatDate = (value) => {
  return new Date(value).toLocaleString()
}

onMounted(() => {
  syncAuthState()
  loadHistory()
})

const formatSize = (bytes) => {
  if (bytes < 1024) return bytes + ' B'
  if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(2) + ' KB'
  return (bytes / (1024 * 1024)).toFixed(2) + ' MB'
}
</script>
