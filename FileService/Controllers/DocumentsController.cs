using Microsoft.AspNetCore.Mvc;
using Tesseract;
using UglyToad.PdfPig;

namespace FileService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public DocumentsController(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Sube un archivo, lo guarda y extrae texto (OCR si es imagen, lectura si es PDF).
        /// </summary>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] UploadRequest request)
        {
            var file = request.File;
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No se subió ningún archivo." });

            var uploadPath = Path.Combine(_env.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            string? extractedText = null;
            var extension = Path.GetExtension(file.FileName).ToLower();

            // 📄 Si es PDF: leer texto directamente con PdfPig
            if (extension == ".pdf")
            {
                try
                {
                    using var pdf = PdfDocument.Open(filePath);
                    extractedText = string.Join("\n", pdf.GetPages().Select(p => p.Text));
                }
                catch
                {
                    extractedText = "No se pudo leer el PDF (puede estar protegido o dañado).";
                }
            }

            // 🧠 Si es imagen: aplicar OCR
            else if (extension is ".jpg" or ".jpeg" or ".png" or ".tiff")
            {
                try
                {
                    var tessdata = Path.Combine(_env.ContentRootPath, "tessdata");
                    if (!Directory.Exists(tessdata))
                        Directory.CreateDirectory(tessdata);

                    using var engine = new TesseractEngine(tessdata, "spa+eng", EngineMode.Default);

                    using var img = Pix.LoadFromFile(filePath);
                    using var page = engine.Process(img);
                    extractedText = page.GetText().Trim();
                }
                catch
                {
                    extractedText = "OCR no disponible o falló el procesamiento.";
                }
            }

            return Ok(new
            {
                success = true,
                fileName = file.FileName,
                fileSize = file.Length,
                contentType = file.ContentType,
                uploadDate = DateTime.UtcNow,
                ocrText = extractedText,
                path = filePath
            });
        }
    }

    public class UploadRequest
    {
        [FromForm(Name = "file")]
        public IFormFile File { get; set; }
    }
}
