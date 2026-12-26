<script setup>
import { computed, ref, watch } from "vue";
import { useRoute } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import NotFoundView from "@/views/NotFoundView.vue";
import { getPublicMarket } from "@/services/marketService";
import { formatDate, formatDateRange } from "@/data/applyStatus";
import { useMarketStore } from "@/stores/market";
import { useAuthStore } from "@/stores/auth";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const route = useRoute();
const store = useMarketStore();
const { favorites } = storeToRefs(store);
const auth = useAuthStore();
const vendor = useVendorStore();
const ui = useUiStore();

// 後端的 MarketPublicDetailDTO
const market = ref(null);
const loading = ref(true);
const notFound = ref(false);
const loadError = ref("");
// 攤商已經報名過這場時，按鈕改成「查看我的報名」
const existingApplicationId = ref(null);
// 目前大圖顯示的圖片
const activeImage = ref("");
// 讀不到的圖片網址（例如種子資料的檔案不存在），不再顯示
const failedImages = ref([]);
const imageOk = (url) => !!url && !failedImages.value.includes(url);
function onImageError(url) {
  failedImages.value.push(url);
  if (activeImage.value === url) activeImage.value = images.value[0] ?? "";
}

async function load(id) {
  loading.value = true;
  notFound.value = false;
  loadError.value = "";
  existingApplicationId.value = null;
  failedImages.value = [];
  try {
    market.value = await getPublicMarket(id);
    activeImage.value = market.value.posterUrl || market.value.photos[0] || "";
  } catch (err) {
    market.value = null;
    if (err.status === 404) notFound.value = true;
    else loadError.value = "活動資料載入失敗，請稍後再試";
  } finally {
    loading.value = false;
  }
  if (market.value && auth.isVendor) {
    const form = await vendor.fetchApplyForm(id).catch(() => null);
    existingApplicationId.value = form?.existingApplicationId ?? null;
  }
}
watch(
  () => Number(route.params.id),
  (id) => load(id),
  { immediate: true },
);

const images = computed(() =>
  [market.value.posterUrl, ...market.value.photos].filter(imageOk),
);
const recruitment = computed(() => market.value.recruitment);
const marketDate = computed(() =>
  formatDateRange(market.value.startDate, market.value.endDate),
);
const location = computed(() =>
  [market.value.city, market.value.district, market.value.address]
    .filter(Boolean)
    .join(""),
);
const mapUrl = computed(
  () =>
    "https://www.google.com/maps/search/?api=1&query=" +
    encodeURIComponent(location.value),
);
// 第一天的時間顯示在上方摘要；每天時間都一樣時不另外列出
const firstTime = computed(() => {
  const s = market.value.schedules[0];
  return s ? `${s.startTime}–${s.endTime}` : "";
});
const sameTimeEveryDay = computed(() =>
  market.value.schedules.every(
    (s) => `${s.startTime}–${s.endTime}` === firstTime.value,
  ),
);
const soldRatio = computed(() => {
  const { boothLimit, remainingBooths } = recruitment.value;
  return boothLimit
    ? Math.round(((boothLimit - remainingBooths) / boothLimit) * 100)
    : 0;
});

const STATUS = {
  open: { label: "攤商招募中", tone: "open" },
  upcoming: { label: "即將開放報名", tone: "upcoming" },
  full: { label: "攤位已額滿", tone: "closed" },
  closed: { label: "報名已截止", tone: "closed" },
};
const status = computed(
  () => STATUS[recruitment.value.status] ?? STATUS.closed,
);

// 攤位費、招募資訊與報名按鈕只給攤商和主辦方看
const showRecruitment = computed(() => auth.isVendor || auth.isOrganizer);

// 報名按鈕：to 有值是連結，沒有就是停用的按鈕
const applyAction = computed(() => {
  if (existingApplicationId.value)
    return {
      label: "查看我的報名",
      to: {
        name: "myapply-detail",
        params: { id: existingApplicationId.value },
      },
    };
  const r = recruitment.value;
  if (r.status === "upcoming")
    return { label: `${formatDate(r.applicationStartDate)} 開放報名` };
  if (r.status === "full") return { label: "攤位已額滿" };
  if (r.status !== "open") return { label: "報名已截止" };
  // 未登入時由 router 導向登入頁，登入後回到報名頁
  if (auth.profile && !auth.isVendor) return { label: "僅限攤商帳號報名" };
  return {
    label: "我要報名出攤",
    to: { name: "vendor-apply", params: { marketId: market.value.id } },
  };
});

