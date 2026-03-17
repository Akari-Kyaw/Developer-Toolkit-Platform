<template>
  <div class="json-formatter">
    <div class="header">
      <h1>JSON Formatter & Validator</h1>
     
    </div>


    <div class="editor-container">
      <div class="editor-panel">
        <div class="panel-header">
          <span>Input JSON</span>
          <button @click="clearAll" class="btn-clear">Clear</button>
        </div>
        <textarea
          v-model="input"
          class="json-input"
          placeholder="Paste your JSON here..."
          @input="onInputChange"
        ></textarea>
      </div>

      <div class="editor-panel">
        <div class="panel-header">
          <span>Output</span>
          <div class="copy-actions" v-if="output">
            <span v-if="copyStatus" class="copy-status">{{ copyStatus }}</span>
            <button @click="copyOutput" class="btn-copy">Copy</button>
          </div>
        </div>
        <div class="output-area" :class="{ 'has-error': error }">
          <pre v-if="output" style="color: black;">{{ output }}</pre>
          <div v-else-if="error" class="error-message">
            <span class="error-icon">✕</span>
            <div class="error-details">
              <strong>Error:</strong> {{ error }}
              <span v-if="errorLine" class="error-location">
                (Line {{ errorLine }}, Position {{ errorPosition }})
              </span>
            </div>
          </div>
          <div v-else class="placeholder">Output will appear here...</div>
        </div>
      </div>
    </div>

    <div class="actions-bar">
      <button @click="formatJson" class="btn-action" :class="{ active: activeAction === 'format' }">
        Process
      </button>
    </div>

    <div v-if="stats" class="stats-bar">
      <div class="stat-item" v-if="stats.elementCount !== undefined">
        <span class="stat-label">Elements:</span>
        <span class="stat-value">{{ stats.elementCount }}</span>
      </div>
      <div class="stat-item" v-if="stats.size !== undefined">
        <span class="stat-label">Original Size:</span>
        <span class="stat-value">{{ formatSize(stats.size) }}</span>
      </div>
      <div class="stat-item" v-if="stats.formattedSize !== undefined">
        <span class="stat-label">Formatted Size:</span>
        <span class="stat-value">{{ formatSize(stats.formattedSize) }}</span>
      </div>
      <div class="stat-item" v-if="stats.minifiedSize !== undefined">
        <span class="stat-label">Minified Size:</span>
        <span class="stat-value">{{ formatSize(stats.minifiedSize) }}</span>
      </div>
      <div class="stat-item" v-if="stats.savings !== undefined">
        <span class="stat-label">Savings:</span>
        <span class="stat-value">{{ formatSize(stats.savings) }} ({{ stats.savingsPercent }}%)</span>
      </div>
    </div>

    <div v-if="isValid" class="valid-badge">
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

<style scoped>

.json-formatter {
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
}

/* Make the editor panels stack vertically */
.editor-container {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 24px;
  width: 100%;
  max-width: 1700px;
  margin: 0 auto 24px;
  margin-bottom: 15px;
}

.header {
  text-align: center;
  margin-bottom: 20px;
}

.header h1 {
  font-size: 2rem;
  color: #333;
  margin-bottom: 8px;
}

.header p {
  color: #666;
}

.options-bar {
  display: flex;
  gap: 20px;
  margin-bottom: 15px;
  padding: 10px;
  background: #f5f5f5;
  border-radius: 6px;
}

.option-group {
  display: flex;
  align-items: center;
  gap: 8px;
}

.option-group select {
  padding: 4px 8px;
  border: 1px solid #ddd;
  border-radius: 4px;
}

.editor-container {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 24px;
  width: 100%;
  max-width: 1700px;
  min-height: 100%;
  margin: 0 auto 24px;
}

.editor-panel {
  display: flex;
  flex-direction: column;
  color: black;
  justify-content: center;
  
}

.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 12px;
  background: #2c3e50;
  color: white;
  border-radius: 6px 6px 0 0;
  font-weight: 500;
}

.json-input {
  flex: 1;
  min-height: 460px;
  padding: 12px;
  border: 1px solid #ddd;
  border-top: none;
  border-radius: 0 0 6px 6px;
  font-family: 'Consolas', 'Monaco', monospace;
  font-size: 14px;
  resize: vertical;
}

.output-area {
  flex: 1;
  min-height: 460px;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 6px;
  background: #fafafa;
  overflow: auto;
}

.output-area.has-error {
  background: #fff5f5;
}

.output-area pre {
  margin: 0;
  font-family: 'Consolas', 'Monaco', monospace;
  font-size: 14px;
  white-space: pre-wrap;
  word-break: break-word;
}

.error-message {
  display: flex;
  align-items: flex-start;
  gap: 10px;
  color: #e74c3c;
}

.error-icon {
  font-size: 18px;
  font-weight: bold;
}

.error-details {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.error-location {
  font-size: 12px;
  color: #999;
}

.placeholder {
  color: #999;
  font-style: italic;
}

.btn-clear, .btn-copy {
  padding: 4px 12px;
  background: #3498db;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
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

.btn-clear:hover, .btn-copy:hover {
  background: #2980b9;
}
  
.actions-bar {
  display: flex;
  gap: 10px;
  margin-bottom: 15px;
  flex-wrap: wrap;
}

.btn-action {
  padding: 10px 20px;
  background: #09a7ce5b;
  border: 1px solid #bdc3c7;
  border-radius: 12px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.2s;
  color: black;
  display: flex;
  align-items: center;
  margin:auto;
}

.btn-action:hover {
  background: #07a0c0;
}

.btn-action.active {
  background: #3498db;
  color: white;
  border-color: #3498db;
}

.stats-bar {
  display: flex;
  gap: 20px;
  padding: 12px;
  background: #e8f5e9;
  border-radius: 6px;
  margin-bottom: 15px;
  flex-wrap: wrap;
}

.stat-item {
  display: flex;
  gap: 6px;
}

.stat-label {
  color: #666;
}

.stat-value {
  font-weight: 600;
  color: #2e7d32;
}

.valid-badge {
  display: inline-block;
  padding: 8px 16px;
  background: #4caf50;
  color: white;
  border-radius: 20px;
  font-weight: 500;
}

@media (max-width: 768px) {
  .editor-container {
    grid-template-columns: 1fr;
  }
}
</style>
