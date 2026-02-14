using System.ComponentModel.DataAnnotations;

namespace Products.Models;

public class CreateProductDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    [MaxLength(500)]
    public string? Description { get; set; }
    [Required]
    public decimal Price { get; set; }
    
}