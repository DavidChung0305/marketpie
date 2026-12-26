<script setup>
import { useRouter } from "vue-router";
import Icon from "@/components/AppIcon.vue";
import { useMarketStore } from "@/stores/market";

const router = useRouter();
const store = useMarketStore();

// 探索頁一次只能篩一個縣市，所以地區卡片裡列出縣市讓人直接點
const regions = [
  {
    name: "北部",
    en: "NORTH",
    note: "老屋、文創園區與河岸草地",
    cities: [
      "臺北市",
      "新北市",
      "基隆市",
      "桃園市",
      "新竹市",
      "新竹縣",
      "宜蘭縣",
    ],
  },
  {
    name: "中部",
    en: "CENTRAL",
    note: "巷弄手作與山城的慢步調",
    cities: ["臺中市", "苗栗縣", "彰化縣", "南投縣", "雲林縣"],
  },
  {
    name: "南部",
    en: "SOUTH",
    note: "陽光、古都與在地好味道",
    cities: ["嘉義市", "嘉義縣", "臺南市", "高雄市", "屏東縣"],
  },
  {
    name: "東部・離島",
    en: "EAST & ISLANDS",
    note: "海風裡的小農與手作",
    cities: ["花蓮縣", "臺東縣", "澎湖縣", "金門縣", "連江縣"],
  },
];

function chooseCity(city) {
  store.reset();
  store.city = city;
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
          WANDER AROUND TAIWAN
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          從你在的地方，出發。
        </h2>
      </div>
      <p class="text-[11px] mt-0 mb-[5px] tablet:text-[10px] mobile:hidden">
        選一個城市，看看附近有什麼好去處。
      </p>
    </div>
    <div
      class="grid grid-cols-4 gap-3.5 compact:grid-cols-2 mobile:grid-cols-1 mobile:gap-2.5"
    >
      <div
        v-for="r in regions"
        :key="r.name"
        class="region relative overflow-hidden rounded-[7px] [border:1px_solid_var(--line)] pt-6 pb-5 px-5.5 mobile:pt-5 mobile:pb-4"
      >
        <span
          class="absolute right-4 top-4 text-[8px] tracking-[1.5px] text-[#a99a80]"
          >{{ r.en }}</span
        >
        <Icon class="region-icon mb-2.5" name="pin" :size="24" />
        <h3 class="font-serif text-[20px] m-0 mb-1">{{ r.name }}</h3>
        <p class="text-[10px] text-[#8e8c80] m-0 mb-4">{{ r.note }}</p>
        <div class="flex flex-wrap gap-1.5">
          <button
            v-for="c in r.cities"
            :key="c"
            type="button"
            class="city"
            @click="chooseCity(c)"
          >
            {{ c }}
          </button>
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
.region {
  background: #f3f0e7;
}
.region:nth-child(2) {
  background: #f3ece2;
}
.region:nth-child(3) {
  background: #eff0e6;
}
.region:nth-child(4) {
  background: #efe9df;
}
.region-icon {
  color: #9c724d;
}
.region:nth-child(3) .region-icon {
  color: #7c8765;
}
.city {
  background: #fffdf8cc;
  border: 1px solid #e3dccd;
  border-radius: 30px;
  color: #6d6a5d;
  font-size: 11px;
  padding: 3px 11px;
  transition:
    background 0.2s,
    color 0.2s;
}
.city:hover {
  color: #fff;
  background: var(--orange);
  border-color: var(--orange);
}
</style>
