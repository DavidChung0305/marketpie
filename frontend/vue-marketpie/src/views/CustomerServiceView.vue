  <template>
    <div class="min-h-screen bg-[#FAF8F2] px-4 py-8 text-[#393C32] font-sans">
      <!-- 返回按鈕頂部列（寬度可對齊下方的表單卡片 max-w-[680px]） -->
      <div class="mx-auto mb-4 max-w-[680px]">
        <button type="button" @click="goBack"
          class="inline-flex items-center gap-1.5 rounded-md border border-[#E8E3D8] bg-[#EEE7D9] px-3.5 py-1.5 text-sm font-medium text-[#393C32] transition hover:bg-[#e2dacd] active:scale-95 cursor-pointer"
          aria-label="返回上一頁">
          <span class="text-base leading-none">←</span>
          <span>返回上一頁</span>
        </button>
      </div>

      <!-- 頁頭資訊 -->
      <div class="mb-8 text-center">
        <h1 class="mb-2 font-serif text-3xl font-bold text-[#393C32]">客服諮詢專區</h1>
        <p class="text-sm text-[#848478]">有任何問題嗎？我們的團隊隨時為您提供協助。</p>
      </div>

      <!-- 表單卡片 -->
      <div class="mx-auto mb-6 max-w-[680px] rounded-lg border border-[#E8E3D8] bg-[#EEE7D9] p-6 shadow-sm">
        <h2 class="mb-5 border-b-2 border-[#DED7C9] pb-2 font-serif text-xl font-bold text-[#393C32]">
          建立新諮詢單
        </h2>

        <div class="mb-4">
          <label class="mb-1.5 block text-sm font-medium text-[#393C32]"></label>
          <select 
            v-model="newTicket.categoryId"
            class="w-full rounded-md border border-[#E8E3D8] bg-white p-2.5 text-sm text-[#393C32] outline-none focus:border-[#BE5C35]"
            :disabled="isSubmitting">
            <option value="" disabled selected>請選擇問題類別...</option>
            <option :value="1">一般問題</option>
            <option :value="2">帳號問題</option>
            <option :value="3">刊登問題</option>
            <option :value="4">修改申請</option>
            <option :value="5">審核問題</option>
            <option :value="6">報名問題</option>
            <option :value="7">繳費問題</option>
            <option :value="8">檢舉用戶</option>
            <option :value="9">其他問題</option>
          </select>
        </div>

        <div class="mb-4">
          <label class="mb-1.5 block text-sm font-medium text-[#393C32]">問題主旨</label>
          <input v-model="newTicket.subject" type="text" maxlength="100" placeholder="請簡述您的問題主旨..."
            class="w-full rounded-md border border-[#E8E3D8] bg-white p-2.5 text-sm text-[#393C32] outline-none focus:border-[#BE5C35]"
            :disabled="isSubmitting" />
        </div>

        <div class="mb-4">
          <label class="mb-1.5 block text-sm font-medium text-[#393C32]">詳細說明</label>
          <textarea v-model="newTicket.description" rows="4" maxlength="1000" placeholder="請詳細說明您遇到的情況..."
            class="w-full rounded-md border border-[#E8E3D8] bg-white p-2.5 text-sm text-[#393C32] outline-none focus:border-[#BE5C35]"
            :disabled="isSubmitting"></textarea>
        </div>

        <button
          class="w-full rounded-md bg-[#BE5C35] py-3 text-base font-medium text-white transition hover:bg-[#A64C2B] disabled:opacity-50 disabled:cursor-not-allowed"
          :disabled="isSubmitting" @click="submitTicket">
          {{ isSubmitting ? "送出中..." : "送出諮詢單" }}
        </button>
      </div>

      <!-- 歷史紀錄卡片 -->
      <div class="mx-auto max-w-[680px] rounded-lg border border-[#E8E3D8] bg-[#EEE7D9] p-6 shadow-sm">
        <h2 class="mb-5 border-b-2 border-[#DED7C9] pb-2 font-serif text-xl font-bold text-[#393C32]">
          歷史諮詢紀錄
        </h2>

        <!-- 載入中狀態 -->
        <div v-if="isLoading" class="py-6 text-center text-sm text-[#848478]">
          紀錄載入中...
        </div>

        <!-- 無紀錄狀態 -->
        <div v-else-if="tickets.length === 0" class="py-6 text-center text-sm text-[#848478]">
          目前尚無歷史紀錄。
        </div>

        <!-- 紀錄清單 -->
        <div v-else class="space-y-4">
          <div v-for="ticket in tickets" :key="ticket.ticketId"
            class="rounded-md border border-[#E8E3D8] bg-white p-4 shadow-sm">
            <div class="mb-2 flex items-center justify-between">
              <div class="flex items-center gap-2">
              <span class="text-xs text-[#848478]">{{ ticket.ticketNo }}</span>
              <span class="rounded bg-[#EEE7D9] px-2 py-0.5 text-xs font-medium text-[#393C32]">
                      {{ ticket.categoryName }}
              </span>
              </div>
              <span class="rounded px-2 py-0.5 text-xs text-white" :class="getStatusBadgeClass(ticket.status)">
                {{ ticket.statusName }}
              </span>
            </div>

            <h3 class="my-1 text-base font-bold text-[#393C32]">
              {{ ticket.subject }}
            </h3>
            <p class="mb-2 text-sm leading-relaxed text-[#393C32] whitespace-pre-line break-all">
              {{ ticket.description }}
            </p>
            <div class="text-xs text-[#848478]">
              提問時間：{{ ticket.createdTime }}
            </div>

            <!-- 專員回覆區塊 -->
            <div v-if="ticket.reply" class="mt-3 rounded-r-md border-l-4 border-[#6C775A] bg-[#FAF8F2] p-3">
              <div class="mb-1 flex items-center justify-between">
                <span class="text-xs font-bold text-[#6C775A]">
                  專員回覆
                  {{ ticket.staffId ? `(Staff #${ticket.staffId})` : "" }}
                </span>
                <span v-if="ticket.updatedTime" class="text-[11px] text-[#848478]">{{ ticket.updatedTime }}</span>
              </div>
              <p class="text-xs text-[#393C32] whitespace-pre-line">
                {{ ticket.reply }}
              </p>
            </div>
          </div>
        </div>
      </div>
      <AppToast />
    </div>
  </template>

