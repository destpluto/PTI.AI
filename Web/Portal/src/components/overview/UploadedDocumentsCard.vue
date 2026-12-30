<script setup lang="ts">
import type { DocumentItem } from '../../types/portal';

defineProps<{ uploadedDocuments: DocumentItem[] }>();
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm lg:col-span-3">
    <h2 class="text-base font-semibold text-slate-900">Uploaded Documents</h2>

    <ul class="mt-3 divide-y divide-slate-100">
      <li
        v-for="document in uploadedDocuments"
        :key="`${document.name}-${document.dateUploaded}`"
        class="flex flex-wrap items-center justify-between gap-2 py-3 text-sm"
      >
        <div>
          <p class="font-medium text-slate-900">{{ document.name }}</p>
          <p class="text-xs text-slate-500">
            {{ document.documentType }} · Uploaded {{ document.dateUploaded }} by {{ document.uploadedBy }}
          </p>
        </div>
        <span class="rounded-full bg-surface px-2 py-0.5 text-xs text-slate-600">{{ document.documentType }}</span>
      </li>
    </ul>
  </section>
</template>