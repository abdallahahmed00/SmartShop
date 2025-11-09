using E_Commerce.API.Base;
using E_Commerce.Core.Features.Products.Commands.Models;
using E_Commerce.Core.Features.Products.Quries.Models;
using E_Commerce.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [ApiController]
    public class ProductController : AppControllerBase
    {
        [HttpGet(Router.ProductRouting.GetProductPaginated)]
        public async Task<IActionResult> GetProductPaginated([FromQuery] GetAllProductsPaginatedQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost(Router.ProductRouting.AddImage)]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> AddImage(AddProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
