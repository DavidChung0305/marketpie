<script setup>
import { ref, computed, watch, onMounted } from "vue";
import {
  getOrganizerMarkets,
  deleteMarketDraft,
} from "@/services/organizerMarketService";
import OrganizerMarketCard from "@/components/OrganizerMarketCard.vue";
import BaseModal from "@/components/BaseModal.vue";

// 審核狀態篩選
const selectedReviewStatus = ref("");

const reviewStatusOptions = [
  { label: "全部", value: "" },
  { label: "待審核", value: 1 },
  { label: "退回修改", value: 2 },
  { label: "審核通過", value: 3 },
  { label: "審核不通過", value: 4 },
];

const selectedMarketStatus = ref("");
// 市集管理分頁
const currentPage = ref(1);
const pageSize = 8;

const marketStatusOptions = [
  { label: "全部狀態", value: "" },
  // { label: "尚未上架", value: 0 },
  { label: "已上架", value: 1 },
  { label: "已下架", value: 2 },
  { label: "已過期", value: 3 },
  { label: "強制下架", value: 4 },
];

//假資料 市集
// const markets = ref([
//   {
//     marketId: 1,
//     marketNo: "MKT20260001",
//     marketName: "秋日散步市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-10-10",
//     endDate: "2026-10-11",

//     city: "高雄市",
//     district: "鹽埕區",

//     status: 1,        // 已上架
//     reviewStatus: 3,  // 審核通過

//     boothFee: 800,
//     boothLimit: 30,

//     applicationStartDate: "2026-09-01",
//     applicationEndDate: "2026-10-05",
//   },
//   {
//     marketId: 2,
//     marketNo: "MKT20260002",
//     marketName: "週末生活節",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-11-02",
//     endDate: "2026-11-03",

//     city: "臺南市",
//     district: "中西區",

//     status: 0,
//     reviewStatus: 1,

//     boothFee: 1000,
//     boothLimit: 40,

//     applicationStartDate: "2026-10-01",
//     applicationEndDate: "2026-10-25",
//   },
//   {
//     marketId: 3,
//     marketNo: "MKT20260003",
//     marketName: "冬日暖暖市集",
//     posterUrl: "",

//     startDate: "2026-12-12",
//     endDate: "2026-12-13",

//     city: "",
//     district: "",

//     status: 0, //尚未上架
//     reviewStatus: 0, //草稿

//     boothFee: 600,
//     boothLimit: 20,

//     applicationStartDate: "2026-11-01",
//     applicationEndDate: "2026-12-01",
//   },
//   {
//     marketId: 4,
//     marketNo: "MKT20260004",
//     marketName: "港邊微風市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-11-15",
//     endDate: "2026-11-16",

//     city: "高雄市",
//     district: "鼓山區",

//     status: 0,
//     reviewStatus: 2, // 退回修改
//     reviewNote: "請補充市集招募條件，並確認活動地址是否完整。",

//     boothFee: 700,
//     boothLimit: 25,

//     applicationStartDate: "2026-10-10",
//     applicationEndDate: "2026-11-05",
//   },
//   {
//     marketId: 5,
//     marketNo: "MKT20260005",
//     marketName: "城市慢生活市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-12-20",
//     endDate: "2026-12-21",

//     city: "臺中市",
//     district: "西區",

//     status: 0,
//     reviewStatus: 4, // 審核不通過
//     reviewNote: "活動內容與平台市集刊登規範不符，暫無法通過審核。",

//     boothFee: 900,
//     boothLimit: 35,

//     applicationStartDate: "2026-11-10",
//     applicationEndDate: "2026-12-10",
//   },
//   {
//     marketId: 6,
//     marketNo: "MKT20260006",
//     marketName: "午後手作市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-11-21",
//     endDate: "2026-11-22",

//     city: "高雄市",
//     district: "苓雅區",

//     status: 0, // 尚未上架
//     reviewStatus: 3,

//     boothFee: 750,
//     boothLimit: 28,

//     applicationStartDate: "2026-10-15",
//     applicationEndDate: "2026-11-10",
//   },
//   {
//     marketId: 7,
//     marketNo: "MKT20260007",
//     marketName: "夏末小日子市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-09-26",
//     endDate: "2026-09-27",

//     city: "高雄市",
//     district: "前金區",

//     status: 2, // 已下架
//     reviewStatus: 3,

