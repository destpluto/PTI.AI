<script setup lang="ts">
import type { DetailRow } from '../../types/portal';
import { formatCurrency } from '../../utils/format';

defineProps<{ detailRows: DetailRow[] }>();
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <h2 class="text-base font-semibold text-slate-900">Assessment Details</h2>

    <div class="mt-3 overflow-x-auto">
      <table class="w-full min-w-[900px] text-sm">
        <thead>
          <tr class="border-b border-slate-200 text-left text-xs uppercase tracking-wide text-slate-500">
            <th class="py-2 pr-3">Record</th>
            <th class="py-2 pr-3">Class / Condition</th>
            <th class="py-2 pr-3 text-right">Front Ft / Unit Price</th>
            <th class="py-2 pr-3 text-right">Repro Cost</th>
            <th class="py-2 pr-3 text-right">Age</th>
            <th class="py-2 pr-3">Eco Level</th>
            <th class="py-2 pr-3 text-right">% Assessed</th>
            <th class="py-2 pr-3 text-right">Assessed Value</th>
            <th class="py-2 text-right">Market Value</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="row in detailRows" :key="row.recNumber" class="border-b border-slate-100 last:border-0">
            <td class="py-3 pr-3 align-top">
              <span class="rounded bg-slate-100 px-2 py-0.5 text-xs font-medium text-slate-700">{{ row.rowType }}</span>
              <p class="mt-1 font-medium text-slate-900">{{ row.recNumber }}</p>
            </td>
            <td class="py-3 pr-3 align-top">
              <p class="text-slate-900">{{ row.unitClass }}</p>
              <p class="text-xs text-slate-500">{{ row.condUnit }}</p>
            </td>
            <td class="py-3 pr-3 text-right align-top">
              {{ row.frontFtPricing }} / {{ row.unitPrice }}
            </td>
            <td class="py-3 pr-3 text-right align-top">{{ formatCurrency(row.reproCost) }}</td>
            <td class="py-3 pr-3 text-right align-top">{{ row.age }}</td>
            <td class="py-3 pr-3 align-top">{{ row.ecoLvl }}</td>
            <td class="py-3 pr-3 text-right align-top">{{ row.pctAssess }}%</td>
            <td class="py-3 pr-3 text-right align-top">{{ formatCurrency(row.assmtVal) }}</td>
            <td class="py-3 text-right align-top">{{ formatCurrency(row.marketVal) }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>