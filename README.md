📄 FileService – Servicio de carga, lectura y OCR de documentos (.NET 8 + Tesseract + PdfPig)

FileService es un microservicio desarrollado en .NET 8 que permite:

📤 Subir documentos vía API

📄 Extraer texto de archivos PDF usando UglyToad.PdfPig

🧠 Realizar OCR a imágenes con Tesseract (spa + eng)

🗂 Guardar metadatos del archivo (nombre, tamaño, tipo, fecha de carga)

Ideal para sistemas que requieren digitalización de documentos, automatización de lectura, clasificación o análisis de contenido.

🚀 Características

Soporte para PDF, JPG, PNG, JPEG, TIFF

OCR con Tesseract

Lector de PDF rápido (PdfPig)

Estructura modular (Controller + Services + Models)

Compatible con cualquier cliente: Angular, React, Flutter, Android, etc.

Código simple, claro y fácil de extender

📁 Estructura del proyecto
FileService/
├── Controllers/
│   └── DocumentsController.cs        # Punto de entrada API
├── Services/
│   ├── FileStorageService.cs         # Guarda archivos
│   └── OcrService.cs                 # Procesa OCR
├── Models/
│   └── DocumentMetadata.cs           # Metadatos del archivo
├── tessdata/                         # Archivos de Tesseract (debes agregarlos)
├── uploads/                          # Archivos recibidos por la API
└── FileService.sln

🔧 Tecnologías usadas

ASP.NET Core 8

Tesseract OCR

UglyToad.PdfPig

IWebHostEnvironment (manejo de rutas)

Multipart form-data

📦 Instalación
1️⃣ Clonar el repositorio
git clone https://github.com/hhuezo/FileService.git
cd FileService

2️⃣ Restaurar paquetes
dotnet restore

3️⃣ Agregar archivos de Tesseract

Coloca los archivos de idioma (spa.traineddata, eng.traineddata) en:

/tessdata/


Puedes descargarlos desde:
https://github.com/tesseract-ocr/tessdata_best

🧠 Uso del OCR / API de carga
📌 Endpoint principal

POST /api/documents/upload

📝 Ejemplo con curl:
curl -X POST https://localhost:5001/api/documents/upload \
  -F "file=@C:/ruta/archivo.pdf"

✔️ Respuesta:
{
  "success": true,
  "fileName": "archivo.pdf",
  "fileSize": 102400,
  "contentType": "application/pdf",
  "uploadDate": "2025-01-01T00:00:00Z",
  "ocrText": "Texto extraído...",
  "path": "C:/proyecto/uploads/archivo.pdf"
}

📘 Documentos PDF

Si el archivo es PDF, se extrae el texto con PdfPig:

using var pdf = PdfDocument.Open(filePath);
extractedText = string.Join("\n", pdf.GetPages().Select(p => p.Text));

🧠 OCR de imágenes

Si el archivo es imagen:

using var engine = new TesseractEngine(tessdata, "spa+eng", EngineMode.Default);
using var img = Pix.LoadFromFile(filePath);
var text = engine.Process(img).GetText();

🛠 Configuración opcional

Puedes activar Swagger en Program.cs para probar desde navegador.

Agrega:

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


Y:

app.UseSwagger();
app.UseSwaggerUI();
