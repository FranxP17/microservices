<template>
  <div class="auth-layout">
    <RouterView />
  </div>
</template>

<style scoped>
.auth-layout {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  padding: 2rem 1.25rem;
  background:
    radial-gradient(ellipse at 10% 5%, var(--palette-3), transparent 40%),
    var(--color-background);
}

.auth-brand {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 2rem;
  color: var(--color-text);
  font-size: 1.1rem;
  font-weight: 750;
}

footer {
  margin-top: 2rem;
  color: var(--color-muted);
  font-size: 0.85rem;
}
</style>
