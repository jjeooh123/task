import { ref } from 'vue'

export function useFiles(fileInput) {
  const files = ref([])

  function addFiles(newFiles) {
    newFiles.forEach(file => {
      if (!files.value.some(f => f.name === file.name && f.size === file.size)) {
        files.value.push(file)
      }
    })
  }

  function handleDrop(event) {
    addFiles(Array.from(event.dataTransfer.files))
  }

  function triggerFileInput() {
    fileInput.value.click()
  }

  function handleFileSelect(event) {
    addFiles(Array.from(event.target.files))
    event.target.value = null
  }

  function removeFile(index) {
    files.value.splice(index, 1)
  }

  return {
    files,
    addFiles,
    handleDrop,
    triggerFileInput,
    handleFileSelect,
    removeFile
  }
}