<script setup lang="ts">
defineProps<{ year?: number }>();

const currentYear = new Date().getFullYear();
</script>

<template>
  <footer class="border-t border-slate-200 bg-white px-6 py-4 text-sm text-slate-500">
    © {{ year ?? currentYear }} PTI AI Tax Appeal Portal. All rights reserved.
  </footer>
</template>