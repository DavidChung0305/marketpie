<!-- src/views/CheckoutView.vue -->
<template>
  <div class="min-h-[85vh] bg-[#f4f6f8] px-5 py-10 font-sans">
    <div class="mx-auto max-w-4xl">
      <h2 class="mb-6 text-2xl font-bold text-[#2c3e50]">
        💳 訂單結帳 (Checkout)
      </h2>

      <!-- 載入中狀態 -->
      <div v-if="isLoading" class="rounded-xl bg-white p-10 text-center text-lg text-gray-600 shadow-sm">
        <p>⏳ 正在載入訂單資料，請稍候...</p>
      </div>

      <!-- 錯誤狀態 -->
      <div v-else-if="errorMessage" class="rounded-xl bg-white p-10 text-center text-lg text-red-500 shadow-sm">
        <p>⚠️ {{ errorMessage }}</p>
        <button class="mt-4 rounded-md bg-gray-600 px-5 py-2 text-white transition hover:bg-gray-700"
          @click="router.back()">
          返回上一頁
        </button>
        <div class="mt-6 flex justify-center gap-3">
          <button type="button"
            class="rounded-lg bg-gray-600 px-5 py-2.5 text-sm font-medium text-white transition hover:bg-gray-700"
            @click="router.push('/login')">
            前往登入
          </button>
        </div>
      </div>

      <!-- 訂單內容區 -->
      <div v-else class="grid grid-cols-1 gap-6 md:grid-cols-12">
        <!-- ==================== 左區塊：訂單資訊摘要 ==================== -->
        <div class="h-fit rounded-xl bg-white p-6 shadow-sm md:col-span-5">
          <h3 class="text-lg font-bold text-gray-800">訂單摘要</h3>
          <hr class="my-4 border-gray-200" />

          <div class="mb-3 flex items-center justify-between text-sm">
            <span class="text-gray-500">訂單編號：</span>
            <span class="rounded bg-gray-100 px-1.5 py-0.5 font-mono font-medium text-gray-800">
              {{
                orderInfo.applicationNo ||
                "APP_" + orderInfo.applicationId ||
                "無"
              }}
            </span>
          </div>

          <div class="mb-3 flex items-center justify-between text-sm">
            <span class="text-gray-500">付款類型：</span>
            <span class="rounded-full bg-sky-100 px-2.5 py-0.5 text-xs font-medium text-sky-700">
              {{ orderInfo.paymentTypeName }}
            </span>
          </div>

          <div class="mb-3 flex items-center justify-between text-sm">
            <span class="text-gray-500">購買項目：</span>
            <span class="font-bold text-[#2c3e50]">{{
              orderInfo.marketName
            }}</span>
          </div>

          <hr class="my-4 border-gray-200" />

          <div class="mt-5 flex items-center justify-between font-bold">
            <span class="text-base text-gray-800">應付總金額：</span>
            <span class="text-2xl text-[#e63946]">NT$ {{ (orderInfo.amount || 0).toLocaleString() }}</span>
          </div>
        </div>

        <!-- ==================== 右區塊：付款方式與動態輸入框 ==================== -->
        <div class="rounded-xl bg-white p-6 shadow-sm md:col-span-7">
          <h3 class="text-lg font-bold text-gray-800">選擇付款方式</h3>

          <!-- 1. 付款管道單選區 -->
          <div class="my-5 flex flex-col gap-3">
            <label class="flex cursor-pointer items-center rounded-lg border-2 p-3.5 transition" :class="selectedMethod === 1
                ? 'border-[#2a9d8f] bg-[#f0fdfa]'
                : 'border-gray-200 hover:border-gray-300'
              ">
              <input type="radio" :value="1" v-model="selectedMethod" class="mr-3 h-4 w-4 accent-[#2a9d8f]" />
              <span class="font-medium text-gray-700">💳 信用卡線上刷卡</span>
            </label>

            <label class="flex cursor-pointer items-center rounded-lg border-2 p-3.5 transition" :class="selectedMethod === 2
                ? 'border-[#2a9d8f] bg-[#f0fdfa]'
                : 'border-gray-200 hover:border-gray-300'
              ">
              <input type="radio" :value="2" v-model="selectedMethod" class="mr-3 h-4 w-4 accent-[#2a9d8f]" />
              <span class="font-medium text-gray-700">🟢 綠界金流 (ECPay)</span>
            </label>

            <label class="flex cursor-pointer items-center rounded-lg border-2 p-3.5 transition" :class="selectedMethod === 3
                ? 'border-[#2a9d8f] bg-[#f0fdfa]'
                : 'border-gray-200 hover:border-gray-300'
              ">
              <input type="radio" :value="3" v-model="selectedMethod" class="mr-3 h-4 w-4 accent-[#2a9d8f]" />
              <span class="font-medium text-gray-700">🏦 ATM 虛擬帳號轉帳</span>
            </label>
          </div>

          <!-- 2. 動態切換：信用卡輸入框 -->
          <div v-if="selectedMethod === 1" class="mb-5 rounded-lg bg-gray-50 p-4 border border-gray-100">
            <div class="mb-3">
              <label class="mb-1 block text-xs font-medium text-gray-600">信用卡號碼</label>
              <input type="text" v-model="cardForm.number" placeholder="4221 0000 0000 0000" maxlength="19"
                class="w-full rounded-md border border-gray-300 p-2.5 text-sm focus:border-[#2a9d8f] focus:outline-none" />
            </div>

            <div class="flex gap-3 mb-3">
              <div class="w-1/2">
                <label class="mb-1 block text-xs font-medium text-gray-600">有效期限 (MM/YY)</label>
                <input type="text" v-model="cardForm.exp" placeholder="09/28" maxlength="5"
                  class="w-full rounded-md border border-gray-300 p-2.5 text-sm focus:border-[#2a9d8f] focus:outline-none" />
              </div>

              <div class="w-1/2">
                <label class="mb-1 block text-xs font-medium text-gray-600">背面末三碼 (CVC)</label>
                <input type="text" v-model="cardForm.cvc" placeholder="123" maxlength="3"
                  class="w-full rounded-md border border-gray-300 p-2.5 text-sm focus:border-[#2a9d8f] focus:outline-none" />
              </div>
            </div>

            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600">持卡人姓名</label>
              <input type="text" v-model="cardForm.holderName" placeholder="請輸入持卡人英文或中文姓名"
                class="w-full rounded-md border border-gray-300 p-2.5 text-sm focus:border-[#2a9d8f] focus:outline-none" />
            </div>
          </div>

          <!-- 3. 動態切換：提示 -->
          <div v-if="selectedMethod === 2"
            class="mb-5 rounded-md border-l-4 border-amber-500 bg-amber-50 p-3 text-sm text-amber-900">
            <p>ℹ️ 點擊下方按鈕後，將跳轉至綠界加密金流頁面完成授權。</p>
          </div>

          <div v-if="selectedMethod === 3"
            class="mb-5 rounded-md border-l-4 border-amber-500 bg-amber-50 p-3 text-sm text-amber-900">
            <p>
              ℹ️ 點擊下方按鈕後，系統將自動為您產生一組專屬的 16 碼轉帳帳號。
            </p>
          </div>

          <!-- 4. 付款提交按鈕 -->
          <button
            class="w-full rounded-lg bg-[#2a9d8f] py-4 text-center text-lg font-bold text-white transition hover:bg-[#218277] disabled:cursor-not-allowed disabled:bg-gray-400"
            :disabled="isProcessing" @click="handlePaymentSubmit">
            <span v-if="!isProcessing">🔒 確認支付 NT$
              {{ (orderInfo.amount || 0).toLocaleString() }}</span>
            <span v-else>⏳ 金流加密處理中，請勿關閉視窗...</span>
          </button>

          <p class="mt-3 text-center text-xs text-gray-400">
            🔒 本網站採用 256-bit SSL 安全加密傳輸，保障您的交易安全
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>

