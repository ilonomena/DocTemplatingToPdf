using DocTemplatingAndConversion.Models;
using DocTemplatingAndConversion.Services.Interfaces;
using DocTemplatingAndConversion.ViewModel;
using DocXToPdfConverter;
using NPOI.WordTemplateMapper.XWPF;
using NPOI.XWPF.UserModel;

namespace DocTemplatingAndConversion.Services.Implementations
{
    public class TemplatingAndConversionService : ITemplatingAndConversionService
    {
        private readonly IS3Client _s3Client;
        private const string _PDF_EXT = ".pdf";
        private const string _LIBREOFFICE_EXE = @"D:\DEV & UTILS SOFT\LibreOfficePortable\App\libreoffice\program\soffice.exe";
        public TemplatingAndConversionService(IS3Client s3Client)
        {
            _s3Client = s3Client;
        }

        public async Task<DocumentVM> TemplateAndConvert(TemplateDocxForm documentForm)
        {
            var srcBytes = await _s3Client.GetObjectFromBucketAsync(documentForm.DocxPath);
            using MemoryStream ms = new MemoryStream(srcBytes);

            XWPFDocument document = new(ms);
            XWPFDocumentMapper documentMapper = new XWPFDocumentMapper();
            documentMapper.MapDocument(document, documentForm.Data);

            string docxLocalTempFileName = Path.GetFileName(documentForm.DocxPath);
            string docxLocalTempFilePath = Path.Combine(Path.GetTempPath(), docxLocalTempFileName);
            using FileStream outputDocx = File.Create(docxLocalTempFilePath);
            document.Write(outputDocx);
            ms.Close();
            outputDocx.Close();
            document.Close();

            var officeGenerator = new ReportGenerator(_LIBREOFFICE_EXE);
            string pdfLocalTempPath = Path.ChangeExtension(docxLocalTempFilePath, _PDF_EXT);
            officeGenerator.Convert(docxLocalTempFilePath, pdfLocalTempPath, null);

            string pdfFinalPath = await _s3Client.UploadFileAsync(pdfLocalTempPath, Path.ChangeExtension(documentForm.DocxPath, _PDF_EXT));

            return new DocumentVM
            {
                PdfPath = pdfFinalPath
            };
        }
    }
}
