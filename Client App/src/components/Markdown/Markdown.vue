<template>
  <div class="markdown-app">

    <!-- Header -->
    <div class="header">
      <h1>Markdown To HTML</h1>
    </div>

    <!-- Editor + Output -->
    <div class="editor-container">

      <!-- Input Panel -->
      <div class="editor-panel">
        <div class="panel-header">
          <span>Input Markdown</span>
          <button @click="clearAll" class="btn-clear">Clear</button>
        </div>

        <textarea
          v-model="input"
          class="markdown-input"
          placeholder="Type Markdown here..."
        ></textarea>
      </div>

      <!-- Output Panel -->
      <div class="editor-panel">
        <div class="panel-header">
          <span>HTML Output</span>

          <div class="copy-actions" v-if="output">
            <span v-if="copyStatus" class="copy-status">{{ copyStatus }}</span>
            <button @click="copyMarkdown" class="btn-copy">Copy</button>
          </div>
        </div>

        <div class="output-area">
          <pre v-if="output" class="html-content">{{ output }}</pre>

          <div v-else class="placeholder">
            HTML output will appear here...
          </div>
        </div>
      </div>

    </div>

    <div v-if="output" class="preview-wrapper">
      <div class="preview-header">Rendered Preview</div>
      <div class="preview-content" v-html="output"></div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { marked } from 'marked'

marked.setOptions({
  gfm: true,
  breaks: true
})

const input = ref('')
const output = ref('')
const copyStatus = ref('')

// Live Markdown -> HTML (frontend only)
watch(
  input,
  async (value) => {
    if (!value.trim()) {
      output.value = ''
      return
    }

    try {
      output.value = await marked.parse(value)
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
</script>

<style scoped>
.markdown-app {
  width: 100%;
  max-width: 1700px;
  min-height: 80%;
  margin: 0 auto;
  padding: 20px;
  background: #ffffff; /* Set background to white */
  border-radius: 16px; /* optional, makes it look nicer */
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05); /* optional */
  align-items: center;
  margin: auto;
  font-family: 'Arial', sans-serif;
}

.header {
  text-align: center;
  margin-bottom: 20px;
}
.header h1 {
  font-size: 2rem;
  color: #333;
}

.editor-container {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;
}

.editor-panel {
  display: flex;
  flex-direction: column;
}

.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 12px;
  background: #2c3e50;
  color: white;
  font-weight: 500;
  border-radius: 6px 6px 0 0;
}

.markdown-input {
  flex: 1;
  min-height: 400px;
  padding: 12px;
  border: 1px solid #ddd;
  border-top: none;
  border-radius: 0 0 6px 6px;
  font-family: 'Consolas', monospace;
  font-size: 14px;
  resize: vertical;
  color: black;
}

.output-area {
  flex: 1;
  min-height: 400px;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 6px;
  background: #fafafa;
  overflow-y: auto;
}

.html-content {
  margin: 0;
  white-space: pre-wrap;
  word-wrap: break-word;
  color: #1a1a1a;
  font-family: 'Consolas', monospace;
}

.preview-content {
  color: #1a1a1a;
}

.preview-wrapper {
  margin-top: 16px;
  border: 1px solid #ddd;
  border-radius: 6px;
  background: #fafafa;
}

.preview-header {
  padding: 8px 12px;
  background: #2c3e50;
  color: #fff;
  border-radius: 6px 6px 0 0;
  font-weight: 500;
}

.preview-content {
  padding: 12px;
}

.preview-content :deep(h1) {
  font-size: 2rem;
  line-height: 1.2;
  font-weight: 700;
  margin: 0 0 0.75rem;
}

.preview-content :deep(h2) {
  font-size: 1.5rem;
  line-height: 1.25;
  font-weight: 700;
  margin: 1rem 0 0.6rem;
}

.preview-content :deep(h3) {
  font-size: 1.25rem;
  font-weight: 700;
  margin: 0.9rem 0 0.5rem;
}

.preview-content :deep(p) {
  margin: 0.6rem 0;
}

.preview-content :deep(strong) {
  font-weight: 700;
}

.preview-content :deep(ul),
.preview-content :deep(ol) {
  padding-left: 1.5rem;
  margin: 0.7rem 0;
}

.preview-content :deep(ul) {
  list-style: disc;
}

.preview-content :deep(ol) {
  list-style: decimal;
}

.preview-content :deep(li) {
  margin: 0.2rem 0;
}

.preview-content :deep(table) {
  width: 100%;
  border-collapse: collapse;
  margin: 0.8rem 0;
  font-size: 0.95rem;
}

.preview-content :deep(th),
.preview-content :deep(td) {
  border: 1px solid #cfd8e3;
  padding: 8px 10px;
  text-align: left;
}

.preview-content :deep(th) {
  background: #eef3f8;
  font-weight: 700;
}

.preview-content :deep(code) {
  background: #eceff3;
  padding: 2px 6px;
  border-radius: 4px;
}

.btn-clear,
.btn-copy {
  background: #ef4444;
  border: none;
  padding: 4px 8px;
  cursor: pointer;
  color: white;
  border-radius: 4px;
}

.btn-copy {
  background: #22c55e;
}

.copy-actions {
  display: flex;
  align-items: center;
  gap: 8px;
}

.copy-status {
  font-size: 12px;
  color: #dfe9f3;
}

.placeholder {
  color: #888;
  font-style: italic;
}

.actions-bar {
  display: flex;
  justify-content: center;
  margin-top: 14px;
}

.btn-action {
  padding: 10px 20px;
  background: #0e758f85;
  border: 1px solid #bdc3c7;
  border-radius: 12px;
  cursor: pointer;
  font-size: 14px;
  color: black;
}

.btn-action:hover {
  background: #07a0c0;
}
</style>