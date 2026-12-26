<script setup>
import Icon from "@/components/AppIcon.vue";
import { useUiStore } from "@/stores/ui";
const { open } = useUiStore();

const faqs = [
  {
    q: "逛市集需要買票嗎？",
    a: "大部分市集都是免費入場，實際規定請以每場市集詳情頁的說明為準。",
  },
  {
    q: "怎麼報名成為市集攤商？",
    a: "註冊攤商帳號，在「我的攤位」填好品牌資料與應附文件，再到想參加的市集詳情頁按「我要報名出攤」。主辦審核通過後，就能線上繳交攤位費。",
  },
  {
    q: "主辦方要怎麼刊登市集？",
    a: "註冊主辦方帳號後選擇刊登方案，填寫活動資訊並送出審核，通過後市集就會出現在探索頁。",
  },
  {
    q: "收藏的市集會保留多久？",
    a: "收藏目前存在這台裝置的瀏覽器裡，重新整理也會保留；清除瀏覽資料或換裝置就看不到囉。",
  },
];
</script>

<template>
  <section class="wrap section">
    <div
      class="grid grid-cols-[0.8fr_1.2fr] gap-14 items-start compact:gap-9 tablet:grid-cols-1 tablet:gap-6"
    >
      <div>
        <div
          class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          GOOD TO KNOW
        </div>
        <h2 class="text-[27px] mb-3 tablet:text-[23px] mobile:text-[22px]">
          出門前，<br class="tablet:hidden" />先知道這些。
        </h2>
        <p class="text-[11px] leading-[1.9] mb-5">
          關於逛市集、出攤與刊登，大家最常問的幾件事。
        </p>
        <div class="flex items-center gap-5 flex-wrap">
          <RouterLink to="/help" class="text-link"
            >看所有常見問題 <Icon name="arrow" :size="18"
          /></RouterLink>
          <button
            type="button"
            class="text-link"
            @click="open('support', '有什麼可以幫你的嗎？')"
          >
            聯繫我們
          </button>
        </div>
      </div>
      <div>
        <details
          v-for="(f, i) in faqs"
          :key="f.q"
          class="faq [border-bottom:1px_solid_#ded7c9] py-[19px]"
          :open="i === 0"
        >
          <summary
            class="flex items-center justify-between gap-4 [cursor:pointer] font-serif font-semibold text-[16px] mobile:text-[15px]"
          >
            {{ f.q }}
            <span
              class="plus shrink-0 text-[#b08a62] text-[18px] font-sans font-normal"
              >+</span
            >
          </summary>
          <p class="text-[12px] leading-[1.95] pt-3 m-0 mobile:text-[12px]">
            {{ f.a }}
          </p>
        </details>
      </div>
    </div>
  </section>
</template>

<style scoped>
.faq:first-child {
  border-top: 1px solid #ded7c9;
}
.faq summary {
  list-style: none;
}
.faq summary::-webkit-details-marker {
  display: none;
}
.plus {
  transition: transform 0.2s;
}
.faq[open] .plus {
  transform: rotate(45deg);
}
.faq summary:hover {
  color: var(--orange);
}
</style>
