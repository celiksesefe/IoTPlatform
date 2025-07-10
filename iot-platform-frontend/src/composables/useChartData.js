import { computed } from 'vue'
import sensorService from '../services/sensorService'

export function useChartData(sensorData) {
  
  //veriler eski tarihten yeni tarihe sıralanır
  const sortDataByTimestamp = (data) => {
    return [...data].sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp))
  }

  //grafik için uygun veri seti oluşturulur
  const createDataset = (label, data, field, colorField = field) => {
    return {
      label,
      data: data.map(d => ({ x: new Date(d.timestamp), y: d[field] })),
      borderColor: sensorService.getFieldColor(colorField),
      backgroundColor: sensorService.getFieldColor(colorField, 0.2),
      tension: 0.4,
      fill: true
    }
  }

  //sıcaklık grafik verisi hazırlanır
  const temperatureChartData = computed(() => {
    const data = sensorData.value.filter(s => s.temperature != null)
    const sorted = sortDataByTimestamp(data)
    
    return {
      datasets: [createDataset('       Sıcaklık/Temperature (°C)', sorted, 'temperature')]
    }
  })

  const showTemperatureChart = computed(() => 
    temperatureChartData.value.datasets[0].data.length > 0
  )

  //nem grafik verisi hazırlanır
  const humidityChartData = computed(() => {
    const data = sensorData.value.filter(s => s.humidity != null)
    const sorted = sortDataByTimestamp(data)
    
    return {
      datasets: [createDataset('       Nem/Humidity (%)', sorted, 'humidity')]
    }
  })

  const showHumidityChart = computed(() => 
    humidityChartData.value.datasets[0].data.length > 0
  )

  //co2 grafik verisi hazırlanır
  const co2ChartData = computed(() => {
    const data = sensorData.value.filter(s => s.co2 != null)
    const sorted = sortDataByTimestamp(data)
    
    return {
      datasets: [createDataset('        CO₂ (ppm)', sorted, 'co2')]
    }
  })

  const showCo2Chart = computed(() => 
    co2ChartData.value.datasets[0].data.length > 0
  )

  //   sıcaklık/nem batarya grafik verisi hazırlanır
  const batteryTempChartData = computed(() => {
    const data = sensorData.value.filter(s =>
      s.battery != null && 
      (
        s.temperature != null || 
        s.humidity != null || 
        s.type === 'temperature-humidity' || 
        s.type === 'temperature' ||
        (s.type == null && s.co2 == null)
      )
    )
    const sorted = sortDataByTimestamp(data)
    
    return {
      datasets: [createDataset('Temp/Humidity Battery (%)', sorted, 'battery')]
    }
  })

  const showBatteryTempChart = computed(() => 
    batteryTempChartData.value.datasets[0].data.length > 0
  )

  //co2 batarya grafik verisi hazırlanır
  const batteryCo2ChartData = computed(() => {
    const data = sensorData.value.filter(s => 
      s.battery != null && 
      (s.co2 != null || s.type === 'co2')  
    )
    const sorted = sortDataByTimestamp(data)
    
    return {
      datasets: [createDataset('       CO₂ Battery (%)', sorted, 'battery', 'co2')]
    }
  })

  const showBatteryCo2Chart = computed(() => 
    batteryCo2ChartData.value.datasets[0].data.length > 0
  )

  //göserilecek veriler
  const chartConfigs = computed(() => {
    const configs = []

    if (showTemperatureChart.value) {
      configs.push({
        id: 'temperature',
        type: 'line',
        title: 'temperature_history',
        data: temperatureChartData.value,
        show: true
      })
    }

    if (showHumidityChart.value) {
      configs.push({
        id: 'humidity',
        type: 'line', 
        title: 'humidity_history',
        data: humidityChartData.value,
        show: true
      })
    }

    if (showCo2Chart.value) {
      configs.push({
        id: 'co2',
        type: 'line',
        title: 'co2_history', 
        data: co2ChartData.value,
        show: true
      })
    }

    if (showBatteryTempChart.value) {
      configs.push({
        id: 'battery-temp',
        type: 'line',
        title: 'temp_humidity_battery',
        data: batteryTempChartData.value,
        show: true
      })
    }

    if (showBatteryCo2Chart.value) {
      configs.push({
        id: 'battery-co2',
        type: 'line',
        title: 'co2_battery',
        data: batteryCo2ChartData.value,
        show: true
      })
    }

    return configs
  })

  const hasAnyChart = computed(() => chartConfigs.value.length > 0)

  return {
    temperatureChartData,
    humidityChartData,
    co2ChartData,
    batteryTempChartData,
    batteryCo2ChartData,
    
    showTemperatureChart,
    showHumidityChart,
    showCo2Chart,
    showBatteryTempChart,
    showBatteryCo2Chart,
    hasAnyChart,
    
    chartConfigs
  }
}