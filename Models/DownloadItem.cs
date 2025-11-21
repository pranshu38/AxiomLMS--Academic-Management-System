namespace AxiomLMS.Models
{
    public class DownloadItem
    {
        public string Title { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; }
        public string FileName { get; set; } = string.Empty;   // logical name
    }
}
