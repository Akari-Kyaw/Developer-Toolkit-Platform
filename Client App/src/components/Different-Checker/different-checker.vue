<template>
  <div
    class="w-full max-w-425 min-h-[80%] mx-auto p-5 bg-white text-slate-900 rounded-2xl shadow-sm"
  >
    <div class="mb-5 text-center">
      <h1 class="text-3xl text-slate-800">Different Checker</h1>
    </div>

    <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
      <div class="rounded-lg border border-slate-300 overflow-hidden">
        <div
          class="flex items-center justify-between bg-slate-800 text-white p-2.5"
        >
          <span class="font-medium">Input A</span>
          <button
            @click="inputA = ''"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>
        <textarea
          v-if="!mergeRows.length"
          v-model="inputA"
          placeholder="Paste text or JSON for A"
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 placeholder:text-slate-500 outline-none"
          @input="onInputChanged"
        ></textarea>
        <div v-else class="h-75 overflow-auto p-2.5 space-y-1.5">
          <div
            v-for="row in mergeRows"
            :key="`inline-A-${row.index}`"
            class="border-b border-slate-200 pb-1.5"
          >
            <div
              class="rounded px-2 py-1 text-sm font-mono whitespace-pre-wrap"
              :class="
                row.isDifferent
                  ? row.selected === 'A'
                    ? 'bg-emerald-100 text-slate-900'
                    : 'bg-red-100 text-slate-900'
                  : 'bg-slate-100 text-slate-700'
              "
            >
              {{ row.index + 1 }}. {{ displayLineValue(row.a) }}
            </div>
            <button
              v-if="row.isDifferent"
              @click="chooseLine(row.index, 'A')"
              class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
            >
              Merge change >
            </button>
          </div>
        </div>
      </div>

      <div class="rounded-lg border border-slate-300 overflow-hidden">
        <div
          class="flex items-center justify-between bg-slate-800 text-white p-2.5"
        >
          <span class="font-medium">Input B</span>
          <button
            @click="inputB = ''"
            class="rounded bg-slate-700 px-3 py-1 text-sm transition hover:bg-slate-600"
          >
            Clear
          </button>
        </div>
        <textarea
          v-if="!mergeRows.length"
          v-model="inputB"
          placeholder="Paste text or JSON for B"
          class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 placeholder:text-slate-500 outline-none"
          @input="onInputChanged"
        ></textarea>
        <div v-else class="h-75 overflow-auto p-2.5 space-y-1.5">
          <div
            v-for="row in mergeRows"
            :key="`inline-B-${row.index}`"
            class="border-b border-slate-200 pb-1.5"
          >
            <div
              class="rounded px-2 py-1 text-sm font-mono whitespace-pre-wrap"
              :class="
                row.isDifferent
                  ? row.selected === 'B'
                    ? 'bg-emerald-100 text-slate-900'
                    : 'bg-green-100 text-slate-900'
                  : 'bg-slate-100 text-slate-700'
              "
            >
              {{ row.index + 1 }}. {{ displayLineValue(row.b) }}
            </div>
            <button
              v-if="row.isDifferent"
              @click="chooseLine(row.index, 'B')"
              class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
            >
              < Merge change
            </button>
          </div>
        </div>
      </div>
    </div>

    <div class="mt-6 flex flex-nowrap items-center justify-center gap-2">
      <button
        v-if="hasInput"
        @click="generateDiff"
        class="shrink-0 px-4 py-2 cursor-pointer rounded bg-sky-500 text-white hover:bg-sky-600"
      >
        Compare
      </button>

      <button
        @click="clearAll"
        class="shrink-0 px-4 py-2 cursor-pointer rounded bg-slate-200 text-slate-800 hover:bg-slate-300"
      >
        Reset
      </button>
      <button
        @click="handleSaveClick"
        class="shrink-0 px-4 py-2 cursor-pointer rounded bg-violet-600 text-white hover:bg-violet-700"
      >
        {{ isLoggedIn ? "Save" : "Login to Save" }}
      </button>
    </div>

    <p v-if="saveStatus" class="mt-3 text-center text-sm text-slate-600">
      {{ saveStatus }}
    </p>

    <div>
      <h3 class="font-semibold mb-2 mt-5">Merged Result</h3>
      <textarea
        :value="result"
        readonly
        placeholder="Merged output will appear here"
        class="w-full h-38 font-mono border-2 border-slate-300 rounded p-2.5 text-slate-900 placeholder:text-slate-500"
      ></textarea>
    </div>

    <div class="mt-6">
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
        {{
          isLoggedIn
            ? "No saved results yet."
            : "Login to view and save your results."
        }}
      </p>

      <div v-else class="mt-3 space-y-3">
        <div
          v-for="item in savedResults"
          :key="item.id"
          class="py-2 border-b border-slate-200"
        >
          <div class="mb-2 text-xs text-slate-500">
            {{ formatDate(item.createdAt) }}
          </div>
          <pre
            class="max-h-40 overflow-auto whitespace-pre-wrap text-sm text-slate-800"
            >{{ item.result }}</pre
          >
          <!-- <button
            @click="result = item.result"
            class="mt-2 px-3 py-1.5 text-sm rounded bg-emerald-600 text-white hover:bg-emerald-700"
          >
            Load To Result
          </button> -->
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import { useRouter } from "vue-router";

const inputA = ref("");
const inputB = ref("");
const result = ref("");
const saveStatus = ref("");
const isLoggedIn = ref(false);

