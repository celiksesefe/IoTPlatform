import { computed } from 'vue'

export function useTimeRange(timeFilters) {
  const { selectedQuickRange, customStart, customEnd } = timeFilters

  //seçilen tarih uyum kontrolü
  const isDateRangeValid = computed(() => {
    if (selectedQuickRange.value === 'custom') {
      return !!(customStart.value && customEnd.value && customStart.value < customEnd.value)
    } else {
      return !!selectedQuickRange.value
    }
  })

  const calculateTimeRange = () => {
    const end = new Date()
    const start = new Date()

    switch (selectedQuickRange.value) {
      case '1m': 
        start.setMinutes(end.getMinutes() - 1)
        break
      case '5m': 
        start.setMinutes(end.getMinutes() - 5)
        break
      case '10m': 
        start.setMinutes(end.getMinutes() - 10)
        break
      case '15m': 
        start.setMinutes(end.getMinutes() - 15)
        break
      case '30m': 
        start.setMinutes(end.getMinutes() - 30)
        break
      case '1h': 
        start.setHours(end.getHours() - 1)
        break
      case '6h': 
        start.setHours(end.getHours() - 6)
        break
      case '12h': 
        start.setHours(end.getHours() - 12)
        break
      case '1d': 
        start.setDate(end.getDate() - 1)
        break
      case '7d': 
        start.setDate(end.getDate() - 7)
        break
      case 'custom':
        if (customStart.value && customEnd.value) {
          return [customStart.value, customEnd.value]
        }
        return null
      default: 
        return null
    }
    return [start, end]
  }

  //ortalama veri 
  const getAggregationSettings = () => {
    const quickRange = selectedQuickRange.value
    let isAggregated = false
    let selectedBucket = null

    //ilk 30 dakikaya kadar veriler aynen alınır
    if (['1m', '5m', '10m', '15m', '30m'].includes(quickRange)) {
      isAggregated = false
    } 
    //ortalama değerler baz alınmaya başlanır bucketta baz alınan ortalama değeri belirtilir
    else if (quickRange === '1h') {
      isAggregated = true
      selectedBucket = '2s'
    } else if (quickRange === '6h') {
      isAggregated = true
      selectedBucket = '12s'
    } else if (quickRange === '12h') {
      isAggregated = true
      selectedBucket = '24s'
    } else if (quickRange === '1d') {
      isAggregated = true
      selectedBucket = '48s'
    } else if (quickRange === '7d') {
      isAggregated = true
      selectedBucket = '336s'
    }

    return { isAggregated, selectedBucket }
  }

  return {
    calculateTimeRange,
    isDateRangeValid,
    getAggregationSettings
  }
}