<script setup lang="ts">
import type { Taxpayer } from '../../types/portal';

defineProps<{ taxpayer: Taxpayer }>();
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <h2 class="text-base font-semibold text-slate-900">Taxpayer</h2>
    <p class="mt-1 text-lg font-semibold text-slate-900">{{ taxpayer.name }}</p>
    <p class="text-sm text-slate-500">{{ taxpayer.entity }}</p>

    <div class="mt-4 space-y-2 text-sm">
      <p>
        <span class="text-slate-500">Email:</span>
        <a :href="`mailto:${taxpayer.contactEmail}`" class="text-brand hover:underline">{{ taxpayer.contactEmail }}</a>
      </p>
      <p>
        <span class="text-slate-500">Mailing Address:</span>
        <span>{{ taxpayer.mailingAddress }}</span>
      </p>
    </div>

    <div class="mt-4 rounded-lg bg-surface p-3 text-sm text-slate-700">
      <p class="font-medium text-slate-900">Notes</p>
      <p class="mt-1">{{ taxpayer.notes }}</p>
    </div>
  </section>
</template>