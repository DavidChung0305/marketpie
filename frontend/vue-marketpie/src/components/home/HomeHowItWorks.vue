<script setup>
import { ref } from "vue";
import Icon from "@/components/AppIcon.vue";

const roles = [
  {
    key: "visitor",
    label: "我想逛市集",
    icon: "heart",
    steps: [
      ["找市集", "依地區、日期或喜歡的風格搜尋"],
      ["收藏", "把想去的市集先收進口袋"],
      ["出發", "看好時間地點，週末見"],
    ],
    cta: { text: "開始探索", to: "/explore" },
  },
  {
    key: "vendor",
    label: "我是攤商",
    icon: "bag",
    steps: [
      ["建立攤位", "註冊後填好品牌、照片與商品"],
      ["報名市集", "上傳文件，等待主辦審核"],
      ["繳費出攤", "審核通過後線上繳攤位費"],
    ],
    cta: { text: "註冊成為攤商", to: "/register/vendor" },
  },
  {
    key: "organizer",
    label: "我是主辦方",
    icon: "star",
    steps: [
      ["選擇方案", "挑一個適合的刊登方案"],
      ["刊登市集", "填寫活動資訊，送出審核"],
      ["招募攤商", "審核報名、安排攤位"],
    ],
    cta: { text: "了解主辦專區", to: "/organizer" },
  },
];
const active = ref(roles[0].key);
</script>

<template>
  <section class="wrap section">
    <div class="section-heading tablet:flex-wrap">
      <div>
        <div
          class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          HOW IT WORKS
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          三個步驟，就能開始。
        </h2>
      </div>
      <div class="flex gap-2 flex-wrap" role="tablist" aria-label="選擇身分">
        <button
          v-for="r in roles"
          :key="r.key"
          type="button"
          role="tab"
          class="chip flex items-center gap-1.5"
          :class="{ selected: active === r.key }"
          :aria-selected="active === r.key"
          @click="active = r.key"
        >
          <Icon :name="r.icon" :size="15" />{{ r.label }}
        </button>
      </div>
    </div>

    <template v-for="r in roles" :key="r.key">
      <div
        v-if="active === r.key"
        role="tabpanel"
        class="grid grid-cols-[1fr_1fr_1fr_auto] items-center gap-4 bg-[#fffdf8] [border:1px_solid_var(--line)] rounded-[8px] py-7 px-8 compact:grid-cols-3 compact:px-6 mobile:grid-cols-1 mobile:p-5 mobile:gap-0"
      >
        <div
          v-for="([title, text], i) in r.steps"
          :key="title"
          class="step relative flex items-start gap-3.5 mobile:py-3.5"
        >
          <span
            class="font-price text-[34px] leading-none text-[#d4a36b] shrink-0 mobile:text-[28px]"
            >{{ String(i + 1).padStart(2, "0") }}</span
          >
          <div>
            <h3 class="font-serif text-[16px] m-0 mb-1">{{ title }}</h3>
            <p class="text-[11px] text-[#8e8c80] m-0">{{ text }}</p>
          </div>
        </div>
        <RouterLink
          :to="r.cta.to"
          class="button primary text-[12px] compact:col-span-3 compact:justify-self-start mobile:col-span-1 mobile:mt-3"
          >{{ r.cta.text }} <Icon name="arrow" :size="18"
        /></RouterLink>
      </div>
    </template>
  </section>
</template>

<style scoped>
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
/* 步驟之間的虛線箭頭 */
.step:not(:nth-child(3))::after {
  content: "";
  position: absolute;
  right: 12px;
  top: 16px;
  width: 36px;
  border-top: 1px dashed #d5c2a8;
}
@media (max-width: 1100px) {
  .step:not(:nth-child(3))::after {
    display: none;
  }
}
@media (max-width: 640px) {
  .chip {
    font-size: 11px;
    padding: 7px 12px;
  }
  .step + .step {
    border-top: 1px dashed #e3d8c6;
  }
}
</style>
