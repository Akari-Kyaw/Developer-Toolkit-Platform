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
          <template
            v-for="row in mergeRows"
            :key="`inline-A-${row.index}`"
          >
            <div
              v-if="row.b === '' && !row.bPadded"
              class="ghost-line rounded px-2 py-1 text-sm font-mono border-b border-slate-200 pb-1.5 min-h-[2rem]"
            ></div>
            <button
              v-if="row.b === '' && !row.bPadded && row.isDifferent"
              @click="chooseLine(row.index, 'A')"
              class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
            >
              Merge change >
            </button>
            <div :class="row.b === '' && !row.bPadded ? 'mt-2 border-b border-slate-200 pb-1.5' : 'border-b border-slate-200 pb-1.5'">
              <div
                class="rounded px-2 py-1 text-sm font-mono whitespace-pre-wrap"
                :class="[
                  row.aPadded ? 'ghost-line' : '',
                  row.isDifferent
                    ? row.selected === 'A'
                      ? 'bg-emerald-100 text-slate-900'
                      : 'bg-red-100 text-slate-900'
                    : 'bg-slate-100 text-slate-700',
                ]"
              >
                {{ row.index+1 }}.
                <span
                  v-html="
                    getLineDiffHtml(
                      row.a,
                      row.b,
                      row.isDifferent,
                      'bg-red-500/50',
                    )
                  "
                ></span>
              </div>
              <button
                v-if="row.isDifferent"
                @click="chooseLine(row.index, 'A')"
                class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
              >
                Merge change >
              </button>
            </div>
          </template>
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
          <template
            v-for="row in mergeRows"
            :key="`inline-B-${row.index}`"
          >
            <div
              v-if="row.a === '' && !row.aPadded"
              class="ghost-line rounded px-2 py-1 text-sm font-mono border-b border-slate-200 pb-1.5 "
            ></div>
            <button
              v-if="row.a === '' && !row.aPadded && row.isDifferent"
              @click="chooseLine(row.index, 'B')"
              class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
            >
              &lt; Merge change
            </button>
            <div :class="row.a === '' && !row.aPadded ? 'mt-2 border-b border-slate-200 pb-1.5' : 'border-b border-slate-200 pb-1.5'">
              <div
                class="rounded px-2 py-1 text-sm font-mono whitespace-pre-wrap"
                :class="[
                  row.bPadded ? 'ghost-line' : '',
                  row.isDifferent
                    ? row.selected === 'B'
                      ? 'bg-emerald-100 text-slate-900'
                      : 'bg-green-100 text-slate-900'
                    : 'bg-slate-100 text-slate-700',
                ]"
              >
                {{ row.index + 1 }}.
                <span
                  v-html="
                    getLineDiffHtml(
                      row.b,
                      row.a,
                      row.isDifferent,
                      'bg-green-500/50',
                    )
                  "
                ></span>
              </div>
              <button
                v-if="row.isDifferent"
                @click="chooseLine(row.index, 'B')"
                class="mt-1 px-3 py-1.5 text-xs rounded bg-teal-600 text-white hover:bg-teal-700"
              >
                < Merge change
              </button>
            </div>
          </template>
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

    <div v-if="mergeRows.length" class="mt-6">
      <h3 class="font-semibold mb-2">Merged Result</h3>
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div class="rounded-lg border border-slate-300 overflow-hidden">
          <div class="flex items-center bg-slate-800 text-white p-2.5">
            <span class="font-medium">Result A</span>
          </div>
          <textarea
            :value="resultA"
            readonly
            class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 outline-none"
          ></textarea>
        </div>

        <div class="rounded-lg border border-slate-300 overflow-hidden">
          <div class="flex items-center bg-slate-800 text-white p-2.5">
            <span class="font-medium">Result B</span>
          </div>
          <textarea
            :value="resultB"
            readonly
            class="h-75 w-full resize-y border-none p-2.5 font-mono text-slate-900 outline-none"
          ></textarea>
        </div>
      </div>
    </div>

    <div class="mt-6">
      <div class="flex items-center justify-between gap-2">
        <h3 class="font-semibold">Saved Results</h3>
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

const resultA = computed(() => mergeRows.value.map((row) => row.a).join("\n"));

const resultB = computed(() => mergeRows.value.map((row) => row.b).join("\n"));

