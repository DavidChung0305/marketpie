<script setup>
import { computed, onMounted, ref } from "vue";
import { useRoute, useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import BrandCard from "@/components/BrandCard.vue";
import MarketCard from "@/components/MarketCard.vue";
import { useMarketStore } from "@/stores/market";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";
import { getFavoriteMarkets } from "@/services/favoriteService";
import { getFollowedBrands, unfollowBrand } from "@/services/brandService";

// 「我的收藏」：會員中心（/member/favorites）與攤商後台（/vendor/favorites）共用
// 一般會員另外有「追蹤的品牌」分頁（追蹤品牌限一般會員）
const route = useRoute();
const router = useRouter();
const store = useMarketStore();
const { favorites } = storeToRefs(store);
const { save } = store;
const { isMember } = storeToRefs(useAuthStore());
const { notify } = useUiStore();

// 分頁記在網址（?tab=brands），重新整理後停在同一頁
const tab = computed(() =>
  isMember.value && route.query.tab === "brands" ? "brands" : "markets",
);
function switchTab(key) {
  router.replace({ query: key === "brands" ? { tab: "brands" } : {} });
}

const list = ref([]);
const loading = ref(true);
const loadError = ref(false);

const brands = ref([]);
const brandsLoading = ref(true);
const brandsError = ref(false);

onMounted(async () => {
  if (isMember.value) loadBrands();
  try {
    list.value = await getFavoriteMarkets();
  } catch {
    loadError.value = true;
  } finally {
    loading.value = false;
  }
});

async function loadBrands() {
  try {
    brands.value = await getFollowedBrands();
  } catch {
    brandsError.value = true;
  } finally {
    brandsLoading.value = false;
  }
}

// 取消收藏後卡片直接消失（愛心狀態以 store 為準）
const visible = computed(() =>
  list.value.filter((m) => favorites.value.includes(m.id)),
);
const active = computed(() =>
  visible.value.filter((m) => ["upcoming", "ongoing"].includes(m.state)),
);
const past = computed(() =>
  visible.value.filter((m) => !["upcoming", "ongoing"].includes(m.state)),
);

const BADGES = { ongoing: "進行中", ended: "已結束", unavailable: "已下架" };

const tabs = computed(() => [
  { key: "markets", label: "收藏的市集", count: visible.value.length },
  { key: "brands", label: "追蹤的品牌", count: brands.value.length },
]);

// 取消追蹤成功後卡片直接消失
const unfollowing = ref(null);
async function unfollow(brand) {
  unfollowing.value = brand.stallId;
  try {
    await unfollowBrand(brand.stallId);
    brands.value = brands.value.filter((b) => b.stallId !== brand.stallId);
    notify(`已取消追蹤「${brand.brand}」`);
  } catch (err) {
    if (err.status !== 401) notify("取消追蹤失敗，請稍後再試");
  } finally {
    unfollowing.value = null;
  }
}
</script>

<template>
  <section class="m-6 max-w-5xl mobile:m-4">
    <h1 class="text-[24px] lg:text-[28px] font-semibold">我的收藏</h1>
    <p class="mt-2 text-[14px] text-[#8d8574] max-w-[640px]">
      收藏的市集開始前 4 天，會在小鈴鐺提醒你。<template v-if="isMember"
        >追蹤的品牌新增行程、發布公告或臨時不出攤時，也會通知你。</template
      >
    </p>

    <!-- 收藏的市集／追蹤的品牌（追蹤品牌限一般會員） -->
    <div
      v-if="isMember"
      class="mt-6 flex gap-6 border-b border-[#e2dacd]"
      role="tablist"
    >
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
        {{ t.label
        }}<span
          v-if="t.key === 'markets' ? !loading : !brandsLoading"
          class="ml-1 opacity-70"
          >{{ t.count }}</span
        >
      </button>
    </div>

    <!-- 收藏的市集 -->
    <template v-if="tab === 'markets'">
      <p v-if="loading" class="mt-8 text-[#8d8574]">收藏載入中…</p>
      <p v-else-if="loadError" class="mt-8 text-[#a94f3d]">
        收藏載入失敗，請稍後再試。
      </p>

      <div v-else-if="!visible.length" class="empty mt-8">
        <Icon class="text-[#bf936e] mb-5" name="heart" :size="44" />
        <h2 class="text-[23px] mobile:text-[21px]">
          口袋裡，還有很多美好的空間。
        </h2>
        <p class="text-[13px] mobile:text-[12px]">
          點一下市集卡片上的愛心，就能把喜歡收藏起來。
        </p>
        <RouterLink to="/explore" class="button primary mt-[15px]"
          >找找心動的市集 <Icon name="arrow"
        /></RouterLink>
      </div>

      <template v-else>
        <template v-if="active.length">
          <h2 class="text-[18px] font-semibold mt-8 mb-4">
            即將開始（{{ active.length }}）
          </h2>
          <div class="card-grid">
            <MarketCard
              v-for="m in active"
              :key="m.id"
              :market="m"
              :saved="true"
              :badge="BADGES[m.state] ?? ''"
              @save="save"
            />
          </div>
        </template>

        <template v-if="past.length">
          <h2 class="text-[18px] font-semibold mt-10 mb-4">
            已結束或下架（{{ past.length }}）
          </h2>
          <div class="card-grid opacity-80">
            <MarketCard
              v-for="m in past"
              :key="m.id"
              :market="m"
              :saved="true"
              :badge="BADGES[m.state]"
              @save="save"
            />
          </div>
        </template>
      </template>
    </template>

    <!-- 追蹤的品牌 -->
    <template v-else>
      <p v-if="brandsLoading" class="mt-8 text-[#8d8574]">品牌載入中…</p>
      <p v-else-if="brandsError" class="mt-8 text-[#a94f3d]">
        追蹤的品牌載入失敗，請稍後再試。
      </p>

      <div v-else-if="!brands.length" class="empty mt-8">
        <Icon class="text-[#bf936e] mb-5" name="bell" :size="44" />
        <h2 class="text-[23px] mobile:text-[21px]">還沒有追蹤的品牌</h2>
        <p class="text-[13px] mobile:text-[12px]">
          在品牌頁按「追蹤品牌」，出攤行程與公告就會通知你。
        </p>
        <RouterLink to="/brands" class="button primary mt-[15px]"
          >認識特色品牌 <Icon name="arrow"
        /></RouterLink>
      </div>

      <div v-else class="card-grid mt-8">
        <BrandCard
          v-for="b in brands"
          :key="b.stallId"
          :brand="b"
          followed
          :busy="unfollowing === b.stallId"
          @unfollow="unfollow"
        />
      </div>
    </template>
  </section>
</template>
