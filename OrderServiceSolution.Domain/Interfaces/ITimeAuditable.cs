namespace OrderServiceSolution.Domain.Interfaces;

public interface ITimeAuditable
{
    DateTime CreatedAt { get; set; }
    
    DateTime UpdatedAt { get; set; }
}