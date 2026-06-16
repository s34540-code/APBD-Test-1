using WebApplication2.DTO;
using WebApplication2.Status;

namespace WebApplication2.Service;

public interface IService
{
    Task<List<GetAllStoresDto>> getAllStores();
    
    Task<PostStatus> AddNewStore(RequestStoreDto requestStoreDto);
}