<script setup>
defineProps({
  eyebrow: { type: String, required: true },
  title: { type: String, required: true },
  description: { type: String, required: true },
  sun: Boolean,
});
</script>

<template>
  <section class="page-banner">
    <div class="wrap mobile:relative mobile:z-1">
      <div class="eyebrow mobile:text-[8px] mobile:tracking-[1.4px]">
        {{ eyebrow }}
      </div>
      <h1
        class="text-[38px] leading-[1.6] mt-0 mb-[11px] mobile:text-[28px] mx-0"
      >
        {{ title }}
      </h1>
      <p class="text-[#87816f] text-[13px] mobile:text-[12px] m-0">
        {{ description }}
      </p>
      <slot />
    </div>
    <span
      v-if="sun"
      class="banner-sun text-[190px] absolute right-[10%] top-0 text-[#ceab7152] leading-[1.4] pointer-events-none mobile:right-[-40px] mobile:text-[150px]"
      >✳</span
    >
  </section>
</template>
