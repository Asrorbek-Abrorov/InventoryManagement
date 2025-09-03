using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Service.Configurations;
using InventoryManagement.WebApi.ApiServices.Permissions;
using InventoryManagement.WebApi.Models.Commons;
using InventoryManagement.WebApi.Models.Permissions;

namespace InventoryManagement.WebApi.Controllers;

public class PermissionsController(IPermissionApiService permissionApiService) : BaseController
{
    [HttpPost]
    public async ValueTask<IActionResult> PostAsync(PermissionCreateModel createModel)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await permissionApiService.PostAsync(createModel)
        });
    }

    [HttpPut("{id:long}")]
    public async ValueTask<IActionResult> PutAsync(long id, PermissionUpdateModel updateModel)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await permissionApiService.PutAsync(id, updateModel)
        });
    }

    [HttpDelete("{id:long}")]
    public async ValueTask<IActionResult> DeleteAsync(long id)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await permissionApiService.DeleteAsync(id)
        });
    }

    [HttpGet("{id:long}")]
    public async ValueTask<IActionResult> GetAsync(long id)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await permissionApiService.GetAsync(id)
        });
    }

    [HttpGet]
    public async ValueTask<IActionResult> GetAllAsync(
        [FromQuery] PaginationParams @params,
        [FromQuery] Filter filter,
        [FromQuery] string search = null)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await permissionApiService.GetAsync(@params, filter, search)
        });
    }
}