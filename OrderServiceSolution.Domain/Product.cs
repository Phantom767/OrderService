using OrderServiceSolution.Domain.Interfaces;

namespace OrderServiceSolution.Domain;

public class Product : Dictionary
{
    public string? Name { get; set; }
    
    public decimal Price { get; set; }
    
    public string? MadeBy { get; set; }
    
    public string? Description { get; set; }
    
    public string? Colour { get; set; }
    
    public int? Size { get; set; }
}