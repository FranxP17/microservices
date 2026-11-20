import { defineStore } from "pinia";
import { ref } from "vue";

import { profileService } from "../services/profile.service";
import { useAuthStore } from "./auth.store";

export const useProfileStore = defineStore("users", () => {
  const auth = useAuthStore();
  const loading = ref(false);
  const error = ref("");

  function clearError() {
    error.value = "";
  }

  async function change(credentials) {
    loading.value = true;
    clearError();

    try {
      await profileService.change(credentials);

      const updatedFields = { ...credentials };
      delete updatedFields.password;
      auth.user = { ...auth.user, ...updatedFields };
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

  async function remove() {
    loading.value = true;
    clearError();

    try {
      await profileService.delete();
      auth.clearSession();
      return true;
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.message ||
        "No fue posible eliminar el perfil. Inténtalo de nuevo.";
      return false;
    } finally {
      loading.value = false;
    }
  }

  return {
    loading,
    error,
    clearError,
    change,
    remove,
  };
});
