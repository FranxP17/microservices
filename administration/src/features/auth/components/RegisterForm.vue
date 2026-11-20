<script setup>
import { ref } from "vue";

defineProps({
  loading: Boolean,
  error: String,
});

const emit = defineEmits(['submit'])
const displayName = ref("");
const email = ref("");
const password = ref("");
const tel = ref("");
function handleSubmit() {
  emit('submit', { email: email.value, password: password.value, displayName: displayName.value, tel: tel.value });
}
</script>

<template>
  <form class="register-form" @submit.prevent="handleSubmit">
    <input type="text" v-model="displayName" placeholder="Nombre completo" required />
    <input type="tel" v-model="tel" placeholder="Telefono" required />
    <input type="email" v-model="email" placeholder="Correo" required />
    <input type="password" v-model="password" placeholder="Contraseña" required />
    <button type="submit" :disabled="loading">Registrarse</button>
    <p v-if="error">{{ error }}</p>
  </form>
</template>

<style scoped>
.register-form {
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

p {
  color: red;
} 
</style>

