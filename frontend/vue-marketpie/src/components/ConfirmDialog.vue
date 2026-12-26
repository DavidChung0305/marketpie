<script setup>
import BaseModal from "@/components/BaseModal.vue";

// 確認視窗：外觀和報名詳情的「取消報名」一致，狀態由 useConfirm 管理
defineProps({
  // useConfirm 的 dialog：{ title, message, confirmText, cancelText }，null 時不顯示
  dialog: { type: Object, default: null },
});
const emit = defineEmits(["answer"]);
</script>

<template>
  <BaseModal :show="!!dialog" @close="emit('answer', false)">
    <template v-if="dialog">
      <h2 class="text-[22px] font-semibold">{{ dialog.title }}</h2>
      <p
        v-if="dialog.message"
        class="mt-4 text-[14px] text-[#6b675f] whitespace-pre-line"
      >
        {{ dialog.message }}
      </p>
      <div class="mt-6 flex justify-end gap-3">
        <button
          type="button"
          class="button secondary"
          @click="emit('answer', false)"
        >
          {{ dialog.cancelText || "取消" }}
        </button>
        <button
          type="button"
          class="button primary"
          @click="emit('answer', true)"
        >
          {{ dialog.confirmText || "確定" }}
        </button>
      </div>
    </template>
  </BaseModal>
</template>
