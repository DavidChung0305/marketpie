<script setup>
import { onMounted, onUnmounted } from "vue";
import Icon from "@/components/AppIcon.vue";

defineProps({
  show: {
    type: Boolean,
    default: false,
  },
});

const emit = defineEmits(["close"]);

//Esc鍵離開Modal
function handleKeydown(event) {
  if (event.key === "Escape") {
    emit("close");
  }
}
//元件被掛到畫面後 開始監聽鍵盤
onMounted(() => {
  window.addEventListener("keydown", handleKeydown);
});
//元件被銷毀時 把剛才註冊的監聽器移除
onUnmounted(() => {
  window.removeEventListener("keydown", handleKeydown);
});
</script>

<template>
  <div
    v-if="show"
    class="fixed inset-0 z-100 flex items-center justify-center bg-[#29291e70] p-6 backdrop-blur-[4px]"
    @click.self="emit('close')"
  >
    <section
      class="relative w-[560px] max-w-full rounded-[10px] bg-[#fffdf7] p-8 shadow-xl max-h-[90vh] overflow-y-auto"
    >
      <!-- 關閉 -->
      <button
        type="button"
        class="absolute right-4 top-4 rounded-md p-1.5 text-[#777665] transition hover:bg-[#f3e8d8] hover:text-[#c86132]"
        aria-label="關閉視窗"
        @click="emit('close')"
      >
        <Icon name="close" />
      </button>

      <slot />
    </section>
  </div>
</template>
<style scoped></style>