const saved = computed(() => favorites.value.includes(market.value.id));
function contact() {
  ui.open("support", "詢問活動｜" + market.value.name, {
    id: market.value.id,
    name: market.value.name,
  });
}
</script>

<template>
  <!-- 載入中 -->
  <section v-if="loading" class="wrap pt-6.5 pb-15" aria-busy="true">
    <div class="skeleton h-4 w-48 mb-5"></div>
    <div class="skeleton h-105 rounded-[10px] tablet:h-75 mobile:h-60"></div>
    <div class="skeleton h-8 w-2/3 mt-9"></div>
    <div class="skeleton h-4 w-1/2 mt-4"></div>
  </section>

  <NotFoundView v-else-if="notFound" />

  <section v-else-if="loadError" class="wrap empty">
    <h1 class="text-[23px]">{{ loadError }}</h1>
    <button
      class="button primary mt-[15px]"
      @click="load(Number(route.params.id))"
    >
      重新載入
    </button>
  </section>

  <section v-else-if="market" class="wrap pt-6.5 pb-15 mobile:pt-5">
    <nav
      class="breadcrumb text-[11px] text-[#9a9181] mb-5 mobile:text-[10px]"
      aria-label="麵包屑"
    >
      <RouterLink to="/">首頁</RouterLink> /
      <RouterLink to="/explore">探索市集</RouterLink> / {{ market.name }}
    </nav>

    <!-- 活動圖片 -->
    <div class="gallery">
      <div
        class="hero relative overflow-hidden rounded-[10px] bg-[#ddd0b9] h-105 tablet:h-75 mobile:h-60"
      >
        <img
          v-if="activeImage"
          :src="activeImage"
          :alt="market.name"
          class="w-full h-full object-cover"
          @error="onImageError(activeImage)"
        />
        <div v-else class="market-photo photo-market h-full"></div>
        <span class="image-label"> {{ market.city }} · 免費入場 </span>
        <span v-if="market.state === 'ended'" class="ended-ribbon"
          >活動已結束</span
        >
      </div>
      <div
        v-if="images.length > 1"
        class="flex gap-2.5 mt-3 overflow-x-auto pb-1"
        role="list"
      >
        <button
          v-for="(img, i) in images"
          :key="img"
          type="button"
          class="thumb"
          :class="{ active: img === activeImage }"
          :aria-label="`查看第 ${i + 1} 張圖片`"
          @click="activeImage = img"
        >
          <img
            :src="img"
            alt=""
            class="w-full h-full object-cover"
            @error="onImageError(img)"
          />
        </button>
      </div>
    </div>

    <div
      class="grid grid-cols-[minmax(0,_1fr)_330px] gap-[60px] mt-9 compact:gap-8 compact:grid-cols-[minmax(0,_1fr)_300px] tablet:grid-cols-1 mobile:mt-6.5 mobile:gap-6"
    >
      <article class="min-w-0">
        <div class="eyebrow mb-2.5">MAKE TIME FOR SOMETHING GOOD</div>
        <h1
          class="text-[32px] leading-[1.35] mb-4 tablet:text-[29px] mobile:text-[25px]"
        >
          {{ market.name }}
        </h1>
        <div class="tags mb-7">
          <span v-for="c in market.categories" :key="c.categoryId" class="tag">
            {{ c.name }}
          </span>
        </div>

        <!-- 時間地點摘要 -->
        <div class="grid grid-cols-3 gap-3 mobile:grid-cols-1 mobile:gap-2.5">
          <div class="fact">
            <Icon name="calendar" :size="20" />
            <div>
              <p class="fact-label">活動日期</p>
              <p class="fact-value">{{ marketDate }}</p>
            </div>
          </div>
          <div class="fact">
            <Icon name="sun" :size="20" />
            <div>
              <p class="fact-label">活動時間</p>
              <p class="fact-value">
                {{ firstTime || "依主辦公告" }}
                <span v-if="!sameTimeEveryDay" class="text-[11px] text-muted"
                  >（每日不同）</span
                >
              </p>
            </div>
          </div>
          <div class="fact">
            <Icon name="pin" :size="20" />
            <div class="min-w-0">
              <p class="fact-label">活動地點</p>
              <p
                class="fact-value truncate"
                :title="market.placeName || location"
              >
                {{ market.placeName || market.city }}
              </p>
            </div>
          </div>
        </div>

        <!-- 介紹 -->
        <div class="content-section">
          <h2 class="block-title">關於這場市集</h2>
          <p class="body-text whitespace-pre-line">{{ market.description }}</p>
        </div>

        <!-- 每日時間 -->
        <div v-if="!sameTimeEveryDay" class="content-section">
          <h2 class="block-title">活動時間</h2>
          <ul class="m-0 p-0 list-none flex flex-col gap-2">
            <li
              v-for="s in market.schedules"
              :key="s.date"
              class="flex justify-between text-[13px] text-[#6f6b5d] py-2.5 px-4 bg-[#f6f2e9] rounded-[5px]"
            >
              <span>{{ formatDate(s.date) }}</span>
              <span>{{ s.startTime }}–{{ s.endTime }}</span>
            </li>
          </ul>
        </div>

        <!-- 招募資訊：只給攤商與主辦方看，一般會員與訪客不顯示（不讓逛市集的人看到攤位費） -->
        <div v-if="showRecruitment" class="content-section">
          <h2 class="block-title">攤商招募資訊</h2>
          <div class="grid grid-cols-2 gap-3 mobile:grid-cols-1">
            <div class="info-cell">
              <span>攤位費用</span>
              <b>NT$ {{ recruitment.boothFee.toLocaleString() }} / 攤</b>
            </div>
            <div class="info-cell">
              <span>攤位尺寸</span>
              <b v-if="recruitment.boothWidth && recruitment.boothDepth"
                >{{ recruitment.boothWidth }} ×
                {{ recruitment.boothDepth }} 公尺</b
              >
              <b v-else>依主辦安排</b>
            </div>
            <div class="info-cell">
              <span>報名期間</span>
              <b
                >{{ formatDate(recruitment.applicationStartDate) }} –
                {{ formatDate(recruitment.applicationEndDate) }}</b
              >
            </div>
            <div class="info-cell">
              <span>招募名額</span>
              <b
                >剩 {{ recruitment.remainingBooths }} /
                {{ recruitment.boothLimit }} 攤</b
              >
            </div>
          </div>
          <h3 class="text-[15px] mt-6 mb-2">招募條件</h3>
          <p class="body-text whitespace-pre-line">
            {{ recruitment.requirements || "主辦方沒有填寫招募條件。" }}
          </p>
          <a
            v-if="recruitment.boothLayoutUrl"
            :href="recruitment.boothLayoutUrl"
            target="_blank"
            rel="noopener"
            class="text-link mt-3"
            >查看攤位配置圖 <Icon name="arrow" :size="16"
          /></a>
        </div>

        <!-- 地點 -->
        <div class="content-section">
          <h2 class="block-title">活動地點</h2>
          <div
            class="flex items-center justify-between gap-4 p-4.5 rounded-[7px] bg-[#f6f2e9] mobile:flex-col mobile:items-start"
          >
            <div class="flex gap-3 min-w-0">
              <Icon name="pin" :size="20" class="text-brand shrink-0 mt-0.5" />
              <div class="min-w-0">
                <b v-if="market.placeName" class="block text-[14px]">{{
                  market.placeName
                }}</b>
                <span class="text-[13px] text-[#7d7b69]">{{ location }}</span>
              </div>
            </div>
            <a
              :href="mapUrl"
              target="_blank"
              rel="noopener"
              class="text-link whitespace-nowrap"
              >在 Google 地圖開啟 <Icon name="arrow" :size="16"
            /></a>
          </div>
        </div>

        <!-- 參與品牌 -->
        <div class="content-section border-b-0!">
          <div class="flex items-end justify-between mb-4">
            <h2 class="block-title mb-0!">參與品牌</h2>
            <RouterLink
              v-if="market.brands.length"
              to="/brands"
              class="text-link"
              >看所有特色品牌 <Icon name="arrow" :size="16"
            /></RouterLink>
          </div>
          <div
            v-if="market.brands.length"
            class="grid grid-cols-2 gap-3 mobile:grid-cols-1"
          >
            <RouterLink
              v-for="b in market.brands"
              :key="b.stallId"
              :to="{ name: 'brand-detail', params: { stallId: b.stallId } }"
              class="brand-card group"
              :class="{ absent: b.isAbsent }"
            >
              <img
                v-if="imageOk(b.logo)"
                :src="b.logo"
                :alt="b.brand"
                class="w-12 h-12 rounded-full object-cover shrink-0"
                @error="onImageError(b.logo)"
              />
              <span v-else class="monogram">{{ b.brand[0] }}</span>
              <div class="min-w-0">
                <b
                  class="block text-[14px] truncate group-hover:text-brand transition-colors"
                  >{{ b.brand }}</b
                >
                <span class="text-[11px] text-[#8a765c]">{{
                  b.categoryName
                }}</span>
                <!-- 攤商宣布這場臨時不出攤，品牌仍列出 -->
                <p v-if="b.isAbsent" class="absent-note">
                  本場暫停出攤<template v-if="b.absenceReason"
                    >：{{ b.absenceReason }}</template
                  >
                </p>
                <p
                  v-if="b.description"
                  class="text-[12px] text-[#7d7b69] mt-1 mb-0 line-clamp-2"
                >
                  {{ b.description }}
                </p>
              </div>
            </RouterLink>
          </div>
          <p v-else class="body-text">品牌名單準備中，更多美好即將登場。</p>
        </div>
      </article>

      <!-- 報名側欄 -->
      <aside
        class="aside self-start sticky top-[110px] tablet:static mobile:p-5"
      >
        <!-- 一般會員與訪客只保留收藏，不顯示攤位費、名額與報名按鈕 -->
        <template v-if="!showRecruitment">
          <h2 class="text-[19px] mt-0 mb-1.5 mx-0">喜歡這場市集嗎？</h2>
          <p class="text-[12px] text-[#8d8574] mt-0 mb-5">
            收藏起來，之後在「我的收藏」就找得到。
          </p>
        </template>
        <template v-else>
          <span class="status" :class="status.tone">● {{ status.label }}</span>
          <h2 class="text-[19px] mt-4.5 mb-1.5 mx-0">一起成為市集的一部分</h2>
          <p class="text-[12px] text-[#8d8574] m-0">
            把你的創作，帶到喜歡的人面前。
          </p>
          <div class="price mb-1!">
            NT$ {{ recruitment.boothFee.toLocaleString() }}
            <small class="[font:12px_var(--font-sans)] text-[#8d8574]"
              >/ 攤</small
            >
          </div>

          <!-- 名額進度 -->
          <div class="mb-5">
            <div class="flex justify-between text-[11px] text-[#8d8574] mb-1.5">
              <span>已報名 {{ soldRatio }}%</span>
              <span
                >剩餘
                <b class="text-ink">{{ recruitment.remainingBooths }}</b> /
                {{ recruitment.boothLimit }} 攤</span
              >
            </div>
            <div class="h-1.5 rounded-full bg-[#e3d7c4] overflow-hidden">
              <div
                class="h-full rounded-full bg-brand transition-[width]"
                :style="{ width: soldRatio + '%' }"
              ></div>
            </div>
            <p class="text-[11px] text-[#8d8574] mt-2.5 mb-0">
              報名截止：{{ formatDate(recruitment.applicationEndDate) }}
            </p>
          </div>

          <RouterLink
            v-if="applyAction.to"
            :to="applyAction.to"
            class="button primary w-full mb-2.5"
            >{{ applyAction.label }}<Icon name="arrow" :size="18"
          /></RouterLink>
          <button
            v-else
            type="button"
            class="button primary w-full mb-2.5"
            disabled
          >
            {{ applyAction.label }}
          </button>
        </template>
        <!-- 收藏限一般會員與攤商；訪客按了會導去登入，登入後自動收藏 -->
        <button
          v-if="!auth.isOrganizer"
          type="button"
          class="button secondary w-full"
          :class="{ saved }"
          :aria-pressed="saved"
          @click="store.save(market.id)"
        >
          <Icon name="heart" :size="18" />{{
            saved ? "已加入收藏" : "收藏這場市集"
          }}
        </button>
        <!-- 訪客可能是還沒登入的攤商：登入後回到這頁就看得到招募資訊與報名按鈕 -->
        <RouterLink
          v-if="!auth.isLoggedIn"
          :to="{ name: 'login', query: { redirect: route.fullPath } }"
          class="text-link mt-3"
          >攤商請登入查看招募資訊與報名 <Icon name="arrow" :size="16"
        /></RouterLink>

        <hr class="[border-width:1px_0_0] border-solid border-[#ddd2bf] my-5" />

        <!-- 主辦單位 -->
        <p class="text-[11px] text-[#8d8574] mt-0 mb-2.5">主辦單位</p>
        <div class="flex items-center gap-3">
          <img
            v-if="imageOk(market.organizer.logoUrl)"
            :src="market.organizer.logoUrl"
            :alt="market.organizer.name"
            class="w-11 h-11 rounded-full object-cover"
            @error="onImageError(market.organizer.logoUrl)"
          />
          <span v-else class="monogram w-11! h-11!">{{
            market.organizer.name[0]
          }}</span>
          <div class="min-w-0">
            <b class="block text-[14px] truncate">{{
              market.organizer.name
            }}</b>
            <a
              v-if="market.organizer.website"
              :href="market.organizer.website"
              target="_blank"
              rel="noopener"
              class="text-[11px] text-[#8d8574] hover:text-brand"
              >前往官方網站 ↗</a
            >
          </div>
        </div>
        <button type="button" class="text-link mt-4" @click="contact">
          聯繫與詢問 <Icon name="arrow" :size="16" />
        </button>
      </aside>
    </div>
  </section>
