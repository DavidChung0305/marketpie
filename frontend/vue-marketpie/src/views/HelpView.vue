<script setup>
import PageBanner from "@/components/PageBanner.vue";
import Icon from "@/components/AppIcon.vue";
import { useUiStore } from "@/stores/ui";

const { open } = useUiStore();

const faqs = [
  {
    question: "參加市集需要購買門票嗎？",
    answer:
      "是否需要購票依各場市集規定而定，建議前往市集詳情頁查看活動資訊。攤商報名費用與一般民眾入場費用不同，請留意相關說明。",
  },
  {
    question: "如何報名成為市集攤商？",
    answer:
      "登入攤商帳號後，前往「探索市集」尋找正在招募的活動，進入市集詳情頁並點選報名出攤，填寫商品資訊及相關需求後送出。報名結果可於攤商專區查看。",
  },
  {
    question: "送出攤商報名後，就代表報名成功了嗎？",
    answer:
      "送出報名後，仍需等待主辦方審核。審核通過後，請依通知及指定期限完成攤位費付款；完成付款後，才算完成報名程序。實際狀態請以報名紀錄為準。",
  },
  {
    question: "主辦單位如何刊登市集活動？",
    answer:
      "登入主辦方帳號後，進入「主辦專區」建立市集，填寫活動資訊、招募條件及攤位資料。完成刊登方案購買並取得可用刊登額度後，即可送出活動審核；審核通過後，市集將正式上架。",
  },
  {
    question: "主辦方可以管理攤商報名與攤位安排嗎？",
    answer:
      "可以。主辦方可在主辦專區查看各場市集的報名名單、審核攤商資料、追蹤付款狀態，並為符合條件的攤商安排攤位。完成安排後，也可公布攤位資訊供攤商查看。",
  },
  {
    question: "收藏的市集與追蹤的品牌會保留嗎？",
    answer:
      "登入帳號後，可以收藏感興趣的市集及追蹤喜歡的攤商品牌，方便日後再次查看。相關紀錄會與帳號關聯，不限於目前使用的瀏覽器。",
  },
  {
    question: "市集派可以進行線上付款嗎？",
    answer:
      "平台提供主辦方刊登方案購買及攤商攤位費付款流程。付款方式、金額及期限依實際訂單與活動規定為準。專題展示環境中的交易可能使用測試或模擬付款，不代表實際扣款。",
  },
  {
    question: "遇到報名、付款或帳號問題怎麼辦？",
    answer:
      "若有平台操作、報名紀錄或付款相關疑問，可以透過下方「聯繫我們」提交問題，由平台管理人員協助處理。若是活動現場安排或招募內容，建議優先向該場市集主辦方確認。",
  },
];
</script>

<template>
  <PageBanner eyebrow="WE ARE HERE FOR YOU" title="有些小疑問？我們在這裡。" description="從探索市集、報名出攤到活動刊登，常見問題一次為你解答。" />

  <section class="wrap section faq max-w-212.5">
    <details v-for="(faq, i) in faqs" :key="i" class="[border-bottom:1px_solid_#ded7c9] py-[21px] px-0">
      <summary class="[cursor:pointer] font-serif font-semibold text-[17px] mobile:text-[15px]">
        {{ faq.question }}
      </summary>

      <p class="text-[13px] pt-[15px] pb-0 mb-0 mobile:text-[12px] px-0 leading-relaxed">
        {{ faq.answer }}
      </p>
    </details>

    <div class="help-box mt-[35px] text-center bg-[#eee7d9] p-7.5 rounded-[7px]">
      <h2 class="text-[23px]">還有其他想問的事？</h2>
      <p class="text-[12px]">
        無論是逛市集、報名出攤或活動刊登，歡迎告訴我們你遇到的問題。
      </p>

      <RouterLink :to="{ name: 'customer-service' }" class="button primary">
        聯繫我們
        <Icon name="arrow" :size="18" />
      </RouterLink>
    </div>
  </section>
</template>
