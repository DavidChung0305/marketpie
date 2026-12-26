<script setup>
import { computed, onMounted, ref } from "vue";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import ApplyStatusBadge from "@/components/ApplyStatusBadge.vue";
import {
  stages,
  getStage,
  isHistory,
  formatDate,
  formatDeadline,
  isDeadlineNear,
  APPLY_REFRESH_INTERVAL,
} from "@/data/applyStatus";
import { useAutoRefresh } from "@/composables/useAutoRefresh";
import { useVendorStore } from "@/stores/vendor";
import { useAuthStore } from "@/stores/auth";

const vendor = useVendorStore();
const { stall, applications } = storeToRefs(vendor);
const auth = useAuthStore();
const loaded = ref(false);
const loadError = ref("");

// 報名狀態由主辦在後台修改，每次進頁面都重抓；攤位資料沿用 store
onMounted(async () => {
  const [stallResult, appResult] = await Promise.allSettled([
    vendor.fetchStall(),
    vendor.fetchApplications(),
  ]);
  // 401 由 http.js 導向登入頁
  const failed = [stallResult, appResult].find(
    (r) => r.status === "rejected" && r.reason.status !== 401,
  );
  if (failed) loadError.value = "部分資料載入失敗，請重新整理頁面";
  loaded.value = true;
});

// 停在頁面上時定時重抓報名，審核結果會反映在統計和最近報名
useAutoRefresh(() => {
  if (loaded.value) vendor.fetchApplications().catch(() => {});
}, APPLY_REFRESH_INTERVAL);

// 各階段的報名數只算進行中（和「我的申請」進行中分頁一致），點了到「我的申請」並帶入篩選；
// 最後一格是歷史紀錄的筆數
const counts = computed(() => {
  const active = applications.value.filter((a) => !isHistory(a));
  return [
    ...stages.map((s) => ({
      ...s,
      label: s.key === "all" ? "進行中" : s.label,
      query: s.key === "all" ? {} : { stage: s.key },
      count:
        s.key === "all"
          ? active.length
          : active.filter((a) => getStage(a) === s.key).length,
    })),
    {
      key: "history",
      label: "歷史紀錄",
      query: { tab: "history" },
      count: applications.value.length - active.length,
    },
  ];
});

// 和「我的攤位」儲存時的必填規則一致
const checklist = computed(() => {
  const s = stall.value;
  if (!s) return [];
  return [
    { label: "品牌名稱與負責人", done: !!(s.brand && s.owner) },
    { label: "聯絡電話", done: !!s.phone },
    { label: "品牌介紹", done: !!s.description },
    { label: "攤商大頭照", done: !!s.logo },
    { label: "攤商分類", done: s.categoryIds.length > 0 },
    {
      label: `攤位照片至少 3 張（目前 ${s.photos.length} 張）`,
      done: s.photos.length >= 3,
    },
    {
      label: `至少 1 項商品（目前 ${s.products.length} 項）`,
      done: s.products.length > 0,
    },
  ];
});
const doneCount = computed(() => checklist.value.filter((c) => c.done).length);

// 後端已依送出時間排序，最新的在最前面
const recent = computed(() => applications.value.slice(0, 3));

// 需要處理：從進行中的報名推算（不經過通知），依急迫程度排序
// 待繳費（期限近的在前）→ 未通過／逾期 → 7 天內開始的市集
const UPCOMING_DAYS = 7;
const DAY = 24 * 60 * 60 * 1000;
const todos = computed(() => {
  const active = applications.value.filter((a) => !isHistory(a));
  const payment = active
    .filter((a) => getStage(a) === "payment")
    .sort((a, b) => new Date(a.paymentDeadline) - new Date(b.paymentDeadline))
    .map((a) => ({
      application: a,
      ...(isDeadlineNear(a.paymentDeadline)
        ? { label: "期限將至", tone: "danger", urgent: true }
        : { label: "待繳費", tone: "warn", urgent: false }),
      detail: a.paymentDeadline
        ? `請於 ${formatDeadline(a.paymentDeadline)} 前完成繳費`
        : "請盡快完成繳費",
    }));
  const failed = active
    .filter((a) => a.reviewStatus === "rejected" || a.paymentStatus === "expired")
    .map((a) => ({
      application: a,
      label: a.reviewStatus === "rejected" ? "未通過審核" : "逾期未繳費",
      tone: "danger",
      urgent: false,
      detail:
        a.reviewStatus === "rejected"
          ? a.reviewNote || "查看主辦方說明"
          : "報名已失效，可在報名期間內重新報名",
    }));
  const upcoming = active
    .filter((a) => {
      const days = (new Date(a.market.startDate) - Date.now()) / DAY;
      return getStage(a) === "success" && days > -1 && days <= UPCOMING_DAYS;
    })
    .sort((a, b) => new Date(a.market.startDate) - new Date(b.market.startDate))
    .map((a) => ({
      application: a,
      label: "即將出攤",
      tone: "ok",
      urgent: false,
      detail: a.boothNumber
        ? `${formatDate(a.market.startDate)} 開始，攤位 ${a.boothNumber}`
        : `${formatDate(a.market.startDate)} 開始，攤位尚未公布`,
    }));
  return [...payment, ...failed, ...upcoming];
});
const toneClass = {
  danger: "bg-[#f8e7e3] text-[#a94f3d]",
  warn: "bg-[#fdf3e7] text-[var(--orange)]",
  ok: "bg-[#eef5ea] text-[#4d733b]",
};
</script>

