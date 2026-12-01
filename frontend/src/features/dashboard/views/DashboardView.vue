<script setup>
import { computed } from "vue";

import { useAuthStore } from "../../../stores/auth.store";

const auth = useAuthStore();
const firstName = computed(
  () => auth.user?.name?.trim().split(/\s+/)[0] || "de nuevo",
);
</script>

<template>
  <section class="dashboard">
    <p class="eyebrow">PANEL DE CONTROL</p>
    <h1>Hola, {{ firstName }}</h1>
    <p class="intro">Tu espacio de administración está listo.</p>

    <div class="welcome-card">
      <div>
        <p class="card-kicker">TODO EN ORDEN</p>
        <h2>Bienvenido a tu panel</h2>
        <p>Desde aquí puedes consultar tu cuenta y administrar tu perfil.</p>
      </div>
      <RouterLink class="profile-link" :to="{ name: 'profile' }">
        Ver mi perfil
        <span aria-hidden="true"><i class="fas fa-arrow-right"></i></span>
      </RouterLink>
    </div>

    <div class="info-grid">
      <article class="info-card">
        <span class="icon" aria-hidden="true"><i class="fas fa-user"></i></span>
        <h2>Tu cuenta</h2>
        <p>Consulta la información asociada a tu perfil cuando lo necesites.</p>
      </article>
    </div>
  </section>
</template>

<style scoped>
.dashboard {
  color: var(--color-text);
}

.eyebrow,
.card-kicker {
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
  margin-bottom: 2rem;
  color: var(--color-muted);
}

.welcome-card {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 2rem;
  padding: clamp(1.5rem, 4vw, 2.25rem);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  background:
    linear-gradient(120deg, var(--color-primary-container), transparent 80%),
    var(--color-surface);
  box-shadow: var(--shadow-card);
}

.card-kicker {
  margin-bottom: 0.75rem;
}

.welcome-card h2,
.info-card h2 {
  margin: 0 0 0.55rem;
  color: var(--color-text);
  font-size: 1.15rem;
  font-weight: 700;
}

.welcome-card p:not(.card-kicker),
.info-card p {
  max-width: 35rem;
  color: var(--color-muted);
  line-height: 1.6;
}

.profile-link {
  display: inline-flex;
  flex: 0 0 auto;
  align-items: center;
  gap: 0.7rem;
  padding: 0.75rem 1rem;
  border-radius: var(--radius-md);
  color: var(--color-primary-foreground);
  background: var(--color-primary);
  font-weight: 650;
  text-decoration: none;
}

.profile-link:hover {
  opacity: 0.85;
}

.profile-link:hover > span {
  transition: all 0.3s cubic-bezier(0.23, 1, 0.320, 1);
  transform: translateX(.2rem);
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 1rem;
  margin-top: 1.25rem;
}

.info-card {
  padding: 1.35rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  background: var(--color-surface);
}

.icon {
  display: inline-grid;
  width: 2.25rem;
  height: 2.25rem;
  place-items: center;
  margin-bottom: 1rem;
  border-radius: var(--radius-md);
  color: var(--color-primary);
  background: var(--color-primary-container);
}

@media (max-width: 640px) {
  .welcome-card {
    align-items: flex-start;
    flex-direction: column;
    gap: 1.25rem;
  }

  .info-grid {
    grid-template-columns: 1fr;
  }
}
</style>
