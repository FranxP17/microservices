import { defineStore } from "pinia";
import { ref } from "vue";

import { adminService } from "../services/admin.service";
import { useAuthStore } from "./auth.store";

export const useAdminStore = defineStore("admin", () => {
  const auth = useAuthStore();
  const users = ref([]);
  const loading = ref(false);
  const error = ref("");

  function updateListedUser(id, changes) {
    const matchesId = (user) => String(user.id) === String(id);

    if (Array.isArray(users.value)) {
      users.value = users.value.map((user) =>
        matchesId(user) ? { ...user, ...changes } : user,
      );
    } else if (Array.isArray(users.value?.data)) {
      users.value = {
        ...users.value,
        data: users.value.data.map((user) =>
          matchesId(user) ? { ...user, ...changes } : user,
        ),
      };
    }

    if (auth.user && matchesId(auth.user)) {
      auth.user = { ...auth.user, ...changes };
    }
  }

  function clearError() {
    error.value = "";
  }

  async function loadUsers() {
    loading.value = true;
    clearError();

    try {
      users.value = await adminService.listUsers();
      return true;
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.message ||
        "No fue posible cargar la lista de usuarios.";
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function create(credentials) {
    loading.value = true;
    clearError();

    try {
      await adminService.createProfile(credentials);
      return true;
    } catch (err) {
      error.value = err.message;
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function change(id, credentials) {
    loading.value = true;
    clearError();

    try {
      await adminService.updateProfile(id, credentials);
      const updatedFields = { ...credentials };
      updateListedUser(id, updatedFields);
      return true;
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.message ||
        "No fue posible actualizar el perfil. Inténtalo de nuevo.";
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function changeRol(id, credentials) {
    loading.value = true;
    clearError();

    try {
      await adminService.changeRol(id, credentials);
      const updateRol = { ...credentials };
      updateListedUser(id, updateRol);
      return true;
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.message ||
        "No fue posible actualizar el rol. Inténtalo de nuevo.";
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function changeStatus(id, credentials) {
    loading.value = true;
    clearError();

    try {
      await adminService.changeStatus(id, credentials);
      const updateStatus = { ...credentials };
      updateListedUser(id, updateStatus);
      return true;
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.message ||
        "No fue posible actualizar el estado. Inténtalo de nuevo.";
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function remove(id) {
    loading.value = true;
    clearError();

    try {
      await adminService.deleteProfile(id);
      const matchesId = (user) => String(user.id) === String(id);

      if (Array.isArray(users.value)) {
        users.value = users.value.filter((user) => !matchesId(user));
      } else if (Array.isArray(users.value?.data)) {
        users.value = {
          ...users.value,
          data: users.value.data.filter((user) => !matchesId(user)),
        };
      }

      return true;
    } catch (err) {
      error.value = err.message;
      return false;
    } finally {
      loading.value = false;
    }
  }

  return {
    users,
    loading,
    error,
    clearError,
    loadUsers,
    create,
    change,
    changeRol,
    changeStatus,
    remove,
  };
});
