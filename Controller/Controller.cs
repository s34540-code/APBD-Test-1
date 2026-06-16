using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTO;
using WebApplication2.Repository;
using WebApplication2.Service;
using WebApplication2.Status;

namespace WebApplication2.Controller;

[ApiController]
[Route("api/stores")]
public class Controller:ControllerBase
{
    private readonly IService service;

    public Controller(IService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetStores()
    {
        var stores = await service.getAllStores();

      
        
        return Ok(stores);
    }


    [HttpPost]
    public async Task<IActionResult> addNewStorewithBooks([FromBody] RequestStoreDto requestStoreDto)
    {
        var result = await service.AddNewStore(requestStoreDto);

        if (result == PostStatus.STORE_CONFLICT || result == PostStatus.STORE_CONFLICT)
        {
            return Conflict();
        }

      
        return Ok();
        
    }
}