using DocTemplatingAndConversion.Models;
using DocTemplatingAndConversion.Services.Interfaces;
using DocTemplatingAndConversion.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace DocTemplatingAndConversion.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TemplatingAndConversionController : Controller
    {
        private readonly ITemplatingAndConversionService _service;
        public TemplatingAndConversionController(ITemplatingAndConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<DocumentVM>> TemplatingAndConversion([FromBody] TemplateDocxForm documentForm)
            => await _service.TemplateAndConvert(documentForm);
    }
}
