import { watch } from 'vue'

export function useFilterPersistence(filters, storagePrefix = 'dashboard_') {
  const {
    selectedSensorType,
    selectedQuickRange,
    customStart,
    customEnd
  } = filters //filtreler tanımlanır

  //filtreyi tarayıcıya kaydeder
  const saveFilterToStorage = () => {
    localStorage.setItem(`${storagePrefix}sensorType`, JSON.stringify(selectedSensorType.value))
    localStorage.setItem(`${storagePrefix}quickRange`, selectedQuickRange.value)
    localStorage.setItem(`${storagePrefix}customStart`, customStart.value ? customStart.value.toISOString() : '')
    localStorage.setItem(`${storagePrefix}customEnd`, customEnd.value ? customEnd.value.toISOString() : '')
  }

  //filtreler yüklenir
  const loadFilterFromStorage = () => {
    try {
      const type = localStorage.getItem(`${storagePrefix}sensorType`)
      const quick = localStorage.getItem(`${storagePrefix}quickRange`)
      const cStart = localStorage.getItem(`${storagePrefix}customStart`)
      const cEnd = localStorage.getItem(`${storagePrefix}customEnd`)

      selectedSensorType.value = type ? JSON.parse(type) : null
      selectedQuickRange.value = quick || ''
      customStart.value = cStart ? new Date(cStart) : null
      customEnd.value = cEnd ? new Date(cEnd) : null
    } catch (error) {
      console.warn('Filter loading error, using defaults:', error)
      selectedSensorType.value = null
      selectedQuickRange.value = ''
      customStart.value = null
      customEnd.value = null
    }
  }

  //filtreler resetlenir
  const resetFilter = () => {
    selectedSensorType.value = null
    selectedQuickRange.value = ''
    customEnd.value = null
    customStart.value = null
    
    localStorage.removeItem(`${storagePrefix}sensorType`)
    localStorage.removeItem(`${storagePrefix}quickRange`)
    localStorage.removeItem(`${storagePrefix}customStart`)
    localStorage.removeItem(`${storagePrefix}customEnd`)
  }

  //filtrede değişiklik varsa kaydedilir
  const setupAutoSave = () => {
    watch([selectedSensorType, selectedQuickRange, customStart, customEnd], () => {
      saveFilterToStorage()
    })
  }

  return {
    saveFilterToStorage,
    loadFilterFromStorage,
    resetFilter,
    setupAutoSave
  }
}