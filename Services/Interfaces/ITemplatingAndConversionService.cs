using DocTemplatingAndConversion.Models;
using DocTemplatingAndConversion.ViewModel;

namespace DocTemplatingAndConversion.Services.Interfaces
{
    public interface ITemplatingAndConversionService
    {
        Task<DocumentVM> TemplateAndConvert(TemplateDocxForm documentForm);
    }
}
