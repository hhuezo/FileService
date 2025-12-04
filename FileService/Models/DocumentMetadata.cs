namespace FileService.Models
{
    public class DocumentMetadata
    {
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Client { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        public string? OcrText { get; set; }
    }
}