</template>

<style scoped>
.breadcrumb a:hover {
  color: var(--orange);
}

/* 圖片 */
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
.ended-ribbon {
  position: absolute;
  top: 14px;
  right: 14px;
  background: #3f3b34cc;
  color: #fff;
  font-size: 11px;
  padding: 4px 12px;
  border-radius: 3px;
  letter-spacing: 1px;
}

/* 內容區塊 */
.tag {
  background: #f0efe6;
  color: #8c8777;
  border-radius: 3px;
  font-size: 11px;
  padding: 3px 10px;
}
.fact {
  display: flex;
  gap: 12px;
  align-items: flex-start;
  padding: 14px 16px;
  border: 1px solid var(--line);
  border-radius: 7px;
  background: #fffdf8;
  color: var(--orange);
}
.fact-label {
  margin: 0;
  font-size: 11px;
  color: #9a9181;
}
.fact-value {
  margin: 2px 0 0;
  font-size: 13px;
  color: var(--color-ink);
  font-weight: 500;
}
.content-section {
  padding: 30px 0;
  border-bottom: 1px solid var(--line);
}
.block-title {
  font-size: 22px;
  margin: 0 0 14px;
}
.body-text {
  font-size: 13px;
  line-height: 2.1;
  color: #77776a;
  margin: 0;
}
.info-cell {
  display: flex;
  flex-direction: column;
  gap: 4px;
  padding: 14px 16px;
  border-radius: 6px;
  background: #f6f2e9;
  font-size: 12px;
  color: #88806c;
}
.info-cell b {
  font-size: 14px;
  font-weight: 500;
  color: #4f5340;
}

