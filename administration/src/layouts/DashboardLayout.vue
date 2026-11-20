<script setup>
import { computed, ref, onMounted, watch } from "vue";
import { useRouter } from "vue-router";

import { useAuthStore } from "../stores/auth.store";

const auth = useAuthStore();
const router = useRouter();
const logoutError = ref("");
const displayName = computed(
  () => auth.user?.name || auth.user?.email || "Usuario",
);
const avatarProfile = computed(() => auth.user?.avatarUrl);
const roleProfile = computed(() => auth.user?.role || "No tiene rol.");
const navString = ref(["dashboard", "profile", "admin", "login", "register"]);
const routes = ref("");

async function handleLogout() {
  logoutError.value = "";
  try {
    await auth.logout();
    await router.replace({ name: "login" });
  } catch {
    logoutError.value = "No fue posible cerrar la sesión. Inténtalo de nuevo.";
  }
}

const isTitlePage = computed(() => {
  if (navString.value.includes(routes.value)) {
    return (
      routes.value.charAt(0).toUpperCase() +
      routes.value.slice(1) +
      " - " +
      displayName.value
    );
  }
});

onMounted(() => {
  document.getElementById("page-title").textContent = isTitlePage.value;
});

watch(isTitlePage, (newTitle) => {
  document.getElementById("page-title").textContent = newTitle;
});
</script>

<template>
  <div class="dashboard-shell">
    <aside class="sidebar">
      <RouterLink class="brand" :to="{ name: 'dashboard' }">
        <h2>Tu Espacio</h2>
      </RouterLink>

      <p class="nav-caption">MENÚ PRINCIPAL</p>
      <nav aria-label="Navegación principal">
        <RouterLink
          class="nav-link"
          :to="{ name: 'dashboard' }"
          exact-active-class="active"
          @click="routes = 'dashboard'"
        >
          <span aria-hidden="true"><i class="fas fa-home"></i>Panel</span>
        </RouterLink>
        <RouterLink
          class="nav-link"
          :to="{ name: 'profile' }"
          active-class="active"
          @click="routes = 'profile'"
        >
          <span aria-hidden="true"><i class="fas fa-user"></i></span>
          Mi perfil
        </RouterLink>
        <RouterLink
          class="nav-link"
          :to="{ name: 'admin' }"
          active-class="active"
          v-if="roleProfile === 'ADMIN'"
          @click="routes = 'admin'"
        >
          <span aria-hidden="true"><i class="fa-solid fa-users-gear"></i></span>
          Administrador
        </RouterLink>
      </nav>

      <div class="sidebar-user">
        <img
          :src="avatarProfile"
          :alt="displayName"
          class="avatar"
          v-if="avatarProfile"
        />
        <span class="avatar" aria-hidden="true" v-else>{{
          displayName.charAt(0).toUpperCase()
        }}</span>
        <div class="content-info">
          <span class="user-name">{{ displayName }}</span>
          <span class="user-role">{{ roleProfile }}</span>
        </div>
      </div>
    </aside>

    <div class="main-column">
      <header class="topbar">
        <div>
          <p class="eyebrow">ESPACIO DE TRABAJO</p>
          <p class="topbar-name">{{ displayName }}</p>
        </div>
        <button
          class="logout-button"
          type="button"
          :disabled="auth.loading"
          @click="handleLogout"
        >
          <i class="fas fa-sign-out-alt" aria-hidden="true"></i>
          {{ auth.loading ? "Cerrando..." : "Cerrar sesión" }}
        </button>
      </header>

      <p v-if="logoutError" class="logout-error" role="alert">
        {{ logoutError }}
      </p>
      <main class="page-content">
        <RouterView />
      </main>
    </div>
  </div>
</template>

<style scoped>
.dashboard-shell {
  display: flex;
  min-height: 100vh;
  background: var(--color-background);
}

.sidebar {
  position: sticky;
  top: 0;
  display: flex;
  flex: 0 0 250px;
  flex-direction: column;
  height: 100vh;
  padding: 1.5rem 1rem;
  border-right: 1px solid var(--color-border);
  background: var(--color-sidebar);
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.7rem;
  margin: 0 0 2.5rem 0.4rem;
  color: var(--color-sidebar-foreground);
  font-weight: 750;
  text-decoration: none;
}

