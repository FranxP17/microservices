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
const roles = ["JOYENT", "CRITIC", "ADMIN"];
const statuses = ["ACTIVE", "INACTIVE", "BLOCKED"];
const name = ref("");
const email = ref("");
const tel = ref("");
const avatarUrl = ref("");
const role = ref("");
const status = ref("");

function normalizeOption(value, options) {
  if (typeof value === "number") return options[value] ?? "";

  const normalized = String(value ?? "").toUpperCase();
  if (/^\d+$/.test(normalized)) return options[Number(normalized)] ?? "";
  return options.includes(normalized) ? normalized : "";
}

watch(
  () => props.user,
  (user) => {
    name.value = user.name || user.displayName || "";
    email.value = user.email || "";
    tel.value = user.tel || "";
    avatarUrl.value = user.avatarUrl || "";
    role.value = normalizeOption(user.role, roles);
    status.value = normalizeOption(user.status, statuses);
  },
  { immediate: true },
);

function handleChange() {
  emit("update", {
    name: name.value.trim(),
    email: email.value.trim(),
    tel: tel.value.trim(),
    avatarUrl: avatarUrl.value.trim(),
    role: String(role.value).trim(),
    status: String(status.value).trim(),
  });
}
</script>

<template>
  <form
    class="update-form"
    :aria-busy="loading"
    @submit.prevent="handleChange"
  >
    <div class="form-grid">
      <div class="field-group">
        <label for="update-name">Nombre</label>
        <input
          id="update-name"
          v-model.trim="name"
          type="text"
          placeholder="Nombre completo"
          autocomplete="name"
          required
        />
      </div>

      <div class="field-group">
        <label for="update-email">Correo electrónico</label>
        <input
          id="update-email"
          v-model.trim="email"
          type="email"
          placeholder="correo@ejemplo.com"
          autocomplete="email"
          required
        />
      </div>

      <div class="field-group">
        <label for="update-tel">Teléfono</label>
        <input
          id="update-tel"
          v-model.trim="tel"
          type="tel"
          placeholder="Número de teléfono"
          autocomplete="tel"
          required
        />
      </div>

      <div class="field-group">
        <label for="update-avatar">URL del avatar</label>
        <input
          id="update-avatar"
          v-model.trim="avatarUrl"
          type="url"
          placeholder="https://ejemplo.com/avatar.jpg"
          required
        />
        <div v-if="avatarUrl" class="avatar-preview">
          <img :src="avatarUrl" alt="Vista previa del avatar" />
          <span>Vista previa</span>
        </div>
      </div>

      <div class="field-group">
        <label for="update-role">Rol</label>
        <select id="update-role" v-model="role" required>
          <option disabled value="">Selecciona un rol</option>
          <option v-for="option in roles" :key="option" :value="option">
            {{ option }}
          </option>
        </select>
      </div>

      <div class="field-group">
        <label for="update-status">Estado</label>
        <select id="update-status" v-model="status" required>
          <option disabled value="">Selecciona un estado</option>
          <option v-for="option in statuses" :key="option" :value="option">
            {{ option }}
          </option>
        </select>
      </div>
    </div>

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

.form-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 1rem;
}

.field-group {
  display: grid;
  align-content: start;
  gap: 0.45rem;
  min-width: 0;
}

label {
  color: var(--color-text);
  font-size: 0.82rem;
  font-weight: 700;
}

input,
select {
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

input::placeholder {
  color: var(--color-muted);
  opacity: 0.75;
}

input:focus-visible {
  border-color: var(--color-primary);
  outline: none;
  box-shadow: 0 0 0 3px var(--color-focus-ring);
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
  width: 2rem;
  height: 2rem;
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
  .form-grid {
    grid-template-columns: 1fr;
    gap: 0.85rem;
  }

  .form-actions button {
    width: 100%;
  }
}

@media (prefers-reduced-motion: reduce) {
  input,
  select {
    transition: none;
  }
}
</style>
