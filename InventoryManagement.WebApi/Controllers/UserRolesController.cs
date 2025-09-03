using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Service.Configurations;
using InventoryManagement.WebApi.ApiServices.UserRoles;
using InventoryManagement.WebApi.Models.Commons;
using InventoryManagement.WebApi.Models.UserRoles;

namespace InventoryManagement.WebApi.Controllers;

public class UserRolesController(IUserRoleApiService userRoleService) : BaseController
{
    [HttpPost]
    public async ValueTask<IActionResult> PostAsync(UserRoleCreateModel createModel)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await userRoleService.PostAsync(createModel)
        });
    }

    [HttpPut("{id:long}")]
    public async ValueTask<IActionResult> PutAsync(long id, UserRoleUpdateModel updateModel)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await userRoleService.PutAsync(id, updateModel)
        });
    }

    [HttpDelete("{id:long}")]
    public async ValueTask<IActionResult> DeleteAsync(long id)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await userRoleService.DeleteAsync(id)
        });
    }

    [HttpGet("{id:long}")]
    public async ValueTask<IActionResult> GetAsync(long id)
    {
        return Ok(new Response
        {
            StatusCode = 200,
            Message = "Ok",
            Data = await userRoleService.GetAsync(id)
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
            Data = await userRoleService.GetAsync(@params, filter, search)
        });
    }
}