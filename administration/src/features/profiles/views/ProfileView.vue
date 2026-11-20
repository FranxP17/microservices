<script setup>
import { computed } from "vue";

import ProfileCard from "../components/ProfileCard.vue";
import { useAuthStore } from "../../../stores/auth.store";

const auth = useAuthStore();
const user = computed(() => auth.user);
</script>

<template>
  <section class="profile-page">
    <p class="eyebrow">CUENTA</p>
    <h1>Mi perfil</h1>
    <p class="intro">Consulta la información asociada a tu cuenta.</p>
    <ProfileCard v-if="user" :user="user" />
    <p v-else class="empty-state">No hay información de perfil disponible.</p>
  </section>
</template>

<style scoped>
.profile-page {
  max-width: 760px;
  color: var(--color-text);
}

.eyebrow {
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 750;
  letter-spacing: 0.08em;
}

h1 {
  margin: 0.55rem 0 0.35rem;
  font-size: clamp(1.8rem, 4vw, 2.4rem);
  letter-spacing: -0.04em;
}

.intro {
  margin-bottom: 1.5rem;
  color: var(--color-muted);
}

.empty-state {
  padding: 1rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  color: var(--color-muted);
  background: var(--color-surface);
}
</style>
