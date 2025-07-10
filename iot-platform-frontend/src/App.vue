<template>
  <div class="app-container">
    <header v-if="isAuthenticated">
      <div class="header-content">
        <!-- Sol: Dil seçici -->
        <div class="header-left">
          <LanguageSwitcher class="lang-switcher" />
        </div>
        <!-- Orta: Menü -->
        <div class="header-center">
          <nav>
            <router-link to="/">{{ t('dashboard') }}</router-link>
            <router-link to="/historical">{{ t('historical') }}</router-link>
          </nav>
        </div>
        <!-- Sağ: Kullanıcı ve çıkış -->
        <div class="header-right">
          <span class="user-info">{{ t('welcome') }}, {{ user?.username }}</span>
          <Button 
            :label="t('logout')" 
            icon="pi pi-sign-out" 
            class="p-button-text p-button-sm"
            @click="handleLogout" 
          />
        </div>
      </div>
    </header>

    <main :class="{ 'main-authenticated': isAuthenticated, 'main-guest': !isAuthenticated }">
      <router-view />
    </main>

    <footer v-if="isAuthenticated">
      <p>&copy; 2025 IoT Platform</p>
    </footer>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import authService from './services/authService'
import Button from 'primevue/button'
import LanguageSwitcher from './components/LanguageSwitcher.vue'
import { useI18n } from 'vue-i18n'

export default {
  name: 'App',
  components: {
    Button,
    LanguageSwitcher
  },
  setup() {
    const router = useRouter()
    const isAuthenticated = ref(false)
    const user = ref(null)
    const { t } = useI18n()

    //giriş kontrol fonksiyonu
    const checkAuth = () => {
      isAuthenticated.value = authService.isAuthenticated()
      user.value = authService.getUser()
    }

    //çıkış işlemi
    const handleLogout = () => {
      authService.logout()
      isAuthenticated.value = false
      user.value = null
      router.push('/login')
    }

    //yönlendirmede oturum kontrolü
    router.afterEach(() => {
      checkAuth()
    })
    
    onMounted(() => {
      checkAuth()
    })

    return {
      isAuthenticated,
      user,
      handleLogout,
      t
    }
  }
}
</script>

<style>
html, body, #app {
  min-height: 100vh;
  height: auto;
  margin: 0;
  padding: 0;
  box-sizing: border-box;
  overflow: auto;   
}
body {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background-color: #f5f5f5;
}
.app-container {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  height: auto;
}

header {
  background-color: #2c3e50;
  color: white;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  position: relative;
  width: 100%;
  z-index: 10;
}

.header-content {
  display: flex;
  flex-direction: row;
  align-items: center;
  max-width: 1200px;
  margin: 0 auto;
  width: 100%;
  padding: 1rem 2rem;
}

.header-left {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: flex-start;
}
.header-center {
  flex: 2;
  display: flex;
  justify-content: center;
  align-items: center;
}
.header-center nav {
  display: flex;
  gap: 2rem;
}
.header-right {
  flex: 1.5;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 1rem;
}
nav a {
  color: white;
  text-decoration: none;
  font-weight: 500;
  padding: 0.5rem 1.3rem;
  border-radius: 0.25rem;
  transition: background-color 0.3s;
  font-size: 1.13rem;
}
nav a:hover,
nav a.router-link-active {
  background-color: rgba(255, 255, 255, 0.14);
}
.user-info {
  font-size: 0.95rem;
  color: #bdc3c7;
  margin-right: 0.8rem;
}

/* Main içerik */
.main-authenticated, .main-guest {
  flex: 1 1 auto;
  width: 100%;
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem 0;
  min-height: 0;
  overflow-y: visible;
}

footer {
  background-color: #2c3e50;
  color: white;
  text-align: center;
  padding: 1rem;
  margin-top: auto;
  width: 100%;
  position: relative;
}

.lang-switcher {
  margin-right: 1.5rem;
}

/*Mobil ve tablet için css tanımlamaları */
@media (max-width: 992px) {
  .header-content {
    flex-direction: column;
    gap: 0.9rem;
    padding: 1rem;
  }
  .header-center nav {
    gap: 1rem;
  }
  .header-center, .header-right, .header-left {
    justify-content: center;
    flex: 1;
    width: 100%;
  }
  .main-authenticated, .main-guest {
    padding: 1rem 0;
  }
  .lang-switcher {
    margin-right: 0;
    margin-bottom: 0.7rem;
  }
}
</style>
