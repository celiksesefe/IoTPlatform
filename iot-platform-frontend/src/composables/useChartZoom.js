import { Chart as ChartJS } from 'chart.js'
import { tr } from 'date-fns/locale'

export function useChartZoom() {

  const chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    scales: {
      x: {
        type: 'time', // zaman ekseni
        time: {
          tooltipFormat: 'yyyy-MM-dd HH:mm:ss',
          displayFormats: {
            second: 'HH:mm:ss',
            minute: 'HH:mm:ss',
            hour: 'HH:mm:ss'
          }
        },
        adapters: {
          date: {
            locale: tr  
          }
        },
        ticks: {
          display: false
        },
        grid: {
          display: true,
          color: 'rgba(0, 0, 0, 0.1)'
        },
        title: {
          display: true,
          text:"Zaman/Time",
          color: '#666',
          font: {
            size: 12
          },
        }
      },
      y: {
        beginAtZero: false,  
        grid: {
          color: 'rgba(0, 0, 0, 0.1)'
        },
        ticks: {
          color: '#666'
        }
      }
    },
    plugins: {
      tooltip: {
        backgroundColor: 'rgba(0, 0, 0, 0.8)',
        titleColor: '#fff',
        bodyColor: '#fff',
        borderColor: 'rgba(255, 255, 255, 0.1)',
        borderWidth: 1,
        callbacks: {
          title: (tooltipItems) => {
            const ts = tooltipItems[0].parsed.x
            const date = new Date(ts)
            return date.toLocaleString('tr-TR', {
              day: '2-digit',
              month: '2-digit',
              year: 'numeric',
              hour: '2-digit',
              minute: '2-digit',
              second: '2-digit'
            }).replace(',', '')
          },
          label: (context) => {
            const label = context.dataset.label || ''
            const value = context.parsed.y
            return `${label}: ${value}`
          }
        }
      },
      legend: {
        position: 'top', 
        labels: {
          color: '#333',
          usePointStyle: true,
          padding: 20
        }
      },
      zoom: {
        pan: {
          enabled: true,
          mode: 'x',            // x ekseni oynatılabiliyor
          modifierKey: 'ctrl',  //ctrl ile kaydırabilme işlemi
          threshold: 5
        },
        zoom: {
          wheel: { 
            enabled: true,
            speed: 0.1
          },    
          pinch: { 
            enabled: true 
          },    
          mode: 'x',                   
          sensitivity: 3
        },
        limits: {
          x: { min: 'original', max: 'original' },
          y: { min: 'original', max: 'original' }
        }
      }
    },
    animation: {
      duration: 750,
      easing: 'easeInOutQuart'
    },
    interaction: {
      intersect: false,
      mode: 'index'
    }
  }

  //tüm zoomlar sıfırlanır
  const resetAllChartsZoom = () => {
    const chartInstances = document.querySelectorAll('.chart canvas')
    let resetCount = 0
    
    chartInstances.forEach(canvas => {
      const chart = ChartJS.getChart(canvas)
      if (chart && typeof chart.resetZoom === 'function') {
        chart.resetZoom()
        resetCount++
      }
    })
    
    if (resetCount > 0) {
      console.log(`Reset zoom for ${resetCount} charts`)
    }
  }

  //chartın sıfırlanması
  const resetChartZoom = (chartId) => {
    const canvas = document.querySelector(`#${chartId} canvas`)
    if (canvas) {
      const chart = ChartJS.getChart(canvas)
      if (chart && typeof chart.resetZoom === 'function') {
        chart.resetZoom()
        console.log(`Reset zoom for chart: ${chartId}`)
      }
    }
  }

  //zaman aralığına göre zoomlama
  const zoomToTimeRange = (chartId, startTime, endTime) => {
    const canvas = document.querySelector(`#${chartId} canvas`)
    if (canvas) {
      const chart = ChartJS.getChart(canvas)
      if (chart && typeof chart.zoomScale === 'function') {
        chart.zoomScale('x', {
          min: startTime,
          max: endTime
        }, 'default')
      }
    }
  }

  const zoomAllChartsToTimeRange = (startTime, endTime) => {
    const chartInstances = document.querySelectorAll('.chart canvas')
    chartInstances.forEach(canvas => {
      const chart = ChartJS.getChart(canvas)
      if (chart && typeof chart.zoomScale === 'function') {
        chart.zoomScale('x', {
          min: startTime,
          max: endTime
        }, 'default')
      }
    })
  }

  return {
    chartOptions,
    resetAllChartsZoom,
    resetChartZoom,
    zoomToTimeRange,
    zoomAllChartsToTimeRange
  }
}