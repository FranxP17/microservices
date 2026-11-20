<script setup>
import { ref, computed, onMounted, watch } from "vue";
import { useRouter } from "vue-router";
import { storeToRefs } from "pinia";

import BaseModal from "../../../components/BaseModal.vue";
import UpdateFrom from "../components/UpdateForm.vue";
import { useAdminStore } from "../../../stores/admin.store";

const adminStore = useAdminStore();
const { users, loading, error } = storeToRefs(adminStore);
const { loadUsers } = adminStore;
const router = useRouter();

onMounted(loadUsers);

function initialUsername(user) {
  const name = user.name || user.displayName || user.email || "?";
  return name.charAt(0).toUpperCase() || "Sin nombre";
}

const roles = ["JOYENT", "CRITIC", "ADMIN"];
const statuses = ["ACTIVE", "INACTIVE", "BLOCKED"];

const activeDialog = ref(null);
const selectedUser = ref(null);

const userRows = computed(() => {
  if (Array.isArray(users.value)) return users.value;
  return Array.isArray(users.value?.data) ? users.value.data : [];
});

function enumName(value, options) {
  if (typeof value === "number") return options[value] ?? "";
  const normalized = String(value ?? "").toUpperCase();
  if (/^\d+$/.test(normalized)) return options[Number(normalized)] ?? "";
  return options.includes(normalized) ? normalized : "";
}

async function updateProfile(credentials) {
  const user = selectedUser.value;
  if (!user) return;

  const profile = {
    name: credentials.name,
    email: credentials.email,
    tel: credentials.tel,
    avatarUrl: credentials.avatarUrl,
  };
  const profileChanged =
    profile.name !== (user.name || user.displayName || "") ||
    profile.email !== (user.email || "") ||
    profile.tel !== (user.tel || "") ||
    profile.avatarUrl !== (user.avatarUrl || "");

  if (profileChanged && !(await adminStore.change(user.id, profile))) return;

  if (
    enumName(user.role, roles) !== credentials.role &&
    !(await adminStore.changeRol(user.id, { role: credentials.role }))
  ) {
    return;
  }

  if (
    enumName(user.status, statuses) !== credentials.status &&
    !(await adminStore.changeStatus(user.id, { status: credentials.status }))
  ) {
    return;
  }

  closeDialog();
}

async function deleteProfile() {
  if (selectedUser.value && (await adminStore.remove(selectedUser.value.id))) {
    closeDialog();
  }
}

function openDialog(dialog, user) {
  adminStore.clearError();
  selectedUser.value = user;
  activeDialog.value = dialog;
}

function closeDialog() {
  activeDialog.value = null;
  selectedUser.value = null;
}

watch(
  () => adminStore.users?.role,
  (newRole, oldRole) => {
    if (newRole !== oldRole) {
      router.push({ name: "dashboard" });
    }
  },
);
</script>

