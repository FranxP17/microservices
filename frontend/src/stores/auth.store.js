import { defineStore } from "pinia";
import { ref } from "vue";
import { authService } from "../services/auth.service";

export const useAuthStore = defineStore("auth", () => {
  const user = ref(null);
  const isAdmin = ref(null);
  const isAuthenticated = ref(false);
  const loading = ref(false);
  const initialized = ref(false);

  async function register(credentials) {
    loading.value = true;
    try {
      await authService.register(credentials);
      return true;
    } finally {
      loading.value = false;
    }
  }

  async function login(credentials) {
    loading.value = true;

    try {
      await authService.login(credentials);

      const session = await getSession();
      if (!session) {
        throw new Error("La sesión no se inició correctamente.");
      }

      return true;
    } finally {
      loading.value = false;
    }
  }

  async function getSession() {
    loading.value = true;

    try {
      const data = await authService.getSession();

      user.value = data;
      isAuthenticated.value = true;
      isAdmin.value = data.role === "ADMIN";

      return data;
    } catch (error) {
      user.value = null;
      isAuthenticated.value = false;
      isAdmin.value = false;

      if (error.response?.status === 401) {
        return null;
      }

      throw error;
    } finally {
      initialized.value = true;
      loading.value = false;
    }
  }

  async function logout() {
    loading.value = true;

    try {
      await authService.logout();
      clearSession();
    } finally {
      loading.value = false;
    }
  }

  function clearSession() {
    user.value = null;
    isAdmin.value = false;
    isAuthenticated.value = false;
    initialized.value = true;
  }

  return {
    user,
    isAdmin,
    isAuthenticated,
    loading,
    initialized,
    login,
    register,
    getSession,
    logout,
    clearSession,
  };
});
