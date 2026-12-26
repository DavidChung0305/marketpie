<script setup>
import { ref } from "vue";
import Icon from "@/components/AppIcon.vue";
import { formatDate } from "@/utils/dateUtils";

defineProps({
  market: {
    type: Object,
    required: true,
  },
});

const showReviewNote = ref(false);
//市集上架狀態
const statusMap = {
  0: "尚未上架",
  1: "已上架",
  2: "已下架",
  3: "已過期",
  4: "強制下架",
};
//市集上架狀態顏色
const statusClassMap = {
  0: "bg-[#f0efe6] text-[#8c8777]", // 尚未上架
  1: "bg-[#edf1e7] text-[#626952]", // 已上架
  2: "bg-[#eee9e2] text-[#756b60]", // 已下架
  3: "bg-[#f2f1ed] text-[#99958b]", // 已過期
  4: "bg-[#f8e7e3] text-[#a94f3d]", // 強制下架
};
//平台審核狀態
const reviewStatusMap = {
  0: "草稿",
  1: "待審核",
  2: "退回修改",
  3: "審核通過",
  4: "審核不通過",
};

</script>

<template>
  <article class="overflow-hidden rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8]">
    <!-- 市集海報 -->
    <div class="relative h-40 overflow-hidden">
      <img :src="market.posterUrl || '/test-images/market-poster-placeholder.png'" :alt="market.posterUrl
          ? `${market.marketName} 市集海報`
          : '尚未上傳市集海報'
        " class="h-full w-full object-cover" />

      <!-- 城市 -->
      <span
        class="absolute right-3 top-3 flex items-center gap-1 rounded-full bg-[#fffdf8e8] px-2.5 py-1 text-[11px] text-[#626952] shadow-sm">
        <Icon name="pin" :size="13" />
        {{ market.city || "尚未設定" }}
      </span>
    </div>

    <!-- 市集資料 -->
    <div class="p-5">
      <div class="min-w-0">
        <p class="text-[11px] text-[#908878]">
          {{ market.marketNo }}
        </p>

        <h3 class="mt-1 truncate text-[17px] font-semibold">
          {{ market.marketName }}
        </h3>
      </div>

      <!-- 日期 -->
      <div v-if="market.reviewStatus !== 0" class="mt-3 space-y-2 text-[12px]">
        <div class="flex items-start gap-2">
          <span class="shrink-0 text-[#908878]"> 活動日期 </span>

          <span>
            {{ formatDate(market.startDate) }} ～ {{ formatDate(market.endDate) }}
          </span>
        </div>

        <div class="flex items-start gap-2">
          <span class="shrink-0 text-[#908878]"> 招募日期 </span>

          <span>
            {{ formatDate(market.applicationStartDate) }} ～ {{ formatDate(market.applicationEndDate) }}
          </span>
        </div>
      </div>
      <!-- Badge -->
      <div class="mt-4 flex flex-wrap items-center gap-2">

        <!-- 審核狀態 -->
        <div class="relative">
          <button type="button" class="rounded-full bg-[#f3e8d8] px-2.5 py-1 text-[11px] text-[#8b684d]" :class="market.reviewStatus === 2 ||
            market.reviewStatus === 3 ||
            market.reviewStatus === 4
            ? 'cursor-pointer hover:bg-[#ead8c1]'
            : 'cursor-default'
            " @click="
                              (market.reviewStatus === 2 ||
                                market.reviewStatus === 3 ||
                                market.reviewStatus === 4) &&
                              (showReviewNote = !showReviewNote)
                              ">
            {{ reviewStatusMap[market.reviewStatus] }}
          </button>

          <!-- 審核意見 -->
          <div v-if="
            showReviewNote &&
            (market.reviewStatus === 2 ||
              market.reviewStatus === 3 ||
              market.reviewStatus === 4)
          "
            class="absolute left-0 top-full z-50 mt-2 w-64 rounded-lg border border-[#e2dacd] bg-[#fffdf8] p-4 shadow-lg">
            <p class="text-[12px] font-semibold text-[#8b684d]">平台審核意見</p>

            <p class="mt-2 break-words text-[12px] leading-5 text-[#625d53]">
              {{ market.reviewNote || "平台未提供審核意見。" }}
            </p>
          </div>
        </div>

        <!-- 審核通過後，才顯示市集上架狀態 -->
        <span v-if="market.reviewStatus === 3" class="rounded-full px-2.5 py-1 text-[11px]"
          :class="statusClassMap[market.status]">
          {{ statusMap[market.status] }}
        </span>
      </div>

      <div class="mt-4 flex items-end justify-between gap-3 border-t border-[#eeeadf] pt-4">
        <!-- 攤位資訊 -->
        <div v-if="market.reviewStatus !== 0" class="flex gap-5 text-[14px]">
          <div>
            <p class="text-[12px] text-[#908878]">攤位費</p>
            <p class="mt-1 font-medium">NT$ {{ market.boothFee }}</p>
          </div>

          <div>
            <p class="text-[12px] text-[#908878]">攤位名額</p>
            <p class="mt-1 font-medium">{{ market.boothLimit }} 攤</p>
          </div>
        </div>

        <RouterLink v-if="market.reviewStatus === 0" :to="{
          name: 'organizer-market-edit',
          params: { id: market.marketId },
        }" class="text-[14px] font-medium text-[var(--orange)]">
          繼續建立 →
        </RouterLink>

        <!-- <RouterLink v-else-if="
                    market.reviewStatus === 1 ||
                    market.reviewStatus === 2
                " :to="{
                    name: 'organizer-market-edit',
                    params: { id: market.marketId }
                }" class="text-[14px] font-medium text-[var(--orange)]">
                    修改資料 →
                </RouterLink> -->

        <!-- 其他狀態:先查看詳情。TODO:退回修改後重新送審 -->
        <RouterLink v-else :to="{
          name: 'organizer-market-detail',
          params: { id: market.marketId }
        }" class="text-[14px] font-medium text-[var(--orange)]">
          查看詳情 →
        </RouterLink>
      </div>

    </div>
  </article>
</template>
<style scoped></style>
