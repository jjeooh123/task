import { ref } from 'vue'

export function useUtils() {
  function formatDateDisplay(dateString) {
    return dateString ? new Date(dateString).toLocaleDateString('ru-RU') : ''
  }

  function formatDateForInput(dateString) {
    return dateString ? new Date(dateString).toISOString().split('T')[0] : ''
  }

  return {
    formatDateDisplay,
    formatDateForInput
  }
}