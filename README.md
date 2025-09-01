# Proyectos Audiovisuales

Aplicación web para gestionar los proyectos presentados por las productoras.
Frontend Vue3 + web API .NET con C#.

## Gestión de documentos

DocumentsTable.vue - Componente Vue para gestionar los documentos enviados por la productora para cada proyecto:
- Permite descargar los documentos para su revisión
- Cambiar el estado del documento
- Función para enviar un email a la empresa cuando un documento es descartado
- Subir nuevos documentos asociados al proyecto

document.js - Store basado en Pinia para registrar los estados del componente. Incluye las funciones que realizan las llamadas a los endpoints de la API.

FileController.cs - Clase C# que define los endpoints de la API para los documentos. 

