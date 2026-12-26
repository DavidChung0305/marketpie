<script setup>
import { ref, onMounted } from "vue";
import PageBanner from "@/components/PageBanner.vue";
import Icon from "@/components/AppIcon.vue";
//import { storeToRefs } from "pinia";
import { useUiStore } from "@/stores/ui";

import { getListingPlans } from "@/services/listingPlanService";
import { Swiper, SwiperSlide } from "swiper/vue";
import { EffectCoverflow, Navigation, Pagination } from "swiper/modules";

import "swiper/css";
import "swiper/css/effect-coverflow";
import "swiper/css/navigation";
import "swiper/css/pagination";

const ui = useUiStore();
// const { selectedPlan } = storeToRefs(ui);
const { open } = ui;

// 目前可以購買的刊登方案
const plans = ref([]);

const plansLoading = ref(true);
const plansError = ref("");

async function loadListingPlans() {
  plansLoading.value = true;
  plansError.value = "";

  try {
    plans.value = await getListingPlans();
  } catch (error) {
    console.error("取得刊登方案失敗：", error);
    plansError.value = "無法取得刊登方案，請稍後再試。";
  } finally {
    plansLoading.value = false;
  }
}

onMounted(() => {
  loadListingPlans();
});

const swiperModules = [
  EffectCoverflow,
  Navigation,
  Pagination,
];

const planSwiper = ref(null);

function onPlanSwiper(swiper) {
  planSwiper.value = swiper;
}

function prevPlan() {
  planSwiper.value?.slidePrev();
}

function nextPlan() {
  planSwiper.value?.slideNext();
}

</script>

