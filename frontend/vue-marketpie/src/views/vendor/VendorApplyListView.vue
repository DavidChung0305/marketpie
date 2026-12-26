<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import ApplyStatusBadge from "@/components/ApplyStatusBadge.vue";
import {
  stages,
  historyStages,
  getStage,
  getHistoryStage,
  isHistory,
  formatDate,
  formatDateRange,
  formatDeadline,
  isDeadlineNear,
  APPLY_REFRESH_INTERVAL,
} from "@/data/applyStatus";
import { useAutoRefresh } from "@/composables/useAutoRefresh";
import { useVendorStore } from "@/stores/vendor";

const route = useRoute();
const router = useRouter();
const vendor = useVendorStore();
const { applications } = storeToRefs(vendor);

// 進行中／歷史紀錄分頁記在網址（?tab=history），重新整理後停在同一頁
const tab = computed(() =>
  route.query.tab === "history" ? "history" : "active",
);
const filters = computed(() =>
  tab.value === "history" ? historyStages : stages,
);
function switchTab(key) {
  router.replace({ query: key === "history" ? { tab: "history" } : {} });
}
// 從總覽點進來時帶入篩選，例如 ?stage=payment；切換分頁就回到「全部」
const current = ref(
  filters.value.some((s) => s.key === route.query.stage)
    ? route.query.stage
    : "all",
);
watch(tab, () => (current.value = "all"));
const loaded = ref(false);
const loadError = ref("");

// 審核狀態由主辦在後台修改，每次進頁面都重抓
onMounted(async () => {
  try {
    await vendor.fetchApplications();
  } catch (err) {
    // 401 由 http.js 導向登入頁
    if (err.status !== 401)
      loadError.value = [403, 404].includes(err.status)
        ? err.message
        : "載入失敗，請重新整理頁面";
  } finally {
    loaded.value = true;
  }
});

// 停在頁面上時定時重抓，主辦方審核通過、退件或付款完成會自動更新
useAutoRefresh(async () => {
  if (!loaded.value) return;
  try {
    await vendor.fetchApplications();
    loadError.value = "";
  } catch {
    // 背景更新失敗就保留原本的列表
  }
}, APPLY_REFRESH_INTERVAL);

const allRows = computed(() =>
  applications.value.map((item) => {
    const history = isHistory(item);
    return {
      ...item,
      history,
      date: formatDateRange(item.market.startDate, item.market.endDate),
      stage: history ? getHistoryStage(item) : getStage(item),
    };
  }),
);
const tabs = computed(() => [
  {
    key: "active",
    label: "進行中",
    count: allRows.value.filter((r) => !r.history).length,
  },
  {
    key: "history",
    label: "歷史紀錄",
    count: allRows.value.filter((r) => r.history).length,
  },
]);
// 進行中沿用後端的送出時間排序（最新在前）；歷史紀錄改成最近結束的市集在前
const rows = computed(() =>
  tab.value === "history"
    ? allRows.value
        .filter((r) => r.history)
        .sort((a, b) => new Date(b.market.endDate) - new Date(a.market.endDate))
    : allRows.value.filter((r) => !r.history),
);
const shown = computed(() =>
  current.value === "all"
    ? rows.value
    : rows.value.filter((row) => row.stage === current.value),
);
const count = (key) =>
  key === "all"
    ? rows.value.length
    : rows.value.filter((row) => row.stage === key).length;
</script>

