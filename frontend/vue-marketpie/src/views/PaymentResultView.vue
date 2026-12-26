<!-- src/views/PaymentResultView.vue -->
<template>
  <div class="min-h-[85vh] bg-[#f8f6f0] px-5 py-12 font-sans flex items-center justify-center">
    <div class="w-full max-w-lg rounded-2xl bg-white p-8 shadow-sm border border-gray-100 text-center">
      <!-- 載入中 -->
      <div v-if="isLoading" class="py-12">
        <div
          class="inline-block h-10 w-10 animate-spin rounded-full border-4 border-solid border-[#2a9d8f] border-r-transparent">
        </div>
        <p class="mt-4 text-gray-600">正在確認金流交易狀態，請稍候...</p>
      </div>

      <!-- 查無交易/錯誤 -->
      <div v-else-if="errorMessage" class="py-8">
        <div class="text-5xl mb-3">⚠️</div>
        <h3 class="text-xl font-bold text-gray-800">查詢交易失敗</h3>
        <p class="mt-2 text-sm text-red-600">{{ errorMessage }}</p>
        <button
          class="mt-6 rounded-lg bg-gray-600 px-6 py-2.5 text-sm font-medium text-white transition hover:bg-gray-700"
          @click="router.push('/')">
          返回首頁
        </button>
      </div>

      <!-- 交易結果展示 -->
      <div v-else>
        <!-- 狀態 1: 已付款成功 -->
        <div v-if="result.status === 1">
          <div
            class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-100 text-emerald-600 mb-4">
            <svg class="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7"></path>
            </svg>
          </div>
          <h2 class="text-2xl font-bold text-gray-800">🎉 付款成功！</h2>
          <p class="mt-1 text-sm text-gray-500" v-if="result.paymentType === 3">感謝您的繳費，系統已成功為您開通刊登方案額度與生效期間。</p>
          <p class="mt-1 text-sm text-gray-500" v-else>感謝您的繳費，系統已自動為您確認市集出攤資格。</p>
        </div>

        <!-- 狀態 0: 真實金流確認中 -->
            <div v-else>
              <div class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-amber-100 text-amber-600 mb-4 shadow-inner">
                <span class="text-2xl animate-pulse">⏳</span>
              </div>
              <h2 class="text-2xl font-bold text-gray-800">金流授權確認中</h2>
              <p class="mt-1 text-sm text-gray-500">
                已收到綠界刷卡授權，系統正在同步銀行入帳資訊...
              </p>

              <!-- Tailwind 自動輪詢進度提示 -->
              <div class="mt-4 rounded-xl bg-amber-50 p-3.5 border border-amber-200 text-xs text-amber-800 flex flex-col items-center gap-2">
                <div v-if="isPolling" class="flex items-center gap-2">
                  <span class="inline-block h-3.5 w-3.5 animate-spin rounded-full border-2 border-solid border-amber-600 border-r-transparent"></span>
                  <span>正在即時同步入帳結果 ({{ pollCount }}/{{ maxPolls }})...</span>
                </div>
                <div v-else-if="pollCount >= maxPolls" class="text-gray-600 flex flex-col items-center gap-1.5">
                  <p>金流中心通訊稍有延遲，若已完成扣款請重新整理：</p>
                  <button
                    type="button"
                    class="mt-1 rounded-lg bg-amber-600 px-4 py-1.5 font-bold text-white transition hover:bg-amber-700 shadow-sm"
                    @click="retryCheck">
                    🔄 重新查詢狀態
                  </button>

                  <!-- 本地開發測試逃生門（僅本機未開 ngrok 時可用） -->
                  <button
                    type="button"
                    class="mt-2 text-[11px] text-gray-400 hover:text-amber-700 underline transition"
                    @click="triggerSimulateReturn">
                    🧪 (開發專用) 本機未開 ngrok？點此手動強制入帳
                  </button>
                </div>
              </div>
            </div>
          
        </div>

        <!-- 交易明細卡片 -->
        <div class="mt-6 rounded-xl bg-gray-50 p-5 text-left text-sm border border-gray-100">
          <div class="flex justify-between py-1.5 border-b border-gray-200/60">
            <span class="text-gray-500">訂單編號</span>
            <span class="font-mono font-medium text-gray-800">{{
              result.paymentNo
            }}</span>
          </div>
          <div class="flex justify-between py-1.5 border-b border-gray-200/60" v-if="result.transactionNo">
            <span class="text-gray-500">綠界交易序號</span>
            <span class="font-mono text-gray-700">{{
              result.transactionNo
            }}</span>
          </div>
          <div class="flex justify-between py-1.5 border-b border-gray-200/60">
            <span class="text-gray-500">實付金額</span>
            <span class="font-bold text-[#e63946] text-base">NT$ {{ (result.amount || 0).toLocaleString() }}</span>
          </div>
          <div class="flex justify-between py-1.5">
            <span class="text-gray-500">付款狀態</span>
             <span class="rounded-full px-2 py-0.5 text-xs font-semibold" :class="{
                    'bg-emerald-100 text-emerald-800': result.status ===1,
                    'bg-amber-100 text-amber-800': result.status === 0
                  }">
              {{ result.status===0?'處理中':result.statusName }}
            </span>
          </div>
        </div>

        <!-- 底部動作按鈕 -->
        <div class="mt-8 flex flex-col gap-3 sm:flex-row sm:justify-center">
          <button v-if="result.paymentType === 3" type="button"
            class="rounded-lg bg-[#2a9d8f] px-6 py-3 font-bold text-white transition hover:bg-[#218277] shadow-sm"
            @click="router.push('/organizer/plans')">
            📦 查看刊登方案
          </button>
          <button v-else type="button"
            class="rounded-lg bg-[#2a9d8f] px-6 py-3 font-bold text-white transition hover:bg-[#218277] shadow-sm"
            @click="goToApplyDetail">
            📋 查看報名進度
          </button>
          <button type="button"
            class="rounded-lg border border-gray-300 bg-white px-6 py-3 font-medium text-gray-700 transition hover:bg-gray-50"
            @click="router.push('/')">
            返回首頁
          </button>
        </div>

      </div>

    </div>
  
