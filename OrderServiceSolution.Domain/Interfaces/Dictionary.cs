namespace OrderServiceSolution.Domain.Interfaces;

public abstract class Dictionary : Entity, IAuditableSoftDelete
{
    public bool IsDeleted { get; set; }
 
    public Guid? DeletedBy { get; set; }
    
    public DateTime? DeletedAt { get; set; }
}