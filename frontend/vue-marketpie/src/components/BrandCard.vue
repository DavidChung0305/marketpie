<script setup>
import Icon from "@/components/AppIcon.vue";
import { formatDate } from "@/data/applyStatus";

// 品牌卡片：特色品牌列表、會員「我的收藏」的追蹤品牌共用
defineProps({
  // 後端的 BrandListItemDTO
  brand: { type: Object, required: true },
  // 收藏頁：右上角顯示取消追蹤按鈕
  followed: { type: Boolean, default: false },
  // 取消追蹤處理中，按鈕停用
  busy: { type: Boolean, default: false },
});
const emit = defineEmits(["unfollow"]);
</script>

<template>
  <!-- 取消追蹤按鈕不能放在連結裡，所以外層是 div，連結蓋住整張卡片 -->
  <div class="brand-card group relative">
    <RouterLink
      :to="{ name: 'brand-detail', params: { stallId: brand.stallId } }"
      class="flex flex-col flex-1"
    >
      <div class="relative h-52 overflow-hidden bg-[#ddd0b9]">
        <img
          v-if="brand.coverPhoto"
          :src="brand.coverPhoto"
          :alt="brand.brand"
          loading="lazy"
          class="w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
        />
        <span v-if="brand.categoryGroup" class="image-label">{{
          brand.categoryGroup
        }}</span>
      </div>
      <div class="relative px-6 pt-9 pb-6 flex flex-col flex-1">
        <img
          v-if="brand.logo"
          :src="brand.logo"
          :alt="brand.brand + ' 標誌'"
          class="avatar object-cover"
        />
        <span v-else class="avatar monogram">{{ brand.brand[0] }}</span>
        <h2 class="text-[21px] m-0 group-hover:text-brand transition-colors">
          {{ brand.brand }}
        </h2>
        <div class="tags mt-2.5">
          <span v-for="c in brand.categories" :key="c" class="tag">{{ c }}</span>
        </div>
        <p class="text-[12px] leading-[1.9] text-[#77776a] mt-3.5 mb-0">
          {{ brand.summary }}
        </p>
        <div
          class="mt-auto pt-4 flex items-center justify-between gap-3 text-[12px]"
        >
          <span
            v-if="brand.nextMarket"
            class="flex items-center gap-1.5 text-[#6e795d] min-w-0"
          >
            <Icon name="calendar" :size="14" class="shrink-0" />
            <span class="truncate"
              >下一場 {{ formatDate(brand.nextMarket.startDate).slice(5) }} ·
              {{ brand.nextMarket.name }}</span
            >
          </span>
          <span v-else class="text-[#a59d8c]">近期尚未排定出攤</span>
          <Icon
            name="arrow"
            :size="18"
            class="text-brand shrink-0 transition-transform group-hover:translate-x-1"
          />
        </div>
      </div>
    </RouterLink>

    <button
      v-if="followed"
      type="button"
      class="unfollow-button"
      :disabled="busy"
      :aria-label="'取消追蹤' + brand.brand"
      @click="emit('unfollow', brand)"
    >
      <Icon name="check" :size="14" />已追蹤
    </button>
  </div>
</template>

<style scoped>
.brand-card {
  display: flex;
  flex-direction: column;
  background: #fffdf8;
  border: 1px solid var(--line);
  border-radius: 8px;
  overflow: hidden;
  transition:
    box-shadow 0.25s,
    transform 0.25s;
}
.brand-card:hover {
  box-shadow: 0 14px 30px #5040201a;
  transform: translateY(-3px);
}
.avatar {
  position: absolute;
  top: -28px;
  left: 24px;
  width: 56px;
  height: 56px;
  border-radius: 999px;
  border: 3px solid #fffdf8;
}
.monogram {
  display: grid;
  place-items: center;
  background: #ded3bd;
  color: #5d5442;
  font-family: var(--font-serif);
  font-size: 20px;
}
.tag {
  background: #f0efe6;
  color: #8c8777;
  border-radius: 3px;
  font-size: 11px;
  padding: 2px 9px;
}
/* 和品牌頁的「已追蹤」按鈕同一種樣式；滑過時提示可以取消 */
.unfollow-button {
  position: absolute;
  top: 12px;
  right: 12px;
  display: inline-flex;
  align-items: center;
  gap: 4px;
  padding: 5px 11px;
  border-radius: 999px;
  border: 1px solid var(--orange);
  background: #fffdf8;
  color: var(--orange);
  font-size: 12px;
}
.unfollow-button:hover:not(:disabled) {
  background: var(--orange);
  color: #fff;
}
.unfollow-button:disabled {
  opacity: 0.6;
}
@media (prefers-reduced-motion: reduce) {
  .brand-card,
  .brand-card img {
    transition: none;
  }
}
</style>
