import api from "./api";

export const profileService = {
  async list() {
    const { data } = await api.get("/users");
    return data;
  },

  async change(credentials) {
    const { data } = await api.put("/users/me/credentials", credentials);
    return data;
  },

  async delete() {
    const { data } = await api.delete("/users/me");
    return data;
  },
};
