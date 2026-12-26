<script setup>
import AppHeader from "@/components/AppHeader.vue";
import AppFooter from "@/components/AppFooter.vue";
import AppModal from "@/components/AppModal.vue";
import AppToast from "@/components/AppToast.vue";
//import CustomerFloatingButton from "@/components/CustomerFloatingButton.vue";
</script>

<template>
  <AppHeader />
  <main id="main">
    <RouterView />
  </main>
  <AppFooter />
  <AppModal />
  <AppToast />
  <!-- <CustomerFloatingButton /> -->
</template>