.brand-mark,
.avatar {
  display: grid;
  flex: 0 0 auto;
  width: 2.25rem;
  height: 2.25rem;
  object-fit: cover;
  place-items: center;
  border-radius: 0.7rem;
  color: var(--color-primary-foreground);
  background: var(--color-primary);
  font-weight: 700;
}

.nav-caption,
.eyebrow {
  color: var(--color-sidebar-muted);
  font-size: 0.68rem;
  font-weight: 700;
  letter-spacing: 0.08em;
}

.nav-caption {
  margin: 0.25rem 0.75rem 0.65rem;
}

nav {
  display: grid;
  gap: 0.35rem;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem;
  border-radius: 0 var(--radius-md) var(--radius-md) 0;
  color: var(--color-sidebar-text);
  text-decoration: none;
  border-left: 2px solid var(--color-sidebar-text);
}

.nav-link > span {
  width: fit-content;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  text-align: center;
  font-size: 1.15rem;
}

.nav-link:not(.nav-link.active):hover > span {
  padding: 0 0 0 0.5rem;
  transition: all ease 0.2s;
}

.nav-link:not(.nav-link.active) {
  border-color: transparent;
}

.nav-link.active {
  font-weight: 600;
  color: var(--color-primary);
  background: var(--color-sidebar-hover);
  border-color: blue;
  transition: all ease 0.2s;
}

.sidebar-user {
  display: flex;
  align-items: center;
  gap: 0.65rem;
  margin-top: auto;
  padding: 0.75rem 0.25rem 0;
  border-top: 1px solid var(--color-border);
}

.content-info {
  display: flex;
  flex-direction: column;
  gap: 0.2rem;
  align-items: start;
}

.content-info > span:last-child {
  font-size: clamp(0.2rem, 2vw + 0.2rem, 0.6rem);
  background-color: rgba(60, 42, 221, 0.781);
  padding: 0.2rem;
  border-radius: 0.2rem;
  color: #fff;
}

.avatar {
  width: 2rem;
  height: 2rem;
  border-radius: 50%;
}

.user-name {
  overflow: hidden;
  color: var(--color-sidebar-foreground);
  font-size: 0.85rem;
  text-overflow: ellipsis;
  font-weight: 500;
  white-space: nowrap;
}

.main-column {
  min-width: 0;
  flex: 1;
}

.topbar {
  display: flex;
  min-height: 76px;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  padding: 1rem clamp(1.25rem, 4vw, 3rem);
  border-bottom: 1px solid var(--color-border);
  background: var(--color-surface);
}

.eyebrow {
  margin-bottom: 0.2rem;
}

.topbar-name {
  color: var(--color-text);
  font-size: 0.9rem;
  font-weight: 650;
}

.logout-button {
  padding: 0.55rem 0.85rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  color: var(--color-text);
  background: var(--color-surface);
  font-weight: 500;
  font-size: 0.85rem;
  transition: all ease 0.2s;
}

.logout-button:hover {
  background: #eb3838;
  border-color: #e90909;
  color: #fff;
}

.logout-button:disabled {
  cursor: wait;
  opacity: 0.65;
}

.page-content {
  width: min(100%, 1200px);
  margin: 0 auto;
  padding: clamp(1.25rem, 4vw, 3rem);
}

.logout-error {
  margin: 1rem clamp(1.25rem, 4vw, 3rem) 0;
  padding: 0.75rem 1rem;
  border: 1px solid var(--color-danger-border);
  border-radius: var(--radius-md);
  color: var(--color-danger);
  background: var(--color-danger-bg);
}

@media (max-width: 700px) {
  .sidebar {
    flex-basis: 68px;
    align-items: center;
    padding: 1.25rem 0.5rem;
  }

  .brand {
    margin: 0 0 2rem;
  }

  .brand > span:last-child,
  .nav-caption,
  .user-name {
    display: none;
  }

  .nav-link {
    justify-content: center;
    padding: 0.65rem;
    font-size: 0;
  }

  .sidebar-user {
    justify-content: center;
  }

  .topbar {
    min-height: 68px;
    padding: 0.75rem 1rem;
  }

  .page-content {
    padding: 1.25rem 1rem;
  }
}
</style>
