<script setup>
import { computed, ref, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import NotFoundView from "@/views/NotFoundView.vue";
import {
  followBrand,
  getBrand,
  getBrandAnnouncements,
  getBrandCalendar,
  unfollowBrand,
} from "@/services/brandService";
import { formatDateRange } from "@/data/applyStatus";
import {
  formatDays,
  formatPlace,
  formatTime,
  mergeMarketDays,
} from "@/data/calendar";
import { formatDateTime } from "@/utils/dateUtils";
import { useAutoRefresh } from "@/composables/useAutoRefresh";
import { useAuthStore } from "@/stores/auth";
import { useMemberNotificationStore } from "@/stores/memberNotification";
import { useUiStore } from "@/stores/ui";

const route = useRoute();
const router = useRouter();
const { isLoggedIn, isMember } = storeToRefs(useAuthStore());
const { notify } = useUiStore();

// 後端的 BrandDetailDTO
const brand = ref(null);
const loading = ref(true);
const notFound = ref(false);
const loadError = ref("");
const activePhoto = ref("");

async function load(id) {
  loading.value = true;
  notFound.value = false;
  loadError.value = "";
  try {
    brand.value = await getBrand(id);
    activePhoto.value = brand.value.photos[0] ?? "";
  } catch (err) {
    brand.value = null;
    if (err.status === 404) notFound.value = true;
    else loadError.value = "品牌資料載入失敗，請稍後再試";
  } finally {
    loading.value = false;
  }
  // 行事曆和公告不擋住品牌介紹，各自載入
  if (brand.value) {
    loadCalendar(id);
    loadAnnouncements(id);
  }
}

// ── 出攤行事曆：今天起一年內，平台市集合併成一場 ────────
const CALENDAR_PREVIEW = 6;
const calendar = ref(null); // null 是載入中
const calendarError = ref(false);
const showAllCalendar = ref(false);
// silent：背景重抓，不顯示載入中、不收起「顯示全部」，失敗就保留原本的內容
async function loadCalendar(id, { silent = false } = {}) {
  if (!silent) {
    calendar.value = null;
    calendarError.value = false;
    showAllCalendar.value = false;
  }
  try {
    const items = mergeMarketDays(await getBrandCalendar(id));
    // 抓的期間換了品牌，結果就不用了
    if (id !== brand.value?.stallId) return;
    calendar.value = items;
    calendarError.value = false;
  } catch {
    if (!silent) calendarError.value = true;
  }
}
const visibleCalendar = computed(() =>
  showAllCalendar.value
    ? calendar.value
    : calendar.value.slice(0, CALENDAR_PREVIEW),
);

// ── 公告 ──────────────────────────────────────────────
const ANNOUNCEMENT_PAGE_SIZE = 3;
const announcements = ref([]);
const announcementTotal = ref(0);
const announcementPage = ref(1);
const announcementError = ref(false);
async function loadAnnouncements(id, page = 1) {
  announcementError.value = false;
  try {
    const data = await getBrandAnnouncements(id, {
      page,
      pageSize: ANNOUNCEMENT_PAGE_SIZE,
    });
    announcements.value =
      page === 1 ? data.items : [...announcements.value, ...data.items];
    announcementTotal.value = data.totalCount;
    announcementPage.value = page;
  } catch {
    announcementError.value = true;
  }
}

// 背景重抓目前已經顯示的頁數（一次抓回），之後「看更多」接著下一頁不會漏掉或重複
async function refreshAnnouncements(id) {
  try {
    const data = await getBrandAnnouncements(id, {
      page: 1,
      pageSize: announcementPage.value * ANNOUNCEMENT_PAGE_SIZE,
    });
    if (id !== brand.value?.stallId) return;
    announcements.value = data.items;
    announcementTotal.value = data.totalCount;
    announcementError.value = false;
  } catch {
    // 背景更新失敗就保留原本的公告
  }
}

// ── 攤商新增行程、發公告、臨時不出攤時更新 ──────────────
// 停在頁面上每 30 秒、切回這個分頁時、小鈴鐺收到這個品牌的新通知時，背景重抓行事曆與公告
const refresh = useAutoRefresh(() => {
  if (!brand.value) return;
  const id = brand.value.stallId;
  loadCalendar(id, { silent: true });
  refreshAnnouncements(id);
});

// 打開小鈴鐺時會重抓通知；出現這個品牌的新通知，代表攤商剛更新過
const memberNotification = useMemberNotificationStore();
const latestBrandNotice = computed(
  () =>
    memberNotification.items.find((n) => n.vendorId === brand.value?.stallId)
      ?.notificationId,
);
watch(
  () => [brand.value?.stallId, latestBrandNotice.value],
  ([stallId, noticeId], [oldStallId, oldNoticeId]) => {
    if (stallId === oldStallId && noticeId && noticeId !== oldNoticeId)
      refresh();
  },
);

// ── 追蹤：限一般會員；未登入先登入再回來 ──────────────
const following = ref(false);
async function toggleFollow() {
  if (!isLoggedIn.value) {
    router.push({ name: "login", query: { redirect: route.fullPath } });
    return;
  }
  if (!isMember.value) {
    notify("追蹤品牌限一般會員帳號");
    return;
  }
  following.value = true;
  try {
    const result = brand.value.isFollowing
      ? await unfollowBrand(brand.value.stallId)
      : await followBrand(brand.value.stallId);
    brand.value.isFollowing = result.isFollowing;
    brand.value.followerCount = result.followerCount;
    notify(
      result.isFollowing
        ? "已追蹤，出攤行程與公告會通知你"
        : "已取消追蹤",
    );
  } catch (err) {
    if (err.status !== 401)
      notify(err.status === 404 ? err.message : "操作失敗，請稍後再試");
  } finally {
    following.value = false;
  }
}
watch(
  () => Number(route.params.stallId),
  (id) => route.name === "brand-detail" && load(id),
  { immediate: true },
);

// 分類可能分屬不同群組，標題旁只放第一個群組
const group = computed(() => brand.value.categories[0]?.categoryGroup);
</script>

<template>
  <!-- 載入中 -->
  <section v-if="loading" class="wrap pt-6.5 pb-15" aria-busy="true">
    <div class="skeleton h-4 w-48 mb-6"></div>
    <div class="flex gap-5 items-center">
      <div class="skeleton w-24 h-24 rounded-full!"></div>
      <div class="flex-1">
        <div class="skeleton h-8 w-1/3"></div>
        <div class="skeleton h-4 w-1/2 mt-3"></div>
      </div>
    </div>
    <div class="skeleton h-90 mt-9 rounded-[10px]!"></div>
  </section>

  <NotFoundView v-else-if="notFound" />

  <section v-else-if="loadError" class="wrap empty">
    <h1 class="text-[23px]">{{ loadError }}</h1>
    <button
      class="button primary mt-[15px]"
      @click="load(Number(route.params.stallId))"
    >
      重新載入
    </button>
  </section>

  <template v-else-if="brand">
    <!-- 品牌介紹 -->
    <section class="intro">
      <div class="wrap pt-6.5 pb-12 mobile:pt-5 mobile:pb-9">
        <nav
          class="breadcrumb text-[11px] text-[#9a9181] mb-8 mobile:mb-6"
          aria-label="麵包屑"
        >
          <RouterLink to="/">首頁</RouterLink> /
          <RouterLink to="/brands">特色品牌</RouterLink> / {{ brand.brand }}
        </nav>
        <div class="flex gap-8 items-start mobile:flex-col mobile:gap-5">
          <img
            v-if="brand.logo"
            :src="brand.logo"
            :alt="brand.brand + ' 標誌'"
            class="logo object-cover"
          />
          <span v-else class="logo monogram">{{ brand.brand[0] }}</span>
          <div class="min-w-0 flex-1">
            <div class="eyebrow mb-2">MEET THE MAKER</div>
            <h1
              class="text-[34px] leading-[1.3] m-0 tablet:text-[30px] mobile:text-[26px]"
            >
              {{ brand.brand }}
              <span v-if="group" class="heading-tag">{{ group }}</span>
            </h1>
            <div class="tags mt-3.5">
              <span
                v-for="c in brand.categories"
                :key="c.categoryId"
                class="tag"
              >
                {{ c.name }}
              </span>
            </div>
            <div class="flex items-center gap-3 mt-4 flex-wrap">
              <button
                type="button"
                class="follow-button"
                :class="{ active: brand.isFollowing }"
                :disabled="following"
                :aria-pressed="brand.isFollowing"
                @click="toggleFollow"
              >
                <Icon :name="brand.isFollowing ? 'check' : 'bell'" :size="15" />
                {{ brand.isFollowing ? "已追蹤" : "追蹤品牌" }}
              </button>
              <span class="text-[12px] text-[#8d8574]"
                >{{ brand.followerCount }} 人追蹤 · 出攤行程與公告會通知追蹤者</span
              >
            </div>
            <p
              class="text-[14px] leading-[2.1] text-[#6f6b5d] mt-5 mb-0 max-w-[680px] whitespace-pre-line mobile:text-[13px]"
            >
              {{ brand.description }}
            </p>
          </div>
        </div>
      </div>
    </section>

    <section class="wrap pt-12 pb-15 mobile:pt-9">
      <!-- 攤位照片 -->
      <div v-if="brand.photos.length">
        <!-- 攤商上傳的照片多在 450～550px 寬，框不超過 560px 才不會放大到模糊 -->
        <div
          class="relative overflow-hidden rounded-[10px] bg-[#ddd0b9] w-full max-w-[560px] aspect-[4/3]"
        >
          <img
            :src="activePhoto"
            :alt="brand.brand + ' 攤位照片'"
            class="w-full h-full object-cover"
          />
        </div>
        <div
          v-if="brand.photos.length > 1"
          class="flex gap-2.5 mt-3 overflow-x-auto pb-1"
        >
          <button
            v-for="(photo, i) in brand.photos"
            :key="photo"
            type="button"
            class="thumb"
            :class="{ active: photo === activePhoto }"
            :aria-label="`查看第 ${i + 1} 張照片`"
            @click="activePhoto = photo"
          >
            <img :src="photo" alt="" class="w-full h-full object-cover" />
          </button>
        </div>
      </div>

      <!-- 出攤行事曆：平台市集＋攤商自填行程 -->
      <div class="content-section">
        <h2 class="section-title">出攤行事曆</h2>
        <div v-if="calendar === null && !calendarError" class="empty-box">
          行事曆載入中…
        </div>
        <div v-else-if="calendarError" class="empty-box">
          行事曆載入失敗，
          <button
            type="button"
            class="text-brand underline"
            @click="loadCalendar(brand.stallId)"
          >
            重新載入
          </button>
        </div>
        <template v-else-if="calendar.length">
          <ul class="m-0 p-0 list-none grid grid-cols-2 gap-4 mobile:grid-cols-1">
            <li
              v-for="item in visibleCalendar"
              :key="item.source + item.id"
              class="schedule-card"
              :class="{ cancelled: item.isCancelled }"
            >
              <div class="date-block">
                <Icon name="calendar" :size="15" />
                <span>{{ formatDays(item.startDate, item.endDate) }}</span>
              </div>
              <div class="min-w-0 flex-1">
                <p class="m-0 text-[11px] text-[#9a9181] flex flex-wrap gap-x-2 gap-y-1">
                  <span v-if="formatTime(item)">{{ formatTime(item) }}</span>
                  <span class="kind" :class="item.source">{{
                    item.source === "market" ? "MarketPie 市集" : "其他出攤"
                  }}</span>
                  <span v-if="item.boothNumber && !item.isCancelled" class="booth"
                    >攤位 {{ item.boothNumber }}</span
                  >
                </p>
                <RouterLink
                  v-if="item.source === 'market'"
                  :to="'/market/' + item.id"
                  class="schedule-title hover:text-brand"
                  >{{ item.title }}</RouterLink
                >
                <p v-else class="schedule-title">{{ item.title }}</p>
                <p
                  v-if="formatPlace(item)"
                  class="m-0 mt-1 text-[12px] text-[#8d8574] flex items-center gap-1.5"
                >
                  <Icon name="pin" :size="13" />{{ formatPlace(item) }}
                </p>
                <p v-if="item.note && !item.isCancelled" class="m-0 mt-1 text-[12px] text-[#6f6b5d]">
                  {{ item.note }}
                </p>
                <p v-if="item.isCancelled" class="absence">
                  臨時不出攤：{{ item.cancelReason }}
                </p>
              </div>
            </li>
          </ul>
          <div v-if="calendar.length > CALENDAR_PREVIEW" class="mt-4 text-center">
            <button
              type="button"
              class="button secondary"
              @click="showAllCalendar = !showAllCalendar"
            >
              {{
                showAllCalendar ? "收起" : `顯示全部 ${calendar.length} 個行程`
              }}
            </button>
          </div>
        </template>
        <div v-else class="empty-box">
          <Icon name="calendar" :size="22" class="text-[#bf936e]" />
          目前沒有排定的出攤行程，追蹤品牌就能在更新時收到通知。
        </div>
      </div>

      <!-- 公告 -->
      <div
        v-if="announcements.length || announcementError"
        class="content-section"
      >
        <h2 class="section-title">品牌公告</h2>
        <div v-if="announcementError" class="empty-box">
          公告載入失敗，
          <button
            type="button"
            class="text-brand underline"
            @click="loadAnnouncements(brand.stallId)"
          >
            重新載入
          </button>
        </div>
        <ul v-else class="m-0 p-0 list-none grid gap-3">
          <li v-for="a in announcements" :key="a.announcementId" class="notice">
            <p class="m-0 text-[11px] text-[#9a9181]">
              {{ formatDateTime(a.createdTime).slice(0, 10) }}
            </p>
            <h3 class="m-0 mt-1 text-[16px]">{{ a.title }}</h3>
            <p
              class="m-0 mt-1.5 text-[13px] leading-[1.9] text-[#6f6b5d] whitespace-pre-line"
            >
              {{ a.content }}
            </p>
          </li>
        </ul>
        <div
          v-if="!announcementError && announcements.length < announcementTotal"
          class="mt-4 text-center"
        >
          <button
            type="button"
            class="button secondary"
            @click="loadAnnouncements(brand.stallId, announcementPage + 1)"
          >
            看更多公告
          </button>
        </div>
      </div>

      <!-- 商品（品牌頁不顯示價格） -->
      <div v-if="brand.products.length" class="content-section">
        <h2 class="section-title">品牌商品</h2>
        <div
          class="grid grid-cols-3 gap-5 compact:grid-cols-2 mobile:grid-cols-1"
        >
          <article
            v-for="p in brand.products"
            :key="p.productId"
            class="product-card"
          >
            <div class="h-48 bg-[#ddd0b9] overflow-hidden">
              <img
                v-if="p.picture"
                :src="p.picture"
                :alt="p.name"
                loading="lazy"
                class="w-full h-full object-cover"
              />
            </div>
            <div class="p-4.5">
              <h3 class="text-[15px] m-0">{{ p.name }}</h3>
              <p
                v-if="p.description"
                class="text-[12px] leading-[1.9] text-[#7d7b69] mt-1.5 mb-0"
              >
                {{ p.description }}
              </p>
            </div>
          </article>
        </div>
      </div>

      <!-- 出攤紀錄 -->
      <div v-if="brand.pastMarkets.length" class="content-section">
        <h2 class="section-title">出攤紀錄</h2>
        <ul class="m-0 p-0 list-none">
          <li v-for="m in brand.pastMarkets" :key="m.marketId">
            <RouterLink :to="'/market/' + m.marketId" class="past-row group">
              <span
                class="text-[12px] text-[#9a9181] w-48 shrink-0 mobile:w-auto"
                >{{ formatDateRange(m.startDate, m.endDate) }}</span
              >
              <span
                class="flex-1 min-w-0 truncate text-[14px] group-hover:text-brand transition-colors"
                >{{ m.name }}</span
              >
              <span class="text-[12px] text-[#9a9181] shrink-0">{{
                m.city
              }}</span>
            </RouterLink>
          </li>
        </ul>
      </div>

      <div class="mt-12 text-center">
        <RouterLink to="/brands" class="button secondary"
          >看看其他品牌 <Icon name="arrow" :size="18"
        /></RouterLink>
      </div>
    </section>
  </template>
</template>

<style scoped>
.breadcrumb a:hover {
  color: var(--orange);
}
.intro {
  background: #eee8db;
  border-bottom: 1px solid #e3dbce;
}
.logo {
  width: 112px;
  height: 112px;
  flex-shrink: 0;
  border-radius: 999px;
  border: 4px solid #faf8f2;
  box-shadow: 0 8px 20px #5040201a;
}
.monogram {
  display: grid;
  place-items: center;
  background: #ded3bd;
  color: #5d5442;
  font-family: var(--font-serif);
  font-size: 40px;
}
@media (max-width: 640px) {
  .logo {
    width: 84px;
    height: 84px;
  }
  .monogram {
    font-size: 30px;
  }
}
.tag {
  background: #f7f3e9;
  color: #8c8777;
  border: 1px solid #e3dbce;
  border-radius: 3px;
  font-size: 11px;
  padding: 2px 10px;
}
.thumb {
  flex: 0 0 96px;
  height: 64px;
  border-radius: 6px;
  overflow: hidden;
  border: 2px solid transparent;
  opacity: 0.7;
  transition:
    opacity 0.2s,
    border-color 0.2s;
}
.thumb:hover {
  opacity: 1;
}
.thumb.active {
  border-color: var(--orange);
  opacity: 1;
}
.content-section {
  padding-top: 44px;
}
.section-title {
  font-size: 23px;
  margin: 0 0 18px;
}
.follow-button {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 7px 16px;
  border-radius: 999px;
  border: 1px solid var(--orange);
  background: var(--orange);
  color: #fff;
  font-size: 13px;
  transition:
    background 0.2s,
    color 0.2s;
}
.follow-button.active {
  background: #fffdf8;
  color: var(--orange);
}
.follow-button:disabled {
  opacity: 0.6;
}
.schedule-card {
  display: flex;
  gap: 14px;
  align-items: flex-start;
  padding: 16px;
  background: #fffdf8;
  border: 1px solid var(--line);
  border-radius: 8px;
}
.schedule-card.cancelled {
  background: #f7f3ea;
}
.schedule-card.cancelled .schedule-title {
  text-decoration: line-through;
  color: #9a9181;
}
.date-block {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
  width: 92px;
  flex-shrink: 0;
  padding: 8px 4px;
  border-radius: 6px;
  background: #f3e8d8;
  color: #a2552c;
  font-size: 12px;
  font-weight: 600;
  text-align: center;
  line-height: 1.4;
}
.schedule-title {
  display: block;
  margin: 4px 0 0;
  font-size: 15px;
  font-weight: 700;
}
.kind {
  border-radius: 3px;
  font-size: 10px;
  padding: 1px 7px;
}
.kind.market {
  background: #f3e3d4;
  color: #a2552c;
}
.kind.event {
  background: #ece6f2;
  color: #6c5784;
}
.absence {
  margin: 6px 0 0;
  display: inline-block;
  background: #f8e7e3;
  color: #a94f3d;
  border-radius: 4px;
  font-size: 12px;
  padding: 3px 8px;
}
.notice {
  padding: 16px 18px;
  background: #fffdf8;
  border: 1px solid var(--line);
  border-left: 3px solid var(--orange);
  border-radius: 8px;
}
.booth {
  background: #e5e9da;
  color: #6e795d;
  border-radius: 3px;
  font-size: 10px;
  padding: 1px 7px;
}
.empty-box {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 20px 22px;
  border: 1px dashed #d8cdbd;
  border-radius: 8px;
  background: #fffdf7;
  font-size: 13px;
  color: #8d8574;
}
.product-card {
  background: #fffdf8;
  border: 1px solid var(--line);
  border-radius: 8px;
  overflow: hidden;
}
.past-row {
  display: flex;
  align-items: center;
  gap: 18px;
  padding: 14px 4px;
  border-bottom: 1px solid var(--line);
}
@media (max-width: 640px) {
  .past-row {
    flex-wrap: wrap;
    gap: 4px 12px;
  }
  .past-row > span:nth-child(2) {
    order: 3;
    flex-basis: 100%;
  }
}
.skeleton {
  background: linear-gradient(90deg, #eee8db 25%, #f6f2e9 50%, #eee8db 75%);
  background-size: 200% 100%;
  animation: shimmer 1.4s infinite;
  border-radius: 4px;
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
