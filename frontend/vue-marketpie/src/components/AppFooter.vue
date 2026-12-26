<script setup>
import AppBrand from "@/components/AppBrand.vue";
</script>

<template>
  <footer>
    <div
      class="wrap footer-main flex items-center justify-between pt-7.5 pb-7 gap-7.5 tablet:items-start mobile:flex-col mobile:gap-[23px] mobile:pt-6.5">
      <div>
        <AppBrand footer />
        <p class="text-[10px] tracking-[0.5px] mt-[15px] mb-0 mx-0">
          每一場相遇，都是生活的一小塊美好。
        </p>
      </div>
      <div
        class="footer-links flex gap-6.5 text-[11px] text-[#777768] compact:gap-4.5 tablet:flex-wrap tablet:max-w-65 tablet:justify-end tablet:gap-y-[15px] tablet:gap-x-5 mobile:max-w-full mobile:justify-start mobile:gap-y-3.5 mobile:gap-x-[21px] mobile:text-[10px]">
        <RouterLink to="/explore">探索市集</RouterLink>
        <RouterLink to="/brands">特色品牌</RouterLink>
        <RouterLink to="/organizer">主辦專區</RouterLink>
        <RouterLink to="/help">常見問題</RouterLink>
        <RouterLink to="/account">會員中心</RouterLink>
      </div>
    </div>
    <div
      class="wrap footer-bottom flex justify-between [border-top:1px_solid_var(--line)] pt-4 pb-[21px] px-0 text-[#989382] text-[9px] gap-[15px] mobile:flex-col mobile:gap-1 mobile:text-[8px]">
      <span>© 2026 MarketPie 市集派 · Made for little joys.</span><span>
        <span class="footer-sun text-[20px] ml-[15px] text-[#9c9878] mobile:text-[16px]">✳</span></span>
    </div>
  </footer>
</template>

<style scoped>
.footer-links a:hover {
  color: var(--orange);
}
</style>
