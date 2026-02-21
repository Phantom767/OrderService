namespace OrderServiceSolution.Domain.Interfaces;

public interface IActorAuditable
{
    Guid? CreatedBy { get; set; }
    
    Guid? UpdatedBy { get; set; }
}