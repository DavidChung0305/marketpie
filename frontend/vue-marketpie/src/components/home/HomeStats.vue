<script setup>
import { onMounted, ref } from "vue";
import Icon from "@/components/AppIcon.vue";
import { getPublicMarkets } from "@/services/marketService";
import { getBrands } from "@/services/brandService";
import { weekendRange } from "@/utils/dateUtils";

// 數字都來自列表 API 的 totalCount，只抓 1 筆；某一個失敗就顯示「—」
const stats = ref([
  { label: "場市集即將登場", value: null, icon: "calendar" },
  { label: "個特色品牌", value: null, icon: "star" },
  { label: "場就在這週末", value: null, icon: "sun" },
]);

onMounted(async () => {
  const { from, to } = weekendRange(0);
  const results = await Promise.allSettled([
    getPublicMarkets({ pageSize: 1 }),
    getBrands({ pageSize: 1 }),
    getPublicMarkets({ dateFrom: from, dateTo: to, pageSize: 1 }),
  ]);
  results.forEach((r, i) => {
    stats.value[i].value = r.status === "fulfilled" ? r.value.totalCount : "—";
  });
});
</script>

<template>
  <section class="wrap pt-9 mobile:pt-7">
    <ul
      class="stats grid grid-cols-3 list-none m-0 p-0 bg-[#f7f3e9] [border:1px_dashed_#dccdb5] rounded-[8px] mobile:grid-cols-1"
    >
      <li
        v-for="s in stats"
        :key="s.label"
        class="flex items-center justify-center gap-3.5 py-5 px-4 tablet:gap-2.5 mobile:justify-start mobile:py-3.5 mobile:px-5"
      >
        <span
          class="w-9 h-9 rounded-full bg-[#efe4d3] grid place-items-center text-[#a26943] shrink-0 tablet:w-8 tablet:h-8"
          ><Icon :name="s.icon" :size="18"
        /></span>
        <b
          class="font-price text-[30px] font-normal text-brand leading-none tablet:text-[24px]"
          :class="{ 'opacity-40': s.value === null }"
          >{{ s.value ?? "…" }}</b
        >
        <span
          class="text-[11px] tracking-[1px] text-[#77776a] tablet:text-[10px]"
          >{{ s.label }}</span
        >
      </li>
    </ul>
  </section>
</template>

<style scoped>
.stats li + li {
  border-left: 1px dashed #dccdb5;
}
@media (max-width: 640px) {
  .stats li + li {
    border-left: 0;
    border-top: 1px dashed #dccdb5;
  }
}
</style>
