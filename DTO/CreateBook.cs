namespace BookStoreApi.DTO;

public class CreateBook
{
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
}