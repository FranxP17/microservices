<script setup>
import { computed, ref, watch } from "vue";
import { useRouter } from "vue-router";
import BaseModal from "../../../components/BaseModal.vue";
import ChangeForm from "../../../features/profiles/components/ChangeForm.vue";

import { useProfileStore } from "../../../stores/profile.store.js";

const props = defineProps({
  user: {
    type: Object,
    required: true,
  },
});

const profile = useProfileStore();
const router = useRouter();
const user = computed(() => props.user);

const activeDialog = ref(null);
const roles = ["JOYENT", "CRITIC", "ADMIN"];
const statuses = ["ACTIVE", "INACTIVE", "BLOCKED"];

const role = ref("");
const status = ref("");
const iconStatus = ref('');

async function updateProfile(credentials) {
  if (await profile.change(credentials)) {
    closeDialog();
  }
}

async function deleteProfile() {
  if (await profile.remove()) {
    closeDialog();
    await router.replace({ name: "login" });
  }
}

function openDialog(dialog) {
  profile.clearError();
  activeDialog.value = dialog;
}

function closeDialog() {
  activeDialog.value = null;
}

function enumName(value, options) {
  if (typeof value === "number") return options[value] ?? "";
  const normalized = String(value ?? "").toUpperCase();
  if (/^\d+$/.test(normalized)) return options[Number(normalized)] ?? "";
  return options.includes(normalized) ? normalized : "";
}

watch(
  () => user.value.role,
  () => {
    switch (enumName(user.value.role, roles)) {
      case "JOYENT":
        role.value = "OYENTE";
        break;
      case "CRITIC":
        role.value = "CRITICO";
        break;
      case "ADMIN":
        role.value = "ADMINISTRADOR";
        break;
      default:
        role.value = "";
    }
  },
  { immediate: true }
);

watch(
  () => user.value.status,
  () => {
    switch (enumName(user.value.status, statuses)) {
      case "ACTIVE":
        status.value = "ACTIVO";
        iconStatus.value = "fa-circle-check";
        break;
      case "INACTIVE":
        status.value = "INACTIVO";
        iconStatus.value = "fa-circle-minus";
        break;
      case "BLOCKED":
        status.value = "BLOQUEADO";
        iconStatus.value = "fa-circle-xmark";
        break;
      default:
        status.value = "";
        iconStatus.value = "";
    }
  },
  { immediate: true }
);
</script>

