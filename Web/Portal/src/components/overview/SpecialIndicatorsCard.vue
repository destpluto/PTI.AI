<script setup lang="ts">
import type { SpecialIndicators } from '../../types/portal';

defineProps<{ specialIndicators: SpecialIndicators }>();
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <h2 class="text-base font-semibold text-slate-900">Special Indicators</h2>
    <div class="mt-4 flex items-center gap-3 rounded-lg bg-surface p-3">
      <span class="h-2 w-2 shrink-0 rounded-full bg-emerald-500"></span>
      <span class="text-sm font-medium text-slate-900">{{ specialIndicators.status }}</span>
    </div>
    <p class="mt-3 text-sm text-slate-500">No special indicators reported for this property.</p>
  </section>
</template>