import { ref } from "vue";

// 取代 window.confirm：搭配 ConfirmDialog 顯示，回傳 Promise<boolean>
// const { dialog, confirm, answer } = useConfirm();
// if (!(await confirm({ title, message, confirmText }))) return;
// 也可以直接當離開頁面的守門：onBeforeRouteLeave(() => confirm({ ... }))
export function useConfirm() {
  // 目前顯示的內容：{ title, message, confirmText, cancelText }；null 是沒有顯示
  const dialog = ref(null);
  let resolver = null;

  function confirm(options) {
    // 上一個還沒回答就被新的取代（例如連按瀏覽器上一頁），當作取消
    resolver?.(false);
    dialog.value = options;
    return new Promise((resolve) => (resolver = resolve));
  }

  function answer(value) {
    resolver?.(value);
    resolver = null;
    dialog.value = null;
  }

  return { dialog, confirm, answer };
}