<template>
  <article class="profile-card">
    <div class="profile-heading">
      <img
        :src="user.avatarUrl"
        :alt="user.name || user.displayName || user.email || 'Avatar'"
        v-if="user.avatarUrl"
      />
      <span class="avatar" aria-hidden="true" v-else>
        {{
          (user.name || user.displayName || user.email || "?")
            .charAt(0)
            .toUpperCase()
        }}
      </span>
      <div>
        <h2>{{ user.name || user.displayName || "Usuario" }}</h2>
        <p>Información de tu cuenta</p>
      </div>
      <div class="action-profile">
        <button type="button" title="Editar perfil" @click="openDialog('edit')">
          <i class="fa-solid fa-edit"></i>Editar
        </button>
        <button
          type="button"
          title="Eliminar perfil"
          @click="openDialog('delete')"
        >
          <i class="fa-solid fa-remove"></i>Eliminar
        </button>
      </div>
    </div>

    <dl class="profile-details info1">
      <div>
        <dt><i class="fas fa-envelope"></i> Correo electrónico</dt>
        <dd>{{ user.email || "No especificado" }}</dd>
      </div>
      <div>
        <dt><i class="fas fa-user-tag"></i> Rol</dt>
        <dd>{{ role || "No especificado" }}</dd>
      </div>
    </dl>
    <dl class="profile-details info2">
      <div>
        <dt><i class="fas fa-phone"></i> Telefono</dt>
        <dd>{{ user.tel || "No especificado" }}</dd>
      </div>
      <div>
        <dt><i :class="['fas', iconStatus]"></i> Estado</dt>
        <dd>{{ status || "No especificado" }}</dd>
      </div>
    </dl>
  </article>

  <BaseModal
    :model-value="activeDialog !== null"
    labelledby="profile-dialog-title"
    :loading="profile.loading"
    @update:model-value="closeDialog"
  >
    <template #default="{ close }">
      <section v-if="activeDialog === 'edit'" class="profile-dialog">
        <button
          class="profile-dialog-close"
          type="button"
          aria-label="Cerrar diálogo"
          @click="close"
        >
          <i class="fa-solid fa-xmark" aria-hidden="true"></i>
        </button>
        <header class="dialog-header">
          <span class="dialog-icon edit-icon" aria-hidden="true">
            <i class="fa-solid fa-user-pen"></i>
          </span>
          <div>
            <p class="dialog-eyebrow">INFORMACIÓN PERSONAL</p>
            <h2 id="profile-dialog-title">Editar perfil</h2>
            <p class="dialog-description">
              Actualiza los datos asociados a tu cuenta.
            </p>
          </div>
        </header>
        <ChangeForm
          :user="user"
          :loading="profile.loading"
          :error="profile.error"
          @update="updateProfile"
        />
      </section>
      <section
        v-else-if="activeDialog === 'delete'"
        class="profile-dialog delete-dialog"
      >
        <button
          class="profile-dialog-close"
          type="button"
          aria-label="Cerrar diálogo"
          @click="close"
        >
          <i class="fa-solid fa-xmark" aria-hidden="true"></i>
        </button>
        <div class="delete-content">
          <div class="content-info">
            <span class="dialog-icon delete-icon" aria-hidden="true">
              <i class="fa-solid fa-trash-can"></i>
            </span>
            <div class="content-confirm">
              <p class="dialog-eyebrow">ACCIÓN PERMANENTE</p>
              <h2 id="profile-dialog-title">¿Eliminar tu perfil?</h2>
            </div>
          </div>
          <p class="dialog-description">
            Esta acción eliminará tu perfil y no se podrá deshacer. ¿Quieres
            continuar?
          </p>
        </div>
        <div class="dialog-actions">
          <p v-if="profile.error" class="error" role="alert">
            {{ profile.error }}
          </p>
          <button type="button" class="cancel-button" @click="close">
            Cancelar
          </button>
          <button
            type="button"
            class="delete-profile"
            :disabled="profile.loading"
            @click="deleteProfile"
          >
            <span v-if="profile.loading">Eliminando...</span>
            <template v-else>
              <i class="fa-solid fa-trash-can" aria-hidden="true"></i>
              Eliminar perfil
            </template>
          </button>
        </div>
      </section>
    </template>
  </BaseModal>
</template>

<style scoped>
.profile-card {
  overflow: hidden;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  background: var(--color-surface);
  box-shadow: var(--shadow-card);
}

.profile-heading {
  display: flex;
  align-items: center;
  gap: 1rem;
  position: relative;
  padding: 1.5rem;
  border-bottom: 1px solid var(--color-border);
}

.profile-heading > img {
  object-fit: cover;
  width: 3.25rem;
  height: 3.25rem;
  border-radius: 50%;
}

.avatar {
  display: grid;
  flex: 0 0 auto;
  width: 3.25rem;
  height: 3.25rem;
  place-items: center;
  border-radius: 50%;
  color: var(--color-primary-foreground);
  background: var(--color-primary);
  font-size: 1.25rem;
  font-weight: 700;
}

h2 {
  margin: 0 0 0.25rem;
  color: var(--color-text);
  font-size: 1.1rem;
  font-weight: 700;
}

.action-profile {
  display: flex;
  flex-direction: row;
  gap: 1em;
  position: absolute;
  right: 1rem;
}

.action-profile > button {
  padding: 0.5rem;
  outline: none;
  color: #fff;
  opacity: 80%;
  transition: cubic-bezier(0.19, 1, 0.22, 1) 0.2s all;
  border-radius: 10px;
}

.action-profile > button:hover {
  opacity: 100%;
}

.action-profile > button:active {
  color: #fbfbfb79;
}

.action-profile > button:nth-child(1) {
  background-color: rgb(119, 197, 41);
}

.action-profile > button:nth-child(2) {
  background-color: rgb(197, 41, 41);
}

.profile-heading p,
dt {
  color: var(--color-muted);
  font-size: 0.85rem;
}

.profile-details {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 1.5rem;
}

.profile-details.info1 {
  padding: 1rem 1.5rem .5rem 1.5rem;
}

.profile-details.info2 {
  padding: 1rem 1.5rem;
}

.profile-dialog {
  position: relative;
  padding: 2rem;
}

