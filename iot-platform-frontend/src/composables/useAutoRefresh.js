import { ref, onUnmounted } from 'vue'

//30 saniyede bir güncellenir
export function useAutoRefresh(refreshCallback, interval = 30000) {
  const autoRefresh = ref(false)
  const refreshInterval = ref(null)

  const toggleAutoRefresh = () => {
    autoRefresh.value = !autoRefresh.value 
    if (autoRefresh.value) {
      refreshInterval.value = setInterval(() => {
        if (typeof refreshCallback === 'function') {
          refreshCallback()
        }
      }, interval)
      
    } else {
      if (refreshInterval.value) {
        clearInterval(refreshInterval.value)
        refreshInterval.value = null
      }
      
    }
  }

  const stopAutoRefresh = () => {
    if (autoRefresh.value) {
      autoRefresh.value = false
      if (refreshInterval.value) {
        clearInterval(refreshInterval.value)
        refreshInterval.value = null
      }
    }
  }

  //ekran yenilendiği zaman autoreflesh temizlenir
  onUnmounted(() => {
    if (refreshInterval.value) {
      clearInterval(refreshInterval.value)
    }
  })

  return {
    autoRefresh,
    toggleAutoRefresh,
    stopAutoRefresh
  }
}