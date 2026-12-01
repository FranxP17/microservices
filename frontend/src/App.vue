<script setup>
import AppHeader from "./components/AppHeader.vue";
import { useAuthStore } from "./stores/auth.store.js";

const auth = useAuthStore();
</script>

<template>
  <AppHeader :isAuthenticated="auth.isAuthenticated" />
  <main class="main">
    <RouterView />
  </main>
</template>
