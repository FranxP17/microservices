<script setup>
defineProps({
  isAuthenticated: Boolean,
});
</script>

<template>
  <header class="app-header" v-if="!isAuthenticated">
    <div>
      <h2>Sistema de autenticacion</h2>
    </div>
  </header>
</template>

<style scoped>
.app-header {
  height: 85px;
  flex: 0 0 85px;
  padding: 16px 28px;
  background: var(--color-surface);
  border-bottom: 1px solid var(--color-border);
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
}

.app-header h2 {
  font-size: clamp(1rem, 2.5vw, 2rem);
  color: var(--color-muted);
  margin-top: 5px;
}
</style>
