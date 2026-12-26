<template>
  <main
    class="min-h-[calc(100vh-100px)] bg-[#f7f4ed] flex items-center justify-center px-4 py-12"
  >
    <div
      class="w-full max-w-4xl rounded-xl border border-[#ddd6c8] bg-white p-8 shadow-sm"
    >
      <!-- 標題 -->
      <div class="mb-10 text-center">
        <p class="mb-3 text-sm tracking-[0.25em] text-[#a14b2a]">
          Join MarketPie
        </p>
        <h1 class="mb-3 text-3xl font-medium text-[#29291e]">選擇註冊身分</h1>
        <p class="text-sm text-[#6b675f]">選擇您的身分，開始探索市集派</p>
      </div>
      <!-- 身分選擇 -->
      <div class="grid grid-cols-1 gap-5 md:grid-cols-3">
        <!-- 主辦方 -->
        <RouterLink
          to="/register/organizer"
          class="rounded-xl border border-[#cdae97] p-6 text-center transition hover:-translate-y-1 hover:border-[#a14b2a] hover:shade-md"
        >
          <h2 class="mb-3 text-xl font-medium text-[#29291e]">主辦方</h2>
          <p class="text-sm leading-6 text-[#6b675f]">
            建立市集活動、招募適合的品牌與攤商
          </p>
        </RouterLink>
        <!-- 攤商 -->
        <RouterLink
          to="/register/vendor"
          class="rounded-xl border border-[#cdae97] p-6 text-center transition hover:-translate-y-1 hover:border-[#a14b2a] hover:shade-md"
        >
          <h2 class="mb-3 text-xl font-medium text-[#29291e]">攤商</h2>
          <p class="text-sm leading-6 text-[#6b675f]">
            探索市集活動、收藏喜愛的市集
          </p>
        </RouterLink>
        <!-- 一般會員 -->
        <RouterLink
          to="/register/member"
          class="rounded-xl border border-[#cdae97] p-6 text-center transition hover:-translate-y-1 hover:border-[#a14b2a] hover:shade-md"
        >
          <h2 class="mb-3 text-xl font-medium text-[#29291e]">一般會員</h2>
          <p class="text-sm leading-6 text-[#6b675f]">
            探索市集活動、收藏喜愛的市集
          </p>
        </RouterLink>
      </div>
      <div>
        <p class="mt-10 text-center text-sm text-[#a14b2a]">
          每一個帳號僅能註冊一種身分，註冊後將無法變更。
        </p>
      </div>
      <!-- 返回登入 -->
      <div class="mt-8 text-center text-sm text-[#6b675f]">
        已經有帳號?
        <RouterLink to="/login" class="ml-1 text-[#a14b2a] hover:underline">
          返回登入
        </RouterLink>
      </div>
    </div>
  </main>
</template>
