<script setup>
import { onMounted, ref } from "vue";
import Icon from "@/components/AppIcon.vue";
import { getBrands } from "@/services/brandService";

// 近期有出攤的品牌排前面；載入失敗或沒有品牌就整塊不顯示
const brands = ref(null);
onMounted(async () => {
  try {
    const data = await getBrands({ sort: "upcoming", pageSize: 8 });
    brands.value = data.items;
  } catch {
    brands.value = [];
  }
});
</script>

<template>
  <section
    v-if="brands === null || brands.length"
    class="bg-[#f0eee5] [border-top:1px_solid_#e8e5da] [border-bottom:1px_solid_#e8e5da]"
  >
    <div class="wrap section pt-[43px] pb-[43px] mobile:pt-8.5">
      <div class="section-heading mobile:items-end">
        <div>
          <div
            class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
          >
            MEET THE MAKERS
          </div>
          <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[21px]">
            認識攤位後面的人
            <span class="heading-tag mobile:hidden">特色品牌</span>
          </h2>
        </div>
        <RouterLink to="/brands" class="text-link"
          >看所有品牌 <Icon name="arrow" :size="18"
        /></RouterLink>
      </div>

      <div class="rail" :aria-busy="brands === null">
        <template v-if="brands === null">
          <div
            v-for="n in 4"
            :key="n"
            class="skeleton h-[250px] rounded-[8px]"
          ></div>
        </template>
        <RouterLink
          v-for="b in brands ?? []"
          :key="b.stallId"
          :to="{ name: 'brand-detail', params: { stallId: b.stallId } }"
          class="brand group"
        >
          <div class="h-32 overflow-hidden bg-[#ddd0b9]">
            <img
              v-if="b.coverPhoto"
              :src="b.coverPhoto"
              :alt="b.brand"
              loading="lazy"
              class="w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
            />
          </div>
          <div class="relative px-4.5 pt-8 pb-4.5 flex flex-col flex-1">
            <img
              v-if="b.logo"
              :src="b.logo"
              :alt="b.brand + ' 標誌'"
              class="avatar object-cover"
            />
            <span v-else class="avatar monogram">{{ b.brand[0] }}</span>
            <h3
              class="font-serif text-[16px] m-0 truncate group-hover:text-brand transition-colors"
            >
              {{ b.brand }}
            </h3>
            <span class="text-[10px] text-[#9a917f] mt-1">{{
              b.categoryGroup
            }}</span>
            <span
              class="mt-auto pt-3 text-[10px] text-[#6e795d] flex items-center gap-1.5 min-w-0"
            >
              <Icon name="calendar" :size="13" class="shrink-0" />
              <span class="truncate">{{
                b.nextMarket
                  ? "下一場 " + b.nextMarket.name
                  : "近期尚未排定出攤"
              }}</span>
            </span>
          </div>
        </RouterLink>
      </div>
    </div>
  </section>
</template>

<style scoped>
/* 橫向捲動，桌機一排四張 */
.rail {
  display: grid;
  grid-auto-flow: column;
  grid-auto-columns: calc((100% - 3 * 18px) / 4);
  gap: 18px;
  overflow-x: auto;
  scroll-snap-type: x mandatory;
  padding-bottom: 12px;
  scrollbar-width: thin;
  scrollbar-color: #d8ccb8 transparent;
}
.rail > * {
  scroll-snap-align: start;
}
@media (max-width: 1100px) {
  .rail {
    grid-auto-columns: calc((100% - 2 * 16px) / 3);
    gap: 16px;
  }
}
@media (max-width: 640px) {
  .rail {
    grid-auto-columns: 68%;
    gap: 12px;
  }
}
.brand {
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
.brand:hover {
  box-shadow: 0 10px 24px #5040201a;
  transform: translateY(-3px);
}
.avatar {
  position: absolute;
  top: -24px;
  left: 18px;
  width: 48px;
  height: 48px;
  border-radius: 999px;
  border: 3px solid #fffdf8;
}
.monogram {
  display: grid;
  place-items: center;
  background: #ded3bd;
  color: #5d5442;
  font-family: var(--font-serif);
  font-size: 18px;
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
  .brand,
  .brand img {
    transition: none;
  }
}
</style>
