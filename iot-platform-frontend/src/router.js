import { createRouter, createWebHistory } from 'vue-router'
import authService from './services/authService'

import LoginView from './views/LoginView.vue'
import RegisterView from './views/RegisterView.vue'
import DashboardView from './views/DashboardView.vue'
import HistoricalView from './views/HistoricalView.vue'

const routes = [
  {
    path: '/login',
    name: 'login',
    component: LoginView,
    meta: { requiresGuest: true }
  },
  {
    path: '/register',
    name: 'register',
    component: RegisterView,
    meta: { requiresGuest: true }
  },
  {
    path: '/',
    name: 'dashboard',
    component: DashboardView,
    meta: { requiresAuth: true }
  },
  {
    path: '/historical',
    name: 'historical',
    component: HistoricalView,
    meta: { requiresAuth: true }
  },
  // Redirect any unknown routes to login
  {
    path: '/:pathMatch(.*)*',
    redirect: '/login'
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// erişim
router.beforeEach((to, from, next) => {
  const isAuthenticated = authService.isAuthenticated()

  // giriş yapılmamışsa logine yönlendir
  if (to.meta.requiresAuth && !isAuthenticated) {
    next('/login')
    return
  }

  // giriş yapamamışssa logine erişemesin
  if (to.meta.requiresGuest && isAuthenticated) {
    next('/')
    return
  }

  // diğer durumlarda devam et
  next()
})

export default router