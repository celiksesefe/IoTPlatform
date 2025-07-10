import { ref, computed } from 'vue'
import sensorService from '../services/sensorService'

export function useDataLoading(calculateTimeRange, getAggregationSettings, filters) {
  const { selectedSensorType } = filters
  
  const sensorData = ref([])
  const loading = ref(false)
  const lastUpdated = ref(null)
  const loadingError = ref(null)

  const noData = computed(() => !loading.value && sensorData.value.length === 0)
  const hasData = computed(() => sensorData.value.length > 0)

  const loadData = async () => {
    const range = calculateTimeRange()
    if (!range || !range[0] || !range[1]) {
      console.warn('Invalid time range, skipping data load')
      return
    }

    try {
      loading.value = true
      loadingError.value = null

      const { isAggregated, selectedBucket } = getAggregationSettings()

      const data = await sensorService.getSensorDataByTimeRange(
        range[0],
        range[1],
        selectedSensorType.value,
        isAggregated,
        selectedBucket
      )

      sensorData.value = data
      lastUpdated.value = new Date()
      
    } catch (error) {
      console.error('Data loading error:', error)
      loadingError.value = error
      sensorData.value = []
    } finally {
      loading.value = false
    }
  }

  const clearData = () => {
    sensorData.value = []
    lastUpdated.value = null
    loadingError.value = null
  }

  const loadLatestSensorData = async () => {
    try {
      const [tempHum, co2] = await Promise.all([
        sensorService.getLatestSensorByType('temperature-humidity'),
        sensorService.getLatestSensorByType('co2')
      ])
      
      return {
        latestTempHumidity: tempHum,
        latestCo2: co2
      }
    } catch (error) {
      console.error('Latest sensor data loading error:', error)
      return {
        latestTempHumidity: null,
        latestCo2: null
      }
    }
  }

  return {
    sensorData,
    loading,
    lastUpdated,
    loadingError,
    noData,
    hasData,
    loadData,
    clearData,
    loadLatestSensorData
  }
}