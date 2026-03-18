<template>
  <div class="w-full max-w-425 min-h-[80%] mx-auto p-5 bg-white text-slate-900 rounded-2xl shadow-sm">
    <div class="mb-5 text-center">
      <h1 class="text-3xl text-slate-800">Different Checker</h1>
    </div>

    <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
      <div class="rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span class="font-medium">Input A</span>
          <button
            @click="inputA = ''"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>
        <textarea
          v-model="inputA"
          placeholder="Paste text or JSON for A"
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 placeholder:text-slate-500 outline-none"
        ></textarea>
      </div>

      <div class="rounded-lg border border-slate-300 overflow-hidden">
        <div class="flex items-center justify-between bg-slate-800 text-white p-2.5">
          <span class="font-medium">Input B</span>
          <button
            @click="inputB = ''"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>
        <textarea
          v-model="inputB"
          placeholder="Paste text or JSON for B"
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 placeholder:text-slate-500 outline-none"
        ></textarea>
      </div>
    </div>

    <div class="mt-6 flex gap-4 justify-center">
      <button
        @click="generateDiff"
        class=" px-4 py-2 cursor-pointer rounded bg-sky-500 text-white hover:bg-sky-600"
      >
        Compare
      </button>
      <button
        @click="clearAll"
        class=" px-4 py-2 cursor-pointer rounded bg-slate-200 text-slate-800 hover:bg-slate-300"
      >
        Reset
      </button>
      <button
        @click="saveResult"
        class="min-w-28 px-4 py-2 cursor-pointer rounded bg-violet-600 text-white hover:bg-violet-700"
      >
        Save
      </button>
    </div>

    <p v-if="saveStatus" class="mt-3 text-center text-sm text-slate-600">{{ saveStatus }}</p>

    <div v-if="diffLines.length" class="mt-5 grid grid-cols-1 md:grid-cols-2 gap-3">
      <div class="rounded-md bg-slate-100 p-2.5 border border-slate-200">
        <h3 class="font-semibold mb-2">Input A </h3>
        <div
          v-for="(line, i) in diffLines"
          :key="`A-${i}`"
          :class="getClass(line, 'A')"
        >
          {{ getDisplayValue(line, 'A') }}
        </div>
      </div>

      <div class="rounded-md bg-slate-100 p-2.5 border border-slate-200">
        <h3 class="font-semibold mb-2">Input B </h3>
        <div
          v-for="(line, i) in diffLines"
          :key="`B-${i}`"
          :class="getClass(line, 'B')"
        >
          {{ getDisplayValue(line, 'B') }}
        </div>
      </div>
    </div>

    <div class="mt-6 mb-4 flex flex-col sm:flex-row sm:justify-center gap-3" v-if="diffLines.length">
      <button
        @click="mergeFromA"
        class="min-w-40 px-4 py-2 cursor-pointer rounded bg-emerald-600 text-white hover:bg-emerald-700"
      >
       Merge Changes >
      </button>
      <button
        @click="mergeFromB"
        class="min-w-40 px-4 py-2 cursor-pointer rounded bg-emerald-600 text-white hover:bg-emerald-700"
      >
               Merge Changes <

      </button>
    </div>

    <div>
      <h3 class="font-semibold mb-2 mt-5">Merged Result</h3>
      <textarea
        :value="result"
        readonly
        placeholder="Merged output will appear here"
        class="w-full h-38 font-mono border-2 border-slate-300 rounded p-2.5 text-slate-900 placeholder:text-slate-500"
      ></textarea>
    </div>

    <div class="mt-6 rounded-lg border border-slate-200 bg-slate-50 p-4">
      <div class="flex items-center justify-between gap-2">
        <h3 class="font-semibold">Saved Results</h3>
        <button
          @click="loadHistory"
          class="px-3 py-1.5 text-sm rounded bg-slate-200 text-slate-800 hover:bg-slate-300"
        >
          Refresh
        </button>
      </div>

      <p v-if="!savedResults.length" class="mt-3 text-sm text-slate-500">
        No saved results yet. Login and click Save to keep results.
      </p>

      <div v-else class="mt-3 space-y-3">
        <div
          v-for="item in savedResults"
          :key="item.id"
          class="rounded-md border border-slate-200 bg-white p-3"
        >
          <div class="mb-2 text-xs text-slate-500">{{ formatDate(item.createdAt) }}</div>
          <pre class="max-h-40 overflow-auto whitespace-pre-wrap text-sm text-slate-800">{{ item.result }}</pre>
          <button
            @click="result = item.result"
            class="mt-2 px-3 py-1.5 text-sm rounded bg-emerald-600 text-white hover:bg-emerald-700"
          >
            Load To Result
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from "vue";
import { useRouter } from "vue-router";
import { diffLines as createDiffLines } from "diff";

const inputA = ref("");
const inputB = ref("");
const result = ref("");
const diffLinesResult = ref<any[]>([]);
const saveStatus = ref("");

type SavedResult = {
  id: number;
  username: string;
  inputA: string;
  inputB: string;
  result: string;
  createdAt: string;
};

const savedResults = ref<SavedResult[]>([]);
const router = useRouter();

const diffLines = diffLinesResult;

function generateDiff() {
  diffLinesResult.value = createDiffLines(inputA.value, inputB.value);
}

function getClass(line: any, side: "A" | "B") {
  const baseClass = "p-1 whitespace-pre-wrap text-slate-900 rounded";

  if (line.added && side === "B") return `${baseClass} bg-green-100`;
  if (line.removed && side === "A") return `${baseClass} bg-red-100`;
  if (!line.added && !line.removed) return `${baseClass} bg-slate-200`;

  return `${baseClass} bg-transparent`;
}

function getDisplayValue(line: any, side: "A" | "B") {
  if (line.added && side === "A") return "";
  if (line.removed && side === "B") return "";
  return line.value;
}

/* --------- MERGE --------- */
function mergeFromA() {
  result.value = inputA.value;
}

function mergeFromB() {
  result.value = inputB.value;
}

function clearAll() {
  inputA.value = "";
  inputB.value = "";
  result.value = "";
  diffLinesResult.value = [];
}

function getAuthUser(): string | null {
  const value = localStorage.getItem("authUser");
  return value && value.trim() ? value.trim() : null;
}

async function saveResult() {
  const authUser = getAuthUser();

  if (!authUser) {
    alert("Please login first to save results.");
    router.push("/login");
    return;
  }

  if (!result.value.trim()) {
    alert("No result to save. Compare or merge first.");
    return;
  }

  saveStatus.value = "Saving...";

  try {
    const response = await fetch("http://localhost:5292/api/DifferentChecker/save", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        username: authUser,
        inputA: inputA.value,
        inputB: inputB.value,
        result: result.value
      })
    });

    if (!response.ok) {
      const errorBody = await response.text();
      throw new Error(errorBody || "Unable to save result");
    }

    saveStatus.value = "Saved successfully.";
    await loadHistory();
  } catch {
    saveStatus.value = "Save failed. Please ensure API is running.";
  }
}

async function loadHistory() {
  const authUser = getAuthUser();
  if (!authUser) {
    savedResults.value = [];
    return;
  }

  try {
    const response = await fetch(`http://localhost:5292/api/DifferentChecker/history/${encodeURIComponent(authUser)}`);
    if (!response.ok) {
      throw new Error("Unable to load history");
    }

    const data = (await response.json()) as SavedResult[];
    savedResults.value = data;
  } catch {
    savedResults.value = [];
  }
}

function formatDate(value: string): string {
  return new Date(value).toLocaleString();
}

onMounted(() => {
  loadHistory();
});
</script>