<template>
  <PageBanner eyebrow="BRING PEOPLE TOGETHER" title="一個好點子，一場好市集。" description="從刊登活動到招募品牌，陪你把理想中的市集變成日常。" sun>
    <RouterLink :to="{ name: 'organizer-markets' }" class="button primary mt-[23px]">
      開始刊登市集
      <Icon name="arrow" :size="18" />
    </RouterLink>
  </PageBanner>
  <section class="wrap section">
    <div class="section-heading">
      <div>
        <div class="eyebrow text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]">
          SMALL STEPS, BIG POSSIBILITIES
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          把人與美好，聚在一起。
        </h2>
      </div>
    </div>
    <div
      class="steps grid grid-cols-[repeat(3,_1fr)] gap-10 mt-10 mb-[55px] mx-0 tablet:gap-5 mobile:grid-cols-1 mobile:gap-5.5 mobile:mt-[27px] mobile:mb-[35px]">
      <div
        class="pl-5 [border-left:1px_solid_#d6c7ae] mobile:grid mobile:grid-cols-[45px_1fr] mobile:gap-y-0 mobile:gap-x-3"
        v-for="(s, i) in ['建立活動資訊', '找到適合的攤商', '一起讓好事發生']">
        <span class="font-handwritten text-[40px] italic text-[#b8875b] mobile:text-[35px] mobile:[grid-row:span_2]">0{{
          i + 1 }}</span>
        <h3 class="font-serif text-[21px] tablet:text-[18px] mobile:mt-[3px] mobile:mb-1.5 my-2.5 mx-0">
          {{ s }}
        </h3>
        <p class="text-[12px] mobile:m-0">
          {{
            [
              "填寫時間、地點與市集特色，讓大家認識你的企劃。",
              "公開招募條件，吸引理念相近的品牌參與。",
              "整理報名、發布公告，準備迎接每一次美好相遇。",
            ][i]
          }}
        </p>
      </div>
    </div>
    <h2 class="section-title mt-10 mobile:text-[24px] mobile:mt-8">
      選一個適合你的開始
    </h2>



    <!-- <div
      class="plan-grid grid grid-cols-[repeat(3,_1fr)] gap-[23px] mt-[25px] tablet:gap-3.5 mobile:grid-cols-1 mobile:gap-5.5">
      <article class="[border:1px_solid_#dfd7c9] bg-[#fffdf7] rounded-[7px] p-7 tablet:p-5 mobile:p-7"
        v-for="(p, i) in ['單次刊登', '季度同行', '品牌共創']" :class="{ recommended: i === 1 }">
        <span class="eyebrow text-[9px]">{{
          ["A LITTLE START", "GROW TOGETHER", "MAKE IT YOURS"][i]
        }}</span>
        <h2>{{ p }}</h2>
        <p class="text-[11px]">
          {{
            [
              "給第一次舉辦市集的你",
              "給持續創造相遇的主辦方",
              "給需要更多曝光的企劃",
            ][i]
          }}
        </p>
        <div class="price tablet:text-[24px] mobile:text-[30px]">
          {{ ["NT$ 299", "NT$ 799", "NT$ 1,499"][i]
          }}<small class="[font:11px_var(--sans)] text-[#8d8574] tablet:block tablet:mt-2 mobile:inline">
            / 示範方案</small>
        </div>
        <ul class="pr-0 pl-4.5 text-[12px] text-[#777665] leading-[2.5] [border-top:1px_solid_var(--line)] py-[15px]">
          <li>活動資訊完整展示</li>
          <li>{{ [1, 3, 6][i] }} 次市集刊登額度</li>
          <li>
            {{
              ["基本品牌招募", "品牌招募與活動公告", "品牌招募與首頁宣傳展示"][
              i
              ]
            }}
          </li>
        </ul>
        <button :class="['button', i === 1 ? 'primary' : 'secondary']" @click="
          selectedPlan = p;
        open('listing', '刊登市集｜' + p);
        ">
          選擇這個方案
          <Icon name="arrow" :size="17" />
        </button>
      </article>
    </div> -->
    <div class="mt-4 overflow-hidden pt-2 pb-6">
      <p v-if="plansLoading" class="py-12 text-center text-sm text-[#8d8574]">
        刊登方案載入中...
      </p>

      <p v-else-if="plansError" class="py-12 text-center text-sm text-red-600">
        {{ plansError }}
      </p>

      <p v-else-if="plans.length === 0" class="py-12 text-center text-sm text-[#8d8574]">
        目前沒有開放購買的刊登方案
      </p>

      <div class="mt-4 pt-2 pb-6">
        <!-- 載入狀態、錯誤訊息、無方案提示：原本的全部保留 -->

        <div v-if="!plansLoading && plans.length > 0" class="plan-carousel-layout">
          <!-- 左箭頭 -->
          <button type="button" class="plan-nav-button" aria-label="上一個方案" @click="prevPlan">
            <i class="fa-solid fa-chevron-left" aria-hidden="true"></i>
          </button>


          <!-- Swiper -->
          <Swiper :key="plans.length" :modules="swiperModules" effect="coverflow" :grab-cursor="true"
            :centered-slides="true" :slides-per-view="'auto'" :initial-slide="Math.floor((plans.length - 1) / 2)"
            :loop="plans.length > 3" :coverflow-effect="{
              rotate: 0,
              stretch: -40,
              depth: 120,
              modifier: 1,
              scale: 0.9,
              slideShadows: false,
            }" :navigation="false" :pagination="{ clickable: true }" class="plans-swiper" @swiper="onPlanSwiper">
            <SwiperSlide v-for="(plan, index) in plans" :key="plan.listingPlanId"
              class="!w-[300px] sm:!w-[340px] lg:!w-[380px]">
              <!-- 方案卡片 -->
              <div class="plan-card flex min-h-[390px] flex-col rounded-2xl border p-6 shadow-sm">
                <!-- 上方 -->
                <div>
                  <p class="text-[11px] font-semibold uppercase tracking-[0.2em] text-[#989382]">
                    MARKETPIE PLAN
                  </p>

                  <h3 class="mt-4 text-[22px] font-semibold">
                    {{ plan.planName }}
                  </h3>

                  <p class="mt-3 min-h-[42px] text-[13px] leading-6 text-[#777665]">
                    {{ plan.description }}
                  </p>
                </div>

                <!-- 額度 -->
                <div class="mt-0 text-center">
                  <div>
                    <span class="text-[42px] font-semibold text-[#c86132]">
                      {{ plan.listingQuota }}
                    </span>

                    <span class="ml-1 text-[14px] text-[#777665]"> 次 </span>
                  </div>

                  <p class="mt-1 text-[12px] text-[#989382]">刊登額度</p>
                </div>

                <!-- 資訊 -->
                <div class="mt-6 border-t border-[#e2dacd] pt-4 text-[13px]">
                  <div class="flex justify-between">
                    <span class="text-[#989382]"> 使用期限 </span>

                    <span class="font-medium"> {{ plan.validMonths }} 個月 </span>
                  </div>
                </div>

                <!-- 價格 -->
                <div class="mt-auto pt-5">
                  <div class="text-center">
                    <span class="text-[13px] text-[#989382]"> NT$ </span>

                    <span class="ml-1 text-[26px] font-semibold text-[#4f4c43]">
                      {{ plan.price.toLocaleString() }}
                    </span>
                  </div>

                  <RouterLink :to="{ name: 'organizer-plans' }"
                    class="mt-4 block w-full rounded-md bg-[#c86132] px-4 py-2.5 text-center text-[14px] text-white no-underline transition hover:opacity-90 hover:text-white hover:no-underline">
                    前往購買
                  </RouterLink>
                </div>
              </div>
            </SwiperSlide>
          </Swiper>
          <!-- 右箭頭 -->
          <button type="button" class="plan-nav-button" aria-label="下一個方案" @click="nextPlan">
            <i class="fa-solid fa-chevron-right" aria-hidden="true"></i>
          </button>
        </div>
      </div>
    </div>
    <p class="demo-note">
      購買方案前須先辦理主辦方帳號，並前往主辦方管理專區購買。
    </p>
  </section>
