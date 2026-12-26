<script setup>
import { computed, onMounted, ref } from "vue";
import { getOrganizerDashboard } from "@/services/organizerDashboardService";
import {
  formatDate,
  formatDateTime,
  formatDateRange,
} from "@/utils/dateUtils";

// Dashboard API 資料
const dashboard = ref(null);
const isLoading = ref(true);
const errorMessage = ref("");


// 取得主辦方總覽資料
async function loadDashboard() {
  isLoading.value = true;
  errorMessage.value = "";

  try {
    dashboard.value = await getOrganizerDashboard();
  } catch (error) {
    console.error("取得主辦方總覽失敗：", error);
    errorMessage.value = error.message || "資料載入失敗";
  } finally {
    isLoading.value = false;
  }
}

onMounted(loadDashboard);


// 統計卡片
const marketCount = computed(
  () => dashboard.value?.marketCount ?? 0,
);

const pendingReviewMarketCount = computed(
  () => dashboard.value?.pendingReviewMarketCount ?? 0,
);

const returnedMarketCount = computed(
  () => dashboard.value?.returnedMarketCount ?? 0,
);

const pendingApplicationCount = computed(
  () => dashboard.value?.pendingApplicationCount ?? 0,
);


// 待完成攤位安排
const pendingBoothMarkets = computed(
  () => dashboard.value?.pendingBoothMarkets ?? [],
);


// 待處理報名
const pendingApplications = computed(
  () => dashboard.value?.pendingApplications ?? [],
);


// 即將到來的市集
const upcomingMarkets = computed(
  () => dashboard.value?.upcomingMarkets ?? [],
);


// 刊登額度
const listingCredit = computed(
  () =>
    dashboard.value?.listingCredit ?? {
      availableCredits: 0,
      nearestExpireCredits: 0,
      nearestExpireDate: null,
    },
);

// ======================================================
// 日期處理
// ======================================================

function startOfToday() {
  const today = new Date();

  today.setHours(0, 0, 0, 0);

  return today;
}

// 將 API 日期轉成本機日期，避免時區轉換影響日期
function parseLocalDate(dateString) {
  if (!dateString) return null;

  const [year, month, day] = dateString
    .slice(0, 10)
    .split("-")
    .map(Number);

  return new Date(year, month - 1, day);
}

// 2026-10-31T00:00:00 → 10/31
function formatShortDate(dateString) {
  if (!dateString) return "—";

  return formatDate(dateString).slice(5);
}


// ======================================================
// 距離活動還有幾天
// ======================================================

function getDaysUntil(dateString) {
  if (!dateString) return null;

  const today = startOfToday();
  const targetDate = parseLocalDate(dateString);

  return Math.ceil((targetDate - today) / (1000 * 60 * 60 * 24));
}

function getUpcomingText(dateString) {
  const days = getDaysUntil(dateString);

  if (days === null) return "";

  if (days === 0) return "今天舉辦";

  if (days === 1) return "明天舉辦";

  return `${days} 天後舉辦`;
}

// ======================================================
// 攤位安排期限
// ======================================================

function getDeadlineDays(dateString) {
  if (!dateString) return null;

  const today = startOfToday();
  const deadline = parseLocalDate(dateString);

  return Math.ceil((deadline - today) / (1000 * 60 * 60 * 24));
}

function getDeadlineText(dateString) {
  const days = getDeadlineDays(dateString);

  if (days === null) return "";

  if (days < 0) {
    return `已超過建議日期 ${Math.abs(days)} 天`;
  }

  if (days === 0) {
    return "今天是建議完成日";
  }

  if (days === 1) {
    return "距建議日期剩 1 天";
  }

  return `距建議日期剩 ${days} 天`;
}

function getDeadlineClass(dateString) {
  const days = getDeadlineDays(dateString);

  if (days === null) {
    return "bg-[#f3efe7] text-[#756f62]";
  }

  if (days <= 3) {
    return "bg-[#f8e8e2] text-[#b65f3e]";
  }

  if (days <= 7) {
    return "bg-[#fff2dc] text-[#a87928]";
  }

  return "bg-[#eef0e8] text-[#626952]";
}
</script>

