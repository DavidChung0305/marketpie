import { onBeforeUnmount, onMounted } from "vue";

// 停在頁面上時定時背景重抓（例如攤商剛發公告、主辦方剛審核）
// 分頁在背景時不抓，切回這個分頁時馬上抓一次；離開頁面自動停止
// refresh 自己決定要不要抓（例如第一次載入還沒完成就跳過），失敗時保留原本的畫面
export function useAutoRefresh(refresh, interval = 30 * 1000) {
  function run() {
    if (document.visibilityState === "visible") refresh();
  }

  let timer;
  onMounted(() => {
    timer = setInterval(run, interval);
    document.addEventListener("visibilitychange", run);
  });
  onBeforeUnmount(() => {
    clearInterval(timer);
    document.removeEventListener("visibilitychange", run);
  });

  return run;
}
