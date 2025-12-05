using E_Commerce.API.Base;
using E_Commerce.Core.Features.ProductImage.Command.Model;
using E_Commerce.Core.Features.ProductImage.Query.Model;
using E_Commerce.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{

    public class ProductImageController : AppControllerBase
    {
        [HttpPost(Router.ProductImageRouting.AddImage)]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> AddImage(AddProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpDelete(Router.ProductImageRouting.Delete)]

        public async Task<IActionResult> DeleteImage(DeleteProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpPut(Router.ProductImageRouting.SetMainImage)]
        public async Task<IActionResult> SetMainImage(SetMainProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);


        }
        [HttpGet(Router.ProductImageRouting.GetAllImageForProduct)]
        public async Task<IActionResult> GetAllImageForProduct([FromRoute] int productId)
        {
            var result = await _mediator.Send(new GetProductImagesQuery { ProductId = productId });
            return NewResult(result);

        }
        [HttpGet(Router.ProductImageRouting.GetAllImageForProductBySku)]
        public async Task<IActionResult> GetAllImageForProductBySku([FromRoute] string sku)
        {
            var result = await _mediator.Send(new GetProductImageBySkuQuery { ProductSku = sku });
            return NewResult(result);

        }

    }
}