//     boothFee: 650,
//     boothLimit: 24,

//     applicationStartDate: "2026-08-20",
//     applicationEndDate: "2026-09-15",
//   },
//   {
//     marketId: 8,
//     marketNo: "MKT20260008",
//     marketName: "夏日生活市集",
//     posterUrl: "/test-images/market-demo.jpg",

//     startDate: "2026-08-15",
//     endDate: "2026-08-16",

//     city: "臺南市",
//     district: "安平區",

//     status: 3, // 已過期
//     reviewStatus: 3,

//     boothFee: 800,
//     boothLimit: 30,

//     applicationStartDate: "2026-07-01",
//     applicationEndDate: "2026-08-01",
//   },

// ]);

// 真實市集資料
const markets = ref([]);

// API 載入狀態
const isLoading = ref(false);
const loadError = ref("");

// 取得目前主辦方的市集
async function loadMarkets() {
  isLoading.value = true;
  loadError.value = "";

  try {
    // 使用專案現有的 fetch 封裝
    const data = await getOrganizerMarkets();

    // http.js 已經將 JSON 轉換成 JavaScript 資料
    markets.value = data;

    console.log("取得市集資料：", data);

  } catch (error) {
    console.error("取得市集列表失敗：", error);

    loadError.value = "無法取得市集資料，請稍後重試";

  } finally {
    isLoading.value = false;
  }
}

// 頁面載入時取得資料
onMounted(() => {
  loadMarkets();
});




// 草稿區是否展開，預設收合
const showDrafts = ref(false);

// 草稿市集
const draftMarkets = computed(() => {
  return markets.value.filter((m) => m.reviewStatus === 0);
});

// 非草稿市集
const normalMarkets = computed(() => {
  let result = markets.value.filter((m) => m.reviewStatus !== 0);

  if (selectedReviewStatus.value !== "") {
    result = result.filter(
      (m) => m.reviewStatus === selectedReviewStatus.value,
    );
  }

  if (selectedReviewStatus.value === 3 && selectedMarketStatus.value !== "") {
    result = result.filter((m) => m.status === selectedMarketStatus.value);
  }

  return result;
});

// 總頁數
const totalPages = computed(() => {
  return Math.ceil(normalMarkets.value.length / pageSize);
});

// 目前頁面要顯示的市集
const pagedMarkets = computed(() => {
  const start = (currentPage.value - 1) * pageSize;
  const end = start + pageSize;

  return normalMarkets.value.slice(start, end);
});

watch(selectedReviewStatus, (newValue) => {
  if (newValue !== 3) {
    selectedMarketStatus.value = "";
  }
});

// 切換篩選條件時，回到第一頁
watch([selectedReviewStatus, selectedMarketStatus], () => {
  currentPage.value = 1;
});

// 刪除草稿
const showDeleteModal = ref(false);
const deletingMarket = ref(null);

function openDeleteModal(market) {
  if (market.reviewStatus !== 0) return;

  deletingMarket.value = market;
  showDeleteModal.value = true;
}

function closeDeleteModal() {
  showDeleteModal.value = false;
  deletingMarket.value = null;
}

