<script setup lang="ts">
import type { Property, PropertySpecs } from '../../types/portal';

defineProps<{ property: Property; specs: PropertySpecs }>();
</script>

<template>
  <section class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <div class="flex items-start justify-between gap-3">
      <div>
        <h2 class="text-base font-semibold text-slate-900">Property Information</h2>
        <p class="mt-1 text-sm text-slate-500">{{ property.address }}</p>
      </div>
      <span class="shrink-0 rounded-full bg-brand/10 px-3 py-1 text-xs font-medium text-brand">
        {{ property.propertyClass }}
      </span>
    </div>

    <img
      :src="property.imageUrl"
      :alt="`${property.name} image`"
      class="mt-4 h-36 w-full rounded-lg border border-slate-200 object-cover"
    />

    <dl class="mt-4 grid grid-cols-2 gap-x-4 gap-y-2 text-sm">
      <div>
        <dt class="text-slate-500">Parcel ID</dt>
        <dd class="font-medium text-slate-900">{{ property.id }}</dd>
      </div>
      <div>
        <dt class="text-slate-500">Tax Code</dt>
        <dd class="font-medium text-slate-900">{{ property.taxCode }}</dd>
      </div>
      <div>
        <dt class="text-slate-500">Building Sq Ft</dt>
        <dd class="font-medium text-slate-900">{{ property.buildingSqFt.toLocaleString() }}</dd>
      </div>
      <div>
        <dt class="text-slate-500">Land Sq Ft</dt>
        <dd class="font-medium text-slate-900">{{ property.landSqFt.toLocaleString() }}</dd>
      </div>
    </dl>

    <div class="mt-4 border-t border-slate-100 pt-4">
      <h3 class="text-sm font-semibold text-slate-900">Specifications</h3>
      <dl class="mt-2 grid grid-cols-2 gap-x-4 gap-y-2 text-sm">
        <div><dt class="text-slate-500">Type</dt><dd class="font-medium text-slate-900">{{ specs.resType }}</dd></div>
        <div><dt class="text-slate-500">Use</dt><dd class="font-medium text-slate-900">{{ specs.buildingUse }}</dd></div>
        <div><dt class="text-slate-500">Description</dt><dd class="font-medium text-slate-900">{{ specs.aptDesc }}</dd></div>
        <div><dt class="text-slate-500">Bathrooms</dt><dd class="font-medium text-slate-900">{{ specs.baths }}</dd></div>
        <div><dt class="text-slate-500">Basement</dt><dd class="font-medium text-slate-900">{{ specs.basement }}</dd></div>
        <div><dt class="text-slate-500">Attic</dt><dd class="font-medium text-slate-900">{{ specs.attic }}</dd></div>
        <div><dt class="text-slate-500">AC</dt><dd class="font-medium text-slate-900">{{ specs.acType }}</dd></div>
        <div><dt class="text-slate-500">Fireplaces</dt><dd class="font-medium text-slate-900">{{ specs.fireplace }}</dd></div>
        <div><dt class="text-slate-500">Garage</dt><dd class="font-medium text-slate-900">{{ specs.garage }}</dd></div>
      </dl>
    </div>
  </section>
</template>