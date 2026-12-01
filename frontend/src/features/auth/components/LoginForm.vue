<script setup>
import { ref } from "vue";

defineProps({
  loading: Boolean,
  error: String,
});

const emit = defineEmits(["login"]);
const email = ref("");
const password = ref("");

function handleLogin() {
  emit("login", { email: email.value.trim(), password: password.value });
}
</script>

<template>
  <form class="auth-card" @submit.prevent="handleLogin">
    <label for="email">Correo electrónico</label>
    <input
      id="email"
      v-model="email"
      type="email"
      placeholder="correo@ejemplo.com"
      autocomplete="username"
      required
    />

    <label for="password">Contraseña</label>
    <input
      id="password"
      v-model="password"
      type="password"
      placeholder="Contraseña"
      autocomplete="current-password"
      required
    />

    <p v-if="error" class="error" role="alert">{{ error }}</p>

    <button type="submit" :disabled="loading">
      {{ loading ? "Ingresando..." : "Ingresar" }}
    </button>
  </form>
</template>

<style scoped>
.auth-card {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  width: min(100%, 420px);
  padding: 2rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  background: var(--color-surface);
  box-shadow: var(--shadow-card);
  text-align: left;
}

label {
  margin-top: 0.5rem;
  color: var(--color-text);
  font-size: 0.9rem;
  font-weight: 700;
}

input {
  width: 100%;
  padding: 0.75rem 0.85rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  color: var(--color-text);
  background: var(--color-surface);
}

button {
  margin-top: 0.75rem;
  padding: 0.8rem 1rem;
  border-radius: var(--radius-md);
  color: var(--color-primary-foreground);
  background: var(--color-primary);
  font-weight: 700;
}

button:disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.error {
  color: var(--color-danger);
  font-size: 0.9rem;
}
</style>
