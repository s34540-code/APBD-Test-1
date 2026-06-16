using System.Collections;

namespace WebApplication2.DTO;

public class GetAllStoresDto
{
    public string Code { get; set; }
    public string Name { get; set; }

    public List<GetBooksDto> books { get; set; }
}