import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import axios from 'axios'

const route = useRoute()
const router = useRouter()
const isPlan = computed(() => route.query.type === 'plan')
const isLoading = ref(true)
const errorMessage = ref('')

const orderInfo = ref({
  applicationId: 0,
  applicationNo: "",
  marketName: "",
  amount: 0,
  paymentType: 1,
  paymentTypeName: "攤位租金",
  vendorName: "",
});

const selectedMethod = ref(2)
const cardForm = ref({ number: '', exp: '', cvc: '', holderName: '' })
const isProcessing = ref(false)
const typeMap = { 1: '攤位租金', 2: '刊登方案', 3: '保證金' }

// 向後端請求真實訂單資料（由後端 Session 認人並從資料庫算金額）
const loadOrderData = async (orderId) => {
  try {
    isLoading.value = true
    errorMessage.value = ''

    const url = isPlan.value
      ? `/api/payment/organizer/plan-preview?planId=${orderId}`
      : `/api/payment/checkout-order?applicationId=${orderId}`

    const response = await axios.get(url, { withCredentials: true })

    if (response.data && response.data.success) {
      orderInfo.value = response.data.data
    } else {
      errorMessage.value = response.data?.message || '讀取訂單失敗'
    }
  } catch (error) {
    console.error('讀取訂單失敗:', error)
    if (error.response?.status === 401) {
      errorMessage.value = isPlan.value
        ? '您尚未登入，請先以主辦方帳號登入系統。'
        : '您尚未登入，請先以攤商帳號登入系統。'
    } else if (error.response?.status === 403) {
      errorMessage.value = error.response?.data?.title ||
        '您無權查看此訂單，請確認登入身分。'
    } else {
      errorMessage.value = error.response?.data?.message ||
        '查無此訂單或訂單無效。'
    }
  } finally {
    isLoading.value = false
  }
}
onMounted(async () => {
  const orderId = route.query.orderId

  // 如果網址完全沒給 orderId，直接擋下提示錯誤
  if (!orderId) {
    errorMessage.value = "未提供有效的報名申請單編號 (orderId)。";
    isLoading.value = false;
    return;
  }
  await loadOrderData(orderId);
});

