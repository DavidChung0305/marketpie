<script setup>
import { computed } from "vue";
import {
  getStage,
  getHistoryStage,
  isHistory,
  stageLabel,
} from "@/data/applyStatus";

const props = defineProps({ application: { type: Object, required: true } });
// 使用完整 class 字串，Tailwind CDN 才找得到
const colors = {
  review: "bg-[#e7dece] text-[#8a765c]",
  payment: "bg-[#f6e1d5] text-brand",
  checking: "bg-[#efe3c4] text-[#8c6a1f]",
  success: "bg-[#e5e9da] text-[#6e795d]",
  failed: "bg-[#ebe8e2] text-[#9a958a]",
};
// 歷史紀錄：只有「已參加」用綠色，其他都是結束的灰色
const color = computed(() =>
  isHistory(props.application)
    ? getHistoryStage(props.application) === "attended"
      ? colors.success
      : colors.failed
    : colors[getStage(props.application)],
);
</script>

<template>
  <span
    class="inline-block rounded-[4px] text-[10px] py-[5px] px-2.5 whitespace-nowrap"
    :class="color"
    >{{ stageLabel(application) }}</span
  >
</template>
