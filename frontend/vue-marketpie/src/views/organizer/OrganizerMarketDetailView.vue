<script setup>
import { computed, ref, onMounted } from "vue";
import { useRoute, useRouter } from "vue-router";
import {
  getOrganizerMarketById,
  unpublishMarket,
  republishMarket,
} from "@/services/organizerMarketService";
import { getCategories } from "@/services/categoryService";
import BaseModal from "@/components/BaseModal.vue";
import {
  formatDate,
  formatDateTime,
  formatDateRange,
} from "@/utils/dateUtils";

const route = useRoute();
const router = useRouter();

function goChangeRequest() {
  router.push({
    name: "customer-service",
    query: { category: 4 },   // 4 = 修改申請
  });
}

const marketId = Number(route.params.id);

const imageDialog = ref(null);
const previewImage = ref({ src: "", alt: "" });
const isImageZoomed = ref(false);

function openImage(src, alt) {
  previewImage.value = { src, alt };
  isImageZoomed.value = false;
  imageDialog.value.showModal();
}

function closeImage() {
  imageDialog.value.close();
}

const showChangeRequestModal = ref(false);
const showChangeRequestSuccessModal = ref(false);

const changeRequestContent = ref("");
const changeRequestError = ref("");

function openChangeRequestModal() {
  changeRequestContent.value = "";
  changeRequestError.value = "";
  showChangeRequestModal.value = true;
}

function closeChangeRequestModal() {
  showChangeRequestModal.value = false;
  changeRequestError.value = "";
}

function submitChangeRequest() {
  const content = changeRequestContent.value.trim();

  if (!content) {
    changeRequestError.value = "請填寫希望修改的內容";
    return;
  }

  console.log("提出市集修改申請", {
    marketId: market.value.marketId,
    requestContent: content,
  });

  // 之後在這裡呼叫修改申請 API

  showChangeRequestModal.value = false;
  showChangeRequestSuccessModal.value = true;
}

const market = ref(null);
// 所有招募類別
const categories = ref([]);
async function loadCategories() {
  try {
    categories.value = await getCategories();
  } catch (error) {
    console.error("招募類別載入失敗", error);
    categories.value = [];
  }
}

// 取得這場市集的招募類別
const marketCategories = computed(() => {
  const ids = market.value?.categoryIds ?? [];

  return categories.value.filter(category =>
    ids.includes(category.categoryId)
  );
});

const isLoading = ref(false);
const loadError = ref("");

async function loadMarket() {
  isLoading.value = true;
  loadError.value = "";

  try {
    market.value = await getOrganizerMarketById(marketId);

    if (market.value.reviewStatus === 0) {
      router.replace({
        name: "organizer-market-edit",
        params: { id: marketId },
      });
    }
  } catch (error) {
    console.error("取得市集詳情失敗：", error);
    loadError.value = "無法取得市集資料，請稍後重試";
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadMarket();
  loadCategories();
});

// 從 API 取得真實攤位資料（包含攤商分配狀態）
const booths = computed(() => {
  return Array.isArray(market.value?.booths)
    ? market.value.booths
    : [];
});

// 尚未開始安排攤位，才允許修改攤位配置
const canEditBoothConfig = computed(() => {
  return (
    market.value != null &&
    market.value.reviewStatus !== 4 &&
    market.value.boothAssignmentStartedAt === null
  );
});


const reviewStatusMap = {
  0: "草稿",
  1: "待審核",
  2: "退回修改",
  3: "審核通過",
  4: "審核不通過",
};

const statusMap = {
  0: "尚未上架",
  1: "已上架",
  2: "已下架",
  3: "已過期",
  4: "強制下架",
};

const statusClassMap = {
  0: "bg-[#f0efe6] text-[#8c8777]",
  1: "bg-[#edf1e7] text-[#626952]",
  2: "bg-[#eee9e2] text-[#756b60]",
  3: "bg-[#f2f1ed] text-[#99958b]",
  4: "bg-[#f8e7e3] text-[#a94f3d]",
};

// 審核通過後才顯示市集上架狀態
const showMarketStatus = computed(() => {
  return market.value?.reviewStatus === 3;
});

