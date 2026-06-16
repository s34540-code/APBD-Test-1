using Microsoft.Data.SqlClient;
using WebApplication2.DTO;
using WebApplication2.Status;

namespace WebApplication2.Repository;

public class Repository:IRepository
{
    private readonly string _connectionString;

    public Repository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string is null");
    }

    public async Task<List<GetAllStoresDto>> GetAllStores()
    {
        await using var connection = new SqlConnection(_connectionString);
        
        await connection.OpenAsync();
        
        
        List<GetAllStoresDto> stores = new List<GetAllStoresDto>();


        const string sqlStore = @"SELECT 
                        s.Code , s.Name,
                         b.Id , b.Title , b.Synopsis , b.BasePrice,
                        g.Name , a.Name , sb.Stock,
                        sb.SellingPrice 
                                        FROM Stores s
                                   LEFT JOIN StoreBooks sb ON sb.StoreCode = s.Code 
                                    JOIN Books b ON b.Id = sb.BookId
                                    JOIN Genres g ON g.Id = b.GenreId 
                                    JOIN Authors a ON a.Id = b.AuthorId";
        
        var byStoreId = new Dictionary<String,GetAllStoresDto>();

        await using (var command = new SqlCommand(sqlStore, connection))
        {
           await using var reader = await command.ExecuteReaderAsync();
           while (await reader.ReadAsync())
           {
               var store_id = reader.GetString(0);

               if (!byStoreId.TryGetValue(store_id, out var store))
               {
                   store = new GetAllStoresDto
                   {
                       Code = store_id,
                       Name = reader.GetString(1),
                       books = new List<GetBooksDto>()
                   };
                   byStoreId.Add(store_id, store);
               }

               if (!reader.IsDBNull(2))
               {
                   store.books.Add(
                       new GetBooksDto
                       {
                           Id = reader.GetInt32(2),
                           Title = reader.GetString(3),
                           Synopsis = reader.IsDBNull(4) ? null : reader.GetString(4),
                           BasePrice = reader.GetDecimal(5),
                           genre = reader.GetString(6),
                           author = reader.GetString(7),
                           stock = reader.GetInt32(8),
                           sellingPrice = reader.GetDecimal(9)
                       });
               }

           }
        }
        
        
        var result = byStoreId.Values.ToList();
        
        return result;
        
        
        
    }

   

    public async Task<PostStatus> AddNewStore(RequestStoreDto requestStoreDto)
    {
       await using var connection = new SqlConnection(_connectionString);

       await connection.OpenAsync();
       
       const string store_check = @"SELECT s.Code FROM Stores s WHERE s.Code = @code";


       await using (var command = new SqlCommand(store_check, connection))
       {
           command.Parameters.AddWithValue("@code", requestStoreDto.Code);
           
           var storeId = await command.ExecuteScalarAsync();

           if (storeId is not null)
           {
               return Status.PostStatus.STORE_CONFLICT;
           }
           
       }
       const string book_check = @"SELECT b.Id FROM Books b";

       await using (var command = new SqlCommand(book_check, connection))
       {
           var books = requestStoreDto.Books;

           foreach (var book in books)
           {
               command.Parameters.AddWithValue("@bookId", book.Id);
               
               var bookId = await command.ExecuteScalarAsync();

               if (bookId is not null)
               {
                   return PostStatus.BOOK_CONFLICT;
               }
           }

       }
       
       const string insertData = @"INSERT INTO Stores(Code,Name) VALUES (@code,@name)";

       await using (var command = new SqlCommand(insertData, connection))
       {
           command.Parameters.AddWithValue("@code", requestStoreDto.Code);
           command.Parameters.AddWithValue("@name", requestStoreDto.Name);
           await command.ExecuteNonQueryAsync();
       }

       const string insertStoreBook = @"INSERT INTO StoreBooks(BookId,StoreCode,Stock,SellingPrice)
                                    VALUES (@bookId, @StoreCode, @Stock, @SellingPrice)";


       for (int i = 0; i < requestStoreDto.Books.Count; i++)
       {
           await using (var command = new SqlCommand(insertStoreBook, connection))
                  {
                    
                    command.Parameters.AddWithValue("@bookId", requestStoreDto.Books[i].Id);
                    command.Parameters.AddWithValue("@StoreCode", requestStoreDto.Code);
                    command.Parameters.AddWithValue("@Stock", requestStoreDto.Books[i].stock);
                    command.Parameters.AddWithValue("@SellingPrice", requestStoreDto.Books[i].sellingPrice);
                    
                    await command.ExecuteNonQueryAsync();

                  }
           
       }


       return PostStatus.ADDED;






    }
}