import { createApp } from 'vue';
import App from './App.vue';

// Importations de PrimeVue
import PrimeVue from 'primevue/config';
import Aura from '@primevue/themes/aura'; // Thème visuel
import 'primeicons/primeicons.css';       // Icônes

// Importations des composants spécifiques de PrimeVue
import FileUpload from 'primevue/fileupload';
import Button from 'primevue/button';

const app = createApp(App);

// Activation de PrimeVue avec le thème Aura
app.use(PrimeVue, {
    theme: {
        preset: Aura
    }
});

// Enregistrement des composants pour qu'ils s'affichent à l'écran
app.component('FileUpload', FileUpload);
app.component('Button', Button);

app.mount('#app');