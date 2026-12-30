<script setup lang="ts">
import type { SidebarNavGroup } from '../../types/portal';

defineProps<{ groups: SidebarNavGroup[] }>();
</script>

<template>
  <nav class="w-60 shrink-0 border-r border-slate-200 bg-surface p-4">
    <p class="px-3 pb-2 text-xs font-semibold uppercase tracking-wider text-slate-500">Menu</p>
    <div v-for="group in groups" :key="group.label" class="mb-6">
      <p class="px-3 pb-2 text-xs font-semibold uppercase tracking-wider text-slate-400">{{ group.label }}</p>
      <ul class="space-y-1">
        <li v-for="item in group.items" :key="item.label">
          <a
            href="#"
            class="block rounded-lg px-3 py-2 text-sm text-slate-700 hover:bg-white hover:text-brand"
          >
            {{ item.label }}
          </a>
        </li>
      </ul>
    </div>
  </nav>
</template>