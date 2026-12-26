import { ref } from "vue";
import { defineStore } from "pinia";

export const useUiStore = defineStore("ui", () => {
  const toast = ref("");
  const modal = ref(null);
  const modalTitle = ref("");
  const modalMarket = ref(null);
  const selectedPlan = ref("單次刊登");
  // 登入相關的共用提示視窗
  const authNotice = ref(null);
  // 顯示登入提示
  function showAuthNotice(type) {
    authNotice.value = type;
  }
  // 關閉登入提示
  function closeAuthNotice() {
    authNotice.value = null;
  }

  let timer;

  function notify(message) {
    toast.value = message;
    clearTimeout(timer);
    timer = setTimeout(() => {
      toast.value = "";
    }, 3500);
  }

  function open(type, title, market = null) {
    modalMarket.value = market;
    modalTitle.value = title;
    modal.value = type;
  }

  function closeModal() {
    modal.value = null;
    modalMarket.value = null;
  }

  return {
    toast,
    modal,
    modalTitle,
    modalMarket,
    selectedPlan,
    notify,
    open,
    closeModal,
    authNotice,
    showAuthNotice,
    closeAuthNotice,
  };
});