async function confirmDeleteDraft() {
  if (!deletingMarket.value || deletingMarket.value.reviewStatus !== 0) {
    return;
  }

  const marketId = deletingMarket.value.marketId;

  try {
    // 1. 呼叫後端 DELETE API
    await deleteMarketDraft(marketId);

    // 2. 後端成功後，才從前端列表移除
    markets.value = markets.value.filter(
      (market) => market.marketId !== marketId
    );

    // 3. 關閉確認視窗
    closeDeleteModal();
  } catch (error) {
    console.error("刪除市集草稿失敗：", error);

    alert(error.message || "刪除草稿失敗，請稍後再試");
  }
}
</script>
<template>
  <section class="m-4 sm:m-6 max-w-7xl">
    <div class="flex items-center justify-between gap-4">
      <!-- 標題 -->
      <!-- <div>
        <h1 class="text-[24px] lg:text-[28px]">
          我的市集
        </h1>

        <p class="mt-2 text-[13px] text-[#8d8574]">
          管理建立的市集，查看審核狀態並維護市集與攤位配置。
        </p>
      </div> -->
      <div>
        <div class="flex items-center gap-2 text-[12px] text-[#908878]">
          <RouterLink :to="{ name: 'organizer-dashboard' }" class="transition hover:text-[#626952] hover:no-underline">
            主辦專區
          </RouterLink>

          <span>/</span>

          <RouterLink :to="{ name: 'organizer-markets' }" class="transition hover:text-[#626952] hover:no-underline">
            我的市集
          </RouterLink>
        </div>

        <h1 class="mt-1 text-[24px] lg:text-[28px] font-semibold text-[#3f3b34]">
          我的市集
        </h1>

        <p class="mt-2 text-[13px] text-[#756f62]">
          管理建立的市集，查看審核狀態並維護市集與攤位配置。
        </p>
      </div>

      <RouterLink :to="{ name: 'organizer-markets-create' }"
        class="rounded-md bg-[var(--orange)] px-4 py-2 text-[13px] font-medium text-white">
        ＋ 建立市集
      </RouterLink>
    </div>

    <!-- 載入中 -->
    <div v-if="isLoading" class="mt-6 rounded-xl border border-[#e2dacd]
         bg-[#fffdf8] px-6 py-10 text-center">
      <i class="fa-solid fa-spinner fa-spin text-[#626952]"></i>
      <p class="mt-3 text-[13px] text-[#756f62]">
        正在載入市集資料...
      </p>
    </div>

    <!-- 載入失敗 -->
    <div v-else-if="loadError" class="mt-6 rounded-xl border border-[#e2dacd]
         bg-[#fffdf8] px-6 py-6 text-center">
      <p class="text-[13px] text-[#b65d45]">
        {{ loadError }}
      </p>

      <button type="button" class="mt-4 rounded-md bg-[#626952]
           px-4 py-2 text-[13px] text-white" @click="loadMarkets">
        重新載入
      </button>
    </div>

    <!-- 草稿收合區 -->
    <section v-if="!isLoading && !loadError && draftMarkets.length > 0"
      class="mt-4 overflow-hidden rounded-xl border border-[#e2dacd] bg-[#fffdf8]">
      <!-- 收合標題列 -->
      <button type="button"
        class="flex w-full items-center justify-between gap-4 px-5 py-4 text-left transition hover:bg-[#f8f3ea]"
        :aria-expanded="showDrafts" aria-controls="draft-market-content" @click="showDrafts = !showDrafts">
        <div class="flex items-center gap-3">
          <i class="fa-regular fa-file-lines text-[#8a6c50]"></i>

          <span class="text-[16px] font-semibold text-[#4f4c43]">
            草稿市集
          </span>

          <!-- 草稿數量 -->
          <span class="rounded-full bg-[#f3eadc] px-2.5 py-0.5 text-[12px] font-medium text-[#8a6c50]">
            {{ draftMarkets.length }}
          </span>
        </div>

        <div class="flex items-center gap-2 text-[12px] text-[#8d8574]">
          <span>{{ showDrafts ? "收合" : "展開" }}</span>

          <i class="fa-solid fa-chevron-down text-[11px] transition-transform duration-200"
            :class="{ 'rotate-180': showDrafts }"></i>
        </div>
      </button>

      <!-- 展開後的草稿卡片 -->
      <div v-if="showDrafts" id="draft-market-content" class="border-t border-[#e2dacd] px-5 py-5">
        <p class="mb-4 text-[12px] text-[#989382]">
          尚未送出審核的市集，可以繼續編輯或刪除。
        </p>

        <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
          <div v-for="market in draftMarkets" :key="market.marketId" class="relative">
            <OrganizerMarketCard :market="market" />

            <!-- 刪除草稿 -->
            <button type="button" class="absolute right-3 top-3 z-10 rounded-md
                 border border-[#e5d1c9] bg-[#fffdf8]
                 px-3 py-1.5 text-[12px] font-medium
                 text-[#b65d45] shadow-sm transition
                 hover:border-[#b65d45] hover:bg-[#f9ebe5]" @click.stop="openDeleteModal(market)">
              刪除草稿
            </button>
          </div>
        </div>
      </div>
    </section>

    <!-- 一般市集 -->
    <section v-if="!isLoading && !loadError" class="mt-4">
      <!-- <h2 class="text-lg font-semibold">
        市集管理
      </h2> -->

      <!-- 桌機版篩選 -->
      <div class="mt-3 hidden sm:block">
        <!-- 審核狀態篩選 -->
        <div class="mt-3 flex flex-wrap gap-2">
          <button v-for="option in reviewStatusOptions" :key="option.label" type="button"
            class="rounded-full border px-3 py-1.5 text-[12px] transition" :class="selectedReviewStatus === option.value
              ? 'border-[var(--orange)] bg-[#f3e8d8] text-[var(--orange)]'
              : 'border-[#e2dacd] bg-[#fffdf8] text-[#756f62]'
              " @click="selectedReviewStatus = option.value">
            {{ option.label }}
          </button>
        </div>
        <!-- 只有審核通過才出現 -->
        <div v-if="selectedReviewStatus === 3" class="mt-3 flex flex-wrap items-center gap-2">
          <span class="mr-1 text-[12px] text-[#908878]"> 市集狀態 </span>

          <button v-for="option in marketStatusOptions" :key="option.label" type="button"
            class="rounded-full border px-3 py-1.5 text-[12px] transition" :class="selectedMarketStatus === option.value
              ? 'border-[var(--orange)] bg-[#f3e8d8] text-[var(--orange)]'
              : 'border-[#e2dacd] bg-[#fffdf8] text-[#756f62]'
              " @click="selectedMarketStatus = option.value">
            {{ option.label }}
          </button>
        </div>
      </div>

      <!-- 手機版篩選 -->
      <div class="mt-3 grid grid-cols-2 gap-2 sm:hidden">
        <!-- 審核狀態 -->
        <select v-model="selectedReviewStatus"
          class="w-full rounded-md border border-[#d8d0be] bg-[#fffdf8] px-3 py-2.5 text-[13px] outline-none focus:border-[var(--orange)]">
          <option v-for="option in reviewStatusOptions" :key="option.label" :value="option.value">
            {{ option.label }}
          </option>
        </select>

        <!-- 市集狀態：審核通過才顯示 -->
        <select v-if="selectedReviewStatus === 3" v-model="selectedMarketStatus"
          class="w-full rounded-md border border-[#d8d0be] bg-[#fffdf8] px-3 py-2.5 text-[13px] outline-none focus:border-[var(--orange)]">
          <option v-for="option in marketStatusOptions" :key="option.label" :value="option.value">
            {{ option.label }}
          </option>
        </select>
      </div>

      <!-- 查無符合條件的市集 -->
      <div v-if="normalMarkets.length === 0"
        class="mt-4 rounded-[7px] border border-dashed border-[#d8d0be] bg-[#fffdf8] px-6 py-10 text-center">
        <p class="text-[14px] text-[#756f62]">目前沒有符合條件的市集</p>
      </div>
      <!-- 市集卡片 -->
      <div v-else class="mt-3 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
        <OrganizerMarketCard v-for="market in pagedMarkets" :key="market.marketId" :market="market" />
      </div>
      <!-- 市集分頁 -->
      <div v-if="totalPages > 0"
        class="mt-6 flex flex-col gap-4 border-t border-[#eee7dc] pt-5 sm:flex-row sm:items-center sm:justify-between">
        <!-- 筆數 -->
        <p class="text-[12px] text-[#989382]">
          共 {{ normalMarkets.length }} 筆， 每頁顯示 {{ pageSize }} 筆
        </p>

        <!-- 分頁按鈕 -->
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
    </section>
  </section>

  <BaseModal :show="showDeleteModal" @close="closeDeleteModal">
    <div class="space-y-5">
      <div>
        <h2 class="text-[22px] font-semibold text-[#403e37]">確定刪除草稿？</h2>

        <p class="mt-3 text-[14px] leading-7 text-[#777165]">
          即將刪除市集
          <span class="font-semibold text-[#403e37]">
            「{{ deletingMarket?.marketName }}」
          </span>
          。
        </p>

        <p class="mt-2 text-[13px] text-[#b65d45]">
          刪除後將無法復原，請確認是否繼續。
        </p>
      </div>

      <div class="flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
        <button type="button"
          class="rounded-md border border-[#d8cdbd] bg-white px-5 py-2.5 text-[14px] text-[#625c50] hover:bg-[#faf8f3]"
          @click="closeDeleteModal">
          取消
        </button>

        <button type="button"
          class="rounded-md bg-[#b65d45] px-5 py-2.5 text-[14px] font-medium text-white hover:opacity-90"
          @click="confirmDeleteDraft">
          確定刪除
        </button>
      </div>
    </div>
  </BaseModal>
</template>
<style scoped></style>