// 可編輯：草稿(但根本不會看到detail 直接進edit)、退回修改
const canEdit = computed(() => {
  return (
    market.value.reviewStatus === 2
  );
});

// 假上架 / 下架，之後換 API
// function publishMarket() {
//     market.value.status = 1;
// }
// function unpublishMarket() {
//     market.value.status = 2;
// }

// 上下架確認視窗
const showStatusModal = ref(false);

// "unpublish" 或 "republish"
const statusAction = ref("");

const isStatusSubmitting = ref(false);
const statusError = ref("");

const statusActionTitle = computed(() =>
  statusAction.value === "unpublish"
    ? "確定下架市集？"
    : "確定重新上架市集？"
);

function openStatusModal(action) {
  if (!market.value) return;

  if (market.value.reviewStatus !== 3) return;

  if (action === "unpublish" && market.value.status !== 1) return;

  if (action === "republish") {
    if (market.value.status !== 2) return;

    if (!market.value.endDate ||
      market.value.endDate.slice(0, 10) < new Date().toLocaleDateString("sv-SE")) {
      return;
    }
  }

  statusAction.value = action;
  statusError.value = "";
  showStatusModal.value = true;
}

function closeStatusModal() {
  if (isStatusSubmitting.value) return;

  showStatusModal.value = false;
  statusAction.value = "";
  statusError.value = "";
}

async function confirmStatusChange() {
  if (!market.value || isStatusSubmitting.value) return;

  isStatusSubmitting.value = true;
  statusError.value = "";

  try {
    if (statusAction.value === "unpublish") {
      await unpublishMarket(marketId);
    } else if (statusAction.value === "republish") {
      await republishMarket(marketId);
    } else {
      return;
    }

    await loadMarket();

    isStatusSubmitting.value = false;
    closeStatusModal();
  } catch (error) {
    console.error("變更市集狀態失敗：", error);
    statusError.value =
      error?.message || "操作失敗，請稍後重試";
  } finally {
    isStatusSubmitting.value = false;
  }
}
</script>