<template>
  <section class="m-4 sm:m-6 max-w-7xl">
    <!--頁面標題-->
    <div>
      <div class="flex items-center gap-2 text-[12px] text-[#908878]">
        <RouterLink :to="{ name: 'organizer-dashboard' }" class="transition hover:text-[#626952] hover:no-underline">
          主辦專區
        </RouterLink>

        <span>/</span>

        <RouterLink :to="{ name: 'organizer-dashboard' }" class="transition hover:text-[#626952] hover:no-underline">
          總覽
        </RouterLink>
      </div>

      <h1 class="mt-1 text-[24px] lg:text-[28px] font-semibold text-[#3f3b34]">
        主辦總覽
      </h1>

      <p class="mt-0 text-[13px] text-[#756f62]">查看近期活動與待處理事項。</p>
    </div>

    <!-- Dashboard 載入中 -->
    <div v-if="isLoading"
      class="mt-6 rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 text-[13px] text-[#756f62]">
      正在載入主辦方總覽資料...
    </div>

    <!-- Dashboard 載入失敗 -->
    <div v-else-if="errorMessage" class="mt-6 rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5">
      <p class="text-[13px] text-[#bd6745]">
        {{ errorMessage }}
      </p>

      <button type="button" class="mt-3 rounded-md bg-[#626952] px-4 py-2 text-[12px] text-white"
        @click="loadDashboard">
        重新載入
      </button>
    </div>

    <template v-else>
      <!---統計卡片 -->
      <div class="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <!-- 我的市集 -->
        <RouterLink :to="{ name: 'organizer-markets' }"
          class="group rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 transition hover:-translate-y-0.5 hover:shadow-sm">
          <div class="flex items-start justify-between">
            <div>
              <p class="text-[17px] text-[#908878]">我的市集</p>

              <p class="mt-3 text-3xl font-semibold text-[#3f3b34]">
                {{ marketCount }}
              </p>
            </div>

            <div class="flex h-10 w-10 items-center justify-center rounded-full bg-[#eef0e8] text-[#626952]">
              <i class="fa-solid fa-store"></i>
            </div>
          </div>

          <p class="mt-4 text-[14px] text-[#908878]">
            查看全部市集
            <span class="ml-1 transition group-hover:ml-2"> → </span>
          </p>
        </RouterLink>

        <!-- 待審核市集 -->
        <RouterLink :to="{ name: 'organizer-markets' }"
          class="group rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 transition hover:-translate-y-0.5 hover:shadow-sm">
          <div class="flex items-start justify-between">
            <div>
              <p class="text-[17px] text-[#908878]">待審核市集</p>

              <p class="mt-3 text-3xl font-semibold text-[#3f3b34]">
                {{ pendingReviewMarketCount }}
              </p>
            </div>

            <div class="flex h-10 w-10 items-center justify-center rounded-full bg-[#fff6df] text-[#a47a20]">
              <i class="fa-regular fa-clock"></i>
            </div>
          </div>

          <p class="mt-4 text-[14px] text-[#908878]">等待平台審核中</p>
        </RouterLink>

        <!-- 退回修改 -->
        <RouterLink :to="{ name: 'organizer-markets' }"
          class="group rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 transition hover:-translate-y-0.5 hover:shadow-sm">
          <div class="flex items-start justify-between">
            <div>
              <p class="text-[17px] text-[#908878]">退回修改</p>

              <p class="mt-3 text-3xl font-semibold text-[#3f3b34]">
                {{ returnedMarketCount }}
              </p>
            </div>

            <div class="flex h-10 w-10 items-center justify-center rounded-full bg-[#fff0ea] text-[#bd6745]">
              <i class="fa-solid fa-rotate-left"></i>
            </div>
          </div>

          <p class="mt-4 text-[14px] text-[#908878]">需要修改後重新送審</p>
        </RouterLink>

        <!-- 待審核報名 -->
        <RouterLink :to="{ name: 'organizer-applications' }"
          class="group rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 transition hover:-translate-y-0.5 hover:shadow-sm">
          <div class="flex items-start justify-between">
            <div>
              <p class="text-[17px] text-[#908878]">待審核報名</p>

              <p class="mt-3 text-3xl font-semibold text-[#3f3b34]">
                {{ pendingApplicationCount }}
              </p>
            </div>

            <div class="flex h-10 w-10 items-center justify-center rounded-full bg-[#f7e9df] text-[#c86132]">
              <i class="fa-regular fa-rectangle-list"></i>
            </div>
          </div>

          <p class="mt-4 text-[14px] text-[#908878]">
            前往報名管理
            <span class="ml-1 transition group-hover:ml-2"> → </span>
          </p>
        </RouterLink>
      </div>

      <!-- ==================================================
             優先待辦
        =================================================== -->
      <div class="mt-6 grid gap-6 xl:grid-cols-[minmax(0,1.2fr)_minmax(320px,0.8fr)]">
        <!-- ==================================================
                 待完成攤位安排
            =================================================== -->
        <section class="min-w-0 overflow-hidden rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8]">
          <div
            class="flex flex-col gap-3 border-b border-[#e5e0d5] px-4 py-4 sm:flex-row sm:items-center sm:justify-between sm:px-5">
            <div>
              <div class="flex items-center gap-2">
                <div class="mb-3 flex h-8 w-8 items-center justify-center rounded-full bg-[#fff0ea] text-[#bd6745]">
                  <i class="fa-solid fa-location-dot text-[13px]"></i>
                </div>

                <h2 class=" text-[17px] font-semibold text-[#3f3b34]">
                  待完成攤位安排
                </h2>
              </div>

              <p class="mt-2 text-[14px] leading-5 text-[#908878]">
                建議於活動開始前三天完成攤位安排及正式公布，以利攤商提前準備。
              </p>
            </div>
          </div>

          <!-- 沒有待安排 -->
          <div v-if="pendingBoothMarkets.length === 0" class="px-5 py-12 text-center">
            <div class="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-[#eef0e8] text-[#626952]">
              <i class="fa-solid fa-check"></i>
            </div>

            <p class="mt-3 text-[14px] font-medium text-[#625c50]">
              目前沒有待完成的攤位安排
            </p>

            <p class="mt-1 text-[12px] text-[#908878]">
              需要處理的市集會顯示在這裡。
            </p>
          </div>

          <!-- 待安排市集 -->
          <div v-else class="divide-y divide-[#eee8dd]">
            <div v-for="market in pendingBoothMarkets" :key="market.marketId" class="px-4 py-5 sm:px-5">
              <!-- 市集名稱 + 緊急程度 -->
              <div class="flex flex-wrap items-start justify-between gap-3">
                <div class="min-w-0">
                  <RouterLink :to="{
                    name: 'organizer-market-detail',
                    params: {
                      id: market.marketId,
                    },
                  }" class="text-[16px] font-semibold text-[#4c473e] hover:text-[#626952]">
                    {{ market.marketName }}
                  </RouterLink>

                  <p class="mt-1 text-[13px] text-[#908878]">
                    {{ formatDateRange(market.startDate, market.endDate) }}
                  </p>
                </div>

                <span class="shrink-0 rounded-full px-2.5 py-1 text-[11px] font-semibold"
                  :class="getDeadlineClass(market.boothAssignmentDeadline)">
                  {{ getDeadlineText(market.boothAssignmentDeadline) }}
                </span>
              </div>

              <!-- 資訊 -->
              <div class="mt-3 grid gap-3 rounded-md bg-[#faf8f3] px-4 py-2 sm:grid-cols-3">
                <div>
                  <p class="text-[12px] text-[#9b9487]">建議公布日期</p>

                  <p class="mt-1 text-[14px] font-medium text-[#4f4c43]">
                    {{ formatDate(market.boothAssignmentDeadline) }}
                  </p>
                </div>

                <div>
                  <p class="text-[12px] text-[#9b9487]">已付款攤商</p>

                  <p class="mt-1 text-[14px] font-medium text-[#4f4c43]">
                    {{ market.paidVendorCount }} 家
                  </p>
                </div>

                <div>
                  <p class="text-[12px] text-[#9b9487]">已安排</p>

                  <p class="mt-1 text-[14px] font-medium text-[#4f4c43]">
                    {{ market.assignedBoothCount }}
                    /
                    {{ market.paidVendorCount }}
                  </p>
                </div>
              </div>

              <!-- 進度 -->
              <div class="mt-4">
                <div class="mb-2 flex items-center justify-between text-[11px] text-[#908878]">
                  <span>攤位安排進度</span>

                  <span>
                    {{
                      market.paidVendorCount
                        ? Math.round(
                          (market.assignedBoothCount / market.paidVendorCount) *
                          100,
                        )
                        : 0
                    }}%
                  </span>
                </div>

                <div class="h-1.5 overflow-hidden rounded-full bg-[#ebe7df]">
                  <div class="h-full rounded-full bg-[#9da58d] transition-all" :style="{
                    width: `${market.paidVendorCount
                      ? Math.min(
                        100,
                        Math.round(
                          (market.assignedBoothCount /
                            market.paidVendorCount) *
                          100,
                        ),
                      )
                      : 0
                      }%`,
                  }"></div>
                </div>
              </div>

              <!-- 按鈕 -->
              <div class="mt-4 flex justify-end">
                <RouterLink :to="{
                  name: 'organizer-booth-assignment',
                  params: {
                    marketId: market.marketId,
                  },
                }"
                  class="inline-flex min-h-9 items-center justify-center gap-2 rounded-md bg-[#626952] px-4 py-2 text-[12px] font-medium text-white transition hover:bg-[#555c48]">
                  前往安排並公布攤位

                  <i class="fa-solid fa-arrow-right text-[10px]"></i>
                </RouterLink>
              </div>
            </div>
          </div>
        </section>

        <!-- ==================================================
                 待處理報名
            =================================================== -->
        <section class="min-w-0 overflow-hidden rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8]">
          <div class="flex items-center justify-between gap-3 border-b border-[#e5e0d5] px-4 py-4 sm:px-5">
            <div>
              <h2 class="text-[17px] font-semibold text-[#3f3b34]">待處理報名</h2>

              <p class="mt-1 text-[14px] text-[#908878]">最近送出的攤商報名。</p>
            </div>

            <RouterLink :to="{ name: 'organizer-applications' }"
              class="shrink-0 text-[13px] font-medium text-[#626952] hover:underline">
              查看全部 →
            </RouterLink>
          </div>

          <!-- 無待處理 -->
          <div v-if="pendingApplications.length === 0" class="px-5 py-12 text-center">
            <div class="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-[#eef0e8] text-[#626952]">
              <i class="fa-solid fa-check"></i>
            </div>

            <p class="mt-3 text-[16px] font-medium text-[#625c50]">
              目前沒有待處理報名
            </p>

            <p class="mt-1 text-[14px] text-[#908878]">
              新的攤商報名會顯示在這裡。
            </p>
          </div>

          <!-- 報名列表 -->
          <div v-else class="divide-y divide-[#eee8dd]">
            <RouterLink v-for="application in pendingApplications" :key="application.applicationId" :to="{
              name: 'organizer-application-detail',
              params: {
                id: application.applicationId,
              },
            }" class="group block px-4 py-4 transition hover:bg-[#faf8f3] sm:px-5">
              <div class="flex items-start justify-between gap-3">
                <div class="min-w-0">
                  <div class="flex flex-wrap items-center gap-2">
                    <p class="truncate text-[14px] font-semibold text-[#4c473e]">
                      {{ application.vendorName }}
                    </p>

                    <span class="rounded-full bg-[#eef0e8] px-2 py-0.5 text-[10px] text-[#626952]">
                      {{ application.categoryName }}
                    </span>
                  </div>

                  <p class="mt-1 truncate text-[12px] text-[#756f62]">
                    {{ application.marketName }}
                  </p>

                  <p class="mt-2 text-[11px] text-[#aaa295]">
                    {{ formatDateTime(application.appliedAt) }}
                  </p>
                </div>

                <i
                  class="fa-solid fa-chevron-right mt-1 text-[11px] text-[#b0a99d] transition group-hover:translate-x-1"></i>
              </div>
            </RouterLink>
          </div>
        </section>
      </div>

      <!-- ==================================================
             即將到來的市集
        =================================================== -->
      <section class="mt-6">
        <div class="flex items-end justify-between gap-4">
          <div>
            <h2 class="text-[17px] font-semibold text-[#3f3b34]">
              即將到來的市集
            </h2>

            <p class="mt-1 text-[14px] text-[#908878]">
              查看近期即將舉辦的市集與招商狀況。
            </p>
          </div>

          <RouterLink :to="{ name: 'organizer-markets' }"
            class="shrink-0 text-[13px] font-medium text-[#626952] hover:underline">
            查看全部 →
          </RouterLink>
        </div>

        <!-- 沒有即將到來 -->
        <div v-if="upcomingMarkets.length === 0"
          class="mt-4 rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] px-5 py-10 text-center">
          <p class="text-[14px] font-medium text-[#625c50]">
            目前沒有即將到來的市集
          </p>
        </div>

        <!-- 市集卡 -->
        <div v-else class="mt-4 grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          <RouterLink v-for="market in upcomingMarkets" :key="market.marketId" :to="{
            name: 'organizer-market-detail',
            params: {
              id: market.marketId,
            },
          }"
            class="group rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-5 transition hover:-translate-y-0.5 hover:border-[#cfc8ba] hover:shadow-sm">
            <div class="flex items-start justify-between gap-3">
              <div class="min-w-0">
                <h3 class="truncate text-[16px] font-semibold text-[#4c473e]">
                  {{ market.marketName }}
                </h3>

                <p class="mt-1 text-[12px] text-[#908878]">
                  {{ market.city }}
                  {{ market.district }}
                </p>
              </div>

              <span class="shrink-0 rounded-full bg-[#eef0e8] px-2.5 py-1 text-[11px] font-medium text-[#626952]">
                {{ getUpcomingText(market.startDate) }}
              </span>
            </div>

            <!-- 日期 -->
            <div class="mt-2 flex items-center gap-2 text-[13px] text-[#625c50]">
              <i class="fa-regular fa-calendar text-[#9b9487]"></i>

              {{ formatDateRange(market.startDate, market.endDate) }}
            </div>

            <!-- 招商 -->
            <div class="mt-4 grid grid-cols-3 gap-3 border-t border-[#eee8dd] pt-4">
              <div>
                <p class="text-[12px] text-[#9b9487]">招商截止</p>

                <p class="mt-1 text-[15px] font-medium text-[#625c50]">
                  {{ formatShortDate(market.applicationEndDate) }}
                </p>
              </div>

              <div>
                <p class="text-[12px] text-[#9b9487]">已通過</p>

                <p class="mt-1 text-[15px] font-medium text-[#625c50]">
                  {{ market.approvedApplicationCount }}
                </p>
              </div>

              <div>
                <p class="text-[12px] text-[#9b9487]">招募名額</p>

                <p class="mt-1 text-[15px] font-medium text-[#625c50]">
                  {{ market.boothLimit }}
                </p>
              </div>
            </div>

            <div class="mt-2 flex items-center justify-end text-[12px] text-[#908878]">
              查看市集

              <i class="fa-solid fa-chevron-right ml-2 text-[9px] transition group-hover:translate-x-1"></i>
            </div>
          </RouterLink>
        </div>
      </section>

      <!-- ==================================================
             刊登額度
        =================================================== -->

      <!-- 刊登額度 -->
      <section class="mt-6 rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-5">
        <!-- 標題與管理按鈕 -->
        <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div class="flex items-center gap-3">
            <div class="flex h-11 w-11 shrink-0 items-center justify-center rounded-lg bg-[#f7e9df] text-[#c86132]">
              <i class="fa-solid fa-ticket text-[17px]"></i>
            </div>

            <div>
              <h2 class="text-[17px] font-semibold text-[#3f3b34]">
                刊登額度
              </h2>

              <p class="mt-1 text-[12px] text-[#908878]">
                掌握可用次數與額度效期
              </p>
            </div>
          </div>

          <RouterLink :to="{ name: 'organizer-plans' }"
            class="inline-flex min-h-10 items-center justify-center gap-2 self-start rounded-md border border-[#cfc8ba] bg-white px-4 py-2 text-[12px] font-medium text-[#625c50] transition hover:border-[#9da58d] hover:bg-[#faf8f3] sm:self-auto">
            前往刊登管理
            <i class="fa-solid fa-arrow-right text-[11px]"></i>
          </RouterLink>
        </div>

        <!-- 額度資訊 -->
        <div class="mt-5 grid gap-3 sm:grid-cols-2">
          <!-- 目前可用額度 -->
          <div class="rounded-lg bg-[#f5f5ef] p-4 sm:p-5">
            <div class="flex items-center gap-2">
              <i class="mb-3 fa-regular fa-circle-check text-[14px] text-[#626952]"></i>

              <p class="text-[14px] font-medium text-[#756f62]">
                目前可用額度
              </p>
            </div>

            <div class="mt-3 flex items-baseline gap-2">
              <span class="text-[32px] font-semibold leading-none text-[#626952]">
                {{ listingCredit.availableCredits }}
              </span>

              <span class="text-[13px] text-[#756f62]">次</span>
            </div>

            <p class="mt-3 text-[11px] text-[#908878]">
              可用於刊登新的市集
            </p>
          </div>

          <!-- 最近到期額度 -->
          <div class="rounded-lg bg-[#fcf5ed] p-4 sm:p-5">
            <div class="flex items-center gap-2">
              <i class="mb-3 fa-regular fa-calendar text-[14px] text-[#c86132]"></i>

              <p class="text-[14px] font-medium text-[#756f62]">
                最近到期額度
              </p>
            </div>

            <template v-if="listingCredit.nearestExpireCredits > 0">
              <div class="mt-3 flex items-baseline gap-2">
                <span class="text-[32px] font-semibold leading-none text-[#c86132]">
                  {{ listingCredit.nearestExpireCredits }}
                </span>

                <span class="text-[13px] text-[#756f62]">次</span>
              </div>

              <p class="mt-3 text-[11px] text-[#908878]">
                到期日期：
                <span class="font-medium text-[#625c50]">
                  {{ formatDate(listingCredit.nearestExpireDate) }}
                </span>
              </p>
            </template>

            <template v-else>
              <div class="mt-3 text-[18px] font-medium text-[#756f62]">
                無即將到期額度
              </div>

              <p class="mt-3 text-[11px] text-[#908878]">
                目前沒有可顯示的額度到期資訊
              </p>
            </template>
          </div>
        </div>
      </section>


      <!-- ==================================================
             快速管理
        =================================================== -->
      <section class="mt-6 rounded-[8px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-5">
        <div class="border-b border-[#e2dacd] pb-3">
          <h2 class="text-[16px] font-semibold text-[#3f3b34]">快速管理</h2>

          <p class="mt-1 text-[12px] text-[#908878]">快速前往常用的主辦功能。</p>
        </div>

        <div class="mt-4 grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
          <!-- 我的市集 -->
          <RouterLink :to="{ name: 'organizer-markets' }"
            class="group flex items-center gap-4 rounded-md border border-[#e5e0d5] bg-white p-4 transition hover:border-[#b9b7a5] hover:bg-[#faf8f3]">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#eef0e8] text-[#626952]">
              <i class="fa-solid fa-store"></i>
            </div>

            <div class="min-w-0">
              <p class="text-[14px] font-medium text-[#4c473e]">我的市集</p>

              <p class="mt-0.5 text-[11px] text-[#908878]">查看與管理市集</p>
            </div>

            <i
              class="fa-solid fa-chevron-right ml-auto text-[10px] text-[#b0a99d] transition group-hover:translate-x-1"></i>
          </RouterLink>

          <!-- 報名管理 -->
          <RouterLink :to="{ name: 'organizer-applications' }"
            class="group flex items-center gap-4 rounded-md border border-[#e5e0d5] bg-white p-4 transition hover:border-[#b9b7a5] hover:bg-[#faf8f3]">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#f7e9df] text-[#c86132]">
              <i class="fa-regular fa-rectangle-list"></i>
            </div>

            <div class="min-w-0">
              <p class="text-[14px] font-medium text-[#4c473e]">報名管理</p>

              <p class="mt-0.5 text-[11px] text-[#908878]">處理審核與攤位安排</p>
            </div>

            <i
              class="fa-solid fa-chevron-right ml-auto text-[10px] text-[#b0a99d] transition group-hover:translate-x-1"></i>
          </RouterLink>

          <!-- 刊登管理 -->
          <RouterLink :to="{ name: 'organizer-plans' }"
            class="group flex items-center gap-4 rounded-md border border-[#e5e0d5] bg-white p-4 transition hover:border-[#b9b7a5] hover:bg-[#faf8f3]">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#f3efe7] text-[#8a6c50]">
              <i class="fa-solid fa-ticket"></i>
            </div>

            <div class="min-w-0">
              <p class="text-[14px] font-medium text-[#4c473e]">刊登管理</p>

              <p class="mt-0.5 text-[11px] text-[#908878]">查看額度與方案</p>
            </div>

            <i
              class="fa-solid fa-chevron-right ml-auto text-[10px] text-[#b0a99d] transition group-hover:translate-x-1"></i>
          </RouterLink>

          <!-- 建立市集 -->
          <RouterLink :to="{ name: 'organizer-markets-create' }"
            class="group flex items-center gap-4 rounded-md border border-[#e5e0d5] bg-white p-4 transition hover:border-[#b9b7a5] hover:bg-[#faf8f3]">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#f3efe7] text-[#756f62]">
              <i class="fa-solid fa-plus"></i>
            </div>

            <div class="min-w-0">
              <p class="text-[14px] font-medium text-[#4c473e]">建立市集</p>

              <p class="mt-0.5 text-[11px] text-[#908878]">建立新的市集活動</p>
            </div>

            <i
              class="fa-solid fa-chevron-right ml-auto text-[10px] text-[#b0a99d] transition group-hover:translate-x-1"></i>
          </RouterLink>
        </div>
      </section>
    </template>
  </section>
</template>