type MergeRow = {
  index: number;
  a: string;
  b: string;
  aPadded: boolean;
  bPadded: boolean;
  isDifferent: boolean;
  selected: "A" | "B" | "same";
};
const hasInput = computed(() => {
  return inputA.value.trim() !== "" || inputB.value.trim() !== "";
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
  const aLines = inputA.value.replace(/\r\n/g, "\n").split("\n");
  const bLines = inputB.value.replace(/\r\n/g, "\n").split("\n");
  const maxLines = Math.max(aLines.length, bLines.length);

  mergeRows.value = Array.from({ length: maxLines }, (_, i) => {
    const aPadded = i >= aLines.length;
    const bPadded = i >= bLines.length;
    const a = aLines[i] ?? "";
    const b = bLines[i] ?? "";
    const isDifferent = a !== b;

    return {
      index: i,
      a,
      b,
      aPadded,
      bPadded,
      isDifferent,
      selected: isDifferent ? "B" : "same",
    };
  })
}

function updateMergedResult() {
  result.value = mergeRows.value
    .map((row) => {
      if (row.selected === "A") return row.a;
      if (row.selected === "B") return row.b;
      return row.a;
    })
    .join("\n");
  // resultA and resultB are computed — they update automatically
}

function syncInputsFromRows() {
  inputA.value = mergeRows.value.map((row) => row.a).join("\n");
  inputB.value = mergeRows.value.map((row) => row.b).join("\n");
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

function escapeHtml(value: string): string {
  return value
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/\"/g, "&quot;")
    .replace(/'/g, "&#39;");
}

function tokenize(value: string): string[] {
  const tokens = value.match(/\s+|[^\s]+/g);
  return tokens ?? [];
}

function getChangedTokenIndexes(
  tokensA: string[],
  tokensB: string[],
): Set<number> {
  const m = tokensA.length;
  const n = tokensB.length;
  const lcs = Array.from({ length: m + 1 }, () => Array(n + 1).fill(0));

  for (let i = m - 1; i >= 0; i--) {
    for (let j = n - 1; j >= 0; j--) {
      if (tokensA[i] === tokensB[j]) {
        lcs[i][j] = lcs[i + 1][j + 1] + 1;
      } else {
        lcs[i][j] = Math.max(lcs[i + 1][j], lcs[i][j + 1]);
      }
    }
  }

  const unchanged = new Set<number>();
  let i = 0;
  let j = 0;

  while (i < m && j < n) {
    if (tokensA[i] === tokensB[j]) {
      unchanged.add(i);
      i++;
      j++;
      continue;
    }

    if (lcs[i + 1][j] >= lcs[i][j + 1]) {
      i++;
    } else {
      j++;
    }
  }

  const changed = new Set<number>();
  for (let idx = 0; idx < m; idx++) {
    if (!unchanged.has(idx)) {
      changed.add(idx);
    }
  }

  return changed;
}

function getLineDiffHtml(
  value: string,
  otherValue: string,
  isDifferent: boolean,
  highlightClass: string,
): string {
  const safeValue = displayLineValue(value);
  if (!isDifferent) {
    return escapeHtml(safeValue);
  }

  const tokens = tokenize(safeValue);
  const otherTokens = tokenize(displayLineValue(otherValue));
  const changedIndexes = getChangedTokenIndexes(tokens, otherTokens);

  if (!tokens.length) {
    return " ";
  }

  return tokens
    .map((token, index) => {
      const escaped = escapeHtml(token);
      return changedIndexes.has(index)
        ? `<span class=\"rounded ${highlightClass} px-0.5\">${escaped}</span>`
        : escaped;
    })
    .join("");
}

function isEmptyLine(value: string | null): boolean {
  return value === "";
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
  row.isDifferent = false;

  updateMergedResult();
  syncInputsFromRows();
}

/* --------- MERGE --------- */
function mergeFromA() {
  mergeRows.value = mergeRows.value.map((row) =>
    row.isDifferent
      ? {
          ...row,
          b:
            isEmptyLine(row.a) && row.b !== null && row.b !== ""
              ? row.b
              : row.a,
          isDifferent:
            isEmptyLine(row.a) && row.b !== null && row.b !== "" ? true : false,
          selected:
            isEmptyLine(row.a) && row.b !== null && row.b !== ""
              ? row.selected
              : "A",
        }
      : row,
  );
  // normalizeRows();
  updateMergedResult();
  syncInputsFromRows();
}

function mergeFromB() {
  mergeRows.value = mergeRows.value.map((row) =>
    row.isDifferent
      ? {
          ...row,
          a:
            isEmptyLine(row.b) && row.a !== null && row.a !== ""
              ? row.a
              : row.b,
          isDifferent:
            isEmptyLine(row.b) && row.a !== null && row.a !== "" ? true : false,
          selected:
            isEmptyLine(row.b) && row.a !== null && row.a !== ""
              ? row.selected
              : "B",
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

<style scoped>
.ghost-line {
  background: repeating-linear-gradient(
    135deg,
    #f3f4f6 0px,
    #f3f4f6 8px,
    #e5e7eb 8px,
    #e5e7eb 16px
  );
  color: #94a3b8;
}
</style>
