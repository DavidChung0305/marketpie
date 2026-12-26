<script setup>
import { computed, ref, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import PageBanner from "@/components/PageBanner.vue";
import Icon from "@/components/AppIcon.vue";
import BrandCard from "@/components/BrandCard.vue";
import { getBrands } from "@/services/brandService";
import { usePagedSearch } from "@/composables/usePagedSearch";
import { GROUP_ORDER } from "@/data/categoryGroups";

const route = useRoute();
const router = useRouter();
const PAGE_SIZE = 12;

const groups = ["全部", ...GROUP_ORDER];
const SORTS = [
  { value: "upcoming", label: "近期出攤優先" },
  { value: "newest", label: "最新加入" },
  { value: "name", label: "依品牌名稱" },
];

// 篩選條件記在網址（?q=&group=&sort=），重新整理或分享連結都會保留
const filters = computed(() => ({
  keyword: typeof route.query.q === "string" ? route.query.q : "",
  categoryGroup: GROUP_ORDER.includes(route.query.group)
    ? route.query.group
    : "",
  sort: SORTS.some((s) => s.value === route.query.sort)
    ? route.query.sort
    : "upcoming",
}));
function setQuery(patch) {
  const next = { ...filters.value, ...patch };
  router.replace({
    query: {
      ...(next.keyword && { q: next.keyword }),
      ...(next.categoryGroup && { group: next.categoryGroup }),
      ...(next.sort !== "upcoming" && { sort: next.sort }),
    },
  });
}

// 搜尋框停止輸入 300ms 才查詢
const keywordInput = ref(filters.value.keyword);
let timer;
watch(keywordInput, (value) => {
  clearTimeout(timer);
  timer = setTimeout(() => setQuery({ keyword: value.trim() }), 300);
});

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
  getBrands({ ...filters.value, page, pageSize: PAGE_SIZE }),
);
// 離開列表頁（例如點進品牌）時網址也會變，這時不用重抓
watch(filters, () => route.name === "brands" && load(), {
  immediate: true,
  deep: true,
});

const hasFilter = computed(
  () => filters.value.keyword || filters.value.categoryGroup,
);
function clearFilters() {
  keywordInput.value = "";
  clearTimeout(timer);
  setQuery({ keyword: "", categoryGroup: "" });
}
</script>

<template>
  <PageBanner
    eyebrow="MEET THE MAKERS"
    title="好物背後，是認真生活的人。"
    description="認識獨立品牌，發現那些有溫度的創作。"
  />
  <section class="wrap section">
    <!-- 搜尋與排序 -->
    <div
      class="flex items-center gap-3.5 bg-white p-4 rounded-[7px] [border:1px_solid_var(--line)] mobile:flex-wrap mobile:gap-2.5 mobile:p-3"
    >
      <label class="flex items-center gap-3 flex-1 mobile:basis-full">
        <Icon class="text-[#aa8967]" name="search" />
        <input
          v-model="keywordInput"
          type="search"
          class="border-0 bg-transparent text-[13px] text-[#68695e] w-full p-2.5 outline-none"
          placeholder="搜尋品牌名稱或介紹"
          aria-label="搜尋品牌"
        />
      </label>
      <select
        class="[border:1px_solid_var(--line)] rounded-[4px] text-[#68695e] bg-[#fcfaf5] text-[12px] p-2.5 mobile:flex-1"
        :value="filters.sort"
        aria-label="排序"
        @change="setQuery({ sort: $event.target.value })"
      >
        <option v-for="s in SORTS" :key="s.value" :value="s.value">
          {{ s.label }}
        </option>
      </select>
    </div>

    <!-- 群組篩選 -->
    <div
      class="flex flex-wrap gap-[9px] mt-[23px] mb-8 mobile:gap-2 mobile:mt-4.5 mobile:mb-6"
      role="tablist"
      aria-label="品牌類型"
    >
      <button
        v-for="g in groups"
        :key="g"
        type="button"
        role="tab"
        class="chip"
        :class="{
          selected: (filters.categoryGroup || '全部') === g,
        }"
        :aria-selected="(filters.categoryGroup || '全部') === g"
        @click="setQuery({ categoryGroup: g === '全部' ? '' : g })"
      >
        {{ g }}
      </button>
    </div>

    <p
      v-if="loaded && !loadError && items.length"
      class="text-[13px] text-[#8d8574] mb-5"
    >
      共 <b class="text-brand">{{ totalCount }}</b> 個品牌
    </p>

    <!-- 載入失敗 -->
    <div v-if="loadError" class="empty">
      <h2 class="text-[21px]">品牌資料載入失敗，請稍後再試</h2>
      <button class="button primary mt-[15px]" @click="load()">重新載入</button>
    </div>

    <!-- 第一次載入 -->
    <div v-else-if="!loaded" class="brand-grid" aria-busy="true">
      <div
        v-for="n in 6"
        :key="n"
        class="skeleton h-[380px] rounded-[8px]"
      ></div>
    </div>

    <!-- 換條件時保留舊結果，查詢較久才調淡 -->
    <div v-else class="results" :class="{ refreshing }" :aria-busy="refreshing">
      <!-- 沒有結果 -->
      <div v-if="!items.length" class="empty">
        <Icon class="text-[#bf936e] mb-5" name="search" :size="40" />
        <h2 class="text-[23px] mobile:text-[21px]">還沒找到符合的品牌</h2>
        <p class="text-[13px]">換個關鍵字或類型，說不定就會遇見喜歡的。</p>
        <button
          v-if="hasFilter"
          class="button primary mt-[15px]"
          @click="clearFilters"
        >
          清除篩選條件
        </button>
      </div>

      <!-- 品牌卡片 -->
      <template v-else>
        <div class="brand-grid">
          <BrandCard v-for="b in items" :key="b.stallId" :brand="b" />
        </div>

        <div v-if="hasMore" class="text-center mt-10">
          <button
            type="button"
            class="button secondary"
            :disabled="loadingMore"
            @click="loadMore"
          >
            {{ loadingMore ? "載入中…" : "載入更多品牌" }}
          </button>
        </div>
      </template>
    </div>
  </section>
</template>

<style scoped>
/* 換條件查詢較久時調淡舊結果，並暫時不能點 */
.results {
  transition: opacity 0.2s;
}
.results.refreshing {
  opacity: 0.55;
  pointer-events: none;
}
.chip {
  border: 1px solid var(--line);
  background: #f7f3e9;
  border-radius: 30px;
  font-size: 12px;
  padding: 8px 16px;
  transition:
    background 0.2s,
    color 0.2s;
}
.chip:hover,
.chip.selected {
  color: #fff;
  background: var(--orange);
  border-color: var(--orange);
}
.brand-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 25px;
}
@media (max-width: 1100px) {
  .brand-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
  }
}
@media (max-width: 640px) {
  .brand-grid {
    grid-template-columns: minmax(0, 1fr);
  }
  .chip {
    font-size: 11px;
    padding: 7px 12px;
  }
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
</style>