<script setup>
import { ref, onMounted } from "vue";
import { useRoute,useRouter } from "vue-router";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";
import { getMyTickets, createTicket } from "@/services/supportTicketService";
import AppToast from "@/components/AppToast.vue";

const route = useRoute();
const router = useRouter();
const authStore = useAuthStore();
const { notify } = useUiStore();

const tickets = ref([]);
const isLoading = ref(false);
const isSubmitting = ref(false);

const newTicket = ref({
  categoryId:"",
  subject: "",
  description: "",
});

// 狀態標籤顏色切換
const getStatusBadgeClass = (status) => {
  switch (status) {
    case 0:
      return "bg-[#BE5C35]"; // 待處理
    case 1:
      return "bg-[#8A765C]"; // 處理中
    case 2:
      return "bg-[#6C775A]"; // 已回覆
    case 3:
      return "bg-[#848478]"; // 已結案
    default:
      return "bg-[#848478]";
  }
};

// 載入歷史紀錄
const loadTickets = async () => {
  isLoading.value = true;
  try {
    tickets.value = await getMyTickets();
  } catch (error) {
    console.error("載入歷史紀錄失敗:", error);
    notify("載入歷史紀錄失敗，請稍後再試");
  } finally {
    isLoading.value = false;
  }
};


// 送出新案件單
const submitTicket = async () => {
  if(!newTicket.value.categoryId){
  notify("請選擇問題類別！");
  return;
  }


  const subject = newTicket.value.subject.trim();
  const description = newTicket.value.description.trim();

  if (!subject || !description) {
    notify("請填寫完整的主旨與問題描述！");
    return;
  }

  isSubmitting.value = true;
  try {
    await createTicket({
      categoryId:Number(newTicket.value.categoryId),
      subject,
      description,
    });
    notify("客服案件已成功送出！");

    // 清空表單
    newTicket.value.categoryId="";
    newTicket.value.subject = "";
    newTicket.value.description = "";

    // 重新載入歷史紀錄
    await loadTickets();
  } catch (error) {
    console.error("送出客服案件失敗:", error);
    notify(error.message || "送出失敗，請確認登入狀態或稍後再試");
  } finally {
    isSubmitting.value = false;
  }
};

onMounted(async () => {
  // 確保登入狀態已從伺服器更新
  if (!authStore.checked) {
    await authStore.fetchMe();
  }

  // 未登入者導向登入頁
  if (!authStore.profile) {
    notify("請先登入會員以使用客服功能");
    router.replace({ name: "login" });
    return;
  }

  // 如果路由有帶 category 參數，自動設定選單
      if (route.query.category) {
        newTicket.value.categoryId = Number(route.query.category);
      }

  // 載入會員的歷史紀錄
  await loadTickets()
})

const goBack = () => {
  //如果有上一頁歷史紀錄，返回上一頁；若沒有（例如直接開啟網址或重新整理），則回到首頁
  if (window.history.state?.back) {
    router.back()
  } else {
    router.push('/')
  }
}
</script>