<template>
  <section class="m-6">
    <h1 class="text-[24px] lg:text-[28px] font-semibold">我的申請</h1>
    <p class="mt-2 text-[14px] text-[#8d8574]">
      追蹤每一場市集的審核與繳費進度，狀態由主辦方更新；市集結束或下架後會移到歷史紀錄。
    </p>

    <!-- 進行中／歷史紀錄 -->
    <div class="mt-6 flex gap-6 border-b border-[#e2dacd]" role="tablist">
      <button
        v-for="t in tabs"
        :key="t.key"
        type="button"
        role="tab"
        class="-mb-px border-b-2 pb-2.5 text-[16px] transition"
        :class="
          tab === t.key
            ? 'border-[var(--orange)] text-[var(--orange)] font-semibold'
            : 'border-transparent text-[#777665] hover:text-[var(--orange)]'
        "
        :aria-selected="tab === t.key"
        @click="switchTab(t.key)"
      >
        {{ t.label }}<span class="ml-1 opacity-70">{{ t.count }}</span>
      </button>
    </div>

    <div class="mt-4 flex flex-wrap gap-2" role="group" aria-label="依狀態篩選">
      <button
        v-for="s in filters"
        :key="s.key"
        type="button"
        class="px-4 py-2 rounded-md text-[15px] border transition"
        :class="
          current === s.key
            ? 'bg-[#c86132] text-white border-[#c86132]'
            : 'bg-[#fffdf7] text-[#777665] border-[#d8cdbd] hover:bg-[#f3e8d8]'
        "
        :aria-pressed="current === s.key"
        @click="current = s.key"
      >
        {{ s.label }}<span class="ml-1 opacity-70">{{ count(s.key) }}</span>
      </button>
    </div>

    <div
      v-if="!loaded || loadError || !shown.length"
      class="mt-6 py-10 px-5 text-center text-[#8d8574] text-[15px] bg-[#fffdf7] border border-dashed border-[#d8cdbd] rounded-lg"
    >
      <template v-if="!loaded">報名資料載入中…</template>
      <template v-else-if="loadError">{{ loadError }}</template>
      <template v-else-if="!applications.length">
        還沒有報名紀錄。<RouterLink class="text-[var(--orange)]" to="/explore"
          >找一場適合你的市集 →</RouterLink
        >
      </template>
      <template v-else-if="!rows.length && tab === 'history'"
        >還沒有已結束的報名。</template
      >
      <template v-else-if="!rows.length">
        目前沒有進行中的報名。<RouterLink
          class="text-[var(--orange)]"
          to="/explore"
          >找一場適合你的市集 →</RouterLink
        >
      </template>
      <template v-else>這個分類目前沒有報名。</template>
    </div>

    <div v-else class="mt-3 grid grid-cols-1 gap-3 xl:grid-cols-2">
      <div
        v-for="row in shown"
        :key="row.id"
        class="mt-3 flex max-w-5xl flex-col gap-4 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4 lg:flex-row lg:items-center lg:justify-between lg:gap-6"
      >
        <!-- 左邊：市集海報與報名資訊 -->
        <div class="flex min-w-0 items-center gap-4">
          <img
            v-if="row.market.posterUrl"
            class="h-16 w-16 shrink-0 rounded-md border border-[#e2dacd] object-cover"
            :src="row.market.posterUrl"
            :alt="row.market.name + ' 海報'"
          />
          <span
            v-else
            class="h-16 w-16 shrink-0 rounded-md bg-[#f3e8d8] text-[var(--orange)] inline-flex items-center justify-center"
          >
            <Icon name="bag" :size="24" />
          </span>

          <div class="min-w-0">
            <h3 class="font-semibold text-[20px] truncate">
              {{ row.market.name }}
            </h3>

            <p class="mt-1 text-[15px] text-[#777665] flex items-center gap-1">
              <Icon name="calendar" :size="14" />{{ row.date || "日期未定" }}
              <span class="mx-1 text-[#d8cdbd]">|</span>
              <Icon name="pin" :size="14" /><span class="truncate">{{
                row.market.city
              }}</span>
            </p>

            <p class="mt-1 text-[14px] text-[#989382]">
              報名時間：{{ formatDate(row.createdTime) }}
            </p>

            <p
              v-if="row.stage === 'payment' && row.paymentDeadline"
              class="mt-1 text-[14px]"
              :class="
                isDeadlineNear(row.paymentDeadline)
                  ? 'font-semibold text-[var(--orange)]'
                  : 'text-[#6b5641]'
              "
            >
              繳費期限：{{ formatDeadline(row.paymentDeadline) }}
            </p>

            <p
              v-if="row.boothNumber"
              class="mt-1 text-[14px] font-semibold text-[var(--orange)]"
            >
              攤位編號：{{ row.boothNumber }}
            </p>
          </div>
        </div>

        <!-- 右邊：狀態 + 查看 -->
        <div
          class="flex shrink-0 items-center justify-between gap-4 lg:justify-start"
        >
          <ApplyStatusBadge
            class="rounded-full! px-2.5! py-1! text-[13px]!"
            :application="row"
          />

          <RouterLink
            :to="{ name: 'myapply-detail', params: { id: row.id } }"
            class="rounded-md border border-[#cdae97] px-3 py-2 text-[15px] hover:bg-[#f3e8d8]"
          >
            查看
          </RouterLink>
        </div>
      </div>
    </div>
  </section>
</template>
