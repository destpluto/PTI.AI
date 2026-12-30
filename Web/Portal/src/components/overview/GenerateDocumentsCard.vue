<script setup lang="ts">
import { ref } from 'vue';
import type { GenerateDocumentItem } from '../../types/portal';

const props = defineProps<{ generateDocuments: GenerateDocumentItem[] }>();

const items = ref(props.generateDocuments.map((item) => ({ ...item })));
const generating = ref(false);
const message = ref('');

async function generate(): Promise<void> {
  generating.value = true;
  message.value = '';
  await new Promise((resolve) => setTimeout(resolve, 800));
  generating.value = false;
  message.value = 'Selected documents have been queued for generation.';
}
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <div class="flex items-center justify-between gap-3">
      <h2 class="text-base font-semibold text-slate-900">Generate Documents</h2>
      <span class="text-xs text-slate-500">{{ items.filter((item) => item.checked).length }} selected</span>
    </div>

    <label
      v-for="item in items"
      :key="item.name"
      class="mt-3 flex items-start gap-2 text-sm text-slate-700"
    >
      <input
        v-model="item.checked"
        type="checkbox"
        class="mt-0.5 h-4 w-4 rounded border-slate-300 text-brand"
      />
      <span>{{ item.name }}</span>
    </label>

    <button
      type="button"
      class="mt-4 w-full rounded-lg bg-brand px-3 py-2 text-sm font-medium text-white hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
      :disabled="generating || !items.some((item) => item.checked)"
      @click="generate"
    >
      {{ generating ? 'Generating…' : 'Generate Selected' }}
    </button>

    <p v-if="message" class="mt-2 text-xs text-emerald-700">{{ message }}</p>
  </section>
</template>