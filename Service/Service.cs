using WebApplication2.DTO;
using WebApplication2.Repository;
using WebApplication2.Status;

namespace WebApplication2.Service;

public class Service:IService
{
    private readonly IRepository _repository;

    public Service(IRepository repository)
    {
        _repository = repository;
    }

    public Task<List<GetAllStoresDto>> getAllStores()
    {
        return _repository.GetAllStores();
    }

    public Task<PostStatus> AddNewStore(RequestStoreDto requestStoreDto)
    {
      return _repository.AddNewStore(requestStoreDto);
    }
}