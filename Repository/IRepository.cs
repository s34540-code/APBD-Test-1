using WebApplication2.DTO;
using WebApplication2.Status;

namespace WebApplication2.Repository;

public interface IRepository
{
    Task <List<GetAllStoresDto>> GetAllStores();
    
    Task <PostStatus> AddNewStore(RequestStoreDto requestStoreDto);
}