<template>
  <p class="eyebrow">Panel de Control</p>
  <h1>Credenciales.</h1>
  <p class="intro">Consulta la información asociada a los usuarios.</p>

  <div class="table-container">
    <table>
      <thead>
        <tr>
          <th>Avatar</th>
          <th>Nombre</th>
          <th>Correo</th>
          <th>Telefono</th>
          <th>Rol</th>
          <th>Estado</th>
          <th>Acciones</th>
        </tr>
      </thead>

      <tbody>
        <tr v-if="loading">
          <td colspan="7" class="empty-state">Cargando usuarios...</td>
        </tr>
        <tr v-else-if="userRows.length === 0 && !loading && !error">
          <td colspan="7" class="empty-state">No hay usuarios.</td>
        </tr>
        <tr v-for="user in userRows" :key="user.id">
          <td>
            <span class="user-avatar" aria-hidden="true">
              <img v-if="user.avatarUrl" :src="user.avatarUrl" alt="" />
              <span v-else class="user-initial">{{
                initialUsername(user)
              }}</span>
            </span>
          </td>
          <td>{{ user.displayName || user.name || "Sin nombre" }}</td>
          <td>{{ user.email }}</td>
          <td>{{ user.tel || "Nulo" }}</td>
          <td>{{ enumName(user.role, roles) || "No especificado" }}</td>
          <td>{{ enumName(user.status, statuses) || "No especificado" }}</td>
          <td>
            <div class="action-profile">
              <button
                type="button"
                title="Editar perfil"
                @click="openDialog('edit', user)"
              >
                <i class="fa-solid fa-edit"></i>Editar
              </button>
              <button
                type="button"
                title="Eliminar perfil"
                @click="openDialog('delete', user)"
              >
                <i class="fa-solid fa-remove"></i>Eliminar
              </button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <BaseModal
    :model-value="activeDialog !== null"
    labelledby="profile-dialog-title"
    :loading="loading"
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
              Actualiza los datos asociados a
              {{
                selectedUser?.displayName ||
                selectedUser?.name ||
                selectedUser?.email
              }}.
            </p>
          </div>
        </header>
        <UpdateFrom
          :user="selectedUser"
          :loading="loading"
          :error="error"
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
              <h2 id="profile-dialog-title">¿Eliminar este usuario?</h2>
            </div>
          </div>
          <p class="dialog-description">
            Se eliminará el perfil de
            {{
              selectedUser?.displayName ||
              selectedUser?.name ||
              selectedUser?.email
            }}. Esta acción no se podrá deshacer. ¿Quieres continuar?
          </p>
        </div>
        <div class="dialog-actions">
          <p v-if="error" class="error" role="alert">
            {{ error }}
          </p>
          <button type="button" class="cancel-button" @click="close">
            Cancelar
          </button>
          <button
            type="button"
            class="delete-profile"
            :disabled="loading"
            @click="deleteProfile"
          >
            <span v-if="loading">Eliminando...</span>
            <template v-else>
              <i class="fa-solid fa-trash-can" aria-hidden="true"></i>
              Eliminar perfil
            </template>
          </button>
        </div>
      </section>
    </template>
  </BaseModal>
  <div v-if="error && activeDialog === null" class="pagination-controls">
    <p v-if="error" class="error-message" role="alert">
      {{ error }}
    </p>
  </div>
</template>

<style scoped>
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

.table-container {
  margin-top: 1rem;
}

.update-message {
  margin-bottom: 16px;
  padding: 12px 14px;
  border: 1px solid var(--color-success-border);
  border-radius: var(--radius-md);
  background: var(--color-success-bg);
  color: var(--color-success);
  font-size: 13px;
}

