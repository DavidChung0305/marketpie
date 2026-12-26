<script setup>
    import { ref, computed, onMounted, onUnmounted } from "vue";
    import { useRouter } from "vue-router";
    import AppIcon from "@/components/AppIcon.vue";
    import { getActiveAnnouncements } from "@/services/announcementService";

    const router = useRouter();
    const messages = ref([]);
    const currentIndex = ref(0);
    const isPaused = ref(false);
    let timer = null;

    // 取得當前輪播項目
    const currentMessage = computed(() => messages.value[currentIndex.value] || {});

    // 切換至下一則（循環播放）
    const next = () => {
      if (messages.value.length <= 1) return;
      currentIndex.value = (currentIndex.value + 1) % messages.value.length;
    };

    // 計時器啟動
    const startTimer = () => {
      stopTimer();
      if (messages.value.length <= 1) return;
      timer = setInterval(() => {
        if (!isPaused.value) next();
      }, 3500);
    };

    const stopTimer = () => {
      if (timer) {
        clearInterval(timer);
        timer = null;
      }
    };

    const onMouseEnter = () => { isPaused.value = true; };
    const onMouseLeave = () => { isPaused.value = false; };

    // 點擊公告跳轉處理
    const handleMessageClick = () => {
      const target = currentMessage.value.targetPath;
      if (target) {
        router.push(target);
      }
    };

    // 載入正式 API 資料
    const loadAnnouncements = async () => {
      try {
        const data = await getActiveAnnouncements();
        messages.value = Array.isArray(data) ? data : [];
        startTimer();
      } catch (err) {
        console.error("載入跑馬燈公告失敗:", err);
        messages.value = [];
      }
    };

    onMounted(() => {
      loadAnnouncements();
    });

    onUnmounted(() => {
      stopTimer();
    });
    </script>

    <template>
      <!-- 1. 新增的最外層：包含 wrap 寬度限制與 pt-4 pb-1 的上下內距 -->
      <div v-if="messages.length > 0" class="wrap w-full pt-4 pb-1">

        <!-- 2. 原本的 announcement-bar 移到裡面 -->
        <div
          class="announcement-bar pointer-events-auto flex items-center gap-3 px-5 py-2.5 rounded-full bg-[#faf8f2]/90 backdrop-blur-md border border-[#e8e3d8] shadow-[0_2px_12px_rgba(57,60,50,0.06)] text-ink overflow-hidden transition-all duration-300 hover:border-brand/40"
          @mouseenter="onMouseEnter"
          @mouseleave="onMouseLeave"
        >
          <div class="flex items-center text-brand shrink-0">
            <AppIcon name="sun" :size="17" />
          </div>

          <div class="relative flex-1 h-[26px] overflow-hidden flex items-center">
            <Transition name="slide-up" mode="out-in">
              <!-- 加入點擊樣式與點擊跳轉事件 @click -->
              <p
                :key="currentMessage.id"
                class="m-0 truncate font-sans text-[14px] font-medium tracking-[0.5px] text-[#4d5045] select-none transition-colors duration-200"
                :class="[
                  currentMessage.targetPath ? 'cursor-pointer hover:text-brand hover:underline' : 'cursor-default'
                ]"
                @click="handleMessageClick"
              >
                {{ currentMessage.content }}
              </p>
            </Transition>
          </div>
        </div>

      </div> <!-- 結束最外層 -->
    </template>

    <style scoped>
    .slide-up-enter-active,
    .slide-up-leave-active {
      transition: all 0.4s cubic-bezier(0.25, 1, 0.5, 1);
    }

    .slide-up-enter-from {
      opacity: 0;
      transform: translateY(12px);
    }

    .slide-up-leave-to {
      opacity: 0;
      transform: translateY(-12px);
    }
    </style>