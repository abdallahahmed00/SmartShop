using E_Commerce.API.Base;
using E_Commerce.Core.Features.Category.Commands.Models;
using E_Commerce.Core.Features.Category.Quries.Models;
using E_Commerce.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [ApiController]
    public class CategoryController : AppControllerBase
    {
        [HttpPost(Router.CategoryRouting.Add)]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpGet(Router.CategoryRouting.GetAll)]
        public async Task<IActionResult> GetAllCategories([FromQuery] GetALLCategoryWithFilterQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet(Router.CategoryRouting.GetById)]
        public async Task<IActionResult> GetById([FromRoute] int Id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(Id));
            return NewResult(result);
        }
        [HttpDelete(Router.CategoryRouting.Delete)]
        public async Task<IActionResult> DeleteCategory([FromRoute] int Id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand { CategoryId = Id });
            return NewResult(result);
        }

        [HttpPut(Router.CategoryRouting.SoftDelete)]
        public async Task<IActionResult> SoftDeleteCategory([FromRoute] int Id)
        {
            var result = await _mediator.Send(new SoftDeleteCategoryCommand { CategoryId = Id });
            return NewResult(result);
        }

        [HttpPut(Router.CategoryRouting.Restore)]
        public async Task<IActionResult> RestoreCategory([FromRoute] int Id)
        {
            var result = await _mediator.Send(new RestoreCategoryCommand { CategoryId = Id });
            return NewResult(result);
        }
        [HttpPut(Router.CategoryRouting.ToggleStatus)]
        public async Task<IActionResult> ToggleStatus([FromRoute] int Id)
        {
            var result = await _mediator.Send(new ToggleCategoryStatusCommand { CategoryId = Id });
            return NewResult(result);
        }
        [HttpPut(Router.CategoryRouting.Update)]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
    }
}
