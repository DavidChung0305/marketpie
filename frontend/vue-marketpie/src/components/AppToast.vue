<script setup>
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import { useUiStore } from "@/stores/ui";
const { toast } = storeToRefs(useUiStore());
</script>

<template>
  <div
    v-if="toast"
    class="toast fixed left-1/2 bottom-7.5 [transform:translateX(-50%)] bg-[#424d3b] text-white py-[13px] px-5.5 rounded-[6px] [box-shadow:0_5px_30px_#1d251b30] z-110 flex items-center gap-2.5 text-[12px] max-w-[90vw] w-max [animation:toast-in_0.25s_ease-out] mobile:text-[11px] mobile:py-3 mobile:px-4"
    role="status"
  >
    <Icon name="check" :size="18" />{{ toast }}
  </div>
</template>

<style scoped>
@keyframes toast-in {
  from {
    opacity: 0;
    bottom: 20px;
  }
  to {
    opacity: 1;
    bottom: 30px;
  }
}
</style>
