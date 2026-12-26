<script setup>
import { ref, computed, onMounted } from "vue";
import { useRouter } from 'vue-router'
import { getOrganizerListingSummary } from "@/services/organizerListingService";
import { getOrganizerListingPurchases } from "@/services/organizerListingPurchaseService";
import { getListingPlans } from "@/services/listingPlanService";
import { Swiper, SwiperSlide } from "swiper/vue";
import { EffectCoverflow, Navigation, Pagination } from "swiper/modules";
import {
  formatDate,
  formatDateTime,
} from "@/utils/dateUtils";

import BaseModal from "@/components/BaseModal.vue";

import "swiper/css";
import "swiper/css/effect-coverflow";
import "swiper/css/navigation";
import "swiper/css/pagination";
const router = useRouter()

// 刊登額度摘要
const listingSummary = ref({
  availableCredits: 0,
  nearestExpireDate: null,
  nearestExpireCredits: 0,
});

const summaryLoading = ref(true);
const summaryError = ref("");

// 取得目前登入主辦方的刊登額度
async function loadListingSummary() {
  summaryLoading.value = true;
  summaryError.value = "";

  try {
    listingSummary.value = await getOrganizerListingSummary();
  } catch (error) {
    console.error("取得刊登額度失敗：", error);
    summaryError.value = "無法取得刊登額度，請稍後再試。";
  } finally {
    summaryLoading.value = false;
  }
}

onMounted(() => {
  loadListingSummary();
  loadListingPlans();
  loadPurchases();
});


const swiperModules = [
  EffectCoverflow,
  Navigation,
  Pagination,
];

// Swiper 實例
const planSwiper = ref(null);

// 取得 Swiper 實例
function onPlanSwiper(swiper) {
  planSwiper.value = swiper;
}

// 上一個方案
function prevPlan() {
  planSwiper.value?.slidePrev();
}

// 下一個方案
function nextPlan() {
  planSwiper.value?.slideNext();
}

const purchaseFilter = ref("all");
const purchaseSort = ref("purchaseDesc");
const currentPage = ref(1);
const pageSize = 5;

//目前展開的購買紀錄
const expandedPurchaseId = ref(null);

function togglePurchaseDetail(purchaseId) {
  expandedPurchaseId.value =
    expandedPurchaseId.value === purchaseId ? null : purchaseId;
}

// 假資料：目前主辦方購買過的刊登方案
// const purchases = ref([
//   {
//     purchaseId: 1,
//     planName: "標準方案",
//     price: 800,
//     listingQuota: 10,
//     usedQuota: 4,
//     purchaseTime: "2026-09-20",
//     expireDate: "2027-03-20",
//     usageRecords: [
//       {
//         usageId: 1,
//         marketId: 1,
//         marketNo: "MKT20260001",
//         marketName: "森日手作市集",
//         usedTime: "2026-09-25 14:32",
//       },
//       {
//         usageId: 2,
//         marketId: 3,
//         marketNo: "MKT20260003",
//         marketName: "秋日生活祭",
//         usedTime: "2026-10-02 09:15",
//       },
//       {
//         usageId: 3,
//         marketId: 5,
//         marketNo: "MKT20260005",
//         marketName: "港邊週末市集",
//         usedTime: "2026-10-05 16:40",
//       },
//       {
//         usageId: 4,
//         marketId: 8,
//         marketNo: "MKT20260008",
//         marketName: "小島生活市集",
//         usedTime: "2026-10-06 10:20",
//       },
//     ],
//   },
//   {
//     purchaseId: 2,
//     planName: "新手方案",
//     price: 300,
//     listingQuota: 3,
//     usedQuota: 1,
//     purchaseTime: "2026-08-10",
//     expireDate: "2027-02-10",
//     usageRecords: [
//       {
//         usageId: 1,
//         marketId: 1,
//         marketNo: "MKT20260001",
//         marketName: "森日手作市集",
//         usedTime: "2026-09-25 14:32",
//       },
//     ],
//   },
//   {
//     purchaseId: 3,
//     planName: "進階方案",
//     price: 1200,
//     listingQuota: 15,
//     usedQuota: 8,
//     purchaseTime: "2026-07-15",
//     expireDate: "2027-01-15",
//     usageRecords: [
//       {
//         usageId: 1,
//         marketId: 1,
//         marketNo: "MKT20260001",
//         marketName: "森日手作市集",
//         usedTime: "2026-09-25 14:32",
//       },
//       {
//         usageId: 2,
//         marketId: 3,
//         marketNo: "MKT20260003",
//         marketName: "秋日生活祭",
//         usedTime: "2026-10-02 09:15",
//       },
//       {
//         usageId: 3,
//         marketId: 5,
//         marketNo: "MKT20260005",
//         marketName: "港邊週末市集",
//         usedTime: "2026-10-05 16:40",
//       },
//       {
//         usageId: 4,
//         marketId: 8,
//         marketNo: "MKT20260008",
//         marketName: "小島生活市集",
//         usedTime: "2026-10-06 10:20",
//       },
//       {
//         usageId: 5,
//         marketId: 1,
//         marketNo: "MKT20260001",
//         marketName: "森日手作市集",
//         usedTime: "2026-09-25 14:32",
//       },
//       {
//         usageId: 6,
//         marketId: 3,
//         marketNo: "MKT20260003",
//         marketName: "秋日生活祭",
//         usedTime: "2026-10-02 09:15",
//       },
//       {
//         usageId: 7,
//         marketId: 5,
//         marketNo: "MKT20260005",
//         marketName: "港邊週末市集",
//         usedTime: "2026-10-05 16:40",
//       },
//       {
//         usageId: 8,
//         marketId: 8,
//         marketNo: "MKT20260008",
//         marketName: "小島生活市集",
//         usedTime: "2026-10-06 10:20",
//       },
//     ],
//   },
//   {
//     purchaseId: 4,
//     planName: "輕量方案",
//     price: 200,
//     listingQuota: 2,
//     usedQuota: 2,
//     purchaseTime: "2026-06-01",
//     expireDate: "2026-09-01",
//   },
//   {
//     purchaseId: 5,
//     planName: "標準方案",
//     price: 800,
//     listingQuota: 10,
//     usedQuota: 10,
//     purchaseTime: "2026-05-20",
//     expireDate: "2026-08-20",
//   },
//   {
//     purchaseId: 6,
//     planName: "新手方案",
//     price: 300,
//     listingQuota: 3,
//     usedQuota: 3,
//     purchaseTime: "2026-04-10",
//     expireDate: "2026-10-10",
//   },
//   {
//     purchaseId: 7,
//     planName: "大量方案",
//     price: 1500,
//     listingQuota: 20,
//     usedQuota: 6,
//     purchaseTime: "2026-09-01",
//     expireDate: "2027-09-01",
//   },
//   {
//     purchaseId: 8,
//     planName: "標準方案",
//     price: 800,
//     listingQuota: 10,
//     usedQuota: 3,
//     purchaseTime: "2026-03-12",
//     expireDate: "2026-09-12",
//   },
//   {
//     purchaseId: 9,
//     planName: "專業方案",
//     price: 2200,
//     listingQuota: 30,
//     usedQuota: 10,
//     purchaseTime: "2026-08-25",
//     expireDate: "2027-08-25",
//   },
//   {
//     purchaseId: 10,
//     planName: "輕量方案",
//     price: 200,
//     listingQuota: 2,
//     usedQuota: 2,
//     purchaseTime: "2026-02-05",
//     expireDate: "2026-05-05",
//   },
//   {
//     purchaseId: 11,
//     planName: "進階方案",
//     price: 1200,
//     listingQuota: 15,
//     usedQuota: 5,
//     purchaseTime: "2026-09-28",
//     expireDate: "2027-09-28",
//   },
//   {
//     purchaseId: 12,
//     planName: "新手方案",
//     price: 300,
//     listingQuota: 3,
//     usedQuota: 3,
//     purchaseTime: "2026-01-15",
//     expireDate: "2026-07-15",
//   },
// ]);

