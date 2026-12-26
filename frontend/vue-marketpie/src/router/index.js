import { createRouter, createWebHashHistory } from "vue-router";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";

//Layout
import DefaultLayout from "@/layouts/DefaultLayout.vue";
import OrganizerLayout from "@/layouts/OrganizerLayout.vue";
import VendorLayout from "@/layouts/VendorLayout.vue";
import MemberLayout from "@/layouts/MemberLayout.vue";

const router = createRouter({
  // Keep the existing #/ URLs and allow refresh on static hosting without rewrites.
  history: createWebHashHistory(import.meta.env.BASE_URL),
  routes: [
    {
      //公開頁面
      path: "/",
      component: DefaultLayout,
      children: [
        {
          path: "",
          name: "home",
          component: () => import("@/views/HomeView.vue"),
          meta: { title: "把日子，逛成喜歡的樣子" },
        },
        {
          path: "/login",
          name: "login",
          component: () => import("@/views/LoginView.vue"),
          meta: { title: "登入" },
        },
        {
          path: "/forgot-password",
          name: "forgot-password",
          component: () => import("@/views/ForgotPasswordView.vue"),
          meta: { title: "忘記密碼" },
        },
        {
          path: "/reset-password",
          name: "reset-password",
          component: () => import("@/views/ResetPasswordView.vue"),
          meta: { title: "重設密碼" },
        },
        {
          path: "register",
          name: "register",
          component: () => import("@/views/RegisterView.vue"),
          meta: { title: "選擇註冊身分" },
        },
        {
          path: "register/organizer",
          name: "organizer-register",
          component: () => import("@/views/OrganizerRegisterView.vue"),
          meta: { title: "主辦方註冊" },
        },
        {
          path: "register/vendor",
          name: "vendor-register",
          component: () => import("@/views/VendorRegisterView.vue"),
          meta: { title: "攤商註冊" },
        },
        {
          path: "register/member",
          name: "member-register",
          component: () => import("@/views/MemberRegisterView.vue"),
          meta: { title: "一般會員註冊" },
        },
        {
          path: "register/verify-email",
          name: "register-verify-email",
          component: () => import("@/views/RegisterOtpView.vue"),
          meta: { title: "電子郵件驗證" },
        },
        {
          path: "explore",
          name: "explore",
          component: () => import("@/views/ExploreView.vue"),
          meta: { title: "探索市集" },
        },
        {
          path: "market/:id",
          name: "market",
          component: () => import("@/views/MarketDetailView.vue"),
          meta: { title: "市集詳情" },
        },
        {
          path: "brands",
          name: "brands",
          component: () => import("@/views/BrandsView.vue"),
          meta: { title: "特色品牌" },
        },
        {
          path: "brands/:stallId(\\d+)",
          name: "brand-detail",
          component: () => import("@/views/BrandDetailView.vue"),
          meta: { title: "品牌介紹" },
        },
        {
          // 舊網址：依身分轉到會員中心或攤商後台的「我的收藏」（未登入會被守門導去登入）
          path: "favorites",
          name: "favorites",
          redirect: () =>
            useAuthStore().isVendor
              ? { name: "vendor-favorites" }
              : { name: "my-favorites" },
        },
        {
          path: "organizer",
          name: "organizer",
          component: () => import("@/views/OrganizerView.vue"),
          meta: { title: "主辦專區" },
        },
        {
          path: "about",
          name: "about",
          component: () => import("@/views/AboutView.vue"),
          meta: { title: "關於市集派" },
        },
        {
          path: "help",
          name: "help",
          component: () => import("@/views/HelpView.vue"),
          meta: { title: "常見問題" },
        },
        {
          path: "account",
          name: "account",
          component: () => import("@/views/AccountView.vue"),
          meta: { title: "會員中心" },
        },
        {
          path: "checkout",
          name: "checkout",
          component: () => import("@/views/CheckoutView.vue"),
          meta: { title: "訂單結帳" },
        },
        {
          path: "payment-result",
          name: "payment-result",
          component: () => import("@/views/PaymentResultView.vue"),
          meta: { title: "付款結果" },
        },
      ],
    },
    {
      //攤商後台：登入攤商才能進入，子路由會繼承 requiresVendor
      path: "/vendor",
      component: VendorLayout,
      meta: { requiresVendor: true },
      redirect: { name: "vendor-dashboard" },
      children: [
        {
          path: "dashboard",
          name: "vendor-dashboard",
          component: () => import("@/views/vendor/VendorDashboardView.vue"),
          meta: { title: "攤商總覽" },
        },
        {
          path: "profile",
          name: "profile",
          component: () => import("@/views/vendor/VendorProfileView.vue"),
          meta: { title: "我的攤位" },
        },
        {
          path: "documents",
          name: "vendor-documents",
          component: () => import("@/views/vendor/VendorDocumentsView.vue"),
          meta: { title: "我的文件" },
        },
        {
          path: "calendar",
          name: "vendor-calendar",
          component: () => import("@/views/vendor/VendorCalendarView.vue"),
          meta: { title: "行事曆與公告" },
        },
        {
          path: "favorites",
          name: "vendor-favorites",
          component: () => import("@/views/FavoritesView.vue"),
          meta: { title: "收藏的市集" },
        },
        {
          path: "myapply",
          name: "myapply",
          component: () => import("@/views/vendor/VendorApplyListView.vue"),
          meta: { title: "我的申請" },
        },
        {
          path: "myapply/:id",
          name: "myapply-detail",
          component: () => import("@/views/vendor/VendorApplyDetailView.vue"),
          meta: { title: "報名狀態" },
        },
        {
          path: "apply/:marketId",
          name: "vendor-apply",
          component: () => import("@/views/vendor/VendorApplyFormView.vue"),
          meta: { title: "報名市集" },
        },
      ],
    },
    {
      //主辦方頁面
      path: "/organizer",
      component: OrganizerLayout,
      meta: { requiresOrganizer: true },
      children: [
        {
          path: "dashboard",
          name: "organizer-dashboard",
          component: () =>
            import("@/views/organizer/OrganizerDashboardView.vue"),
          meta: { title: "主辦方總覽" },
        },
        {
          path: "markets",
          name: "organizer-markets",
          component: () => import("@/views/organizer/OrganizerMarketsView.vue"),
          meta: { title: "我的市集" },
        },
        {
          path: "market/create",
          name: "organizer-markets-create",
          component: () =>
            import("@/views/organizer/OrganizerMarketCreateView.vue"),
          meta: { title: "建立市集" },
        },
        {
          path: "market/:id",
          name: "organizer-market-detail",
          component: () =>
            import("@/views/organizer/OrganizerMarketDetailView.vue"),
          meta: { title: "市集管理" },
        },
        {
          path: "market/:id/edit",
          name: "organizer-market-edit",
          component: () =>
            import("@/views/organizer/OrganizerMarketEditView.vue"),
          meta: { title: "編輯市集" },
        },
        {
          path: "applications",
          name: "organizer-applications",
          component: () =>
            import("@/views/organizer/OrganizerApplicationsView.vue"),
          meta: { title: "報名管理" },
        },
        {
          path: "applications/:id",
          name: "organizer-application-detail",
          component: () =>
            import("@/views/organizer/OrganizerApplicationDetailView.vue"),
          meta: { title: "報名詳細" },
        },
        {
          path: "markets/:marketId/booths",
          name: "organizer-booth-assignment",
          component: () =>
            import("@/views/organizer/OrganizerBoothAssignmentView.vue"),
          meta: { title: "攤位安排" },
        },
        {
          path: "plans",
          name: "organizer-plans",
          component: () => import("@/views/organizer/OrganizerPlansView.vue"),
          meta: { title: "刊登管理" },
        },
        {
          path: "promotions",
          name: "organizer-promotions",
          component: () =>
            import("@/views/organizer/OrganizerPromotionsView.vue"),
          meta: { title: "曝光管理" },
        },
        {
          path: "profile",
          name: "organizer-profile",
          component: () => import("@/views/organizer/OrganizerProfileView.vue"),
          meta: { title: "主辦資料" },
        },
      ],
    },
    {
      // 一般會員頁面
      path: "/member",
      component: MemberLayout,
      meta: { requiresMember: true },
      redirect: { name: "member-profile" },
      children: [
        {
          path: "profile",
          name: "member-profile",
          component: () => import("@/views/member/MemberProfileView.vue"),
          meta: { title: "一般會員資料" },
        },
        {
          path: "favorites",
          name: "my-favorites",
          component: () => import("@/views/FavoritesView.vue"),
          meta: { title: "我的收藏" },
        },
      ],
    },

    {
      path: "/customer-service",
      name: "customer-service",
      component: () => import("@/views/CustomerServiceView.vue"),
      meta: { title: "線上客服" },
    },
    {
      path: "/:pathMatch(.*)*",
      name: "not-found",
      component: () => import("@/views/NotFoundView.vue"),
      meta: { title: "找不到頁面" },
    },
  ],

  scrollBehavior(to, from, savedPosition) {
    if (to.hash) {
      return {
        el: to.hash,
        behavior: "smooth",
      };
    }

    if (savedPosition) {
      return savedPosition;
    }

    // 同一頁只改網址參數（例如篩選條件 ?group=）時不捲動，停在原本的位置
    if (to.path === from.path) {
      return false;
    }

    return { top: 0 };
  },
});

