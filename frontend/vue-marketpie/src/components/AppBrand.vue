<script setup>
import logoUrl from "@/assets/images/logo.svg";
defineProps({ footer: Boolean });
</script>

<template>
  <RouterLink to="/" class="brand">
    <img
      class="mobile:h-[35px] mobile:w-[35px]"
      :src="logoUrl"
      :width="footer ? 40 : 43"
      :height="footer ? 40 : 43"
      alt=""
    /><span
      class="tracking-[-1px] leading-[1.12] font-extrabold text-[#925334]"
      :class="footer ? 'text-[23px]' : 'text-[24px] tablet:text-[21px]'"
      >MarketPie<small
        class="block text-[10px] tracking-[5px] text-center mt-1.5 font-medium mobile:text-[8px] mobile:mt-1"
        >市 集 派</small
      ></span
    >
  </RouterLink>
</template>