// 真實購買紀錄
const purchases = ref([]);

const purchasesLoading = ref(false);
const purchasesError = ref("");

async function loadPurchases() {
  purchasesLoading.value = true;
  purchasesError.value = "";

  try {
    purchases.value = await getOrganizerListingPurchases();
  } catch (error) {
    console.error("取得刊登方案購買紀錄失敗：", error);
    purchasesError.value = error.message || "購買紀錄載入失敗";
  } finally {
    purchasesLoading.value = false;
  }
}


// 目前可以購買的刊登方案
const plans = ref([]);

const plansLoading = ref(true);
const plansError = ref("");

async function loadListingPlans() {
  plansLoading.value = true;
  plansError.value = "";

  try {
    plans.value = await getListingPlans();
  } catch (error) {
    console.error("取得刊登方案失敗：", error);
    plansError.value = "無法取得刊登方案，請稍後再試。";
  } finally {
    plansLoading.value = false;
  }
}

// 目前剩餘刊登額度
const availableCredits = computed(
  () => listingSummary.value.availableCredits
);

//即將到期的額度
const nearestExpireCredit = computed(() => {
  const summary = listingSummary.value;

  if (!summary.nearestExpireDate || summary.nearestExpireCredits <= 0) {
    return null;
  }

  return {
    credits: summary.nearestExpireCredits,
    expireDate: formatDate(summary.nearestExpireDate),
  };
});

//判斷購買方案是否到期
function isExpired(purchase) {
  if (!purchase.expireDate) return false;

  const today = new Date();
  const todayString = [
    today.getFullYear(),
    String(today.getMonth() + 1).padStart(2, "0"),
    String(today.getDate()).padStart(2, "0"),
  ].join("-");

  return purchase.expireDate.slice(0, 10) < todayString;
}

const filteredPurchases = computed(() => {
  let result = [...purchases.value];

  if (purchaseFilter.value === "active") {
    result = result.filter((purchase) => !isExpired(purchase));
  }

  if (purchaseFilter.value === "expired") {
    result = result.filter((purchase) => isExpired(purchase));
  }

  return result;
});

//一鍵排序
const sortedPurchases = computed(() => {
  const result = [...filteredPurchases.value];

  return result.sort((a, b) => {
    if (purchaseSort.value === "purchaseDesc") {
      return new Date(b.purchasedTime) - new Date(a.purchasedTime);
    }

    return new Date(a.purchasedTime) - new Date(b.purchasedTime);
  });
});

function togglePurchaseSort() {
  purchaseSort.value =
    purchaseSort.value === "purchaseDesc" ? "purchaseAsc" : "purchaseDesc";

  currentPage.value = 1;
}

//分頁
const totalPages = computed(() => {
  return Math.ceil(sortedPurchases.value.length / pageSize);
});

//目前顯示哪五筆
const pagedPurchases = computed(() => {
  const start = (currentPage.value - 1) * pageSize;
  const end = start + pageSize;

  return sortedPurchases.value.slice(start, end);
});

//切換tab回到第一頁
function changePurchaseFilter(filter) {
  purchaseFilter.value = filter;
  currentPage.value = 1;
}

//購買方案
const selectedPlan = ref(null);
const showPurchaseModal = ref(false);

// 點擊方案的「購買方案」
function buyPlan(plan) {
  selectedPlan.value = plan;
  showPurchaseModal.value = true;
}

// 關閉購買確認視窗
function closePurchaseModal() {
  showPurchaseModal.value = false;
  selectedPlan.value = null;
}

// 計算「今天購買」的預估到期日
const estimatedExpireDate = computed(() => {
  if (!selectedPlan.value) return "";

  const today = new Date();
  const months = selectedPlan.value.validMonths;

  // 取得購買日期
  const year = today.getFullYear();
  const month = today.getMonth();
  const day = today.getDate();

  // 計算目標月份的最後一天
  const lastDayOfTargetMonth = new Date(
    year,
    month + months + 1,
    0
  ).getDate();

  // 如果目標月份沒有該日期，就使用月底
  const targetDay = Math.min(day, lastDayOfTargetMonth);

  // 建立正確的到期日期
  const expireDate = new Date(
    year,
    month + months,
    targetDay
  );

  return expireDate.toLocaleDateString("zh-TW", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  });
});
// 前往付款
function confirmPurchase() {
  if (!selectedPlan.value) return;

  const planId = selectedPlan.value.listingPlanId;
  closePurchaseModal();

  // 直接攜帶方案 ID 與 type=plan 前往結帳台
  router.push({
    path: "/checkout",
    query: {
      orderId: planId,
      type: "plan"
    }
  });
}

function getPlanTheme(index) {
  const themes = [
    "bg-[#fffaf0] border-[#e3d8c5]", // 奶油
    "bg-[#fdf1e8] border-[#e6cdbb]", // 淡杏橘
    "bg-[#f5eee3] border-[#ddd0be]", // 淡奶茶
    "bg-[#f7ece8] border-[#dfcbc3]", // 陶粉
  ];

  return themes[index % themes.length];
}
</script>

