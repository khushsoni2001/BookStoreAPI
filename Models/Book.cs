using System.ComponentModel.DataAnnotations;
namespace BookStoreApi.Models;

public class Book
{
    public int Id{get ; set; }
    
    [Required(ErrorMessage = "Title is required")] 
    public string Title { get; set; } = string.Empty;
    
    [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage = "name must be letters only")]
    [Required(ErrorMessage = "Author is required")]
    public string Author { get; set; } = string.Empty;
    
    [Range(10,600,ErrorMessage = "price must be between 10 and 600")]
    public decimal Price{get; set;}
}