type MergeRow = {
  index: number;
  a: string | null;
  b: string | null;
  isDifferent: boolean;
  selected: "A" | "B" | "same";
};
const hasInput = computed(() => {
  return inputA.value !== "" || inputB.value !== "";
});
const mergeRows = ref<MergeRow[]>([]);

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

function generateDiff() {
  buildMergeRows();
  updateMergedResult();
}

function onInputChanged() {
  mergeRows.value = [];
  result.value = "";
}

function buildMergeRows() {
  const toLines = (value: string): string[] => {
    const normalized = value.replace(/\r\n/g, "\n");
    return normalized === "" ? [] : normalized.split("\n");
  };

  const aLines = toLines(inputA.value);
  const bLines = toLines(inputB.value);

  const m = aLines.length;
  const n = bLines.length;
  const lcs = Array.from({ length: m + 1 }, () => Array(n + 1).fill(0));

  for (let i = m - 1; i >= 0; i--) {
    for (let j = n - 1; j >= 0; j--) {
      if (aLines[i] === bLines[j]) {
        lcs[i][j] = lcs[i + 1][j + 1] + 1;
      } else {
        lcs[i][j] = Math.max(lcs[i + 1][j], lcs[i][j + 1]);
      }
    }
  }

  const rows: Omit<MergeRow, "index">[] = [];
  let i = 0;
  let j = 0;

  while (i < m && j < n) {
    if (aLines[i] === bLines[j]) {
      rows.push({
        a: aLines[i],
        b: bLines[j],
        isDifferent: false,
        selected: "same",
      });
      i++;
      j++;
      continue;
    }

    if (lcs[i + 1][j] >= lcs[i][j + 1]) {
      rows.push({
        a: aLines[i],
        b: null,
        isDifferent: true,
        selected: "A",
      });
      i++;
    } else {
      rows.push({
        a: null,
        b: bLines[j],
        isDifferent: true,
        selected: "B",
      });
      j++;
    }
  }

  while (i < m) {
    rows.push({
      a: aLines[i],
      b: null,
      isDifferent: true,
      selected: "A",
    });
    i++;
  }

  while (j < n) {
    rows.push({
      a: null,
      b: bLines[j],
      isDifferent: true,
      selected: "B",
    });
    j++;
  }

  mergeRows.value = rows.map((row, index) => ({
    index,
    ...row,
  }));
}

function updateMergedResult() {
  result.value = mergeRows.value
    .map((row) => {
      if (row.selected === "A") return row.a ?? "";
      if (row.selected === "B") return row.b ?? "";
      return row.a ?? row.b ?? "";
    })
    .join("\n");
}

function syncInputsFromRows() {
  inputA.value = mergeRows.value
    .filter((row) => row.a !== null)
    .map((row) => row.a ?? "")
    .join("\n");
  inputB.value = mergeRows.value
    .filter((row) => row.b !== null)
    .map((row) => row.b ?? "")
    .join("\n");
}

function normalizeRows() {
  mergeRows.value = mergeRows.value
    .filter((row) => !(row.a === null && row.b === null))
    .map((row, index) => ({
      ...row,
      index,
      isDifferent: row.a !== row.b,
      selected: row.a === row.b ? "same" : row.selected,
    }));
}

function displayLineValue(value: string | null): string {
  return value === null ? " " : value;
}

function chooseLine(index: number, source: "A" | "B") {
  const row = mergeRows.value[index];
  if (!row || !row.isDifferent) return;

  if (source === "A") {
    row.b = row.a;
    row.selected = "A";
  } else {
    row.a = row.b;
    row.selected = "B";
  }
  row.isDifferent = row.a !== row.b;

  normalizeRows();

  updateMergedResult();
  syncInputsFromRows();
}

/* --------- MERGE --------- */
function mergeFromA() {
  mergeRows.value = mergeRows.value.map((row) =>
    row.isDifferent
      ? {
          ...row,
          b: row.a,
          isDifferent: false,
          selected: "A",
        }
      : row,
  );
  normalizeRows();
  updateMergedResult();
  syncInputsFromRows();
}

function mergeFromB() {
  mergeRows.value = mergeRows.value.map((row) =>
    row.isDifferent
      ? {
          ...row,
          a: row.b,
          isDifferent: false,
          selected: "B",
        }
      : row,
  );
  normalizeRows();
  updateMergedResult();
  syncInputsFromRows();
}

function clearAll() {
  inputA.value = "";
  inputB.value = "";
  result.value = "";
  mergeRows.value = [];
}

function getAuthUser(): string | null {
  const value = localStorage.getItem("authUser");
  return value && value.trim() ? value.trim() : null;
}

function syncAuthState() {
  isLoggedIn.value = !!getAuthUser();
}

function handleSaveClick() {
  if (!isLoggedIn.value) {
    saveStatus.value = "Please login to save results.";
    router.push("/login");
    return;
  }

  saveResult();
}

async function saveResult() {
  const authUser = getAuthUser();

  if (!authUser) {
    alert("Please login first to save results.");
    router.push("/login");
    return;
  }

  if (result.value === "") {
    alert("No result to save. Compare or merge first.");
    return;
  }

  saveStatus.value = "Saving...";

  try {
    const response = await fetch(
      "http://localhost:5292/api/DifferentChecker/save",
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          username: authUser,
          inputA: inputA.value,
          inputB: inputB.value,
          result: result.value,
        }),
      },
    );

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
    const response = await fetch(
      `http://localhost:5292/api/DifferentChecker/history/${encodeURIComponent(authUser)}`,
    );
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
  syncAuthState();
  loadHistory();
});
</script>
