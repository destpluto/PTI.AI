<script setup lang="ts">
import type { PortalUser } from '../../types/portal';

defineProps<{ user: PortalUser }>();
</script>

<template>
  <header class="flex items-center justify-between border-b border-slate-200 bg-white px-6 py-4">
    <div>
      <h1 class="text-lg font-semibold text-slate-900">Tax Appeal Portal</h1>
      <p class="text-sm text-slate-500">Property assessment review</p>
    </div>
    <div class="flex items-center gap-3">
      <div class="text-right">
        <p class="text-sm font-medium text-slate-900">{{ user.name }}</p>
        <p class="text-xs text-slate-500">Property Owner</p>
      </div>
      <div class="flex h-9 w-9 items-center justify-center rounded-full bg-brand text-sm font-semibold text-white">
        {{ user.name.charAt(0) }}
      </div>
    </div>
  </header>
</template>