<template>
  <section class="@container m-4 sm:m-6 [&_p]:mb-0 [&_h1]:mb-0 [&_h2]:mb-0">
    <div v-if="isLoading" class="py-12 text-center text-[#756f62]">
      正在載入市集資料...
    </div>

    <div v-else-if="loadError" class="py-12 text-center">
      <p class="text-[#b65d45]">{{ loadError }}</p>
      <button type="button" class="mt-4 rounded-md bg-[#626952] px-4 py-2 text-white" @click="loadMarket">
        重新載入
      </button>
    </div>

    <!-- API 載入成功，才顯示市集詳細內容 -->
    <template v-else-if="market">

      <!-- 返回 -->
      <RouterLink :to="{ name: 'organizer-markets' }" class="text-[15px] text-[#756f62] hover:text-[var(--orange)]">
        ← 返回我的市集
      </RouterLink>

      <!-- 麵包屑 -->
      <!-- <div class="flex items-center gap-2 text-[12px] text-[#908878]">
            <RouterLink :to="{ name: 'organizer-dashboard' }"
                class="no-underline transition hover:text-[#626952] hover:no-underline">
                主辦專區
            </RouterLink>

            <span>/</span>

            <RouterLink :to="{ name: 'organizer-markets' }"
                class="no-underline transition hover:text-[#626952] hover:no-underline">
                我的市集
            </RouterLink>

            <span>/</span>

            <RouterLink :to="{
                name: 'organizer-market-detail',
                params: { id: market.marketId }
            }" class="no-underline transition hover:text-[#626952] hover:no-underline">
                市集詳情
            </RouterLink>
        </div> -->

      <!-- 標題 -->
      <div class="mt-5 flex flex-wrap items-start justify-between gap-4">
        <div>
          <p class="text-[14px] text-[#908878]">
            {{ market.marketNo }}
          </p>

          <h1 class="mt-1 text-2xl lg:text-[28px] font-semibold">
            {{ market.marketName }}
          </h1>

          <!-- 狀態 -->
          <div class="mt-3 flex flex-wrap gap-2">
            <span class="rounded-full bg-[#f3e8d8] px-2.5 py-1
                   text-[13px] text-[#8b684d]">
              {{ reviewStatusMap[market.reviewStatus] }}
            </span>

            <span v-if="showMarketStatus" class="rounded-full px-2.5 py-1 text-[13px]"
              :class="statusClassMap[market.status]">
              {{ statusMap[market.status] }}
            </span>
          </div>
        </div>

        <!-- 主要操作 -->
        <div
          class="lg:mt-10 grid w-full grid-cols-1 gap-2 @min-[600px]:flex @min-[600px]:w-auto @min-[600px]:flex-wrap [&>*]:inline-flex [&>*]:min-h-11 [&>*]:items-center [&>*]:justify-center [&>*]:text-center">

          <RouterLink v-if="market.reviewStatus === 3 && market.status === 1" :to="{
            name: 'market',
            params: { id: market.marketId }
          }" target="_blank" class="rounded-md border border-[#d8d0be]
                 bg-[#fffdf8] px-4 py-2
                 text-[15px] text-[#625d53]">
            查看公開頁面 ↗
          </RouterLink>

          <RouterLink v-if="canEdit" :to="{
            name: 'organizer-market-edit',
            params: { id: market.marketId }
          }" class="rounded-md border border-[#d8d0be]
                 bg-[var(--orange)] px-4 py-2
                 text-[15px] text-white">
            修改市集
          </RouterLink>

          <RouterLink v-if="canEditBoothConfig" :to="{
            name: 'organizer-market-edit',
            params: { id: market.marketId },
            query: { tab: 'booth' }
          }" class="rounded-md border border-[#d8d0be]
           bg-[#fffdf8] px-4 py-2
           text-[15px] text-[#625d53]">
            設定攤位配置
          </RouterLink>

          <RouterLink v-if="market.reviewStatus === 3" :to="{
            name: 'organizer-applications',
            query: { marketId: market.marketId }
          }" class="rounded-md border border-[#d8d0be]
           bg-[#fffdf8] px-4 py-2
           text-[15px] text-[#625d53]">
            報名管理
          </RouterLink>

          <button v-if="market.reviewStatus === 3" type="button"
            class="rounded-md border border- [#d8d0be] bg-[#fffdf8] px-4 py-2 text-[15px] text-[#625d53]"
            @click="goChangeRequest">
            提出修改申請
          </button>

          <button v-if="
            market.reviewStatus === 3 &&
            market.status === 2
          " type="button" class="rounded-md bg-[var(--orange)] px-4 py-2
                 text-[15px] font-medium text-white" @click="openStatusModal('republish')">
            {{ "重新上架" }}
          </button>

          <button v-if="market.reviewStatus === 3 && market.status === 1" type="button" class="rounded-md border border-[#d8d0be]
                 bg-[#fffdf8] px-4 py-2
                 text-[15px] text-[#756f62]" @click="openStatusModal('unpublish')">
            下架市集
          </button>

        </div>
      </div>

      <!-- 市集主要資料 -->
      <div class="mt-6 grid gap-6 rounded-[7px]
             border border-[#e5e0d5] bg-[#fffdf8]
             p-4 sm:p-6 @min-[900px]:grid-cols-[260px_minmax(0,1fr)]">

        <!-- 海報 -->
        <div class="mx-auto w-full max-w-80">
          <button type="button" class="block w-full max-w-full cursor-zoom-in p-0"
            :aria-label="`放大 ${market.marketName} 市集海報`"
            @click="openImage(market.posterUrl || '/test-images/market-poster-placeholder.png', `${market.marketName} 市集海報`)">
            <img :src="market.posterUrl ||
              '/test-images/market-poster-placeholder.png'
              " :alt="`${market.marketName} 市集海報`" class="block aspect-[3/4] w-full rounded-[7px] object-contain" />
          </button>
        </div>

        <!-- 資料 -->
        <div class="@container min-w-0">

          <h2 class="text-xl font-semibold">
            基本資料
          </h2>

          <div
            class="mt-5 grid gap-x-8 gap-y-5 @min-[600px]:grid-cols-2 [&>div]:min-w-0 [&>div]:[overflow-wrap:anywhere]">
            <div>
              <p class="text-[14px] text-[#908878]">
                市集名稱
              </p>

              <p class="mt-1 text-[16px]">
                {{ market.marketName }}
              </p>
            </div>

            <div>
              <p class="text-[14px] text-[#908878]">聯絡信箱</p>
              <p class="mt-1 break-all text-[16px]">
                {{ market.contactEmail }}
              </p>
            </div>

          </div>

          <!-- 市集介紹 -->
          <div class="mt-6 border-t border-[#eeeadf] pt-5">
            <p class="text-[14px] text-[#908878]">
              市集介紹
            </p>

            <p class="mt-2 whitespace-pre-line text-[16px] leading-7">
              {{ market.description }}
            </p>
          </div>

        </div>
      </div>

      <!-- 活動資訊 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5]
         bg-[#fffdf8] p-4 sm:p-6">
        <h2 class="text-xl font-semibold">
          活動資訊
        </h2>

        <div
          class="mt-5 grid gap-x-8 gap-y-5 @min-[600px]:grid-cols-2 [&>div]:min-w-0 [&>div]:[overflow-wrap:anywhere]">

          <div>
            <p class="text-[14px] text-[#908878]">活動日期</p>
            <p class="mt-1 text-[16px]">
              {{ formatDateRange(market.startDate, market.endDate) }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">活動地點</p>
            <p class="mt-1 text-[16px]">
              {{ market.city }} {{ market.district }}
            </p>
          </div>

          <div class="@min-[600px]:col-span-2">
            <p class="text-[14px] text-[#908878]">詳細地址</p>
            <p class="mt-1 text-[16px]">
              {{ market.address }}
            </p>
          </div>

        </div>

        <div class="mt-5 border-t border-[#eeeadf] pt-5">
          <p class="text-[14px] text-[#908878]">
            每日活動時間
          </p>

          <div class="mt-2 space-y-2">
            <div v-for="schedule in market.schedules" :key="schedule.scheduleDate"
              class="flex flex-wrap gap-x-6 gap-y-1 text-[16px]">
              <span>{{ schedule.scheduleDate }}</span>

              <span>
                {{ schedule.startTime }} ～ {{ schedule.endTime }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- 招募資訊 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5]
         bg-[#fffdf8] p-4 sm:p-6">
        <h2 class="text-xl font-semibold">
          招募與攤位資訊
        </h2>

        <div
          class="mt-5 grid gap-x-8 gap-y-5 @min-[600px]:grid-cols-2 [&>div]:min-w-0 [&>div]:[overflow-wrap:anywhere]">

          <div class="@min-[600px]:col-span-2">
            <p class="text-[14px] text-[#908878]">招募類別</p>

            <div class="mt-2 flex flex-wrap gap-2">
              <span v-for="category in marketCategories" :key="category.categoryId" class="rounded-full bg-[#f3e8d8] px-2.5 py-1
                 text-[14px] text-[#8b684d]">
                {{ category.categoryName }}
              </span>
            </div>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">招募日期</p>
            <p class="mt-1 text-[16px]">
              {{ formatDateRange(market.applicationStartDate, market.applicationEndDate) }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">攤位費</p>
            <p class="mt-1 text-[16px]">
              NT$ {{ market.boothFee }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">攤位名額</p>
            <p class="mt-1 text-[16px]">
              {{ market.boothLimit }} 攤
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">攤位大小</p>
            <p class="mt-1 text-[16px]">
              {{ market.boothWidth }} × {{ market.boothDepth }} 公尺
            </p>
          </div>

          <div class="@min-[600px]:col-span-2">
            <p class="text-[14px] text-[#908878]">招募條件</p>
            <p class="mt-2 whitespace-pre-line text-[16px] leading-7">
              {{ market.recruitmentRequirements }}
            </p>
          </div>

        </div>
      </div>

      <!-- 攤位配置 -->
      <div id="booth-section" class="mt-6 rounded-[7px]
           border border-[#e5e0d5]
           bg-[#fffdf8] p-4 sm:p-6">
        <div class="flex flex-wrap items-center justify-between gap-3">
          <h2 class="text-xl font-semibold">
            攤位配置
          </h2>

          <!-- 尚未開始安排 -->
          <span v-if="canEditBoothConfig" class="text-[14px] text-[#908878]">
            共 {{ booths.length }} 個攤位
          </span>

          <!-- 已開始安排，但尚未公布 -->
          <span v-else-if="market.boothAssignmentStartedAt &&
            !market.boothAssignmentPublishedAt" class="text-[14px] text-[#908878]">
            攤位安排中，尚未公布
          </span>

          <!-- 已正式公布 -->
          <span v-else-if="market.boothAssignmentPublishedAt" class="text-[14px] text-[#908878]">
            攤位安排已於
            {{ formatDateTime(market.boothAssignmentPublishedAt) }}
            公布
          </span>
        </div>

        <!-- 配置圖 -->
        <div class="mt-5">
          <div class="flex flex-wrap items-center justify-between gap-3">
            <p class="text-[14px] text-[#908878]">
              攤位配置圖
            </p>

            <RouterLink v-if="canEditBoothConfig" :to="{
              name: 'organizer-market-edit',
              params: { id: market.marketId },
              query: { tab: 'booth' }
            }" class="inline-flex min-h-10 items-center justify-center
                   rounded-md border border-[#d8d0be]
                   bg-[#fffdf8] px-4 py-2
                   text-[14px] text-[#625d53]
                   transition hover:bg-[#f7f4ed]">
              更改攤位配置
            </RouterLink>
          </div>

          <div v-if="market.boothLayoutUrl" class="mt-3">
            <button type="button" class="mx-auto block max-w-full cursor-zoom-in p-0" aria-label="放大市集攤位配置圖" @click="
              openImage(
                market.boothLayoutUrl,
                '市集攤位配置圖'
              )
              ">
              <img :src="market.boothLayoutUrl" alt="市集攤位配置圖" class="block max-h-[500px] max-w-full
                           rounded-[7px]
                           border border-[#e5e0d5]
                           object-contain" />
            </button>
          </div>

          <p v-else class="mt-3 text-[15px] text-[#908878]">
            尚未上傳攤位配置圖
          </p>
        </div>

        <!-- <div v-if="booths.every(b => !b.vendorApplicationId)" class="mt-4 rounded-md bg-[#f7f4ed] px-4 py-3">
          <p class="text-[14px] text-[#756f62]">
            攤位尚未安排
          </p>
        </div> -->

        <!-- 攤位編號 -->
        <div class="mt-6 border-t border-[#eeeadf] pt-5">
          <div class="flex flex-wrap items-center justify-between gap-3">
            <p class="text-[14px] text-[#908878]">
              攤位編號
            </p>

            <!-- <div class="flex gap-4 text-[13px] text-[#756f62]">
              <span>
                已安排
                {{booths.filter(b => b.vendorApplicationId).length}}
              </span>

              <span>
                閒置攤位
                {{booths.filter(b => !b.vendorApplicationId).length}}
              </span>
            </div> -->
          </div>

          <div v-if="booths.length" class="mt-3 flex flex-wrap gap-2">
            <div v-for="booth in booths" :key="booth.marketBoothId"
              class="min-w-[90px] rounded-md border px-3 py-2 text-center transition" :class="booth.vendorApplicationId
                ? 'cursor-pointer border-[#e6d5aa] bg-[#fff7df] hover:border-[#d2b66f] hover:shadow-sm'
                : 'border-[#d8d0be] bg-white'
                ">
              <p class="text-[15px] font-medium">
                {{ booth.boothNumber }}
              </p>

              <!-- 攤位分配狀態 -->
              <p v-if="!booth.vendorApplicationId" class="mt-1 text-[12px]" :class="booth.vendorApplicationId
                ? 'text-[#9a7535]'
                : 'text-[#908878]'">
                {{ booth.vendorApplicationId ? "已安排" : "待安排" }}
              </p>

              <!-- 已分配的攤商名稱 -->
              <!-- 已分配的攤商名稱：點擊查看報名詳細資料 -->
              <RouterLink v-if="booth.vendorApplicationId" :to="{
                name: 'organizer-application-detail',
                params: { id: booth.vendorApplicationId }
              }"
                class="mt-1 block max-w-[130px] break-words text-[12px] font-medium text-[#75603c] underline-offset-2 hover:text-[#9a7535] hover:no-underline"
                @click.stop>
                {{ booth.vendorName || "查看報名資料" }}
              </RouterLink>
            </div>
          </div>

          <p v-else class="mt-3 text-[15px] text-[#908878]">
            尚未建立攤位編號
          </p>
        </div>

      </div>


      <!-- 審核資訊 -->
      <div v-if="market.reviewStatus !== 0" class="mt-6 rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-6">
        <h2 class="text-xl font-semibold">
          審核資訊
        </h2>

        <div class="mt-5 grid gap-x-8 gap-y-5
                @min-[600px]:grid-cols-2
                @min-[900px]:grid-cols-3">

          <!-- 審核狀態 -->
          <div>
            <p class="text-[14px] text-[#908878]">
              審核狀態
            </p>
            <p class="mt-1 text-[16px]">
              {{ reviewStatusMap[market.reviewStatus] }}
            </p>
          </div>

          <!-- 送審時間 -->
          <div>
            <p class="text-[14px] text-[#908878]">
              送審時間
            </p>
            <p class="mt-1 text-[16px]">
              {{ market.submittedTime
                ? formatDateTime(market.submittedTime)
                : "尚無送審時間紀錄" }}
            </p>
          </div>

          <!-- 審核時間 -->
          <div>
            <p class="text-[14px] text-[#908878]">
              審核時間
            </p>
            <p class="mt-1 text-[16px]">
              {{ market.reviewedTime
                ? formatDateTime(market.reviewedTime)
                : "尚未審核" }}
            </p>
          </div>
          <!-- 補件截止時間：只有退回修改時顯示 -->
          <div v-if="market.reviewStatus === 2">
            <p class="text-[14px] text-[#908878]">
              補件截止時間
            </p>

            <p class="mt-1 text-[16px] font-medium text-[#b65d45]">
              {{
                market.correctionDeadline
                  ? formatDateTime(market.correctionDeadline)
                  : "尚未設定補件截止時間"
              }}
            </p>
          </div>

        </div>

        <!-- 平台審核意見 -->
        <div v-if="[2, 3, 4].includes(market.reviewStatus)" class="mt-5 border-t border-[#eeeadf] pt-5">
          <p class="text-[14px] text-[#908878]">
            平台審核意見
          </p>
          <p class="mt-2 whitespace-pre-line text-[16px] leading-7">
            {{ market.reviewNote || "平台未提供審核意見。" }}
          </p>
        </div>
      </div>

      <!-- 系統資訊 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5]
         bg-[#fffdf8] p-4 sm:p-6">
        <h2 class="text-xl font-semibold">
          系統資訊
        </h2>

        <div
          class="mt-5 grid gap-x-8 gap-y-5 @min-[600px]:grid-cols-2 @min-[900px]:grid-cols-3 [&>div]:min-w-0 [&>div]:[overflow-wrap:anywhere]">

          <div>
            <p class="text-[14px] text-[#908878]">
              市集編號
            </p>
            <p class="mt-1 text-[16px]">
              {{ market.marketNo }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">
              建立時間
            </p>
            <p class="mt-1 text-[16px]">
              {{ formatDateTime(market.createdTime) }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#908878]">
              最後更新時間
            </p>
            <p class="mt-1 text-[16px]">
              {{ market.updatedTime
                ? formatDateTime(market.updatedTime)
                : "尚無更新紀錄" }}
            </p>
          </div>




        </div>
      </div>


      <dialog ref="imageDialog"
        class="w-[min(1200px,calc(100vw_-_32px))] max-w-[calc(100vw_-_32px)] max-h-[90dvh] rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 text-ink open:flex open:flex-col open:gap-4 backdrop:bg-black/65"
        aria-labelledby="market-image-title" @click.self="closeImage">
        <div class="flex shrink-0 flex-wrap items-center gap-2">
          <h2 id="market-image-title" class="flex-[1_0_100%] text-xl">{{ previewImage.alt }}</h2>
          <button type="button"
            class="inline-flex min-h-11 items-center justify-center rounded-md border border-[#d8d0be] px-3 py-2 text-[15px]"
            :aria-pressed="isImageZoomed" @click="isImageZoomed = !isImageZoomed">
            {{ isImageZoomed ? '符合視窗' : '放大圖片' }}
          </button>
          <a class="inline-flex min-h-11 items-center justify-center rounded-md border border-[#d8d0be] px-3 py-2 text-[15px]"
            :href="previewImage.src" target="_blank" rel="noopener noreferrer">開啟原圖 ↗</a>
          <button type="button"
            class="inline-flex min-h-11 items-center justify-center rounded-md border border-[#d8d0be] px-3 py-2 text-[15px]"
            autofocus @click="closeImage">關閉</button>
        </div>
        <div class="min-h-0 overflow-auto overscroll-contain">
          <img :src="previewImage.src || undefined" :alt="previewImage.alt" class="block object-contain"
            :class="isImageZoomed ? 'w-[200%] max-w-none max-h-none' : 'w-full max-h-[65dvh]'" />
        </div>
      </dialog>

    </template>
  </section>
  <BaseModal :show="showChangeRequestModal" @close="closeChangeRequestModal">
    <div class="p-6">
      <h2 class="text-lg font-semibold">
        提出修改申請
      </h2>

      <p class="mt-2 text-[13px] leading-6 text-[#756f62]">
        此市集已通過平台審核，如需修改市集資料，
        請說明需要調整的內容，平台人員將協助處理。
      </p>

      <div class="mt-5">
        <label for="changeRequestContent" class="text-[13px] font-medium">
          修改內容
          <span class="text-red-500">*</span>
        </label>

        <textarea id="changeRequestContent" v-model="changeRequestContent" rows="5"
          placeholder="例如：活動地址需修改為高雄市鹽埕區大勇路 2 號。"
          class="mt-2 w-full resize-none rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"></textarea>

        <p v-if="changeRequestError" class="mt-1 text-[12px] text-red-600">
          {{ changeRequestError }}
        </p>
      </div>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]"
          @click="closeChangeRequestModal">
          取消
        </button>

        <button type="button" class="rounded-md bg-[var(--orange)] px-4 py-2 text-[13px] text-white"
          @click="submitChangeRequest">
          送出申請
        </button>
      </div>
    </div>
  </BaseModal>

  <BaseModal :show="showChangeRequestSuccessModal" @close="showChangeRequestSuccessModal = false">
    <div class="p-6">
      <h2 class="text-lg font-semibold">修改申請已送出</h2>

      <p class="mt-2 text-[13px] leading-6 text-[#756f62]">
        平台人員將查看你的修改需求並協助處理， 請留意後續處理結果。
      </p>

      <div class="mt-6 flex justify-end">
        <button type="button" class="rounded-md bg-[var(--orange)]
                       px-4 py-2 text-[13px] text-white" @click="showChangeRequestSuccessModal = false">
          我知道了
        </button>
      </div>
    </div>
  </BaseModal>

  <BaseModal :show="showStatusModal" @close="closeStatusModal">
    <div class="p-6">
      <h2 class="text-[22px] font-semibold text-[#403e37]">
        {{ statusActionTitle }}
      </h2>

      <p class="mt-3 text-[14px] leading-7 text-[#756f62]">
        市集「{{ market?.marketName }}」
        <template v-if="statusAction === 'unpublish'">
          下架後將不再公開顯示，市集資料仍會保留。
          若活動尚未過期，之後可重新上架。
        </template>

        <template v-else>
          重新上架後，市集將恢復公開顯示，
          不需要重新經過平台審核。
        </template>
      </p>

      <p v-if="statusError" class="mt-3 text-[13px] text-[#b65d45]">
        {{ statusError }}
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" :disabled="isStatusSubmitting" class="rounded-md border border-[#d8cdbd]
                       bg-white px-5 py-2.5 text-[14px]
                       text-[#625c50] disabled:opacity-50" @click="closeStatusModal">
          取消
        </button>

        <button type="button" :disabled="isStatusSubmitting" class="rounded-md px-5 py-2.5
                       text-[14px] font-medium text-white
                       disabled:opacity-50" :class="statusAction === 'unpublish'
                        ? 'bg-[#b65d45]'
                        : 'bg-[#626952]'
                        " @click="confirmStatusChange">
          {{
            isStatusSubmitting
              ? "處理中..."
              : statusAction === "unpublish"
                ? "確認下架"
                : "確認重新上架"
          }}
        </button>
      </div>
    </div>
  </BaseModal>

</template>