</template>

<style scoped>
/* Swiper */
.plans-swiper {
  max-width: 1100px;
  padding: 25px 70px 60px;
}

/* 左右箭頭 */
.plans-swiper :deep(.swiper-button-prev),
.plans-swiper :deep(.swiper-button-next) {
  width: 42px;
  height: 42px;
  border: 1px solid #d8cdbd;
  border-radius: 9999px;
  background: #fffdf7;
  color: #c86132;
  z-index: 20;
}

/* 左箭頭往左移 */
.plans-swiper :deep(.swiper-button-prev) {
  left: 0;
}

/* 右箭頭往右移 */
.plans-swiper :deep(.swiper-button-next) {
  right: 0;
}



.plans-swiper :deep(.swiper-button-prev::after),
.plans-swiper :deep(.swiper-button-next::after) {
  font-size: 15px;
  font-weight: 700;
}

/* 下方點點 */
.plans-swiper :deep(.swiper-pagination-bullet) {
  background: #b9ae9d;
  opacity: 1;
}

.plans-swiper :deep(.swiper-pagination-bullet-active) {
  width: 22px;
  border-radius: 9999px;
  background: #c86132;
}

/* 卡片顏色  */
/* 左右卡片 */
.plan-card {
  background: #e8dfd2;
  border-color: #d3c6b5;

  box-shadow: 0 4px 12px rgba(91, 76, 57, 0.08);

  transition:
    background-color 0.35s ease,
    border-color 0.35s ease,
    box-shadow 0.35s ease,
    opacity 0.35s ease;
}

/* 正中間卡片 */
.plans-swiper :deep(.swiper-slide-active) .plan-card {
  background: #fffaf0;
  border-color: #e3d8c5;

  box-shadow: 0 18px 40px rgba(91, 76, 62, 0.22);

  opacity: 1;
}

.plans-swiper :deep(.swiper-slide:not(.swiper-slide-active)) .plan-card {
  opacity: 0.78;
}

.plans-swiper :deep(.swiper-slide-active) .plan-card {
  opacity: 1;
}

/* swiper左右箭頭 */
/* 箭頭 + Swiper 三欄排列 */
.plan-carousel-layout {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
}

/* Swiper 佔據中間剩餘空間 */
.plans-swiper {
  flex: 1;
  min-width: 0;
  max-width: none;
  padding: 25px 0 60px;
}

/* 外側箭頭 */
.plan-nav-button {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 44px;
  height: 44px;
  border: 1px solid #d8cdbd;
  border-radius: 50%;
  background: #fffdf7;
  color: #c86132;
  font-size: 30px;
  line-height: 1;
  cursor: pointer;
  transition: background 0.2s ease;
}

.plan-nav-button:hover {
  background: #f3e8d8;
}

@media (max-width: 640px) {
  .plan-carousel-layout {
    gap: 0;
  }

  .plan-nav-button {
    display: none;
  }

  .plans-swiper {
    padding: 20px 0 55px;
  }
}


/* 手機 */
@media (max-width: 640px) {
  .plans-swiper {
    padding: 20px 0 55px;
  }

  /* 手機不要箭頭 */
  .plans-swiper :deep(.swiper-button-prev),
  .plans-swiper :deep(.swiper-button-next) {
    display: none;
  }
}
</style>
