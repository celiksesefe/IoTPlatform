import axios from 'axios'
import authService from './authService'

const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7183/api'

//api isteğinde kullanılacak özel axios nesnesi
const apiClient = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

//istek öncesinde token ekleniyor
apiClient.interceptors.request.use(
  (config) => {
    const token = authService.getToken()
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
//hatalı yanıt durumu
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      authService.logout()
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default {
  //son gelen sensör verisi
  async getLatestSensorData() {
    try {
      const response = await apiClient.get('/sensors/latest')
      return response.data
    } catch (error) {
      console.error('Error fetching latest sensor data:', error)
      throw error
    }
  },

  //zamana aralığına göre çekilen sensör verisi  
  async getSensorDataByTimeRange(start, end, type = null, aggregated = false, bucket = null) {
  try {
    const startIso = start.toISOString()
    const endIso = end.toISOString()

    const params = new URLSearchParams({
      start: startIso,
      end: endIso
    })

    if (type) {
      params.append('type', type)
    }

    if (aggregated) {
      params.append('aggregated', true)
    }

    if (aggregated && bucket) {
      params.append('bucket', bucket)
    }

    const url = `/sensors/range?${params.toString()}`
    const response = await apiClient.get(url)
    return response.data
  } catch (error) {
    console.error('Error fetching sensor data by time range:', error)
    throw error
  }
  },

  //istenilen tipte son sensör verileri 
  async getLatestSensorByType(type) {
    try {
      const allSensors = await this.getLatestSensorData()
      
      const typeSensors = allSensors
        .filter(sensor => sensor.type === type)
        .sort((a, b) => new Date(b.timestamp) - new Date(a.timestamp))
      
      return typeSensors.length > 0 ? typeSensors[0] : null
    } catch (error) {
      console.error(`Error fetching latest ${type} sensor:`, error)
      throw error
    }
  },

  //co2 ve sıcaklık/nem kontrolü
  filterValidSensors(sensors) {
    return sensors.filter(sensor => {
      if (sensor.type === 'temperature-humidity') {
        return sensor.temperature !== null && sensor.humidity !== null
      } else if (sensor.type === 'co2') {
        return sensor.co2 !== null
      }
      return false
    })
  },


  getSensorInfo(type) {
    switch (type) {
      case 'temperature-humidity':
        return {
          icon: 'pi pi-thermometer',
          title: 'Temperature & Humidity Sensor',
          fields: ['temperature', 'humidity', 'battery']
        }
      case 'co2':
        return {
          icon: 'pi pi-filter',
          title: 'CO₂ Sensor',
          fields: ['co2', 'battery'] 
        }
      default:
        return {
          icon: 'pi pi-circle',
          title: 'Unknown Sensor',
          fields: []
        }
    }
  },

  //format atanır
  formatSensorValue(field, value) {
    if (value === null || value === undefined) return '-'
    
    switch (field) {
      case 'temperature':
        return `${value}°C`
      case 'humidity':
      case 'battery':
        return `${value}%`
      case 'co2':
        return `${value} ppm`
      default:
        return value.toString()
    }
  },

  //grafikteki renk karşılığı gösterilir
  getFieldColor(field, alpha = 1) {
    const colors = {
      temperature: `rgba(255, 99, 132, ${alpha})`,
      humidity: `rgba(54, 162, 235, ${alpha})`,
      co2: `rgba(75, 192, 192, ${alpha})`,
      battery: `rgba(153, 102, 255, ${alpha})`
    }
    return colors[field] || `rgba(201, 203, 207, ${alpha})`
  }
}