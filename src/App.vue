<script setup lang="ts">
import CvUpload from './components/CvUpload.vue';
</script>

<template>
  <div class="min-h-screen flex align-items-center justify-content-center bg-gray-50 p-4">
    <CvUpload />
  </div>
</template>

<style>
/* Style global rapide */
body {
  margin: 0;
  font-family: var(--font-family, sans-serif);
  background-color: #f8f9fa;
}
</style>