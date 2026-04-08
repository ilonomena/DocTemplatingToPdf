namespace DocTemplatingAndConversion.Models
{
    public class TemplateDocxForm
    {
        public string DocxPath { get; set; } = string.Empty; //s3 path
        public Dictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
    }
}
