<script setup>
import Icon from "@/components/AppIcon.vue";
import marketArtUrl from "@/assets/images/market-art.svg";
</script>

<template>
  <section class="about-hero wrap text-center pt-15 mobile:pt-[35px]">
    <div class="eyebrow justify-center mobile:text-[8px]">
      A LITTLE MARKET, A LOT OF JOY
    </div>
    <h1 class="text-[44px] leading-[1.9] mb-5 mobile:text-[29px]">
      生活就像一塊派，<br />分享了，<em class="not-italic text-brand"
        >才更有滋味。</em
      >
    </h1>
    <p class="leading-[2.2] text-[14px] mobile:text-[12px]">
      Market 是相遇的地方，Pie 是分享的美好。<br />我們是市集派，相信每一份熱愛，都值得被看見。
    </p>
    <img
      class="w-full h-87.5 [object-fit:cover] [object-position:center_46%] rounded-[8px] mt-[25px] mobile:h-62.5 mobile:mt-[15px]"
      :src="marketArtUrl"
      alt="暖陽下的人們，在手作與美食攤位之間享受市集時光"
    />
  </section>
  <section
    class="wrap section about-values grid grid-cols-[1fr_1.4fr] gap-17.5 mobile:grid-cols-1 mobile:gap-2.5"
  >
    <div>
      <div class="eyebrow">OUR LITTLE BELIEFS</div>
      <h2 class="mobile:text-[27px]">讓美好的相遇，<br />離日常近一點。</h2>
    </div>
    <div>
      <p class="text-[13px] leading-[2] mobile:text-[12px]">
        市集不只是買東西的地方。它是一段和創作者聊天的時間，是認識在地風味的起點，也是讓城市慢下來的小小角落。
      </p>
      <p class="text-[13px] leading-[2] mobile:text-[12px]">
        我們連結喜歡逛市集的人、用心創作的攤商，以及懷抱想法的主辦單位，讓找市集、報名出攤、舉辦活動都更簡單。
      </p>
      <RouterLink to="/explore" class="text-link"
        >一起出發，尋找你的美好 <Icon name="arrow"
      /></RouterLink>
    </div>
  </section>
</template>
