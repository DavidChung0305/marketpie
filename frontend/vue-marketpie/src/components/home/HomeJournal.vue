<script setup>
import { useRouter } from "vue-router";
import Icon from "@/components/AppIcon.vue";
import { useMarketStore } from "@/stores/market";

const router = useRouter();
const store = useMarketStore();

// 編輯推薦的逛法（靜態內容），點了帶條件到探索頁
const notes = [
  {
    no: "01",
    photo: "photo-plants",
    tag: "植栽花藝",
    title: "把一點綠意，帶回家",
    text: "從一盆好養的多肉開始。逛植栽攤時，記得問問攤主日照和澆水的習慣，讓喜歡可以長長久久。",
    search: { keyword: "植栽" },
  },
  {
    no: "02",
    photo: "photo-craft",
    tag: "文創手作",
    title: "第一次買手作陶器",
    text: "拿起來的重量、杯緣的觸感，都是挑選的線索。和創作者聊聊釉色的故事，會更捨不得放下。",
    search: { categoryGroup: "文創手作" },
  },
  {
    no: "03",
    photo: "photo-food",
    tag: "美食餐飲",
    title: "秋天的餐桌，從市集開始",
    text: "空著肚子出門剛剛好。一杯手沖、一塊磅蛋糕，再帶一罐小農果醬回家。",
    search: { categoryGroup: "美食餐飲" },
  },
];

function follow(note) {
  store.reset();
  Object.assign(store, note.search);
  router.push("/explore");
}
</script>

<template>
  <section class="wrap section">
    <div class="section-heading">
      <div>
        <div
          class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          MARKET NOTES
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          市集小誌・逛法提案
          <span
            class="small-sun font-sans text-[#c09d65] ml-3 text-[28px] mobile:text-[23px] mobile:ml-2"
            >✳</span
          >
        </h2>
      </div>
      <p class="text-[11px] mt-0 mb-[5px] tablet:text-[10px] mobile:hidden">
        不知道從哪裡逛起？跟著我們的小筆記。
      </p>
    </div>
    <div class="journal grid gap-5 compact:gap-4 mobile:gap-[21px]">
      <button
        v-for="n in notes"
        :key="n.no"
        type="button"
        class="note group text-left flex flex-col bg-[#fffdf8] [border:1px_solid_#e5e0d5] rounded-[7px] overflow-hidden p-0"
        @click="follow(n)"
      >
        <div class="photo relative overflow-hidden w-full">
          <div
            class="market-photo h-full transition-transform duration-500 group-hover:scale-105"
            :class="n.photo"
          ></div>
          <span class="image-label">{{ n.tag }}</span>
          <span
            class="absolute right-4 bottom-2 font-handwritten italic text-[#fff9ea] text-[34px] leading-none [text-shadow:0_1px_6px_#62513780]"
            >No.{{ n.no }}</span
          >
        </div>
        <div class="flex flex-col flex-1 pt-4.5 pb-4 px-5">
          <h3
            class="font-serif text-[18px] font-semibold m-0 mb-2 group-hover:text-brand transition-colors mobile:text-[17px]"
          >
            {{ n.title }}
          </h3>
          <p class="text-[11px] leading-[1.95] text-[#77776a] m-0 mb-3.5">
            {{ n.text }}
          </p>
          <span class="text-link mt-auto text-[11px]"
            >跟著去逛逛 <Icon name="arrow" :size="16"
          /></span>
        </div>
      </button>
    </div>
  </section>
</template>

<style scoped>
/* 第一篇放大在左側，另外兩篇疊在右邊 */
.journal {
  grid-template-columns: 1.25fr 1fr;
  grid-template-rows: auto auto;
}
.note:first-child {
  grid-row: span 2;
}
.note:first-child .photo {
  height: 300px;
}
.photo {
  height: 150px;
}
.note:not(:first-child) {
  flex-direction: row;
}
.note:not(:first-child) .photo {
  width: 42%;
  height: auto;
  min-height: 170px;
  flex-shrink: 0;
}
.note {
  transition:
    box-shadow 0.2s,
    transform 0.2s;
}
.note:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px #50402010;
}
.note .text-link {
  gap: 8px;
}
@media (max-width: 850px) {
  .journal {
    grid-template-columns: 1fr;
  }
  .note:first-child {
    grid-row: auto;
  }
  .note:first-child .photo {
    height: 220px;
  }
}
@media (max-width: 640px) {
  .note:not(:first-child) {
    flex-direction: column;
  }
  .note:not(:first-child) .photo {
    width: 100%;
    min-height: 0;
    height: 180px;
  }
}
@media (prefers-reduced-motion: reduce) {
  .note,
  .note .market-photo {
    transition: none;
  }
}
</style>
