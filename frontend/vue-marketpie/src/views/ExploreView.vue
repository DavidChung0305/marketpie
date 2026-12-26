<script setup>
import { computed, ref, watch } from "vue";
import { storeToRefs } from "pinia";
import PageBanner from "@/components/PageBanner.vue";
import Icon from "@/components/AppIcon.vue";
import MarketCard from "@/components/MarketCard.vue";
import { GROUP_ORDER } from "@/data/categoryGroups";
import { CITIES } from "@/data/cities";
import { getPublicMarkets } from "@/services/marketService";
import { usePagedSearch } from "@/composables/usePagedSearch";
import { useMarketStore } from "@/stores/market";

const PAGE_SIZE = 12;
const GROUP_ICONS = {
  文創手作: "star",
  美食餐飲: "cup",
  小農特產: "leaf",
  古董二手: "bag",
  體驗服務: "sun",
  其他: "heart",
};
const chips = [
  { label: "全部市集", value: "", icon: "grid" },
  ...GROUP_ORDER.map((g) => ({ label: g, value: g, icon: GROUP_ICONS[g] })),
];

// 搜尋條件放在 store，首頁的搜尋框和分類會先設定好再導過來
const store = useMarketStore();
const { keyword, city, categoryGroup, date, sort, favorites } =
  storeToRefs(store);
const { save, reset } = store;

// 搜尋框停止輸入 300ms 才查詢
const keywordInput = ref(keyword.value);
let timer;
watch(keywordInput, (value) => {
  clearTimeout(timer);
  timer = setTimeout(() => (keyword.value = value.trim()), 300);
});
// 「清除篩選」會從 store 清掉關鍵字，輸入框要跟著清
watch(keyword, (value) => {
  if (value !== keywordInput.value.trim()) keywordInput.value = value;
});

const filters = computed(() => ({
  keyword: keyword.value,
  city: city.value,
  categoryGroup: categoryGroup.value,
  dateFrom: date.value,
  sort: sort.value,
}));

// 換條件時保留舊結果，不閃骨架；查詢較久才調淡（見 usePagedSearch）
const {
  items,
  totalCount,
  loaded,
  refreshing,
  loadingMore,
  loadError,
  hasMore,
  load,
  loadMore,
} = usePagedSearch((page) =>
  getPublicMarkets({ ...filters.value, page, pageSize: PAGE_SIZE }),
);
watch(filters, () => load(), { immediate: true, deep: true });

function clearFilters() {
  clearTimeout(timer);
  reset();
}
</script>

