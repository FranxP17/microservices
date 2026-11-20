<script setup>
import { ref } from "vue";
import { useRoute, useRouter } from "vue-router";

import LoginForm from "../components/LoginForm.vue";
import { useAuthStore } from "../../../stores/auth.store";

const auth = useAuthStore();
const route = useRoute();
const router = useRouter();
const error = ref(
  route.query.sessionError
    ? "No se pudo verificar la sesión con el servidor. Puedes intentar iniciar sesión."
    : "",
);

async function handleLogin(credentials) {
  error.value = "";

  try {
    await auth.login(credentials);
    const redirect = route.query.redirect;
    const destination =
      typeof redirect === "string" &&
      redirect.startsWith("/") &&
      !redirect.startsWith("//")
        ? redirect
        : "/";

    await router.replace(destination);
  } catch (err) {
    error.value =
      err.response?.data?.message ||
      "No fue posible iniciar sesión. Verifica tus datos e inténtalo de nuevo.";
  }
}
</script>

<template>
  <main class="auth-container">
    <h1>Iniciar sesión</h1>
    <p>Ingresa tus credenciales para continuar.</p>
    <LoginForm :loading="auth.loading" :error="error" @login="handleLogin" />
    <p class="auth-footer">
      ¿No tienes una cuenta?
      <router-link to="/register">Regístrate aquí</router-link>.
    </p>
  </main>
</template>

<style scoped>
.auth-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
  position: relative;
}

h1 {
  margin: 0 0 0.5rem;
  font-size: clamp(1.7rem, 4vw, 2.2rem);
}

p {
  margin-bottom: 2rem;
  color: var(--color-muted);
}

.auth-footer {
  margin-top: 2rem;
  color: var(--color-muted);
}
</style>