const handlePaymentSubmit = async () => {
  isProcessing.value = true;

  const checkoutUrl = isPlan.value
    ? '/api/payment/organizer/ecpay-checkout'
    : '/api/payment/ecpay-checkout'

  // 資安防護：只傳送Id 與付款方式，不傳送金額
  const payload = isPlan.value
    ? {
      planId: orderInfo.value.applicationId,
      paymentMethod: selectedMethod.value
    }
    : {
      applicationId: orderInfo.value.applicationId,
      paymentMethod: selectedMethod.value
    }

  try {
    const response = await axios.post(checkoutUrl, payload, {
      withCredentials: true
    })

    if (response.data && response.data.success) {
      // 成功取得後端產生的綠界自動送出表單 HTML
      const htmlForm = response.data.htmlForm;

      // 動態建立 DOM 節點塞入 HTML 並觸發自動提交
      const div = document.createElement('div')
      div.innerHTML = htmlForm
      document.body.appendChild(div)

      const form = div.querySelector('form')
      if (form) {
        form.submit() // 跳轉前往綠界
      } else {
        errorMessage.value = '無法自動導向綠界支付，請稍後再試'
        isProcessing.value = false
      }
    } else {
      errorMessage.value = response.data?.message || '建立交易失敗'
      isProcessing.value = false
    }
  } catch (error) {
    console.error('發起結帳失敗：', error)
    errorMessage.value = error.response?.data?.message || '連線付款服務失敗，請重試'
    isProcessing.value = false
  }
}

</script>

<!-- 不需要寫任何 <style scoped> ！ -->