// 前端守門只是使用者體驗，後端 API 仍會自己檢查登入與身分


router.beforeEach(async (to, from) => {
  const auth = useAuthStore();
  const ui = useUiStore();

  // 第一次進站時取得目前登入者
  if (!auth.checked) {
    await auth.fetchMe();
  }

  // 已登入者不可再次進入登入頁
  if (to.name === "login" && auth.isLoggedIn) {
    // 保留組員原本 App.vue 的彈跳視窗事件
    ui.showAuthNotice("already-logged-in");

    // 已在網站內，取消跳轉並保留原畫面
    if (from.name) {
      return false;
    }

    // 直接輸入登入網址，依身分導向首頁
    if (auth.isOrganizer) {
      return { name: "organizer-dashboard" };
    }

    if (auth.isVendor) {
      return { name: "vendor-dashboard" };
    }

    if (auth.isMember) {
      return { name: "member-profile" };
    }

    return { name: "home" };
  }

  // 判斷目標頁面是否需要特定身分
  const requiresVendor = to.matched.some(
    (record) => record.meta.requiresVendor
  );

  const requiresOrganizer = to.matched.some(
    (record) => record.meta.requiresOrganizer
  );

  const requiresMember = to.matched.some(
    (record) => record.meta.requiresMember
  );

  const requiresLogin =
    requiresVendor ||
    requiresOrganizer ||
    requiresMember;

  // 未登入時，不允許進入受保護頁面
  if (requiresLogin && !auth.isLoggedIn) {
    // 通知 App.vue 顯示未登入視窗
    ui.showAuthNotice("login-required");

    // 強制導向登入頁，不保留原網址
    return { name: "login" };
  }

  // 攤商專屬頁面
  if (requiresVendor && !auth.isVendor) {
    ui.notify("此頁面僅限攤商使用");
    return { name: "home" };
  }

  // 主辦方專屬頁面
  if (requiresOrganizer && !auth.isOrganizer) {
    ui.notify("此頁面僅限主辦方使用");
    return { name: "home" };
  }

  // 一般會員專屬頁面
  if (requiresMember && !auth.isMember) {
    ui.notify("此頁面僅限一般會員使用");
    return { name: "home" };
  }

  return true;
});



router.afterEach((to) => {
  document.title = `${to.meta.title || "週末提案"}｜MarketPie 市集派`;
});

export default router;
