<script setup>
import RegisterForm from "../components/RegisterForm.vue";
import { useAuthStore } from "../../../stores/auth.store";

import { ref } from "vue";
import { useRoute, useRouter } from "vue-router";

const auth = useAuthStore();
const route = useRoute();
const router = useRouter();
const error = ref(
  route.query.sessionError
    ? "No se pudo verificar la sesión con el servidor. Puedes intentar iniciar sesión."
    : "",
);

async function handleRegister({ email, password, displayName, tel }) {
  error.value = "";
  try {
    await auth.register({ email, password, displayName, tel });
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
      "No fue posible registrarse. Verifica tus datos e inténtalo de nuevo.";
  }
}
</script>

<template>
  <main class="auth-container">
    <h1>Registrarse</h1>
    <p>Ingresa tus datos para crear una cuenta.</p>
    <RegisterForm
      :loading="auth.loading"
      :error="error"
      @submit="handleRegister"
    />
    <p class="auth-footer">
      ¿Ya tienes una cuenta?
      <router-link to="/login">Inicia sesión aquí</router-link>.
    </p>
  </main>
</template>

<style scoped>
.auth-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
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
