# 📄 FileService – API de Procesamiento Documental (OCR + PDF)
**FileService** es una API construida en **.NET 8** diseñada para recibir documentos, procesarlos con **OCR (Tesseract)** o lectura directa de texto (PDF), y devolver información estructurada para sistemas de gestión documental tipo *DocuWare*.
---
## 🚀 Características principales
- 🧠 **OCR integrado** (Tesseract con soporte `spa` y `eng`)
- 📄 **Lectura directa de PDFs** con texto embebido (usando *PdfPig*)
- 💾 **Almacenamiento local** de archivos (`/uploads`)
- 🧩 **Metadatos de documentos** (nombre, tamaño, tipo, fecha)
- 🔍 **Listo para futuras integraciones** (Lucene.NET, ElasticSearch, SQL)
- 🌐 **Interfaz de prueba** con Swagger (autodocumentada)
---
## 🛠️ Tecnologías utilizadas
| Componente | Descripción |
|-------------|--------------|
| **.NET 8 (ASP.NET Core)** | API REST principal |
| **Tesseract OCR** | Reconocimiento óptico de caracteres (imágenes) |
| **UglyToad.PdfPig** | Extracción de texto de archivos PDF |
| **Swagger / Swashbuckle** | Documentación interactiva |
| **C#** | Lenguaje base del proyecto |
---
## ⚙️ Requisitos previos
1. **.NET SDK 8.0 o superior** 👉 [Descargar .NET](https://dotnet.microsoft.com/download)
2. **Archivos de idioma de Tesseract** En la carpeta `tessdata/` deben existir los siguientes archivos:  
tessdata/  
├── eng.traineddata  
└── spa.traineddata  

Puedes descargarlos desde el repositorio oficial: 🔗 [https://github.com/tesseract-ocr/tessdata](https://github.com/tesseract-ocr/tessdata)
3. (Opcional) **Visual Studio 2022** o **VS Code** con extensión C#

---
## 📤 Endpoint principal
`POST /api/documents/upload`
Sube un documento (.pdf, .jpg, .png, .tiff) y recibe una respuesta como esta:  
{  
  "success": true,  
  "fileName": "documento.pdf",  
  "fileSize": 245812,  
  "contentType": "application/pdf",  
  "uploadDate": "2025-11-08T04:00:00Z",  
  "ocrText": "Texto extraído del documento...",  
  "path": "C:\\FileService\\uploads\\documento.pdf"  
}
---
## 🧱 Estructura del proyecto
FileService/  
├── Controllers/  
│   └── DocumentsController.cs → Lógica principal de subida y OCR  
├── tessdata/ → Archivos de idioma de Tesseract  
├── uploads/ → Archivos guardados (generado automáticamente)  
├── Program.cs → Configuración inicial de la API  
└── README.md → Documentación del proyecto
---
## 🧩 Próximas funcionalidades
- [ ] Guardado de metadatos en base de datos (EF Core)  
- [ ] Búsqueda por texto y metadatos  
- [ ] Indexación con Lucene.NET  
- [ ] Control de versiones de documentos  
- [ ] Roles, auditoría y flujos de aprobación
---
## 👨‍💻 Autor
**Hugo Alexander Huezo Barahona**  
📧 Contacto: [github.com/hhuezo](https://github.com/hhuezo)  
💼 Proyecto personal de gestión documental en .NET 8 con OCR.
---

