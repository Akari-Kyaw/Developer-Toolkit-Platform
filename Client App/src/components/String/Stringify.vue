<template>
  <div class="app">

    <div class="header">
      <h1>JSON to String Converter</h1>
    </div>

    <div class="container">

      <!-- Input -->
      <div class="panel">
        <div class="panel-header">
          <span>Input (JSON)</span>
          <button @click="clearAll">Clear</button>
        </div>

        <textarea
          v-model="input"
          placeholder='Paste JSON here...'
        ></textarea>
      </div>

      <!-- Output -->
      <div class="panel">
        <div class="panel-header">
          <span>Output (String)</span>
          <button v-if="output" @click="copyJson">Copy</button>
        </div>

        <div class="output">
          <pre v-if="output">{{ output }}</pre>

         
          <div v-else-if="error" class="error">{{ error }}</div>

          <!-- Placeholder -->
          <div v-else class="placeholder">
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

<style scoped>
.app {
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

.container {
  display: flex;
  gap: 20px;
}

.panel {
  flex: 1;
  background: white;
  border-radius: 8px;
  border: 1px solid #ddd;
  overflow: hidden;
}

.panel-header {
  display: flex;
  justify-content: space-between;
  background: #2c3e50;
  color: white;
  padding: 10px;
}

textarea {
  width: 100%;
  height: 300px;
  border: none;
  padding: 10px;
  font-family: monospace;
color:black;
}

.output {
  padding: 10px;
  min-height: 300px;
color:black;

}

pre {
  white-space: pre-wrap;
}

.error {
  color: red;
}

.placeholder {
  color: #888;
}
</style>