</template>

<script setup>
import { ref, onMounted,onUnmounted } from "vue";
import { useRoute, useRouter } from "vue-router";
import axios from "axios";

const route = useRoute();
const router = useRouter();

const isLoading = ref(true);
const errorMessage = ref("");
const result = ref({
  paymentNo: "",
  amount: 0,
  status: 0,
  statusName: "",
  transactionNo: null,
  applicationId: null,
});

    let pollTimer = null;
    const pollCount = ref(0);
    const maxPolls = 6; // 最多嘗試 6 次 (約 9 秒)
    const isPolling = ref(false);

    // 向後端確認入帳狀態
    // isInitial = true 時顯示全螢幕 Spinner；輪詢時採用靜默更新，體驗更絲滑
    const checkPaymentStatus = async (paymentNo, isInitial = true) => {
      try {
        if (isInitial) isLoading.value = true;
        errorMessage.value = "";
        const response = await axios.get(
          `/api/payment/result?paymentNo=${paymentNo}`
        );

        if (response.data && response.data.success) {
          result.value = response.data.data;
        } else {
          errorMessage.value = response.data?.message || "查無交易結果";
        }
      } catch (error) {
        console.error("查詢付款狀態失敗：", error);
        errorMessage.value =
          error.response?.data?.message || "無法取得付款狀態，請重新整理試試";
      } finally {
        if (isInitial) isLoading.value = false;
      }
    };

    // 啟動真實金流自動輪詢
    const startAutoPolling = (paymentNo) => {
      stopAutoPolling();
      isPolling.value = true;
      pollCount.value = 0;

      pollTimer = setInterval(async () => {
        pollCount.value++;
        await checkPaymentStatus(paymentNo, false);

        // 一旦綠界 Webhook 入帳成功 (status === 1) 或達上限，立即銷毀定時器
        if (result.value.status === 1 || pollCount.value >= maxPolls) {
          stopAutoPolling();
        }
      }, 1500); // 每 1.5 秒查詢一次
    };

    const stopAutoPolling = () => {
      if (pollTimer) {
        clearInterval(pollTimer);
        pollTimer = null;
      }
      isPolling.value = false;
    };

    // 手動重新查詢備案
    const retryCheck = async () => {
      const paymentNo = route.query.paymentNo;
      if (!paymentNo) return;
      await checkPaymentStatus(paymentNo, true);
      if (result.value.status === 0) {
        startAutoPolling(paymentNo);
      }
    };

    onMounted(async () => {
      const paymentNo = route.query.paymentNo;
      if (!paymentNo) {
        errorMessage.value = "網址未帶有付款單號 (paymentNo)";
        isLoading.value = false;
        return;
      }

      // 1. 首次載入先查一次
      await checkPaymentStatus(paymentNo, true);

      // 2. 若綠界 Webhook 還在傳送中 (status === 0)，自動啟動輪詢等待通知
      if (result.value.status === 0) {
        startAutoPolling(paymentNo);
      }
    });

    // 元件卸載時銷毀定時器，杜絕記憶體洩漏
    onUnmounted(() => {
      stopAutoPolling();
    });

    const triggerSimulateReturn = async () => {
      try {
        const paymentNo = route.query.paymentNo;
        await axios.post(`/api/payment/simulate-return?paymentNo=${paymentNo}`);
        await checkPaymentStatus(paymentNo, true);
      } catch (error) {
        alert("強制入帳失敗：" + (error.response?.data?.message || error.message));
      }
    };

    const goToApplyDetail = () => {
         if (result.value?.applicationId) {
           router.push({ name: "myapply-detail", params: { id: result.value.applicationId } });
        } else {
           router.push({ name: "myapply" });
         }
     };
</script>
