<script setup>
import { computed, onMounted, ref } from "vue";
import Icon from "@/components/AppIcon.vue";
import { useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import MarketCard from "@/components/MarketCard.vue";
import { categories } from "@/data/categories";
import { getPublicMarkets } from "@/services/marketService";
import { useMarketStore } from "@/stores/market";
import AnnouncementBar from "@/components/AnnouncementBar.vue";
import HomeStats from "@/components/home/HomeStats.vue";
import HomeWeekend from "@/components/home/HomeWeekend.vue";
import HomeRegions from "@/components/home/HomeRegions.vue";
import HomeBrands from "@/components/home/HomeBrands.vue";
import HomeJournal from "@/components/home/HomeJournal.vue";
import HomeVoices from "@/components/home/HomeVoices.vue";
import HomeHowItWorks from "@/components/home/HomeHowItWorks.vue";
import HomeFaq from "@/components/home/HomeFaq.vue";
const store = useMarketStore();
const { keyword, city, date, favorites } = storeToRefs(store);
const { save } = store;
const router = useRouter();
const search = () => router.push("/explore");

// 最近要登場的 4 場：第 1 場放主視覺的本月精選，第 2～4 場放精選市集，兩邊不重複；null 是載入中
const upcoming = ref(null);
const featuredFailed = ref(false);
async function loadFeatured() {
  featuredFailed.value = false;
  try {
    const data = await getPublicMarkets({ sort: "date", pageSize: 4 });
    upcoming.value = data.items;
  } catch {
    featuredFailed.value = true;
  }
}
onMounted(loadFeatured);
const featured = computed(() => upcoming.value?.slice(1) ?? null);

// 2026-10-18T00:00:00 → 10.18，同一天只顯示一次
const dotDate = (value) => value.slice(5, 10).replace("-", ".");
const heroMarket = computed(() => {
  const m = upcoming.value?.[0];
  if (!m) return null;
  const from = dotDate(m.startDate);
  const to = m.endDate ? dotDate(m.endDate) : from;
  return {
    id: m.id,
    name: m.name,
    place: [m.city, m.district].filter(Boolean).join("・"),
    date: from === to ? from : `${from} — ${to}`,
  };
});
// 首頁的風格分類是展示用的名稱，探索頁改用資料庫的分類群組；
// 對不到群組的用關鍵字搜尋（比對市集名稱、介紹與招募分類名稱）
const CATEGORY_SEARCH = {
  生活風格: { keyword: "生活" },
  手作設計: { categoryGroup: "文創手作" },
  美食甜點: { categoryGroup: "美食餐飲" },
  植栽花藝: { keyword: "植栽" },
  古著選物: { categoryGroup: "古董二手" },
  毛孩友善: { keyword: "寵物" },
};
const chooseCategory = (name) => {
  store.reset();
  Object.assign(store, CATEGORY_SEARCH[name]);
  search();
};
</script>

<template>
  <!--跑馬燈-->
      <AnnouncementBar />

  <section
    class="hero wrap relative grid grid-cols-[1fr_1.08fr] gap-12.5 items-center wide:gap-17.5 wide:pt-6 wide:pb-[55px] compact:gap-8 tablet:gap-[23px] mobile:grid-cols-1 mobile:gap-[35px] mobile:pt-4 mobile:pb-8 pt-6 pb-12.5"
  >
    <div class="hero-copy">
      <div
        class="eyebrow compact:text-[8px] tablet:text-[6px] tablet:tracking-[1.3px] mobile:text-[8px] mobile:tracking-[1.7px] mobile:mb-4"
      >
        <span class="w-1.5 h-1.5 bg-brand rounded-full"></span> WEEKENDS ARE
        MADE FOR WANDERING
      </div>
      <h1
        class="text-[48px] leading-[1.7] font-bold tracking-[0.02em] mb-[23px] whitespace-nowrap wide:text-[51px] compact:text-[39px] tablet:text-[31px] mobile:text-[36px] mobile:leading-[1.65] mobile:mb-[19px]"
      >
        把日子，<br />逛成<span class="orange-word text-brand relative"
          >喜歡的樣子<svg
            class="absolute left-0 bottom-[-6px] w-full h-[15px] [fill:none] [stroke:#d4a36b] [stroke-width:2.5]"
            viewBox="0 0 370 16"
          >
            <path d="M2 12Q180-4 368 8" /></svg></span
        >。
      </h1>
      <p
        class="text-[14px] leading-[2.1] tracking-[1px] mb-[29px] tablet:text-[12px] tablet:tracking-[0] mobile:leading-[2] mobile:mb-[21px]"
      >
        一點手作的溫度，一口在地的滋味。<br />在市集派，找到你的下一個美好週末。
      </p>
      <RouterLink to="/explore" class="button primary"
        >出發，逛市集 <Icon name="arrow" :size="18"
      /></RouterLink>
      <div
        class="hero-foot flex gap-3 items-center mt-[33px] compact:gap-2 tablet:hidden"
      >
        <div class="little-faces flex pl-1">
          <span
            class="w-[31px] h-[31px] rounded-full [border:2px_solid_var(--cream)] bg-[#d6bc93] grid place-items-center ml-[-5px] font-serif text-[11px]"
            >陶</span
          ><span
            class="w-[31px] h-[31px] rounded-full [border:2px_solid_var(--cream)] bg-[#d6bc93] grid place-items-center ml-[-5px] font-serif text-[11px]"
            >食</span
          ><span
            class="w-[31px] h-[31px] rounded-full [border:2px_solid_var(--cream)] bg-[#d6bc93] grid place-items-center ml-[-5px] font-serif text-[11px]"
            >植</span
          >
        </div>
        <p class="text-[10px] tracking-[0.5px] compact:text-[9px] m-0">
          和喜歡生活的人，<strong class="font-medium text-[#626658]"
            >一起發現美好。</strong
          >
        </p>
      </div>
    </div>
    <div
      class="hero-visual h-[457px] relative pb-4.5 wide:h-[485px] compact:h-105 tablet:h-90 mobile:h-90 mobile:my-0 mobile:ml-0 mobile:mr-2"
    >
      <div
        class="hero-picture h-full w-full rounded-[105px_8px_8px_8px] bg-[#d4ba91] relative mobile:rounded-[80px_7px_7px_7px]"
      ></div>
      <span
        class="handwritten absolute top-[27px] left-10 text-[#fff9ea] font-handwritten italic text-[20px] [text-shadow:0_1px_5px_#625137] [transform:rotate(-6deg)] tablet:text-[16px] tablet:top-9.5 tablet:left-[25px] mobile:left-8.5 mobile:top-[33px] mobile:text-[19px]"
        >a good day, a little market.</span
      >
      <div
        class="round-stamp w-26 h-26 absolute top-[-22px] right-[-22px] rounded-full bg-[#f3e3bd] text-[#856136] [border:1px_solid_#ac8757] [outline:5px_solid_var(--cream)] flex flex-col items-center justify-center text-[8px] tracking-[1.5px] leading-[1.5] [transform:rotate(12deg)] tablet:w-[85px] tablet:h-[85px] tablet:right-[-10px] tablet:top-[-15px] tablet:text-[7px] mobile:right-[-8px]"
      >
        MEET AT<br /><b
          class="font-serif text-[22px] tracking-[1px] tablet:text-[18px]"
          >市集派</b
        ><br />THE MARKET
        <Icon class="mt-[3px]" name="sun" :size="22" />
      </div>
      <RouterLink
        v-if="heroMarket"
        :to="`/market/${heroMarket.id}`"
        class="hero-caption absolute bottom-10 left-[23px] right-[23px] bg-[rgba(255,_252,_242,_0.94)] [backdrop-filter:blur(8px)] py-[17px] px-5 rounded-[5px] flex justify-between items-center [box-shadow:0_8px_25px_#302d1712] tablet:left-[13px] tablet:right-[13px] tablet:p-[13px] mobile:left-[17px] mobile:right-[17px] mobile:bottom-9 mobile:py-[15px] mobile:px-[17px]"
        ><div>
          <span
            class="text-[8px] tracking-[1.1px] text-[#717b5f] tablet:text-[6px] mobile:text-[8px]"
            ><i
              class="h-[5px] w-[5px] bg-[#7d8c67] inline-block rounded-full mr-[7px]"
            ></i>
            本月精選 MARKET OF THE MONTH</span
          >
          <h3
            class="font-serif text-[18px] tablet:text-[14px] mobile:text-[18px] my-1 mx-0"
          >
            {{ heroMarket.name }}
          </h3>
          <p
            class="text-[10px] flex items-center gap-[5px] tablet:text-[8px] mobile:text-[10px] m-0"
          >
            <Icon name="pin" :size="14" />{{ heroMarket.place }}
            <span class="ml-[15px] tablet:ml-[5px] mobile:ml-[13px]">{{
              heroMarket.date
            }}</span>
          </p>
        </div>
        <span
          class="caption-arrow rounded-full w-[35px] h-[35px] [border:1px_solid_#d5c2a8] grid place-items-center text-[#a46640] tablet:w-[27px] tablet:h-[27px] mobile:w-8 mobile:h-8"
          ><Icon name="arrow" /></span></RouterLink
      ><span
        class="visual-note text-[8px] tracking-[1.5px] absolute bottom-[-8px] right-0 text-[#858479]"
        >01 / 03
        <span class="text-[#c49d7c] my-0 mx-[9px]">──────</span>
        AUTUMN EDITION</span
      >
    </div>
  </section>
  <section class="search-section wrap pt-0">
    <form
      class="search-bar py-5 px-[23px] bg-white [border:1px_solid_var(--line)] rounded-[8px] flex items-center [box-shadow:0_9px_25px_#50401b05] compact:p-[17px] tablet:flex-wrap tablet:gap-3.5 mobile:p-[17px] mobile:gap-y-4.5 mobile:gap-x-0"
      @submit.prevent="search"
    >
      <label
        class="search-key flex items-center gap-3.5 w-[22%] [border-right:1px_solid_var(--line)] compact:gap-2 tablet:w-[26%] tablet:[border:0] mobile:w-1/2 mobile:pr-2.5 mobile:pl-0 py-0 px-5.5 compact:px-3"
        ><Icon class="text-[#9a8c74]" name="search" /><span
          class="text-[10px] font-semibold block w-full text-[#4e5145]"
          >想找什麼市集？<input
            class="block w-full [border:0] bg-transparent text-[12px] mt-[3px] [outline-offset:0] text-[#7b7c70] min-w-0 py-0.5 px-0"
            v-model="keyword"
            placeholder="搜尋市集、地點或喜歡的風格" /></span></label
      ><label
        class="flex items-center gap-3.5 w-[22%] [border-right:1px_solid_var(--line)] compact:gap-2 tablet:w-[26%] tablet:[border:0] mobile:w-1/2 mobile:pr-2.5 mobile:pl-0 py-0 px-5.5 compact:px-3"
        ><Icon class="text-[#9a8c74]" name="pin" /><span
          class="text-[10px] font-semibold block w-full text-[#4e5145]"
          >探索地區<select
            class="block w-full [border:0] bg-transparent text-[12px] mt-[3px] [outline-offset:0] text-[#7b7c70] min-w-0 py-0.5 px-0"
            v-model="city"
          >
            <option value="">所有縣市</option>
            <option>臺北市</option>
            <option>臺中市</option>
            <option>臺南市</option>
            <option>高雄市</option>
          </select></span
        ></label
      ><label
        class="flex items-center gap-3.5 w-[22%] [border-right:1px_solid_var(--line)] compact:gap-2 tablet:w-[26%] tablet:[border:0] mobile:w-1/2 mobile:pr-2.5 mobile:pl-0 py-0 px-5.5 compact:px-3"
        ><Icon class="text-[#9a8c74]" name="calendar" /><span
          class="text-[10px] font-semibold block w-full text-[#4e5145]"
          >出發日期<input
            class="block w-full [border:0] bg-transparent text-[12px] mt-[3px] [outline-offset:0] text-[#7b7c70] min-w-0 py-0.5 px-0"
            aria-label="出發日期"
            type="date"
            v-model="date" /></span></label
      ><button
        class="button primary shrink-0 text-[12px] tablet:w-full mobile:mt-0 py-3 px-[23px] compact:px-4"
        type="submit"
      >
        尋找好去處 <Icon name="search" :size="18" />
      </button>
    </form>
    <div
      class="hot-search flex gap-[17px] text-[10px] items-center mt-3.5 text-[#8e8c80] flex-wrap mobile:gap-y-[7px] mobile:gap-x-[11px] mobile:text-[9px]"
    >
      <span class="text-[#626557]">大家都在找</span
      ><button
        class="text-[10px] mobile:text-[9px] p-0"
        @click="chooseCategory('手作設計')"
      >
        # 手作的溫度</button
      ><button
        class="text-[10px] mobile:text-[9px] p-0"
        @click="chooseCategory('毛孩友善')"
      >
        # 帶毛孩散步</button
      ><button
        class="text-[10px] mobile:text-[9px] p-0"
        @click="chooseCategory('美食甜點')"
      >
        # 甜點控集合</button
      ><button
        class="text-[10px] mobile:text-[9px] p-0"
        @click="
          city = '臺北市';
          search();
        "
      >
        # 臺北週末提案
      </button>
    </div>
  </section>
  <HomeStats />
  <section class="section wrap">
    <div class="section-heading">
      <div>
        <div
          class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          FIND YOUR KIND OF JOY
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          今天，想逛哪一派？<span
            class="small-sun font-sans text-[#c09d65] ml-3 text-[28px] mobile:text-[23px] mobile:ml-2"
            >✳</span
          >
        </h2>
      </div>
      <p
        class="text-[11px] mt-0 mb-[5px] tablet:text-[10px] mobile:hidden mx-0"
      >
        跟著喜歡，找到屬於你的市集風景。
      </p>
    </div>
    <div
      class="category-grid grid grid-cols-[repeat(6,_1fr)] gap-3.5 tablet:gap-2 mobile:grid-cols-[repeat(3,_1fr)] mobile:gap-2.5"
    >
      <button
        class="flex flex-col items-center bg-[#f3f0e7] [border:1px_solid_transparent] rounded-[7px] pt-[23px] pb-4.5 gap-1 mobile:pt-[13px] mobile:pb-3.5 px-2 tablet:py-[15px] tablet:px-[5px] mobile:px-1"
        v-for="c in categories.slice(1)"
        @click="chooseCategory(c.name)"
      >
        <span
          class="category-icon h-11.5 w-11.5 grid place-items-center text-[#9c724d] mb-[7px] mobile:h-[35px] mobile:mb-1"
          ><Icon :name="c.icon" :size="27" /></span
        ><b class="text-[12px] tracking-[1px] font-medium tablet:text-[11px]">{{
          c.name
        }}</b
        ><span>{{
          {
            生活風格: "生活的美好提案",
            手作設計: "獨一無二的心意",
            美食甜點: "每一口都是幸福",
            植栽花藝: "把自然帶回家",
            古著選物: "尋找時光的寶藏",
            毛孩友善: "和牠一起去散步",
          }[c.name]
        }}</span>
      </button>
    </div>
  </section>
  <HomeWeekend />
  <section
    class="featured-section bg-[#f0eee5] [border-top:1px_solid_#e8e5da] [border-bottom:1px_solid_#e8e5da]"
  >
    <div class="wrap section pt-[43px] pb-[29px] mobile:pt-8.5">
      <div class="section-heading mobile:items-end">
        <div>
          <div
            class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
          >
            GOOD DAYS AHEAD
          </div>
          <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[21px]">
            下一站，美好週末
            <span class="heading-tag mobile:hidden">精選市集</span>
          </h2>
        </div>
        <RouterLink to="/explore" class="text-link"
          >探索所有市集 <Icon name="arrow" :size="18"
        /></RouterLink>
      </div>
      <div v-if="featuredFailed" class="empty py-12!">
        <p class="text-[13px]">市集資料載入失敗，請稍後再試。</p>
        <button class="button secondary" @click="loadFeatured">重新載入</button>
      </div>
      <div v-else-if="!featured" class="card-grid" aria-busy="true">
        <div
          v-for="n in 3"
          :key="n"
          class="skeleton h-[340px] rounded-[7px]"
        ></div>
      </div>
      <div v-else-if="!featured.length" class="empty py-12!">
        <p class="text-[13px]">
          {{ upcoming.length ? "除了本月精選那場，" : "" }}近期還沒有新的市集，過幾天再回來看看。
        </p>
      </div>
      <div v-else class="card-grid">
        <MarketCard
          v-for="m in featured"
          :key="m.id"
          :market="m"
          :saved="favorites.includes(m.id)"
          @save="save"
        />
      </div>
      <div
        class="editor-note flex items-center justify-center gap-2 text-[#8e8d7d] text-[10px] mt-6 tracking-[1px] mobile:text-[8px] mobile:tracking-[0]"
      >
        <Icon name="sun" :size="17" />
        不用安排得太滿，留一點時間，給剛剛好的遇見。
      </div>
    </div>
  </section>
  <HomeRegions />
  <HomeBrands />
  <HomeJournal />
  <HomeVoices />
  <HomeHowItWorks />
  <HomeFaq />
  <section
    class="wrap join-section bg-[#efe4d3] [border:1px_solid_#e6d9c3] grid grid-cols-[170px_1fr_auto] items-center gap-6 py-[29px] px-8.5 rounded-[7px] compact:grid-cols-[120px_1fr_auto] compact:p-[25px] tablet:grid-cols-[1fr_auto] mobile:flex mobile:items-start mobile:flex-col mobile:p-[25px] mobile:gap-[21px] my-[49px] mobile:my-[31px]"
  >
    <div
      class="join-art relative h-32 flex items-center justify-center text-[#a26943] gap-[11px] [transform:rotate(-5deg)] tablet:hidden"
    >
      <Icon name="bag" :size="60" /><span
        class="font-handwritten text-[15px] leading-[1.25] tracking-[1px] compact:hidden"
        >HELLO,<br />CREATORS!</span
      ><i
        class="absolute right-[17px] top-0 text-[34px] not-italic text-[#a3a279] compact:right-[5px]"
        >✳</i
      >
    </div>
    <div>
      <div class="eyebrow text-[8px] mb-[9px] mobile:tracking-[1.6px]">
        YOUR PASSION BELONGS HERE
      </div>
      <h2 class="text-[25px] mb-[11px] compact:text-[21px] mobile:text-[23px]">
        讓你的熱愛，被更多人看見。
      </h2>
      <p class="text-[11px] leading-[1.9] m-0">
        你專心創作，我們幫你找到舞台。<br />無論是第一次出攤，還是想辦一場理想中的市集。
      </p>
    </div>
    <div
      class="join-actions flex items-center flex-col gap-[15px] mobile:items-start mobile:gap-3"
    >
      <RouterLink to="/explore" class="button primary text-[11px]"
        >尋找出攤機會 <Icon name="arrow" :size="18" /></RouterLink
      ><RouterLink to="/organizer" class="text-link"
        >我是主辦方，想刊登市集 ↗</RouterLink
      >
    </div>
  </section>
</template>

<style scoped>
.little-faces span:nth-child(2) {
  background: #b9c4a6;
}
.little-faces span:nth-child(3) {
  background: #e4b398;
}
.hero-picture {
  background:
    linear-gradient(0deg, #30271538, transparent 60%),
    url("@/assets/images/market-generated.png") center/cover,
    url("@/assets/images/market-art.svg") center/cover;
  background-color: #d4ba91;
}
.hero-picture:after {
  content: "";
  position: absolute;
  inset: 0;
  box-shadow: inset 0 0 70px #70442013;
  border-radius: inherit;
}
.hero-caption:hover {
  background: white;
  transform: translateY(-3px);
}
.search-bar > label:first-child {
  padding-left: 0;
  width: 38%;
}
.search-bar > label:nth-child(3) {
  border: 0;
}
.hot-search button:hover {
  color: var(--orange);
}
.category-grid > button:nth-child(2n) {
  background: #f3ece2;
}
.category-grid > button:nth-child(3n) {
  background: #eff0e6;
}
.category-grid > button:hover {
  border-color: #c99a78;
  transform: translateY(-4px);
  background: #f0e5d3;
}
.category-grid > button:nth-child(3n) .category-icon {
  color: #7c8765;
}
.category-grid > button > span:last-child {
  font-size: 9px;
  color: #949083;
}
.join-actions .text-link {
  font-size: 10px;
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
@media (max-width: 850px) {
  .category-grid > button > span:last-child {
    font-size: 8px;
  }
  .featured-section .market-card:last-child {
    display: none;
  }
  .search-bar > label:first-child {
    width: 44%;
  }
}
@media (max-width: 640px) {
  .search-bar > label:first-child {
    width: 100%;
    border-bottom: 1px solid var(--line);
    padding-bottom: 13px;
  }
  .search-bar > label:nth-child(3) {
    padding-left: 14px;
    border-left: 1px solid var(--line);
  }
  .category-grid > button > span:last-child {
    font-size: 8px;
  }
  .featured-section .market-card:last-child {
    display: block;
  }
}
</style>