/* 品牌 */
.brand-card {
  transition: box-shadow 0.25s;
  display: flex;
  gap: 14px;
  align-items: flex-start;
  padding: 16px;
  border: 1px solid var(--line);
  border-radius: 7px;
  background: #fffdf8;
}
.brand-card.absent {
  background: #f7f3ea;
}
.brand-card.absent img,
.brand-card.absent .monogram {
  opacity: 0.55;
}
.absent-note {
  margin: 6px 0 0;
  display: block;
  width: fit-content;
  background: #f8e7e3;
  color: #a94f3d;
  border-radius: 4px;
  font-size: 11px;
  padding: 2px 7px;
}
.monogram {
  display: grid;
  place-items: center;
  flex-shrink: 0;
  width: 48px;
  height: 48px;
  border-radius: 999px;
  background: #ded3bd;
  color: #5d5442;
  font-family: var(--font-serif);
  font-size: 18px;
}

.brand-card:hover {
  box-shadow: 0 10px 24px #5040201a;
}

/* 側欄 */
.aside {
  padding: 26px;
  background: #f0e8d9;
  border: 1px solid #e3d7c4;
  border-radius: 9px;
}
.status {
  display: inline-block;
  font-size: 11px;
  padding: 5px 10px;
  border-radius: 4px;
  white-space: nowrap;
}
.status.open {
  background: #e5e9da;
  color: #6e795d;
}
.status.upcoming {
  background: #f3e3cf;
  color: #a5683a;
}
.status.closed {
  background: #e7e2d8;
  color: #8d8574;
}
.aside .button[disabled] {
  background: #d8cfc0;
  border-color: #d8cfc0;
  color: #7d7563;
  cursor: not-allowed;
  transform: none;
}
.aside .button.saved {
  color: var(--orange);
  border-color: var(--orange);
}

/* 載入骨架 */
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
