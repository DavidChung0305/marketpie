<script setup>
import { computed, ref, watch } from "vue";
import Icon from "@/components/AppIcon.vue";
import { formatDateRange } from "@/utils/dateUtils";
import { useAuthStore } from "@/stores/auth";
const props = defineProps({
  market: { type: Object, required: true },
  saved: Boolean,
  // 收藏頁用：圖片左上角的狀態標籤（例如「已結束」）
  badge: { type: String, default: "" },
});
defineEmits(["save"]);

// 主辦方不能收藏，不顯示愛心；訪客按愛心會導去登入
const auth = useAuthStore();

// 圖片網址讀不到（例如種子資料的檔案不存在）時改用預設插圖
const coverFailed = ref(false);
watch(
  () => props.market.coverUrl,
  () => (coverFailed.value = false),
);

// 探索頁、首頁、收藏頁傳後端的 MarketListItemDTO；沒有 startDate 的是 data/markets.js 的舊假資料
const card = computed(() => {
  const m = props.market;
  if (!("startDate" in m)) return m;
  const coverUrl = coverFailed.value ? null : m.coverUrl;
  return {
    id: m.id,
    name: m.name,
    coverUrl,
    // 沒有海報也沒有活動照片時用預設插圖
    image: coverUrl ? null : "market",
    category: m.categoryGroups[0] ?? "",
    city: m.city,
    date: formatDateRange(m.startDate, m.endDate),
    place: `${m.district ?? ""}${m.address ?? ""}`,
    tags: m.categories.slice(0, 2),
  };
});
</script>

<template>
  <article
    class="market-card bg-[#fffdf8] [border:1px_solid_#e5e0d5] rounded-[7px] overflow-hidden [transition:box-shadow_0.2s,_transform_0.2s]"
  >
    <div
      class="card-image h-52 relative overflow-hidden compact:h-45 tablet:h-[205px] mobile:h-55"
    >
      <RouterLink
        class="block h-full"
        :to="'/market/' + card.id"
        :aria-label="'查看' + card.name"
        ><img
          v-if="card.coverUrl"
          class="market-photo w-full h-full object-cover [transition:transform_0.5s]"
          :src="card.coverUrl"
          :alt="card.name"
          loading="lazy"
          @error="coverFailed = true" />
        <div
          v-else
          class="market-photo h-full [transition:transform_0.5s]"
          :class="'photo-' + card.image"
        ></div></RouterLink
      ><span v-if="badge" class="state-badge">{{ badge }}</span
      ><span v-else-if="card.category" class="image-label">{{
        card.category
      }}</span
      ><button
        v-if="!auth.isOrganizer"
        class="heart-button absolute right-[13px] top-[13px] bg-[#fffdf3e8] w-8 h-8 rounded-full grid place-items-center text-[#74705f]"
        :class="{ saved }"
        @click="$emit('save', card.id)"
        :aria-label="saved ? '取消收藏' + card.name : '收藏' + card.name"
        :aria-pressed="saved"
      >
        <Icon name="heart" /></button
      ><span
        class="city-label absolute left-3.5 bottom-[13px] bg-[#313c2ec9] text-white text-[10px] rounded-[3px] py-[3px] px-2 flex items-center gap-1"
        ><Icon name="pin" :size="14" />{{ card.city }}</span
      >
    </div>
    <div
      class="card-body pt-4.5 pb-[13px] px-[19px] compact:p-[15px] mobile:p-4.5"
    >
      <div
        class="card-date text-[9px] text-[#908878] flex items-center gap-1.5 compact:text-[8px] mobile:text-[10px]"
      >
        <Icon name="calendar" :size="15" />{{ card.date
        }}<span class="ml-auto text-[#798263] text-[8px] mobile:text-[9px]"
          >免費入場</span
        >
      </div>
      <h3
        class="text-[17px] font-serif mt-[9px] mb-[7px] font-semibold compact:text-[15px] tablet:text-[17px] mobile:text-[18px] mx-0"
      >
        <RouterLink :to="'/market/' + card.id">{{ card.name }}</RouterLink>
      </h3>
      <p
        class="flex items-center gap-[5px] text-[10px] mb-[17px] mobile:text-[11px]"
      >
        <Icon name="pin" :size="15" />{{ card.place }}
      </p>
      <div
        class="card-bottom flex items-center justify-between [border-top:1px_solid_#eeeadf] pt-[11px]"
      >
        <div class="tags">
          <span
            class="bg-[#f0efe6] text-[#8c8777] rounded-[3px] text-[9px] py-0.5 px-1.5"
            v-for="tag in card.tags"
            :key="tag"
            >{{ tag }}</span
          >
        </div>
        <RouterLink
          :to="'/market/' + card.id"
          class="circle-link grid place-items-center w-6.5 h-6.5 [border:1px_solid_#d8d0be] rounded-full text-[#9d7858]"
          aria-label="查看市集詳情"
          ><Icon name="arrow" :size="17"
        /></RouterLink>
      </div>
    </div>
  </article>
</template>

<style scoped>
.market-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px #50402010;
}
.market-card:hover .market-photo {
  transform: scale(1.045);
}
.heart-button:hover {
  color: var(--orange);
  background: white;
}
.heart-button.saved {
  color: var(--orange);
}
.state-badge {
  position: absolute;
  left: 14px;
  top: 14px;
  background: #4a463ee6;
  color: white;
  font-size: 11px;
  border-radius: 3px;
  padding: 3px 8px;
}
.heart-button.saved svg {
  fill: #be5c352b;
}
</style>
