using Tesseract;

namespace FileService.Services
{
    public class OcrService
    {
        private readonly string _tessDataPath;

        public OcrService(IWebHostEnvironment env)
        {
            _tessDataPath = Path.Combine(env.ContentRootPath, "tessdata");
            if (!Directory.Exists(_tessDataPath))
                Directory.CreateDirectory(_tessDataPath);
        }

        public string ExtractText(string imagePath)
        {
            using var engine = new TesseractEngine(_tessDataPath, "spa+eng", EngineMode.Default);
            using var img = Pix.LoadFromFile(imagePath);
            using var page = engine.Process(img);
            return page.GetText();
        }
    }
}
