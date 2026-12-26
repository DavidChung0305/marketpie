<script setup>
import { computed, ref, watch } from "vue";
import { useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import MarketCard from "@/components/MarketCard.vue";
import { getPublicMarkets } from "@/services/marketService";
import { useMarketStore } from "@/stores/market";
import { weekendRange } from "@/utils/dateUtils";

const router = useRouter();
const store = useMarketStore();
const { favorites } = storeToRefs(store);

const tabs = [
  { label: "這週末", range: weekendRange(0) },
  { label: "下週末", range: weekendRange(1) },
];
const active = ref(0);
const range = computed(() => tabs[active.value].range);
// 2026-10-17 → 10/17
const short = (value) => value.slice(5).replace("-", "/");

// 每個頁籤只抓一次；切回來直接用上次的結果
const results = ref({});
const failed = ref(false);
async function load(index) {
  if (results.value[index]) return;
  failed.value = false;
  const { from, to } = tabs[index].range;
  try {
    results.value[index] = await getPublicMarkets({
      dateFrom: from,
      dateTo: to,
      sort: "date",
      pageSize: 3,
    });
  } catch {
    if (active.value === index) failed.value = true;
  }
}
watch(active, load, { immediate: true });
const current = computed(() => results.value[active.value]);

// 探索頁只有「此日期起」，帶週六過去
function seeAll() {
  store.reset();
  store.date = range.value.from;
  router.push("/explore");
}
</script>

<template>
  <section class="wrap section">
    <div class="section-heading tablet:flex-wrap">
      <div>
        <div
          class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          PLANS FOR THE WEEKEND
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[21px]">
          週末，要去哪裡走走？
        </h2>
      </div>
      <div class="flex items-center gap-2" role="tablist" aria-label="選擇週末">
        <button
          v-for="(t, i) in tabs"
          :key="t.label"
          type="button"
          role="tab"
          class="tab"
          :class="{ selected: active === i }"
          :aria-selected="active === i"
          @click="active = i"
        >
          {{ t.label }}
          <small>{{ short(t.range.from) }} – {{ short(t.range.to) }}</small>
        </button>
      </div>
    </div>

    <div v-if="failed" class="empty py-12!">
      <p class="text-[13px]">市集資料載入失敗，請稍後再試。</p>
      <button class="button secondary" @click="load(active)">重新載入</button>
    </div>

    <div v-else-if="!current" class="card-grid" aria-busy="true">
      <div
        v-for="n in 3"
        :key="n"
        class="skeleton h-[340px] rounded-[7px]"
      ></div>
    </div>

    <div
      v-else-if="!current.items.length"
      class="weekend-empty flex items-center justify-between gap-6 bg-[#f7f3e9] rounded-[7px] py-8 px-9 mobile:flex-col mobile:items-start mobile:p-6"
    >
      <div class="flex items-center gap-4">
        <Icon class="text-[#c09d65] shrink-0" name="sun" :size="34" />
        <div>
          <h3 class="font-serif text-[18px] m-0 mb-1">
            {{ tabs[active].label }}還沒有排定的市集
          </h3>
          <p class="text-[12px] m-0">
            留一點空白也很好，或看看再往後的週末提案。
          </p>
        </div>
      </div>
      <RouterLink to="/explore" class="button secondary shrink-0"
        >看看其他日子 <Icon name="arrow" :size="18"
      /></RouterLink>
    </div>

    <template v-else>
      <div class="card-grid">
        <MarketCard
          v-for="m in current.items"
          :key="m.id"
          :market="m"
          :saved="favorites.includes(m.id)"
          @save="store.save"
        />
      </div>
      <div class="text-center mt-7">
        <button type="button" class="text-link" @click="seeAll">
          {{ tabs[active].label }}共 {{ current.totalCount }} 場，看更多
          <Icon name="arrow" :size="18" />
        </button>
      </div>
    </template>
  </section>
</template>

<style scoped>
.tab {
  display: flex;
  flex-direction: column;
  align-items: center;
  border: 1px solid var(--line);
  background: #f7f3e9;
  border-radius: 6px;
  font-size: 12px;
  line-height: 1.5;
  padding: 7px 16px;
  transition:
    background 0.2s,
    color 0.2s;
}
.tab small {
  font-size: 9px;
  letter-spacing: 1px;
  color: #9a917f;
}
.tab:hover,
.tab.selected {
  color: #fff;
  background: var(--orange);
  border-color: var(--orange);
}
.tab:hover small,
.tab.selected small {
  color: #ffe9dc;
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
}
</style>
