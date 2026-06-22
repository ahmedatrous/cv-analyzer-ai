<script setup lang="ts">
import { ref } from 'vue';
import axios from 'axios';

const isUploading = ref(false);
const extractedCv = ref<any>(null);
const errorMessage = ref('');

const onUpload = async (event: any) => {
  const file = event.files[0];
  if (!file) return;

  isUploading.value = true;
  errorMessage.value = '';
  extractedCv.value = null;

  const formData = new FormData();
  formData.append('file', file);

  try {
    const response = await axios.post('https://localhost:7030/api/Cv/upload', formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
    extractedCv.value = response.data;
  } catch (error) {
    console.error(error);
    errorMessage.value = "Une erreur est survenue lors de l'analyse du CV.";
  } finally {
    isUploading.value = false;
  }
};
</script>

<template>
  <div class="cv-container p-6">
    <h2 class="text-2xl font-bold mb-4 text-center">Analyseur de CV Intelligent</h2>
    
    <FileUpload 
      mode="basic" 
      name="file" 
      accept="application/pdf,application/msword,application/vnd.openxmlformats-officedocument.wordprocessingml.document" 
      :maxFileSize="5000000" 
      customUpload 
      @uploader="onUpload" 
      :auto="true"
      chooseLabel="Glissez ou sélectionnez un CV (PDF, Word)"
      class="w-full justify-content-center"
      :disabled="isUploading"
    />

    <div v-if="isUploading" class="text-center mt-4">
      <p class="text-primary font-semibold animate-pulse">Analyse du CV par l'IA en cours...</p>
    </div>

    <div v-if="errorMessage" class="text-red-500 text-center mt-4 font-semibold">
      {{ errorMessage }}
    </div>

    <div v-if="extractedCv" class="result-card mt-6 p-4 border-1 border-round surface-border surface-card shadow-2">
      <h3 class="text-xl font-bold text-green-600 mb-3 border-bottom-1 pb-2">🎉 CV Analysé avec succès !</h3>
      
      <div class="grid">
        <div class="col-12 md:col-6 mb-2">
          <strong>👤 Nom du candidat :</strong> {{ extractedCv.candidateName }}
        </div>
        <div class="col-12 md:col-6 mb-2">
          <strong>📧 Email :</strong> {{ extractedCv.email }}
        </div>
        <div class="col-12 mb-2">
          <strong>🎓 Éducation :</strong> {{ extractedCv.education }}
        </div>
        <div class="col-12 mb-2">
          <strong>💼 Expériences :</strong> {{ extractedCv.experiences }}
        </div>
        <div class="col-12 mb-2">
          <strong>🛠️ Compétences :</strong> {{ extractedCv.skills }}
        </div>
        <div class="col-12 mb-2">
          <strong>🗣️ Langues :</strong> {{ extractedCv.languages }}
        </div>
        <div class="col-12 mt-3 p-3 bg-blue-50 border-round text-blue-800">
          <strong>🤖 Résumé de l'IA :</strong><br />
          <p class="mt-1 font-italic">{{ extractedCv.aiSummary }}</p>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.cv-container {
  max-width: 800px;
  margin: 0 auto;
}
</style>