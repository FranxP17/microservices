import api from "./api";

export const adminService = {
  async listUsers() {
    const { data } = await api.get("admin/users");
    return data;
  },

  async updateProfile(id, credentials) {
    const { data } = await api.put(`admin/users/${id}`, credentials);
    return data;
  },

  async countsProfile() {
    const { data } = await api.get("admin/counts/users");
    return data;
  },

  async createProfile(credentials) {
    const { data } = await api.post("admin/users", credentials);
    return data;
  },

  async deleteProfile(id) {
    const { data } = await api.delete(`admin/users/${id}`);
    return data;
  },

  async changeRol(id, credentials) {
    const { data } = await api.patch(`admin/users/${id}/rol`, credentials);
    return data;
  },

  async changeStatus(id, credentials) {
    const { data } = await api.patch(`admin/users/${id}/status`, credentials);
    return data;
  },
};