<template>
  <section class="m-6 max-w-5xl">
    <h1 class="text-2xl lg:text-[28px] font-semibold">總覽</h1>
    <p class="mt-2 text-[14px] text-[#8d8574]">
      {{ stall?.brand || auth.profile?.name }}，歡迎回來。
    </p>

    <p v-if="!loaded" class="mt-6 text-[15px] text-[#8d8574]">資料載入中…</p>

    <template v-else>
      <p v-if="loadError" class="mt-4 text-[14px] text-[#a94f3d]">
        {{ loadError }}
      </p>

      <!-- 需要處理 -->
      <div class="mt-8 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <div class="flex items-center justify-between">
          <h2 class="text-[18px] font-semibold">需要處理</h2>
          <span v-if="todos.length" class="text-[13px] text-[#8d8574]">
            共 {{ todos.length }} 項
          </span>
        </div>
        <p v-if="!todos.length" class="mt-4 text-[14px] text-[#8d8574]">
          目前沒有需要處理的事項。
        </p>
        <RouterLink
          v-for="t in todos"
          :key="t.application.id"
          :to="{ name: 'myapply-detail', params: { id: t.application.id } }"
          class="mt-3 flex items-center justify-between gap-4 border-t border-[#e2dacd] pt-3 hover:text-[var(--orange)]"
        >
          <div class="min-w-0">
            <p class="truncate text-[15px]">{{ t.application.market.name }}</p>
            <p
              class="mt-0.5 truncate text-[13px]"
              :class="t.urgent ? 'text-[#a94f3d]' : 'text-[#989382]'"
            >
              {{ t.detail }}
            </p>
          </div>
          <span
            class="shrink-0 rounded-full px-2.5 py-1 text-[13px]"
            :class="toneClass[t.tone]"
          >
            {{ t.label }}
          </span>
        </RouterLink>
      </div>

      <!-- 報名狀態統計 -->
      <h2 class="mt-8 text-lg font-semibold">我的報名</h2>
      <div class="mt-3 grid grid-cols-2 gap-3 sm:grid-cols-4 xl:grid-cols-7">
        <RouterLink
          v-for="s in counts"
          :key="s.key"
          :to="{ name: 'myapply', query: s.query }"
          class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4 transition hover:bg-[#f3e8d8]"
        >
          <p class="text-[13px] text-[#989382]">{{ s.label }}</p>
          <p
            class="mt-1 text-[26px] font-semibold"
            :class="
              s.count && ['payment', 'review'].includes(s.key)
                ? 'text-[var(--orange)]'
                : ''
            "
          >
            {{ s.count }}
          </p>
        </RouterLink>
      </div>

      <div class="mt-8 grid grid-cols-1 gap-6 lg:grid-cols-2">
        <!-- 最近報名 -->
        <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
          <div class="flex items-center justify-between">
            <h2 class="text-[18px] font-semibold">最近報名</h2>
            <RouterLink
              :to="{ name: 'myapply' }"
              class="text-[13px] text-[#8d8574] hover:text-[var(--orange)]"
            >
              查看全部 →
            </RouterLink>
          </div>
          <p v-if="!recent.length" class="mt-4 text-[14px] text-[#8d8574]">
            還沒有報名紀錄。<RouterLink
              class="text-[var(--orange)]"
              to="/explore"
              >找一場適合你的市集 →</RouterLink
            >
          </p>
          <RouterLink
            v-for="a in recent"
            :key="a.id"
            :to="{ name: 'myapply-detail', params: { id: a.id } }"
            class="mt-3 flex items-center justify-between gap-4 rounded-md border-t border-[#e2dacd] pt-3 hover:text-[var(--orange)]"
          >
            <div class="min-w-0">
              <p class="truncate text-[15px]">{{ a.market.name }}</p>
              <p class="mt-0.5 text-[13px] text-[#989382]">
                送出 {{ formatDate(a.createdTime) }}
              </p>
            </div>
            <ApplyStatusBadge
              class="rounded-full! px-2.5! py-1! text-[13px]!"
              :application="a"
            />
          </RouterLink>
        </div>

        <!-- 攤位資料完整度 -->
        <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
          <div class="flex items-center justify-between">
            <h2 class="text-[18px] font-semibold">攤位資料</h2>
            <span v-if="checklist.length" class="text-[13px] text-[#8d8574]">
              已完成 {{ doneCount }} / {{ checklist.length }}
            </span>
          </div>
          <p v-if="!stall" class="mt-4 text-[14px] text-[#8d8574]">
            攤位資料載入失敗。
          </p>
          <ul v-else class="mt-4 grid gap-2.5 list-none p-0 m-0">
            <li
              v-for="item in checklist"
              :key="item.label"
              class="flex items-center gap-2 text-[14px]"
              :class="item.done ? 'text-[#626952]' : 'text-[#a94f3d]'"
            >
              <Icon :name="item.done ? 'check' : 'close'" :size="16" />{{
                item.label
              }}
            </li>
          </ul>
          <RouterLink
            :to="{ name: 'profile' }"
            class="mt-5 inline-block rounded-md border border-[#cdae97] px-3 py-2 text-[15px] hover:bg-[#f3e8d8]"
          >
            {{
              doneCount === checklist.length ? "編輯攤位" : "前往完成攤位資料"
            }}
          </RouterLink>
        </div>
      </div>
    </template>
  </section>
</template>
