<template>
  <div class="auth-bg">
    <div class="auth-center">
      <Card class="auth-card">
        <template #title>
          <div class="title-center">
            <h2>{{ t('welcome') }}</h2>
            <p class="subtitle">{{ t('login_subtitle') }}</p>
          </div>
        </template>
        <template #content>
          <form @submit.prevent="handleLogin">
            <div class="form-group">
              <label for="username">{{ t('username') }}</label>
              <InputText 
                id="username" 
                v-model="username" 
                :placeholder="t('username_placeholder')" 
                class="w-full"
                :class="{ 'p-invalid': errors.username }"
                required
              />
              <small v-if="errors.username" class="p-error">{{ errors.username }}</small>
            </div>
            <div class="form-group">
              <label for="password">{{ t('password') }}</label>
              <Password
                id="password"
                v-model="password"
                :placeholder="t('password_placeholder')"
                :feedback="false"
                toggleMask
                inputClass="w-full"
                class="w-full"
                :class="{ 'p-invalid': errors.password }"
                required
              />
              <small v-if="errors.password" class="p-error">{{ errors.password }}</small>
            </div>
            <div v-if="loginError" class="error-message">
              <i class="pi pi-exclamation-triangle"></i>
              {{ loginError }}
            </div>
            <div class="button-wrapper">
              <Button 
                type="submit"
                :label="t('login')" 
                icon="pi pi-sign-in" 
                class="login-btn"
                :loading="loading"
                :disabled="loading"
              />
            </div>
          </form>
          <div class="auth-links">
            <p>{{ t('no_account') }}</p>
            <Button 
              :label="t('register')" 
              class="register-link-button"
              @click="goToRegister"
            />
          </div>
        </template>
      </Card>
    </div>
    <div class="lang-switcher-absolute">
      <LanguageSwitcher />
    </div>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useI18n } from 'vue-i18n'
import authService from '../services/authService'
import Card from 'primevue/card'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Button from 'primevue/button'
import LanguageSwitcher from '../components/LanguageSwitcher.vue'

export default {
  name: 'LoginView',
  components: {
    Card,
    InputText,
    Password,
    Button,
    LanguageSwitcher
  },
  setup() {
    const router = useRouter()
    const { t } = useI18n()
    const username = ref('')
    const password = ref('')
    const loading = ref(false)
    const loginError = ref('')
    const errors = ref({})

    onMounted(() => {
      document.title = t('login')
      authService.logout()
    })

    const validateForm = () => {
      errors.value = {}
      if (!username.value.trim()) {
        errors.value.username = t('username_required')
      }
      if (!password.value.trim()) {
        errors.value.password = t('password_required')
      }
      return Object.keys(errors.value).length === 0
    }

    const handleLogin = async () => {
      if (!validateForm()) return
      loading.value = true
      loginError.value = ''
      try {
        const result = await authService.login(username.value, password.value)
        if (result.success) {
          await router.push('/')
        } else {
          loginError.value = result.message
        }
      } catch (error) {
        console.error('Login error:', error)
        loginError.value = t('unexpected_error')
      } finally {
        loading.value = false
      }
    }

    const goToRegister = () => {
      router.push('/register')
    }

    return {
      username,
      password,
      loading,
      loginError,
      errors,
      handleLogin,
      goToRegister,
      t
    }
  }
}
</script>

<style scoped>
:global(html), :global(body), :global(#app) {
  height: 100%;
  width: 100%;
  min-height: 100vh;
  min-width: 100vw;
  margin: 0;
  padding: 0;
  overflow: auto !important;
  box-sizing: border-box;
}

.auth-bg {
  height: 100vh;
  width: 100vw;
  min-height: 100vh;
  min-width: 100vw;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  position: fixed;    
  left: 0;
  top: 0;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}


.auth-center {
  width: 100vw;
  height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
}

.auth-card {
  width: 100%;
  max-width: 450px;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2);
  border-radius: 1rem;
  overflow: hidden;
  position: relative;
}

.lang-switcher-absolute {
  position: absolute;
  right: 2rem;
  bottom: 1.5rem;
  z-index: 2;
}
.lang-switcher-absolute :deep(.lang-switcher button) {
  background: #ffffff;
  color: #5b7be6;
  border: 2px solid #5b7be6;
  margin-left: 0.4rem;
  font-weight: 600;
  padding: 0.35rem 0.9rem;
  border-radius: 7px;
  transition: all 0.2s;
}
.lang-switcher-absolute :deep(.lang-switcher button.active),
.lang-switcher-absolute :deep(.lang-switcher button:hover) {
  background: #5b7be6;
  color: #fff;
  border-color: #5b7be6;
}

.register-link-button {
  background: transparent;
  color: #5b7be6;
  font-weight: 600;
  border: none;
  padding: 0;
  font-size: 0.95rem;
}

.register-link-button:hover {
  text-decoration: underline;
  color: #3f51b5;
}

.title-center {
  text-align: center;
  margin-bottom: 1rem;
}
.title-center h2 {
  color: #2c3e50;
  margin-bottom: 0.5rem;
}
.subtitle {
  color: #7f8c8d;
  font-size: 0.9rem;
  margin: 0;
}
.form-group {
  margin-bottom: 1.5rem;
}
label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #2c3e50;
}
.error-message {
  background-color: #fee;
  color: #c62828;
  padding: 0.75rem;
  border-radius: 0.25rem;
  margin-bottom: 1rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.9rem;
}
.button-wrapper {
  margin-top: 1.5rem;
  display: flex;
  justify-content: center;
}
.login-btn {
  min-width: 130px;
  justify-content: center;
  display: flex;
}
.auth-links {
  text-align: center;
  margin-top: 1.5rem;
  padding-top: 1.5rem;
  border-top: 1px solid #eee;
}
.auth-links p {
  margin-bottom: 0.5rem;
  color: #7f8c8d;
  font-size: 0.9rem;
}
.p-error {
  color: #c62828;
  font-size: 0.875rem;
  margin-top: 0.25rem;
}

:deep(.p-inputtext) {
  width: 100%;
}
:deep(.p-password) {
  width: 100%;
}
:deep(.p-password input) {
  width: 100%;
}
:deep(.p-invalid) {
  border-color: #c62828;
}
@media (max-width: 480px) {
  .auth-bg,
  .auth-center {
    padding: 0;
    width: 100vw;
    height: 100vh;
    min-width: 100vw;
    min-height: 100vh;
  }
  .auth-card {
    max-width: 100%;
  }
  .lang-switcher-absolute {
    right: 1rem;
    bottom: 0.5rem;
  }
}
</style>
