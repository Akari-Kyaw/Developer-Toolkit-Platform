<template>
  <div class="w-full max-w-425 min-h-[80%] mx-auto p-5 bg-white rounded-2xl shadow-sm font-sans">

    <!-- Header -->
    <div class="text-center mb-5">
      <h1 class="text-3xl text-slate-800">Markdown To HTML</h1>
    </div>

    <!-- Editor + Output -->
    <div class="grid grid-cols-1 md:grid-cols-2 gap-5">

      <!-- Input Panel -->
      <div class="flex flex-col">
        <div class="flex justify-between items-center px-3 py-2 bg-slate-800 text-white font-medium rounded-t-md">
          <span>Input Markdown</span>
          <button
            @click="clearAll"
            class="bg-red-500 border-none px-2 py-1 cursor-pointer text-white rounded text-sm hover:bg-red-600"
          >
            Clear
          </button>
        </div>

        <textarea
          v-model="input"
          class="flex-1 min-h-100 p-3 border border-slate-300 border-t-0 rounded-b-md font-mono text-sm resize-y text-black"
          placeholder="Type Markdown here..."
        ></textarea>
      </div>

      <!-- Output Panel -->
      <div class="flex flex-col">
        <div class="flex justify-between items-center px-3 py-2 bg-slate-800 text-white font-medium rounded-t-md">
          <span>HTML Output</span>

          <div class="flex items-center gap-2" v-if="output">
            <span v-if="copyStatus" class="text-xs text-slate-100">{{ copyStatus }}</span>
            <button
              @click="copyMarkdown"
              class="bg-green-500 border-none px-2 py-1 cursor-pointer text-white rounded text-sm hover:bg-green-600"
            >
              Copy
            </button>
          </div>
        </div>

        <div class="flex-1 min-h-100 p-3 border border-slate-300 rounded-md bg-slate-50 overflow-y-auto">
          <pre v-if="output" class="m-0 whitespace-pre-wrap wrap-break-word text-slate-900 font-mono">{{ output }}</pre>

          <div v-else class="text-slate-500 italic">
            HTML output will appear here...
          </div>
        </div>
      </div>

    </div>

    <div v-if="output" class="mt-4 border border-slate-300 rounded-md bg-slate-50">
      <div class="px-3 py-2 bg-slate-800 text-white rounded-t-md font-medium">Rendered Preview</div>
      <div class="p-3 text-slate-900" v-html="output"></div>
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
        {{ isLoggedIn ? 'No saved markdown results yet.' : 'Login to view your saved markdown results.' }}
      </p>

      <div v-else class="mt-3 space-y-3">
        <div
          v-for="item in savedResults"
          :key="item.id"
          class="rounded-md border border-slate-200 bg-white p-3"
        >
          <div class="text-xs text-slate-500 mb-2">{{ formatDate(item.createdAt) }}</div>
          <pre class="max-h-32 overflow-auto whitespace-pre-wrap text-sm text-slate-800">{{ item.htmlOutput }}</pre>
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
import { onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { marked } from 'marked'

marked.setOptions({
  gfm: true,
  breaks: true
})

const input = ref('')
const output = ref('')
const copyStatus = ref('')
const saveStatus = ref('')
const savedResults = ref([])
const isLoggedIn = ref(false)
const router = useRouter()

const styleRenderedHtml = (html) => {
  return html
    .replaceAll('<h1>', '<h1 style="font-size:2rem;line-height:1.2;font-weight:700;margin:0 0 0.75rem;">')
    .replaceAll('<h2>', '<h2 style="font-size:1.5rem;line-height:1.25;font-weight:700;margin:1rem 0 0.6rem;">')
    .replaceAll('<h3>', '<h3 style="font-size:1.25rem;font-weight:700;margin:0.9rem 0 0.5rem;">')
    .replaceAll('<p>', '<p style="margin:0.6rem 0;">')
    .replaceAll('<ul>', '<ul style="list-style:disc;padding-left:1.5rem;margin:0.7rem 0;">')
    .replaceAll('<ol>', '<ol style="list-style:decimal;padding-left:1.5rem;margin:0.7rem 0;">')
    .replaceAll('<li>', '<li style="margin:0.2rem 0;">')
    .replaceAll('<table>', '<table style="width:100%;border-collapse:collapse;margin:0.8rem 0;font-size:0.95rem;">')
    .replaceAll('<th>', '<th style="border:1px solid #cfd8e3;padding:8px 10px;text-align:left;background:#eef3f8;font-weight:700;">')
    .replaceAll('<td>', '<td style="border:1px solid #cfd8e3;padding:8px 10px;text-align:left;">')
    .replaceAll('<code>', '<code style="background:#eceff3;padding:2px 6px;border-radius:4px;">')
}

// Live Markdown -> HTML (frontend only)
watch(
  input,
  async (value) => {
    if (!value.trim()) {
      output.value = ''
      return
    }

    try {
      const parsedHtml = await marked.parse(value)
      output.value = styleRenderedHtml(parsedHtml)
    } catch {
      output.value = ''
    }
  },
  { immediate: true }
)

// Clear input
const clearAll = () => {
  input.value = ''
}

// Copy HTML
const copyMarkdown = async () => {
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
    alert('Please login first to save results.')
    router.push('/login')
    return
  }

  if (!output.value.trim()) {
    alert('No result to save. Enter markdown first.')
    return
  }

  saveStatus.value = 'Saving...'

  try {
    const res = await fetch('http://localhost:5292/api/Markdown/save', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        username: authUser,
        markdownInput: input.value,
        htmlOutput: output.value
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
    const res = await fetch(`http://localhost:5292/api/Markdown/history/${encodeURIComponent(authUser)}`)
    if (!res.ok) {
      throw new Error('Load failed')
    }

    savedResults.value = await res.json()
  } catch {
    savedResults.value = []
  }
}

const applySaved = (item) => {
  input.value = item.markdownInput || ''
  output.value = item.htmlOutput || ''
}

const formatDate = (value) => {
  return new Date(value).toLocaleString()
}

onMounted(() => {
  syncAuthState()
  loadHistory()
})
</script>
