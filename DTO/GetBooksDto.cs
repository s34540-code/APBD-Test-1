namespace WebApplication2.DTO;

public class GetBooksDto
{
    public int Id{get;set;}
    public string Title { get; set; }
    public string? Synopsis{get;set;}
    public decimal BasePrice { get; set; }
    public string genre { get; set; }
    public string author { get; set; }
    public int stock {get;set;}
    public decimal sellingPrice {get;set;}
}