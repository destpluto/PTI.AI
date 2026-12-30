<script setup lang="ts">
import AppFooter from './components/layout/AppFooter.vue';
import SidebarNav from './components/layout/SidebarNav.vue';
import TopBar from './components/layout/TopBar.vue';
import PropertyOverviewView from './views/PropertyOverviewView.vue';
import {
  mockAssessmentYears,
  mockDetailRows,
  mockGenerateDocuments,
  mockProperty,
  mockPropertySpecs,
  mockSpecialIndicators,
  mockTaxpayer,
  mockUploadedDocuments,
  mockUser,
  sidebarGroups,
  subNavTabs,
} from './data/mockPortalData';
import type { OverviewProps } from './types/portal';

const overview: OverviewProps = {
  property: mockProperty,
  propertySpecs: mockPropertySpecs,
  assessmentYears: mockAssessmentYears,
  detailRows: mockDetailRows,
  uploadedDocuments: mockUploadedDocuments,
  taxpayer: mockTaxpayer,
  generateDocuments: mockGenerateDocuments,
  specialIndicators: mockSpecialIndicators,
  subNavTabs,
};
</script>

<template>
  <div class="flex min-h-screen flex-col bg-surface text-slate-900">
    <TopBar :user="mockUser" />
    <div class="flex flex-1">
      <SidebarNav :groups="sidebarGroups" />
      <main class="flex-1 p-6">
        <PropertyOverviewView :overview="overview" />
      </main>
    </div>
    <AppFooter />
  </div>
</template>