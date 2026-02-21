namespace OrderServiceSolution.Domain.Interfaces;

public interface IAuditableSoftDelete
{
    bool IsDeleted { get; set; }
    
    Guid? DeletedBy { get; set; }
    
    DateTime? DeletedAt { get; set; }
}