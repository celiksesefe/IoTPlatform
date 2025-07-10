import axios from 'axios'

const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7183/api'

class AuthService {
  constructor() {
    this.token = localStorage.getItem('auth_token')
    this.user = this.token ? JSON.parse(localStorage.getItem('user_data') || '{}') : null
    //kullanıcı bilgileri alınır
    this.setupAxiosInterceptors()
  }

  //istek başlığına token eklenir
  setupAxiosInterceptors() {
    axios.interceptors.request.use(
      (config) => {
        if (this.token && config.url?.startsWith(API_URL)) {
          config.headers.Authorization = `Bearer ${this.token}`
        }
        return config
      },
      (error) => {
        return Promise.reject(error)
      }
    )

    //response olamazsa 401 yetkilendirme hatası
    axios.interceptors.response.use(
      (response) => response,
      (error) => {
        console.error('[RESPONSE ERROR]', error) // hata olursa loglanır
        if (error.response?.status === 401) {
          this.logout()                         // token temizlenir
          window.location.href = '/login'       // logine yönlendirilir
        }
        return Promise.reject(error)
      }
    )
  }

  async login(username, password) {
    try {
      //sunucuya POST isteği gönderilir
      const response = await axios.post(`${API_URL}/auth/login`, {
        username,
        password
      })

      // response'dan veri alınır
      const { token, username: user, email, role, expiration } = response.data
      
      // bilgiler bellekte tutulur
      this.token = token
      this.user = { username: user, email, role }
      
      // bilgiler localStoragede tutulur
      localStorage.setItem('auth_token', token)
      localStorage.setItem('user_data', JSON.stringify(this.user))
      localStorage.setItem('token_expiration', expiration)

      return {
        success: true,
        user: this.user,
        token: this.token
      }
    } catch (error) {
      console.error('Login error:', error)
      return {
        success: false,
        message: error.response?.data?.message || 'Giriş başarısız'
      }
    }
  }

  async register(username, email, password) {
    try {
      //sunucuya POST isteği atılır
      const response = await axios.post(`${API_URL}/auth/register`, {
        username,
        email,
        password
      })

      return {
        success: true,
        message: response.data.message || 'Kayıt başarılı'
      }
    } catch (error) {
      console.error('Registration error:', error)
      return {
        success: false,
        message: error.response?.data?.message || 'Kayıt başarısız'
      }
    }
  }

  logout() {
    this.token = null
    this.user = null
    localStorage.removeItem('auth_token')
    localStorage.removeItem('user_data')
    localStorage.removeItem('token_expiration')
  }

  isAuthenticated() {
    //token yoksa giriş yapılmamıştır
    if (!this.token) return false

    const expiration = localStorage.getItem('token_expiration')
    if (expiration && new Date() > new Date(expiration)) { // token süresi aşılmışsa çıkışa yönlendirilir
      this.logout()
      return false
    }

    return true
  }

  //oturum açılmış üye bilgileri
  getUser() {
    return this.user
  }

  //jwt token verir
  getToken() {
    return this.token
  }

  //admin rolleri kullanılması durumunda(api tarafında da güncelleme gerekir)
  hasRole(role) {
    return this.user?.role === role
  }

  isAdmin() {
    return this.hasRole('Administrator')
  }
}

const authService = new AuthService()
export default authService