.dialog-header {
  display: flex;
  align-items: flex-start;
  gap: 1rem;
  padding-right: 2rem;
  margin-bottom: 1.5rem;
}

.content-info {
  display: flex;
  gap: 1rem;
}

.content-confirm {
  margin: auto 0;
}

.dialog-header h2,
.delete-content h2 {
  margin: 0.25rem 0 0.4rem;
  color: var(--color-text);
  font-size: 1.35rem;
  letter-spacing: -0.03em;
}

.dialog-eyebrow {
  margin: 0;
  color: var(--color-primary);
  font-size: 0.68rem;
  font-weight: 800;
  letter-spacing: 0.1em;
}

.dialog-description {
  margin: 0;
  color: var(--color-muted);
  font-size: 0.9rem;
  line-height: 1.55;
}

.dialog-icon {
  display: grid;
  flex: 0 0 auto;
  width: 2.8rem;
  height: 2.8rem;
  place-items: center;
  border-radius: 0.85rem;
  font-size: 1.1rem;
}

.edit-icon {
  color: var(--color-primary);
  background: var(--color-primary-container);
}

.profile-dialog-close {
  display: grid;
  position: absolute;
  top: 1rem;
  right: 1rem;
  z-index: 1;
  width: 2rem;
  height: 2rem;
  place-items: center;
  border: 1px solid var(--color-border);
  border-radius: 50%;
  color: var(--color-muted);
  background: var(--color-surface);
  cursor: pointer;
}

.profile-dialog-close:hover {
  color: var(--color-text);
  background: var(--color-hover);
}

:deep(.auth-card) {
  width: 100%;
  gap: 0.55rem;
  padding: 0;
  border: 0;
  border-radius: 0;
  box-shadow: none;
}

:deep(.auth-card label) {
  margin-top: 0.45rem;
  font-size: 0.82rem;
}

:deep(.auth-card input) {
  padding: 0.75rem 0.85rem;
  border-radius: var(--radius-md);
  transition:
    border-color 150ms ease,
    box-shadow 150ms ease;
}

:deep(.auth-card input:focus) {
  border-color: var(--color-primary);
  outline: none;
  box-shadow: 0 0 0 3px var(--color-focus-ring);
}

:deep(.auth-card button) {
  margin-top: 0.8rem;
  border-radius: var(--radius-md);
  cursor: pointer;
}

.delete-dialog {
  padding: 2.25rem;
}

.delete-content {
  text-align: left;
}

.delete-icon {
  width: 3.5rem;
  height: 3.5rem;
  margin: 1.25rem 0;
  border: 1px solid var(--color-danger-border);
  border-radius: 1rem;
  color: var(--color-danger);
  background: var(--color-danger-bg);
  font-size: 1.35rem;
}

.delete-content .dialog-eyebrow {
  color: var(--color-danger);
}

.delete-content h2 {
  margin-top: 0.45rem;
}

.dialog-actions {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 0.75rem;
  margin-top: 1.75rem;
}

.dialog-actions button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  min-height: 2.7rem;
  padding: 0.65rem 1rem;
  border: 1px solid transparent;
  border-radius: var(--radius-md);
  font-weight: 700;
  cursor: pointer;
}

.cancel-button {
  border-color: var(--color-border) !important;
  color: var(--color-text);
  background: var(--color-surface);
}

.cancel-button:hover {
  background: var(--color-hover);
}

.delete-profile {
  color: #fff;
  background: var(--color-danger);
}

.delete-profile:hover {
  filter: brightness(0.92);
}

.delete-profile:disabled {
  cursor: wait;
  opacity: 0.65;
}

.error {
  margin-right: auto;
  color: var(--color-danger);
  font-size: 0.85rem;
}

dt {
  margin-bottom: 0.4rem;
}

dd {
  overflow-wrap: anywhere;
  color: var(--color-text);
  font-weight: 600;
}

@media (max-width: 520px) {
  .profile-details {
    grid-template-columns: 1fr;
    gap: 1rem;
  }

  .profile-dialog,
  .delete-dialog {
    padding: 1.5rem;
  }

  .dialog-header {
    gap: 0.75rem;
  }

  .dialog-icon {
    width: 2.5rem;
    height: 2.5rem;
  }

  .dialog-actions {
    flex-direction: column-reverse;
  }

  .dialog-actions button {
    width: 100%;
  }
}
</style>
