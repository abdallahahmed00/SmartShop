using E_Commerce.API.Base;
using E_Commerce.Core.Features.Customer.Commands.Models;
using E_Commerce.Core.Features.Customers.Commands.Models;
using E_Commerce.Core.Features.Customers.Quries.Model;
using E_Commerce.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

[ApiController]
public class CustomerController : AppControllerBase
{
    [HttpPost(Router.CustomerRouting.Add)]
    public async Task<IActionResult> AddCustomer([FromBody] AddCustomerCommand command)
    {
        var result = await _mediator.Send(command);
        return NewResult(result);
    }
    [HttpGet(Router.CustomerRouting.GetCustomerPaginated)]
    public async Task<IActionResult> GetCustomerPaginated([FromQuery] GetCustomerPaginateedListQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    [HttpGet(Router.CustomerRouting.GetCustomerById)]
    public async Task<IActionResult> GetCustomerById(int Id)
    {
        var result = await _mediator.Send(new GetCustomerByIdQuery(Id));
        return NewResult(result);
    }
    [HttpGet(Router.CustomerRouting.SearchByName)]
    public async Task<IActionResult> SearchByName(string Name)
    {
        var result = await _mediator.Send(new SearchCustomersByNameQuery(Name));
        return NewResult(result);
    }
    [HttpPut(Router.CustomerRouting.Update)]
    public async Task<IActionResult> Update([FromBody] UpdateCustomerCommand command)
    {
        var result = await _mediator.Send(command);
        return NewResult(result);
    }
    [HttpGet(Router.CustomerRouting.GetPhoneaneAddress)]
    public async Task<IActionResult> GetPhoneaneAddress(string Name)
    {
        var result = await _mediator.Send(new GetPhoneAndAddressByNameQuery(Name));
        return NewResult(result);
    }
    [HttpPut(Router.CustomerRouting.ToggleStatus)]
    public async Task<IActionResult> ToggleStatus(int Id)
    {
        var result = await _mediator.Send(new ToggleCustomerStatusCommand(Id));
        return NewResult(result);
    }
    [HttpGet(Router.CustomerRouting.GetCustomerAnalytics)]
    public async Task<IActionResult> GetCustomerAnalytics()
    {
        var result = await _mediator.Send(new GetCustomerAnalyticsQuery());
        return NewResult(result);
    }
    [HttpDelete(Router.CustomerRouting.SoftDelete)]
    public async Task<IActionResult> SoftDelete(int Id)
    {
        var result = await _mediator.Send(new SoftDeleteCustomerCommand(Id));
        return NewResult(result);
    }
    [HttpPut(Router.CustomerRouting.Restore)]
    public async Task<IActionResult> Restore(int Id)
    {
        var result = await _mediator.Send(new RestoreCustomerCommand(Id));
        return NewResult(result);
    }


}
