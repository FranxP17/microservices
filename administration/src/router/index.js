import { createRouter, createWebHistory } from "vue-router";

import { useAuthStore } from "../stores/auth.store";

import AuthLayout from "../layouts/AuthLayout.vue";
import LoginView from "../features/auth/views/LoginView.vue";
import RegisterView from "../features/auth/views/RegisterView.vue";
import DashboardLayout from "../layouts/DashboardLayout.vue";
import DashboardView from "../features/dashboard/views/DashboardView.vue";
import ProfileView from "../features/profiles/views/ProfileView.vue";
import AdminView from "../features/admin/views/AdminView.vue";

const routes = [
  {
    path: "/login",
    component: AuthLayout,
    children: [
      {
        path: "",
        name: "login",
        component: LoginView,
        meta: { guestOnly: true },
      },
    ],
  },
  {
    path: "/register",
    component: AuthLayout,
    children: [
      {
        path: "",
        name: "register",
        component: RegisterView,
        meta: { guestOnly: true },
      },
    ],
  },
  {
    path: "/",
    component: DashboardLayout,
    meta: { requiresAuth: true },
    children: [
      {
        path: "",
        name: "dashboard",
        component: DashboardView,
      },
      {
        path: "profile",
        name: "profile",
        component: ProfileView,
      },
      {
        path: "admin",
        name: "admin",
        component: AdminView,
        meta: { requiresAdmin: true },
      }
    ],
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

router.beforeEach(async (to) => {
  const auth = useAuthStore();

  if (!auth.initialized) {
    try {
      await auth.getSession();
    } catch {
      return {
        name: "login",
        query: {
          ...(to.meta.requiresAuth ? { redirect: to.fullPath } : {}),
          sessionError: "1",
        },
      };
    }
  }

  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return { name: "login", query: { redirect: to.fullPath } };
  }

  if (to.meta.requiresAdmin && !auth.isAdmin) {
    return { name: "dashboard" };
  }

  if (to.meta.guestOnly && auth.isAuthenticated) {
    const redirect = to.query.redirect;
    return typeof redirect === "string" &&
      redirect.startsWith("/") &&
      !redirect.startsWith("//")
      ? redirect
      : { name: "dashboard" };
  }

  return true;
});

export default router;
