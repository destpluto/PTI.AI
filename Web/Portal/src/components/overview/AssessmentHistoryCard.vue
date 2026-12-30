<script setup lang="ts">
import type { AssessmentYear } from '../../types/portal';
import { formatCurrency } from '../../utils/format';

const props = defineProps<{ assessmentYears: AssessmentYear[] }>();

const latestYear = Math.max(...props.assessmentYears.map((year) => year.year));
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <div class="flex items-center justify-between gap-3">
      <h2 class="text-base font-semibold text-slate-900">Assessment History</h2>
      <span class="text-xs text-slate-500">Recent years</span>
    </div>

    <div class="mt-3 overflow-x-auto">
      <table class="w-full text-sm">
        <thead>
          <tr class="border-b border-slate-200 text-left text-xs uppercase tracking-wide text-slate-500">
            <th class="py-2 pr-3">Year</th>
            <th class="py-2 pr-3">Pass</th>
            <th class="py-2 pr-3 text-right">Land</th>
            <th class="py-2 pr-3 text-right">Improvement</th>
            <th class="py-2 text-right">Total</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="year in assessmentYears"
            :key="year.year"
            class="border-b border-slate-100 last:border-0"
            :class="year.year === latestYear ? 'font-medium text-slate-900' : 'text-slate-700'"
          >
            <td class="py-2 pr-3">{{ year.year }}</td>
            <td class="py-2 pr-3">{{ year.passType }}</td>
            <td class="py-2 pr-3 text-right">{{ formatCurrency(year.land) }}</td>
            <td class="py-2 pr-3 text-right">{{ formatCurrency(year.imp) }}</td>
            <td class="py-2 text-right">{{ formatCurrency(year.total) }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>