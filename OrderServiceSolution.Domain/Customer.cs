using OrderServiceSolution.Domain.Interfaces;

namespace OrderServiceSolution.Domain;

public class Customer : Entity
{
    public required string Name { get; set; }
    
    public required string Address { get; set; }
    
    public string? Email { get; set; }
    
    public required string PhoneNumber { get; set; }
}