.action-profile {
  display: flex;
  flex-direction: row;
  gap: 1em;
  position: relative;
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
  padding: 1rem 1.5rem 0.5rem 1.5rem;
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

.edit-form {
  display: flex;
  flex-direction: column;
  gap: 0;
  padding: 0;
}

.edit-header,
.edit-actions {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.edit-header h2 {
  font-size: 20px;
  line-height: 1.3;
}

.edit-header {
  position: sticky;
  top: 0;
  z-index: 1;
  padding: 20px 24px;
  border-bottom: 1px solid var(--color-border);
  background: var(--color-surface);
}

.edit-header .page-kicker {
  margin-bottom: 5px;
}

.modal-close {
  width: 34px;
  min-width: 34px;
  min-height: 34px;
  padding: 0;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
}

.edit-fields {
  display: grid;
  gap: 14px;
  padding: 20px 24px;
}

.edit-fields :deep(.base-input),
.form-group select {
  height: 42px;
}

.form-group {
  display: grid;
  gap: 7px;
  color: var(--color-text);
  font-size: 13px;
  font-weight: 600;
}

.form-group select {
  width: 100%;
  height: 46px;
  padding: 0 13px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  background: var(--color-surface);
  color: var(--color-text);
}

.form-group select:disabled {
  background: var(--color-disabled);
  cursor: not-allowed;
}

.error-message {
  padding: 12px;
  border: 1px solid var(--color-danger-border);
  border-radius: var(--radius-md);
  background: var(--color-danger-bg);
  color: var(--color-danger);
  font-size: 13px;
}

.edit-form > .error-message {
  margin: 16px 24px 0;
}

.delete-copy {
  margin: 0;
  padding: 22px 24px;
  color: var(--color-muted);
  font-size: 14px;
  line-height: 1.6;
}

.delete-copy strong {
  color: var(--color-text);
}

.delete-copy + .error-message {
  margin: 0 24px 16px;
}

.edit-actions {
  justify-content: flex-end;
  position: sticky;
  bottom: 0;
  padding: 14px 24px;
  border-top: 1px solid var(--color-border);
  background: var(--color-hover);
}

.users-page {
  width: 100%;
  max-width: 1440px;
  margin: 0 auto;
}

.page-heading {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  gap: 20px;
  margin-bottom: 24px;
}

.page-kicker {
  display: block;
  margin-bottom: 7px;
  color: var(--color-primary);
  font-size: 11px;
  font-weight: 700;
  text-transform: uppercase;
}

.page-actions {
  display: flex;
  align-items: center;
  gap: 10px;
}

.page-heading h1 {
  margin-bottom: 6px;
  font-size: 26px;
  line-height: 1.2;
}

.page-heading p {
  color: var(--color-muted);
  font-size: 14px;
}

.record-count {
  flex: 0 0 auto;
  padding: 7px 10px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  background: var(--color-surface);
  color: var(--color-muted);
  font-size: 12px;
}

.users-card {
  background: var(--color-surface);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  overflow: hidden;
}

.realtime-note {
  padding: 8px 18px;
  border-bottom: 1px solid var(--color-border);
  color: var(--color-muted);
  font-size: 11px;
}

.connection-status {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  color: var(--color-muted);
  font-size: 11px;
}

.connection-status i {
  color: var(--color-muted);
  font-size: 7px;
}

.connection-status.online,
.connection-status.online i {
  color: var(--color-success);
}

.pagination-controls {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-wrap: wrap;
  gap: 12px;
  padding: 16px 20px;
  border-top: 1px solid var(--color-border);
}

.table-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  padding: 18px 20px;
  border-bottom: 1px solid var(--color-border);
}

.table-heading h2 {
  font-size: 14px;
  font-weight: 650;
}

.table-heading p {
  margin-top: 4px;
  color: var(--color-muted);
  font-size: 12px;
}

.search-control {
  width: min(100%, 340px);
}

.search-control input {
  width: 100%;
  height: 40px;
  padding: 0 12px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  background: var(--color-surface);
  color: var(--color-text);
}

.table-container {
  overflow-x: auto;
  overscroll-behavior-x: contain;
}

table {
  width: 100%;
  min-width: 720px;
  border-collapse: collapse;
  text-align: left;
  white-space: nowrap;
}

th,
td {
  padding: 14px 18px;
  border-top: 1px solid var(--color-border);
  font-size: 13px;
}

th {
  color: var(--color-muted);
  font-weight: 600;
  background: var(--color-table-head);
}

td > button {
  margin: 0 0.5rem 0 0;
}

tbody tr:not(:has(.empty-state)):hover {
  background: var(--color-hover);
}

.user-avatar {
  display: grid;
  width: 36px;
  height: 36px;
  place-items: center;
  overflow: hidden;
  border-radius: var(--radius-lg);
  background: var(--color-primary);
  color: var(--color-primary-foreground);
  font-size: 13px;
  font-weight: 700;
}

.user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.status {
  display: inline-flex;
  align-items: center;
  min-height: 24px;
  padding: 3px 8px;
  border-radius: var(--radius-sm);
  background: var(--color-hover);
  color: var(--color-muted);
  font-size: 11px;
}

.active {
  background: var(--color-success-bg);
  color: var(--color-success);
}

.inactive {
  background: var(--color-danger-bg);
  color: var(--color-danger);
}

.empty-state {
  text-align: center;
  color: var(--color-muted);
  padding: 34px 20px;
}

.empty-state button {
  margin-left: 10px;
  padding: 7px 10px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  background: var(--color-surface);
  color: var(--color-primary);
  font-weight: 600;
}

.visually-hidden {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}

@media (max-width: 560px) {
  .edit-header,
  .edit-fields {
    padding-right: 18px;
    padding-left: 18px;
  }

  .edit-actions {
    padding: 12px 18px;
  }

  .delete-copy {
    padding: 20px 18px;
  }

  .edit-form > .error-message {
    margin-right: 18px;
    margin-left: 18px;
  }

  .page-heading {
    align-items: center;
  }

  .page-heading h1 {
    font-size: 23px;
  }

  .table-toolbar {
    align-items: stretch;
    flex-direction: column;
    gap: 14px;
    padding: 16px;
  }

  .search-control {
    width: 100%;
  }

  .edit-form {
    padding: 20px;
  }

  .edit-actions {
    align-items: stretch;
    flex-direction: column-reverse;
  }
}
</style>