<template>
  <PageBanner
    eyebrow="EXPLORE THE LITTLE JOYS"
    title="下一個喜歡，就在這裡。"
    description="從街角到遠方，找到值得出門的理由。"
    sun
  />
  <section class="wrap section">
    <form
      class="filter-bar flex items-center gap-3.5 bg-white p-4 rounded-[7px] [border:1px_solid_var(--line)] mobile:flex-wrap mobile:gap-2.5 mobile:p-3"
      @submit.prevent
    >
      <label class="flex items-center gap-3 flex-1 mobile:[flex-basis:100%]"
        ><Icon class="text-[#aa8967]" name="search" /><input
          class="[border:0] rounded-[4px] text-[#68695e] bg-transparent text-[12px] w-full p-2.5"
          v-model="keywordInput"
          placeholder="搜尋市集名稱、地點、主辦或招募類型"
          aria-label="搜尋市集" /></label
      ><select
        class="[border:1px_solid_var(--line)] rounded-[4px] text-[#68695e] bg-[#fcfaf5] text-[12px] mobile:flex-1 mobile:min-w-0 p-2.5"
        v-model="city"
        aria-label="篩選縣市"
      >
        <option value="">所有縣市</option>
        <option v-for="c in CITIES" :key="c">{{ c }}</option></select
      ><input
        class="[border:1px_solid_var(--line)] rounded-[4px] text-[#68695e] bg-[#fcfaf5] text-[12px] mobile:w-[45%] mobile:min-w-0 p-2.5"
        type="date"
        v-model="date"
        aria-label="此日期起的市集"
      /><button type="button" class="text-link" @click="clearFilters">
        清除篩選
      </button>
    </form>
    <div
      class="filter-chips flex flex-wrap gap-[9px] mt-[23px] mb-8 mx-0 mobile:gap-2 mobile:mt-4.5 mobile:mb-6"
    >
      <button
        class="[border:1px_solid_var(--line)] bg-[#f7f3e9] rounded-[30px] flex items-center gap-[7px] text-[12px] mobile:gap-[5px] mobile:text-[10px] py-2 px-4 mobile:py-[7px] mobile:px-3"
        v-for="c in chips"
        :key="c.label"
        type="button"
        :class="{ selected: categoryGroup === c.value }"
        :aria-pressed="categoryGroup === c.value"
        @click="categoryGroup = c.value"
      >
        <Icon :name="c.icon" :size="16" />{{ c.label }}
      </button>
    </div>
    <div class="results-heading">
      <span
        >找到
        <b class="text-brand">{{ loaded ? totalCount : "…" }}</b>
        場美好相遇</span
      ><select
        class="[border:1px_solid_var(--line)] rounded-[4px] text-[#68695e] bg-[#fcfaf5] text-[12px] mobile:text-[10px] p-2.5 mobile:p-2"
        v-model="sort"
        aria-label="排序"
      >
        <option value="date">依活動日期排序</option>
        <option value="newest">最新上架</option>
        <option value="name">依市集名稱排序</option>
      </select>
    </div>

    <!-- 載入失敗 -->
    <div v-if="loadError" class="empty">
      <h2 class="text-[21px]">市集資料載入失敗，請稍後再試</h2>
      <button class="button primary mt-[15px]" @click="load()">重新載入</button>
    </div>

    <!-- 第一次載入 -->
    <div v-else-if="!loaded" class="card-grid" aria-busy="true">
      <div
        v-for="n in 6"
        :key="n"
        class="skeleton h-[360px] rounded-[7px]"
      ></div>
    </div>

    <!-- 換條件時保留舊結果，查詢較久才調淡 -->
    <div v-else class="results" :class="{ refreshing }" :aria-busy="refreshing">
      <!-- 沒有結果 -->
      <div v-if="!items.length" class="empty">
        <Icon class="text-[#bf936e] mb-5" name="search" :size="40" />
        <h2 class="text-[23px] mobile:text-[21px]">這次還沒找到合適的市集</h2>
        <p class="text-[13px] mobile:text-[12px]">
          換個地區或關鍵字，新的喜歡也許就在下一頁。
        </p>
        <button class="button primary mt-[15px]" @click="clearFilters">
          看看所有市集
        </button>
      </div>

      <template v-else>
        <div class="card-grid">
          <MarketCard
            v-for="m in items"
            :key="m.id"
            :market="m"
            :saved="favorites.includes(m.id)"
            @save="save"
          />
        </div>
        <div v-if="hasMore" class="text-center mt-10">
          <button
            type="button"
            class="button secondary"
            :disabled="loadingMore"
            @click="loadMore"
          >
            {{ loadingMore ? "載入中…" : "載入更多市集" }}
          </button>
        </div>
      </template>
    </div>
  </section>
</template>

<style scoped>
.filter-bar .text-link {
  white-space: nowrap;
  padding: 0 6px;
}
.filter-chips button.selected,
.filter-chips button:hover {
  color: #fff;
  background: var(--orange);
  border-color: var(--orange);
}
/* 換條件查詢較久時調淡舊結果，並暫時不能點 */
.results {
  transition: opacity 0.2s;
}
.results.refreshing {
  opacity: 0.55;
  pointer-events: none;
}
.skeleton {
  background: linear-gradient(90deg, #eee8db 25%, #f6f2e9 50%, #eee8db 75%);
  background-size: 200% 100%;
  animation: shimmer 1.4s infinite;
}
@keyframes shimmer {
  to {
    background-position: -200% 0;
  }
}
@media (prefers-reduced-motion: reduce) {
  .skeleton {
    animation: none;
  }
  .results {
    transition: none;
  }
}
@media (max-width: 640px) {
  .filter-bar > .text-link {
    font-size: 11px;
    margin-top: 4px;
  }
}
</style>