<template>
  <section class="m-4 sm:m-6 max-w-7xl">
    <!-- 標題 -->
    <div>
      <div class="flex items-center gap-2 text-[12px] text-[#908878]">
        <RouterLink :to="{ name: 'organizer-dashboard' }"
          class="no-underline transition hover:text-[#626952] hover:no-underline">
          主辦專區
        </RouterLink>

        <span>/</span>

        <RouterLink :to="{ name: 'organizer-plans' }"
          class="no-underline transition hover:text-[#626952] hover:no-underline">
          刊登管理
        </RouterLink>
      </div>
      <h1 class="mt-1 text-[24px] lg:text-[28px] font-semibold text-[#3f3b34]">
        刊登管理
      </h1>

      <p class="mt-0 text-[13px] text-[#756f62]">
        查看刊登額度、購買刊登方案與管理購買紀錄。
      </p>
    </div>

    <!-- 目前刊登額度 -->
    <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
      <p class="text-[13px] text-[#8d8574]">目前可用刊登額度</p>

      <div class="mt-2 flex items-end gap-2">
        <span class="text-[36px] font-semibold text-[#c86132]">
          {{ summaryLoading ? "..." : summaryError ? "--" : availableCredits }}
        </span>

        <span class="mb-3 text-[14px] text-[#777665]"> 次 </span>
      </div>

      <!-- 最近到期 -->
      <div v-if="!summaryLoading && !summaryError && nearestExpireCredit" class="mt-4 border-t border-[#e2dacd] pt-4">
        <p class="text-[13px] text-[#777665]">
          其中
          <span class="font-semibold text-[#c86132]">
            {{ nearestExpireCredit.credits }} 次
          </span>
          刊登額度將於
          <span class="font-semibold text-[#4f4c43]">
            {{ nearestExpireCredit.expireDate }}
          </span>
          到期
        </p>
      </div>

      <p v-if="summaryError" class="mt-3 text-[12px] text-red-600">
        {{ summaryError }}
      </p>

      <p class="mt-3 text-[12px] text-[#989382]">
        首次送出市集審核時將使用 1 次刊登額度，建立草稿不扣除額度。
      </p>
    </div>

    <!-- 購買紀錄 -->
    <section class="mt-8">
      <div class="rounded-2xl border border-[#e2dacd] bg-[#fffdf8] p-5 sm:p-6">
        <!-- 標題 -->
        <div>
          <h2 class="text-xl font-semibold text-[#4f4c43]">購買紀錄</h2>

          <p class="mt-1 text-[13px] text-[#989382]">
            查看過去購買的刊登方案與使用期限
          </p>
        </div>

        <!-- 篩選 + 排序 -->
        <div class="mt-6 flex flex-col gap-4 border-b border-[#e2dacd] sm:flex-row sm:items-end sm:justify-between">
          <!-- Tab -->
          <div class="flex gap-6">
            <button type="button" class="border-b-2 px-0.5 pb-3 text-[13px] transition" :class="purchaseFilter === 'all'
              ? 'border-[#8a6c50] font-semibold text-[#4f4c43]'
              : 'border-transparent text-[#8d8574] hover:text-[#4f4c43]'
              " @click="changePurchaseFilter('all')">
              全部
              <span class="ml-1 text-[11px]"> ({{ purchases.length }}) </span>
            </button>

            <button type="button" class="border-b-2 px-0.5 pb-3 text-[13px] transition" :class="purchaseFilter === 'active'
              ? 'border-[#8a6c50] font-semibold text-[#4f4c43]'
              : 'border-transparent text-[#8d8574] hover:text-[#4f4c43]'
              " @click="changePurchaseFilter('active')">
              尚未到期
              <span class="ml-1 text-[11px]">
                ({{purchases.filter((p) => !isExpired(p)).length}})
              </span>
            </button>

            <button type="button" class="border-b-2 px-0.5 pb-3 text-[13px] transition" :class="purchaseFilter === 'expired'
              ? 'border-[#8a6c50] font-semibold text-[#4f4c43]'
              : 'border-transparent text-[#8d8574] hover:text-[#4f4c43]'
              " @click="changePurchaseFilter('expired')">
              已到期
              <span class="ml-1 text-[11px]">
                ({{purchases.filter((p) => isExpired(p)).length}})
              </span>
            </button>
          </div>

          <!-- 一鍵切換排序 -->
          <button type="button"
            class="mb-3 flex items-center gap-2 self-start rounded-lg border border-[#ddd4c5] bg-white px-3 py-2 text-[12px] text-[#625d52] transition hover:border-[#b9a992] sm:self-auto"
            @click="togglePurchaseSort">
            <i class="fa-solid fa-arrow-down-wide-short"></i>

            {{
              purchaseSort === "purchaseDesc"
                ? "購買時間：新到舊"
                : "購買時間：舊到新"
            }}
          </button>
        </div>

        <!-- 紀錄 -->
        <div v-if="purchasesLoading" class="py-14 text-center text-[13px] text-[#989382]">
          購買紀錄載入中...
        </div>

        <div v-else-if="purchasesError" class="py-14 text-center text-[13px] text-[#a45543]">
          {{ purchasesError }}

          <button type="button" class="ml-2 underline" @click="loadPurchases">
            重新載入
          </button>
        </div>
        <div v-else-if="pagedPurchases.length" class="divide-y divide-[#eee7dc]">
          <div v-for="(purchase, index) in pagedPurchases" :key="purchase.purchaseId" class="py-5">
            <!-- 第一層 -->
            <div class="group flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
              <!-- 左側 -->
              <div class="flex min-w-0 items-center gap-4">
                <!-- 序號 -->
                <div
                  class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[13px] font-semibold text-[#8a6c50]">
                  {{ (currentPage - 1) * pageSize + index + 1 }}
                </div>

                <!-- 方案資料 -->
                <div class="min-w-0">
                  <div class="flex flex-wrap items-center gap-2">
                    <h3 class="font-semibold text-[#4f4c43]">
                      {{ purchase.planName }}
                    </h3>

                    <span v-if="!isExpired(purchase)"
                      class="mb-3 rounded-md bg-[#e8f1e3] px-2 py-1 text-[11px] font-medium text-[#63765a]">
                      尚未到期
                    </span>

                    <span v-else class="mb-3 rounded-md bg-[#f6dfd9] px-2 py-1 text-[11px] font-medium text-[#a45543]">
                      已到期
                    </span>
                  </div>

                  <div class="mt-2 flex flex-wrap gap-x-5 gap-y-1 text-[12px] text-[#8d8574]">
                    <span>購買 {{ formatDateTime(purchase.purchasedTime) }}</span>
                    <span>到期 {{ formatDate(purchase.expireDate) }}</span>
                  </div>
                </div>
              </div>

              <!-- 右側 -->
              <div class="flex items-center justify-between gap-5 pl-14 sm:pl-0">
                <div class="text-right">
                  <div class="font-semibold text-[#4f4c43]">
                    NT$ {{ purchase.price.toLocaleString() }}
                  </div>

                  <div class="mt-1 text-[11px] text-[#989382]">
                    {{ purchase.listingQuota }} 次額度
                  </div>
                </div>

                <button type="button"
                  class="flex h-8 w-8 items-center justify-center rounded-full text-[#9b8d7a] transition hover:bg-[#f3eadc] hover:text-[#c86132]"
                  @click="togglePurchaseDetail(purchase.purchaseId)">
                  <i class="fa-solid fa-chevron-right text-xs transition-transform duration-200" :class="{
                    'rotate-90': expandedPurchaseId === purchase.purchaseId,
                  }"></i>
                </button>
              </div>
            </div>

            <!-- ↓↓↓ 注意：使用紀錄是在上面 flex 的外面 ↓↓↓ -->

            <div v-if="expandedPurchaseId === purchase.purchaseId" class="mt-5 rounded-xl bg-[#f8f3ea] p-5">
              <div class="mb-2 flex items-center justify-between border-b border-[#ddd3c4] pb-4">
                <div class="flex items-center gap-3">
                  <!-- 小色塊 -->
                  <div class="h-5 w-1 rounded-full bg-[#c86132]"></div>

                  <h4 class="text-[15px] font-semibold text-[#4f4c43]">
                    額度使用紀錄
                  </h4>
                </div>

                <div class="rounded-full bg-[#eee5d8] px-3 py-1 text-[11px] font-medium text-[#7d705f]">
                  已使用 {{ purchase.usedQuota }} 次
                </div>
              </div>

              <div v-if="purchase.usageRecords?.length" class="divide-y divide-[#e4dbce]">
                <div v-for="usage in purchase.usageRecords" :key="usage.usageId"
                  class="flex flex-col gap-2 py-4 first:pt-0 last:pb-0 sm:flex-row sm:items-center sm:justify-between">
                  <div>
                    <!-- 市集名稱 + 市集編號 + 退回狀態 -->
                    <div class="flex flex-wrap items-center gap-2">
                      <p class="text-[13px] font-medium"
                        :class="usage.returnedTime ? 'text-[#989382]' : 'text-[#4f4c43]'">
                        {{ usage.marketName }}
                      </p>

                      <span class="rounded-md bg-[#eee5d8] px-2 py-0.5 text-[10px] text-[#8d8574]">
                        {{ usage.marketNo }}
                      </span>

                      <!-- 已退回標籤 -->
                      <span v-if="usage.returnedTime"
                        class="rounded-md bg-[#e9e5df] px-2 py-0.5 text-[10px] font-medium text-[#81786c]">
                        <i class="fa-solid fa-rotate-left mr-1"></i>
                        已退回
                      </span>
                    </div>

                    <p class="mt-1 text-[11px] text-[#989382]">
                      {{
                        usage.returnedTime
                          ? "原使用的 1 次刊登額度已退回"
                          : "使用 1 次刊登額度"
                      }}
                    </p>
                  </div>

                  <div class="space-y-1 text-[12px] text-[#8d8574] sm:text-right">
                    <p>
                      使用：{{ formatDateTime(usage.usedTime) }}
                    </p>

                    <p v-if="usage.returnedTime" class="text-[#a45543]">
                      退回：{{ formatDateTime(usage.returnedTime) }}
                    </p>
                  </div>
                </div>
              </div>

              <div v-else class="py-5 text-center text-[12px] text-[#989382]">
                此方案目前尚無額度使用紀錄
              </div>
            </div>
          </div>
        </div>

        <!-- 沒資料 -->
        <div v-else class="py-14 text-center text-[13px] text-[#989382]">
          目前沒有符合條件的購買紀錄
        </div>

        <!-- 底部分頁 -->
        <div v-if="totalPages > 0"
          class="mt-3 flex flex-col gap-4 border-t border-[#eee7dc] pt-5 sm:flex-row sm:items-center sm:justify-between">
          <!-- 筆數 -->
          <p class="text-[12px] text-[#989382]">
            共 {{ sortedPurchases.length }} 筆， 每頁顯示 {{ pageSize }} 筆
          </p>

          <!-- Pagination -->
          <div class="flex items-center gap-1">
            <!-- 上一頁 -->
            <button type="button"
              class="flex h-8 w-8 items-center justify-center rounded-md border border-[#e2dacd] bg-[#fffdf8] text-[12px] text-[#6f685d] transition hover:border-[#a98c70] hover:bg-[#f6efe5] disabled:cursor-not-allowed disabled:opacity-35"
              :disabled="currentPage === 1" @click="currentPage--">
              <i class="fa-solid fa-chevron-left text-[10px]"></i>
            </button>

            <!-- 頁碼 -->
            <button v-for="page in totalPages" :key="page" type="button"
              class="flex h-8 w-8 items-center justify-center rounded-md border text-[12px] transition" :class="currentPage === page
                ? 'border-[#80664e] bg-[#80664e] text-white'
                : 'border-[#e2dacd] bg-[#fffdf8] text-[#6f685d] hover:border-[#a98c70] hover:bg-[#f6efe5]'
                " @click="currentPage = page">
              {{ page }}
            </button>

            <!-- 下一頁 -->
            <button type="button"
              class="flex h-8 w-8 items-center justify-center rounded-md border border-[#e2dacd] bg-[#fffdf8] text-[12px] text-[#6f685d] transition hover:border-[#a98c70] hover:bg-[#f6efe5] disabled:cursor-not-allowed disabled:opacity-35"
              :disabled="currentPage === totalPages" @click="currentPage++">
              <i class="fa-solid fa-chevron-right text-[10px]"></i>
            </button>
          </div>
        </div>
      </div>
    </section>

    <!-- 刊登方案 -->
    <div class="mt-12">
      <div class="text-center">
        <h2 class="text-xl font-semibold">刊登方案</h2>

        <p class="mt-2 text-[13px] text-[#8d8574]">選擇適合你的刊登方案</p>
      </div>

      <div class="mt-4 overflow-hidden pt-2 pb-6">
        <p v-if="plansLoading" class="py-12 text-center text-sm text-[#8d8574]">
          刊登方案載入中...
        </p>

        <p v-else-if="plansError" class="py-12 text-center text-sm text-red-600">
          {{ plansError }}
        </p>

        <p v-else-if="plans.length === 0" class="py-12 text-center text-sm text-[#8d8574]">
          目前沒有開放購買的刊登方案
        </p>
        <div v-if="!plansLoading && plans.length > 0" class="plan-carousel-layout">
          <!-- 左箭頭 -->
          <button type="button" class="plan-nav-button" aria-label="上一個方案" @click="prevPlan">
            <i class="fa-solid fa-chevron-left" aria-hidden="true"></i>
          </button>

          <!-- Swiper -->
          <Swiper :key="plans.length" :modules="swiperModules" effect="coverflow" :grab-cursor="true"
            :centered-slides="true" :slides-per-view="'auto'" :initial-slide="Math.floor((plans.length - 1) / 2)"
            :loop="plans.length > 3" :coverflow-effect="{
              rotate: 0,
              stretch: -40,
              depth: 120,
              modifier: 1,
              scale: 0.9,
              slideShadows: false,
            }" :navigation="false" :pagination="{ clickable: true }" class="plans-swiper" @swiper="onPlanSwiper">
            <SwiperSlide v-for="(plan, index) in plans" :key="plan.listingPlanId"
              class="!w-[300px] sm:!w-[340px] lg:!w-[380px]">
              <!-- 方案卡片 -->
              <div class="plan-card flex min-h-[390px] flex-col rounded-2xl border p-6 shadow-sm">
                <!-- 上方 -->
                <div>
                  <p class="text-[11px] font-semibold uppercase tracking-[0.2em] text-[#989382]">
                    MARKETPIE PLAN
                  </p>

                  <h3 class="mt-4 text-[22px] font-semibold">
                    {{ plan.planName }}
                  </h3>

                  <p class="mt-3 min-h-[42px] text-[13px] leading-6 text-[#777665]">
                    {{ plan.description }}
                  </p>
                </div>

                <!-- 額度 -->
                <div class="mt-0 text-center">
                  <div>
                    <span class="text-[42px] font-semibold text-[#c86132]">
                      {{ plan.listingQuota }}
                    </span>

                    <span class="ml-1 text-[14px] text-[#777665]"> 次 </span>
                  </div>

                  <p class="mt-1 text-[12px] text-[#989382]">刊登額度</p>
                </div>

                <!-- 資訊 -->
                <div class="mt-6 border-t border-[#e2dacd] pt-4 text-[13px]">
                  <div class="flex justify-between">
                    <span class="text-[#989382]"> 使用期限 </span>

                    <span class="font-medium"> {{ plan.validMonths }} 個月 </span>
                  </div>
                </div>

                <!-- 價格 -->
                <div class="mt-auto pt-5">
                  <div class="text-center">
                    <span class="text-[13px] text-[#989382]"> NT$ </span>

                    <span class="ml-1 text-[26px] font-semibold text-[#4f4c43]">
                      {{ plan.price.toLocaleString() }}
                    </span>
                  </div>

                  <button type="button"
                    class="mt-4 w-full rounded-md bg-[#c86132] px-4 py-2.5 text-[14px] text-white transition hover:opacity-90"
                    @click="buyPlan(plan)">
                    購買方案
                  </button>
                </div>
              </div>
            </SwiperSlide>
          </Swiper>
          <!-- 右箭頭 -->
          <button type="button" class="plan-nav-button" aria-label="下一個方案" @click="nextPlan">
            <i class="fa-solid fa-chevron-right" aria-hidden="true"></i>
          </button>
        </div>
      </div>
    </div>

    <!-- 刊登方案說明 -->
    <section class="mt-12 border-t border-[#e2dacd] pt-12">
      <!-- 標題 -->
      <div class="text-center">
        <p class="text-[11px] font-semibold tracking-[0.18em] text-[#c86132]">
          MARKETPIE LISTING
        </p>

        <h2 class="mt-3 text-[22px] font-semibold text-[#4f4c43]">
          不只是刊登，也幫你把招募流程整理好
        </h2>

        <p class="mx-auto mt-3 max-w-2xl text-[13px] leading-7 text-[#8d8574]">
          從市集建立、平台審核、公開刊登，到攤商報名與審核，
          市集派協助主辦方把活動與招募資訊集中在同一個地方管理。
        </p>
      </div>

      <!-- 三大優勢 -->
      <div class="mt-9 grid gap-4 md:grid-cols-3">
        <!-- 首次送審時扣除額度 -->
        <div class="rounded-2xl border border-[#e2dacd] bg-[#fffdf8] p-6">
          <div class="flex h-11 w-11 items-center justify-center rounded-full bg-[#f4e8dc] text-[#c86132]">
            <i class="fa-solid fa-circle-check"></i>
          </div>

          <h3 class="mt-5 text-[16px] font-semibold text-[#4f4c43]">
            首次送審扣除額度
          </h3>

          <p class="mt-2 text-[13px] leading-6 text-[#8d8574]">
            首次送出市集審核時扣除 1 次刊登額度。
            審核通過後自動上架，不會重複扣除。
          </p>

          <div class="mt-4 inline-flex rounded-full bg-[#edf3e9] px-3 py-1 text-[11px] font-medium text-[#63765a]">
            補件重送不重扣，審核不通過歸還額度
          </div>
        </div>

        <!-- 攤商免費瀏覽 -->
        <div class="rounded-2xl border border-[#e2dacd] bg-[#fffdf8] p-6">
          <div class="flex h-11 w-11 items-center justify-center rounded-full bg-[#f4e8dc] text-[#c86132]">
            <i class="fa-solid fa-store"></i>
          </div>

          <h3 class="mt-5 text-[16px] font-semibold text-[#4f4c43]">
            攤商免費瀏覽招募資訊
          </h3>

          <p class="mt-2 text-[13px] leading-6 text-[#8d8574]">
            市集成功刊登後，攤商可以免費查看公開的活動資訊、
            招募條件與攤位資訊，尋找適合自己的市集。
          </p>

          <div class="mt-4 inline-flex rounded-full bg-[#f3ede3] px-3 py-1 text-[11px] font-medium text-[#806f5c]">
            不向攤商收取市集查看費
          </div>
        </div>

        <!-- 集中管理 -->
        <div class="rounded-2xl border border-[#e2dacd] bg-[#fffdf8] p-6">
          <div class="flex h-11 w-11 items-center justify-center rounded-full bg-[#f4e8dc] text-[#c86132]">
            <i class="fa-solid fa-layer-group"></i>
          </div>

          <h3 class="mt-5 text-[16px] font-semibold text-[#4f4c43]">
            招募流程集中管理
          </h3>

          <p class="mt-2 text-[13px] leading-6 text-[#8d8574]">
            市集資訊、攤商報名與審核結果集中在主辦專區，
            減少使用不同表單與訊息工具來回整理資料。
          </p>

          <div class="mt-4 inline-flex rounded-full bg-[#f3ede3] px-3 py-1 text-[11px] font-medium text-[#806f5c]">
            一個平台掌握市集招募進度
          </div>
        </div>
      </div>

      <!-- 流程 -->
      <div class="mt-8 rounded-2xl border border-[#e2dacd] bg-[#f8f3ea] p-6 sm:p-8">
        <div>
          <h3 class="text-[17px] font-semibold text-[#4f4c43]">
            一次刊登額度，怎麼使用？
          </h3>

          <p class="mt-2 text-[12px] text-[#8d8574]">
            每 1 次刊登額度，可用於 1 場通過平台審核的市集。
          </p>
        </div>

        <!-- 桌機 / 手機都可以換行 -->
        <div class="mt-7 flex flex-wrap items-center justify-center gap-3">
          <div class="rounded-xl border border-[#e2dacd] bg-[#fffdf8] px-5 py-3 text-center">
            <p class="text-[11px] text-[#989382]">STEP 1</p>
            <p class="mt-1 text-[13px] font-medium text-[#4f4c43]">建立市集</p>
          </div>

          <i class="fa-solid fa-arrow-right text-[12px] text-[#b9aa96]"></i>

          <div class="rounded-xl border border-[#e2dacd] bg-[#fffdf8] px-5 py-3 text-center">
            <p class="text-[11px] text-[#989382]">STEP 2</p>
            <p class="mt-1 text-[13px] font-medium text-[#4f4c43]">首次送審(扣除額度)</p>
          </div>

          <i class="fa-solid fa-arrow-right text-[12px] text-[#b9aa96]"></i>

          <div class="rounded-xl border border-[#e2dacd] bg-[#fffdf8] px-5 py-3 text-center">
            <p class="text-[11px] text-[#989382]">STEP 3</p>
            <p class="mt-1 text-[13px] font-medium text-[#4f4c43]">平台審核</p>
          </div>

          <i class="fa-solid fa-arrow-right text-[12px] text-[#b9aa96]"></i>

          <div class="rounded-xl border border-[#e6c8b9] bg-[#fff7f1] px-5 py-3 text-center">
            <p class="text-[11px] text-[#c86132]">STEP 4</p>
            <p class="mt-1 text-[13px] font-semibold text-[#c86132]">
              審核通過
            </p>
          </div>

          <i class="fa-solid fa-arrow-right text-[12px] text-[#b9aa96]"></i>

          <div class="rounded-xl border border-[#d5dfcf] bg-[#f3f7f0] px-5 py-3 text-center">
            <p class="text-[11px] text-[#718269]">STEP 5</p>
            <p class="mt-1 text-[13px] font-semibold text-[#63765a]">
              自動上架
            </p>
          </div>
        </div>

        <!-- 審核失敗說明 -->
        <div class="mt-6 flex items-start gap-3 rounded-xl border border-[#e5ddd0] bg-[#fffdf8] p-4">
          <i class="fa-solid fa-circle-info mt-0.5 text-[13px] text-[#a98c70]"></i>

          <p class="text-[12px] leading-6 text-[#777165]">
            若市集遭退回修改，原本扣除的額度會繼續保留，
            在補件期限內重新送審不會再次扣除。
            <span class="font-semibold text-[#4f4c43]">
              若審核不通過或補件逾期，系統將歸還原本扣除的額度。
            </span>
            已到期方案的歸還額度不會重新開放使用。
          </p>
        </div>
      </div>

      <!-- 詳細規則 -->
      <div class="mt-10">
        <div>
          <h3 class="text-[18px] font-semibold text-[#4f4c43]">
            刊登方案使用說明
          </h3>

          <p class="mt-2 text-[12px] text-[#989382]">
            購買前常見問題與額度使用規則
          </p>
        </div>

        <div class="mt-5 overflow-hidden rounded-2xl border border-[#e2dacd] bg-[#fffdf8]">
          <!-- 1 -->
          <details class="group border-b border-[#eee7dc]">
            <summary class="flex cursor-pointer list-none items-center justify-between gap-5 px-5 py-5 sm:px-6">
              <div class="flex items-center gap-4">
                <div
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[12px] font-semibold text-[#8a6c50]">
                  01
                </div>

                <span class="text-[14px] font-medium text-[#4f4c43]">
                  什麼時候會扣除刊登額度？
                </span>
              </div>

              <i
                class="fa-solid fa-chevron-down text-[11px] text-[#9b8d7a] transition-transform group-open:rotate-180"></i>
            </summary>

            <div class="px-5 pb-5 pl-[68px] sm:px-6 sm:pb-6 sm:pl-[76px]">
              <p class="text-[13px] leading-7 text-[#777165]">
                建立或修改市集草稿不會扣除額度。
                當市集
                <span class="font-semibold text-[#c86132]">首次送出審核</span>
                時，系統會扣除 1 次刊登額度。
                若遭退回修改，在補件期限內重新送審不會重複扣除。
                審核通過後自動上架，不再扣除額度；
                審核不通過或補件逾期則歸還原本扣除的額度。
              </p>
            </div>
          </details>

          <!-- 2 -->
          <details class="group border-b border-[#eee7dc]">
            <summary class="flex cursor-pointer list-none items-center justify-between gap-5 px-5 py-5 sm:px-6">
              <div class="flex items-center gap-4">
                <div
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[12px] font-semibold text-[#8a6c50]">
                  02
                </div>

                <span class="text-[14px] font-medium text-[#4f4c43]">
                  同時擁有多個方案，額度會從哪一筆扣？
                </span>
              </div>

              <i
                class="fa-solid fa-chevron-down text-[11px] text-[#9b8d7a] transition-transform group-open:rotate-180"></i>
            </summary>

            <div class="px-5 pb-5 pl-[68px] sm:px-6 sm:pb-6 sm:pl-[76px]">
              <p class="text-[13px] leading-7 text-[#777165]">
                如果帳戶同時擁有多筆尚未到期且仍有剩餘額度的方案， 系統會
                <span class="font-semibold text-[#c86132]">
                  優先使用最早到期的額度
                </span>
                ，盡量避免較早購買的額度因到期而無法使用。
              </p>

              <div class="mt-4 rounded-lg bg-[#f8f3ea] px-4 py-3 text-[12px] leading-6 text-[#777165]">
                例如：A 方案於 12/31 到期、B 方案於隔年 6/30 到期，
                下一場市集送出審核時，會優先從 A 方案扣除額度。
              </div>
            </div>
          </details>

          <!-- 3 -->
          <details class="group border-b border-[#eee7dc]">
            <summary class="flex cursor-pointer list-none items-center justify-between gap-5 px-5 py-5 sm:px-6">
              <div class="flex items-center gap-4">
                <div
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[12px] font-semibold text-[#8a6c50]">
                  03
                </div>

                <span class="text-[14px] font-medium text-[#4f4c43]">
                  刊登額度有使用期限嗎？
                </span>
              </div>

              <i
                class="fa-solid fa-chevron-down text-[11px] text-[#9b8d7a] transition-transform group-open:rotate-180"></i>
            </summary>

            <div class="px-5 pb-5 pl-[68px] sm:px-6 sm:pb-6 sm:pl-[76px]">
              <p class="text-[13px] leading-7 text-[#777165]">
                有。每一筆購買方案都有自己的使用期限。
                方案到期後，該筆尚未使用的刊登額度將無法繼續使用。
                你可以在「刊登管理」查看目前可用額度、到期日期與歷史使用紀錄。
              </p>
            </div>
          </details>

          <!-- 4 -->
          <details class="group border-b border-[#eee7dc]">
            <summary class="flex cursor-pointer list-none items-center justify-between gap-5 px-5 py-5 sm:px-6">
              <div class="flex items-center gap-4">
                <div
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[12px] font-semibold text-[#8a6c50]">
                  04
                </div>

                <span class="text-[14px] font-medium text-[#4f4c43]">
                  攤商需要付費才能看到我的市集嗎？
                </span>
              </div>

              <i
                class="fa-solid fa-chevron-down text-[11px] text-[#9b8d7a] transition-transform group-open:rotate-180"></i>
            </summary>

            <div class="px-5 pb-5 pl-[68px] sm:px-6 sm:pb-6 sm:pl-[76px]">
              <p class="text-[13px] leading-7 text-[#777165]">
                不需要。市集成功刊登後，攤商可以
                <span class="font-semibold text-[#4f4c43]">
                  免費瀏覽公開的市集資訊與招募內容
                </span>
                ，包含活動日期、地點、攤位資訊與招募條件等。
                主辦方購買的是市集刊登額度，不會向攤商收取市集查看費。
              </p>
            </div>
          </details>

          <!-- 5 -->
          <details class="group">
            <summary class="flex cursor-pointer list-none items-center justify-between gap-5 px-5 py-5 sm:px-6">
              <div class="flex items-center gap-4">
                <div
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f3eadc] text-[12px] font-semibold text-[#8a6c50]">
                  05
                </div>

                <span class="text-[14px] font-medium text-[#4f4c43]">
                  市集刊登後，平台可以協助管理什麼？
                </span>
              </div>

              <i
                class="fa-solid fa-chevron-down text-[11px] text-[#9b8d7a] transition-transform group-open:rotate-180"></i>
            </summary>

            <div class="px-5 pb-5 pl-[68px] sm:px-6 sm:pb-6 sm:pl-[76px]">
              <p class="text-[13px] leading-7 text-[#777165]">
                市集派將市集刊登與攤商招募流程集中在主辦專區， 協助主辦方管理：
              </p>

              <div class="mt-4 grid gap-3 sm:grid-cols-2">
                <div class="flex items-start gap-3 rounded-lg bg-[#f8f3ea] p-3">
                  <i class="fa-solid fa-check mt-1 text-[11px] text-[#c86132]"></i>
                  <span class="text-[12px] leading-6 text-[#777165]">
                    市集基本資訊與活動狀態
                  </span>
                </div>

                <div class="flex items-start gap-3 rounded-lg bg-[#f8f3ea] p-3">
                  <i class="fa-solid fa-check mt-1 text-[11px] text-[#c86132]"></i>
                  <span class="text-[12px] leading-6 text-[#777165]">
                    平台審核結果與修改狀態
                  </span>
                </div>

                <div class="flex items-start gap-3 rounded-lg bg-[#f8f3ea] p-3">
                  <i class="fa-solid fa-check mt-1 text-[11px] text-[#c86132]"></i>
                  <span class="text-[12px] leading-6 text-[#777165]">
                    攤商報名資料與審核結果
                  </span>
                </div>

                <div class="flex items-start gap-3 rounded-lg bg-[#f8f3ea] p-3">
                  <i class="fa-solid fa-check mt-1 text-[11px] text-[#c86132]"></i>
                  <span class="text-[12px] leading-6 text-[#777165]">
                    刊登額度與歷史使用紀錄
                  </span>
                </div>
              </div>
            </div>
          </details>
        </div>
      </div>

      <!-- 最後 CTA -->
      <div class="mt-10 rounded-2xl bg-[#4f4c43] px-6 py-8 text-center sm:px-10">
        <p class="text-[11px] font-semibold tracking-[0.18em] text-[#d9c9b5]">
          READY FOR YOUR NEXT MARKET?
        </p>

        <h3 class="mt-3 text-[20px] font-semibold text-white">
          準備好舉辦下一場市集了嗎？
        </h3>

        <p class="mx-auto mt-3 max-w-xl text-[13px] leading-6 text-[#ddd8ce]">
          選擇符合活動頻率的刊登方案，
          把市集資訊、攤商招募與報名管理集中在市集派。
        </p>

        <button type="button"
          class="mt-6 rounded-lg bg-[#c86132] px-6 py-3 text-[13px] font-medium text-white transition hover:opacity-90"
          @click="window.scrollTo({ top: 0, behavior: 'smooth' })">
          查看刊登方案
          <i class="fa-solid fa-arrow-up ml-2 text-[11px]"></i>
        </button>
      </div>
    </section>
  </section>
  <!-- 購買刊登方案 Modal -->
  <!-- 購買刊登方案 Modal -->
  <BaseModal :show="showPurchaseModal" @close="closePurchaseModal">
    <div v-if="selectedPlan">
      <!-- 標題 -->
      <div class="border-b border-[#e2dacd] pb-5">
        <p class="text-[11px] font-semibold tracking-[0.15em] text-[#c86132]">
          MARKETPIE PLAN
        </p>

        <h3 class="mt-1 text-[20px] font-semibold text-[#4f4c43]">
          確認購買方案
        </h3>

        <p class="mt-2 text-[12px] text-[#989382]">請確認方案內容與使用期限</p>
      </div>

      <!-- 方案內容 -->
      <div class="mt-5 rounded-xl bg-[#f8f3ea] p-5">
        <div class="flex items-start justify-between gap-5">
          <div>
            <p class="text-[12px] text-[#989382]">您選擇的方案</p>

            <h4 class="mt-1 text-[18px] font-semibold text-[#4f4c43]">
              {{ selectedPlan.planName }}
            </h4>
          </div>

          <div class="text-right">
            <span class="text-[12px] text-[#989382]"> NT$ </span>

            <span class="ml-1 text-[22px] font-semibold text-[#c86132]">
              {{ selectedPlan.price.toLocaleString() }}
            </span>
          </div>
        </div>

        <!-- 額度 / 使用期限 -->
        <div class="mt-5 space-y-3 border-t border-[#e2dacd] pt-4">
          <div class="flex items-center justify-between">
            <span class="text-[13px] text-[#8d8574]"> 刊登額度 </span>

            <span class="text-[13px] font-semibold text-[#4f4c43]">
              {{ selectedPlan.listingQuota }} 次
            </span>
          </div>

          <div class="flex items-center justify-between">
            <span class="text-[13px] text-[#8d8574]"> 使用期限 </span>

            <span class="text-[13px] font-semibold text-[#4f4c43]">
              {{ selectedPlan.validMonths }} 個月
            </span>
          </div>
        </div>
      </div>

      <!-- 預估到期日 -->
      <div class="mt-4 rounded-xl border border-[#e5d8c8] bg-[#fffaf2] p-4">
        <div class="flex items-start gap-3">
          <div
            class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-[#f4e8dc] text-[12px] text-[#c86132]">
            <i class="fa-regular fa-calendar"></i>
          </div>

          <div>
            <p class="text-[12px] text-[#8d8574]">若於今日完成購買</p>

            <p class="mt-1 text-[14px] text-[#4f4c43]">
              額度使用期限預估至

              <span class="font-semibold text-[#c86132]">
                {{ estimatedExpireDate }}
              </span>
            </p>
          </div>
        </div>
      </div>

      <!-- 額度使用提醒 -->
      <div class="mt-4 flex items-start gap-2">
        <i class="fa-solid fa-circle-info mt-1 text-[11px] text-[#a98c70]"></i>

        <p class="text-[11px] leading-5 text-[#8d8574]">
          首次送出市集審核時扣除 1 次刊登額度。
          補件期限內重新送審不會重複扣除；
          審核不通過或補件逾期將歸還額度。
        </p>
      </div>

      <!-- 應付金額 -->
      <div class="mt-6 flex items-center justify-between border-t border-[#e2dacd] pt-5">
        <span class="text-[14px] font-medium text-[#4f4c43]"> 應付金額 </span>

        <div>
          <span class="text-[12px] text-[#989382]"> NT$ </span>

          <span class="ml-1 text-[26px] font-semibold text-[#c86132]">
            {{ selectedPlan.price.toLocaleString() }}
          </span>
        </div>
      </div>

      <!-- 按鈕 -->
      <div class="mt-6 flex gap-3">
        <button type="button"
          class="flex-1 rounded-lg border border-[#d8cdbd] bg-white px-4 py-3 text-[13px] font-medium text-[#6f685d] transition hover:bg-[#f8f3ea]"
          @click="closePurchaseModal">
          再想一下
        </button>

        <button type="button"
          class="flex-1 rounded-lg bg-[#c86132] px-4 py-3 text-[13px] font-medium text-white transition hover:opacity-90"
          @click="confirmPurchase">
          前往付款

          <i class="fa-solid fa-arrow-right ml-2 text-[10px]"></i>
        </button>
      </div>
    </div>
  </BaseModal>
</template>
<style scoped>
/* 箭頭 + Swiper */
.plan-carousel-layout {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
}

/* Swiper */
.plans-swiper {
  flex: 1;
  min-width: 0;
  max-width: none;
  padding: 25px 0 60px;
}

/* 左右外置箭頭 */
.plan-nav-button {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 44px;
  height: 44px;
  border: 1px solid #d8cdbd;
  border-radius: 50%;
  background: #fffdf7;
  color: #c86132;
  font-size: 16px;
  cursor: pointer;
  transition: background 0.2s ease;
}

.plan-nav-button:hover {
  background: #f3e8d8;
}

@media (max-width: 640px) {
  .plan-carousel-layout {
    gap: 0;
  }

  .plan-nav-button {
    display: none;
  }

  .plans-swiper {
    padding: 20px 0 55px;
  }
}


/* 下方點點 */
.plans-swiper :deep(.swiper-pagination-bullet) {
  background: #b9ae9d;
  opacity: 1;
}

.plans-swiper :deep(.swiper-pagination-bullet-active) {
  width: 22px;
  border-radius: 9999px;
  background: #c86132;
}

/* 卡片顏色  */
/* 左右卡片 */
.plan-card {
  background: #e8dfd2;
  border-color: #d3c6b5;

  box-shadow: 0 4px 12px rgba(91, 76, 57, 0.08);

  transition:
    background-color 0.35s ease,
    border-color 0.35s ease,
    box-shadow 0.35s ease,
    opacity 0.35s ease;
}

/* 正中間卡片 */
.plans-swiper :deep(.swiper-slide-active) .plan-card {
  background: #fffaf0;
  border-color: #e3d8c5;

  box-shadow: 0 18px 40px rgba(91, 76, 62, 0.22);

  opacity: 1;
}

.plans-swiper :deep(.swiper-slide:not(.swiper-slide-active)) .plan-card {
  opacity: 0.78;
}

.plans-swiper :deep(.swiper-slide-active) .plan-card {
  opacity: 1;
}

/* 手機 */
@media (max-width: 640px) {
  .plans-swiper {
    padding: 20px 0 55px;
  }

  /* 手機不要箭頭 */
  .plans-swiper :deep(.swiper-button-prev),
  .plans-swiper :deep(.swiper-button-next) {
    display: none;
  }
}
</style>
