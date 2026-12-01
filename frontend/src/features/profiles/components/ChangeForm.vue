<script setup>
import { ref, watch } from "vue";

const props = defineProps({
  user: {
    type: Object,
    required: true,
  },
  loading: {
    type: Boolean,
    default: false,
  },
  error: {
    type: String,
    default: "",
  },
});

const emit = defineEmits(["update"]);
const name = ref("");
const email = ref("");
const tel = ref("");
const avatarUrl = ref("");
const password = ref("");

watch(
  () => props.user,
  (user) => {
    name.value = user.name || user.displayName || "";
    email.value = user.email || "";
    tel.value = user.tel || "";
    avatarUrl.value = user.avatarUrl || "";
    password.value = "";
  },
  { immediate: true },
);

function handleChange() {
  emit("update", {
    name: name.value.trim(),
    email: email.value.trim(),
    tel: tel.value.trim(),
    avatarUrl: avatarUrl.value.trim(),
    password: password.value,
  });
}
</script>

<template>
  <form
    class="update-form"
    :aria-busy="loading"
    @submit.prevent="handleChange"
  >
    <div class="form-section">
      <div class="field-group">
        <label for="profile-update-name">Nombre</label>
        <input
          id="profile-update-name"
          v-model.trim="name"
          type="text"
          placeholder="Nombre completo"
          autocomplete="name"
          required
        />
      </div>

      <div class="field-group">
        <label for="profile-update-email">Correo electrónico</label>
        <input
          id="profile-update-email"
          v-model.trim="email"
          type="email"
          placeholder="correo@ejemplo.com"
          autocomplete="email"
          required
        />
      </div>

      <div class="field-group">
        <label for="profile-update-tel">Teléfono</label>
        <input
          id="profile-update-tel"
          v-model.trim="tel"
          type="tel"
          placeholder="Número de teléfono"
          autocomplete="tel"
          required
        />
      </div>

      <div class="field-group">
        <label for="profile-update-avatar">Foto de perfil</label>
        <div class="avatar-field">
          <input
            id="profile-update-avatar"
            v-model.trim="avatarUrl"
            type="url"
            placeholder="https://ejemplo.com/avatar.jpg"
            required
          />
          <div v-if="avatarUrl" class="avatar-preview">
            <img :src="avatarUrl" alt="Vista previa de la foto de perfil" />
          </div>
          <span v-else class="avatar-placeholder" aria-hidden="true">
            <i class="fa-solid fa-image"></i>
          </span>
        </div>
        <p class="field-hint">Pega un enlace directo a tu imagen.</p>
      </div>
    </div>

    <section class="security-section" aria-labelledby="security-title">
      <div class="field-group">
        <label for="profile-update-password">Contraseña nueva (opcional)</label>
        <input
          id="profile-update-password"
          v-model="password"
          type="password"
          placeholder="Tu contraseña"
          autocomplete="current-password"
        />
      </div>
    </section>

    <p v-if="error" class="error" role="alert">{{ error }}</p>

    <div class="form-actions">
      <button type="submit" :disabled="loading">
        <i
          v-if="loading"
          class="fa-solid fa-spinner"
          aria-hidden="true"
        ></i>
        <i v-else class="fa-solid fa-floppy-disk" aria-hidden="true"></i>
        {{ loading ? "Actualizando..." : "Guardar cambios" }}
      </button>
    </div>
  </form>
</template>

<style scoped>
.update-form {
  width: 100%;
}

.form-section {
  display: grid;
  gap: 1rem;
}

.field-group {
  display: grid;
  align-content: start;
  gap: 0.45rem;
  min-width: 0;
}

.field-group label {
  color: var(--color-text);
  font-size: 0.82rem;
  font-weight: 700;
}

.field-group input {
  width: 100%;
  min-height: 2.8rem;
  padding: 0.7rem 0.8rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  color: var(--color-text);
  background: var(--color-surface);
  font-size: 0.88rem;
  transition:
    border-color 150ms ease,
    box-shadow 150ms ease;
}

.field-group input::placeholder {
  color: var(--color-muted);
  opacity: 0.75;
}

.field-group input:focus-visible {
  border-color: var(--color-primary);
  outline: none;
  box-shadow: 0 0 0 3px var(--color-focus-ring);
}

.avatar-field {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.avatar-field input {
  min-width: 0;
}

.avatar-preview,
.avatar-placeholder {
  display: grid;
  width: 2.8rem;
  height: 2.8rem;
  flex: 0 0 auto;
  place-items: center;
  overflow: hidden;
  border: 1px solid var(--color-border);
  border-radius: 50%;
  color: var(--color-muted);
  background: var(--color-surface-muted);
}

.avatar-preview img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.field-hint {
  margin: -0.15rem 0 0;
  color: var(--color-muted);
  font-size: 0.76rem;
}

.security-section {
  display: grid;
  gap: 0.9rem;
  margin-top: 1.4rem;
  padding-top: 1.25rem;
  border-top: 1px solid var(--color-border);
}

.section-heading {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.section-icon {
  display: grid;
  width: 2.3rem;
  height: 2.3rem;
  flex: 0 0 auto;
  place-items: center;
  border-radius: 0.7rem;
  color: var(--color-primary);
  background: var(--color-primary-container);
}

.section-heading h3 {
  margin: 0;
  color: var(--color-text);
  font-size: 0.88rem;
  font-weight: 750;
}

.section-heading p {
  margin: 0.2rem 0 0;
  color: var(--color-muted);
  font-size: 0.78rem;
}

.avatar-preview {
  display: flex;
  align-items: center;
  gap: 0.6rem;
  min-width: 0;
  color: var(--color-muted);
  font-size: 0.75rem;
}

.avatar-preview img {
  width: 100%;
  height: 100%;
  flex: 0 0 auto;
  border: 1px solid var(--color-border);
  border-radius: 50%;
  object-fit: cover;
}

.avatar-preview span {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.error {
  margin-top: 1rem;
  padding: 0.75rem 0.85rem;
  border: 1px solid var(--color-danger-border);
  border-radius: var(--radius-md);
  color: var(--color-danger);
  background: var(--color-danger-bg);
  font-size: 0.85rem;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 1.25rem;
}

button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  min-height: 2.8rem;
  padding: 0.7rem 1rem;
  border-radius: var(--radius-md);
  color: var(--color-primary-foreground);
  background: var(--color-primary);
  font-size: 0.88rem;
  font-weight: 700;
}

button:hover:not(:disabled) {
  background: var(--color-primary-dark);
}

button:disabled {
  cursor: wait;
  opacity: 0.65;
}

@media (max-width: 520px) {
  .security-section {
    margin-top: 1.1rem;
    padding-top: 1rem;
  }

  .form-actions button {
    width: 100%;
  }
}

@media (prefers-reduced-motion: reduce) {
  .field-group input {
    transition: none;
  }
}
</style>
