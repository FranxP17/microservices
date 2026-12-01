import api from './api'

export const authService = {

  async register(credentials) {
    const { data } = await api.post(
      '/auth/register',
      credentials
    )
    return data
  },

  async login(credentials) {
    const { data } = await api.post(
      '/auth/login',
      credentials
    )
    return data
  },

  async getSession() {
    const { data } = await api.get('/users/me')
    return data
  },

  async logout() {
    await api.post('/auth/logout')
  }

}