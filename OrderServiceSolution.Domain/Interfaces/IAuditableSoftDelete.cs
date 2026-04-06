namespace OrderServiceSolution.Domain.Interfaces;

public interface IAuditableSoftDelete
{
    public bool IsDeleted { get; set; }
    
    public Guid? DeletedBy { get; set; }
    
    public DateTime? DeletedAt { get; set; }
}