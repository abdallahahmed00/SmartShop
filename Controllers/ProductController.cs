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
        [HttpPost(Router.ProductRouting.Add)]
        public async Task<IActionResult> AddProduct([FromBody] AddProductCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpGet(Router.ProductRouting.GetProductBySku)]
        public async Task<IActionResult> GetProductBySku(string sku)
        {
            var result = await _mediator.Send(new GetProductBySkuQuery { SKU = sku });
            return NewResult(result);
        }
        [HttpGet(Router.ProductRouting.GetProductById)]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery { Id = id });
            return NewResult(result);
        }
        [HttpGet(Router.ProductRouting.GetProductByName)]
        public async Task<IActionResult> GetProductByName(string Name)
        {
            var result = await _mediator.Send(new GetProductByNameQuery { ProductName = Name });
            return NewResult(result);
        }
        [HttpGet(Router.ProductRouting.GetProductByCategoryId)]
        public async Task<IActionResult> GetProductByCategoryId(int CategoryId)
        {
            var result = await _mediator.Send(new GetProdouctByCategoryIdQuery { CategoryId = CategoryId });
            return NewResult(result);
        }
        [HttpPut(Router.ProductRouting.ChangeProductStatus)]
        public async Task<IActionResult> ChangeProductStatus([FromRoute] int Id)
        {
            var result = await _mediator.Send(new ChangeProductStatusCommand { ProductId = Id });
            return NewResult(result);
        }
        [HttpDelete(Router.ProductRouting.Delete)]
        public async Task<IActionResult> DeleteProduct([FromRoute] int Id)
        {
            var result = await _mediator.Send(new ReomveProductCommand { ProductId = Id });
            return NewResult(result);
        }

        [HttpPut(Router.ProductRouting.SoftDelete)]
        public async Task<IActionResult> SoftDeleteProduct([FromRoute] int Id)
        {
            var result = await _mediator.Send(new SoftDeleteProductCommand { ProductId = Id });
            return NewResult(result);
        }

        [HttpPut(Router.ProductRouting.Restore)]
        public async Task<IActionResult> RestoreProduct([FromRoute] int Id)
        {
            var result = await _mediator.Send(new RestoreProductCommand { ProductId = Id });
            return NewResult(result);
        }

        [HttpPut(Router.ProductRouting.Update)]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
    }
}
