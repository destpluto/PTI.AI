<script setup lang="ts">
import { ref } from 'vue';
import AssessmentDetailsTable from '../components/overview/AssessmentDetailsTable.vue';
import GenerateDocumentsCard from '../components/overview/GenerateDocumentsCard.vue';
import PropertyInfoCard from '../components/overview/PropertyInfoCard.vue';
import SpecialIndicatorsCard from '../components/overview/SpecialIndicatorsCard.vue';
import TaxpayerCard from '../components/overview/TaxpayerCard.vue';
import UploadedDocumentsCard from '../components/overview/UploadedDocumentsCard.vue';
import AssessmentHistoryCard from '../components/overview/AssessmentHistoryCard.vue';
import type { OverviewProps, SubNavTab } from '../types/portal';

defineProps<{ overview: OverviewProps }>();
const activeTab = ref<SubNavTab>('Overview');
</script>

<template>
  <div>
    <div class="flex flex-wrap items-end justify-between gap-3">
      <div>
        <h2 class="text-xl font-semibold text-slate-900">{{ overview.property.name }}</h2>
        <p class="text-sm text-slate-500">
          {{ overview.property.address }}, {{ overview.property.township }}
        </p>
      </div>
      <div class="flex gap-1 rounded-lg bg-surface p-1">
        <button
          v-for="tab in overview.subNavTabs"
          :key="tab"
          type="button"
          class="rounded-md px-3 py-1.5 text-sm font-medium transition"
          :class="activeTab === tab ? 'bg-white text-brand shadow-sm' : 'text-slate-600 hover:text-slate-900'"
          @click="activeTab = tab"
        >
          {{ tab }}
        </button>
      </div>
    </div>

    <div v-if="activeTab === 'Overview'" class="mt-6 grid gap-4 lg:grid-cols-3">
      <TaxpayerCard :taxpayer="overview.taxpayer" />
      <SpecialIndicatorsCard :specialIndicators="overview.specialIndicators" />
      <PropertyInfoCard :property="overview.property" :specs="overview.propertySpecs" />
      <AssessmentHistoryCard :assessmentYears="overview.assessmentYears" />
      <AssessmentDetailsTable :detailRows="overview.detailRows" />
      <GenerateDocumentsCard :generateDocuments="overview.generateDocuments" />
      <UploadedDocumentsCard :uploadedDocuments="overview.uploadedDocuments" />
    </div>

    <div
      v-else
      class="mt-6 rounded-xl border border-dashed border-slate-300 bg-white p-8 text-center text-sm text-slate-500"
    >
      The {{ activeTab }} view is not available in this dashboard.
    </div>
  </div>
</template>