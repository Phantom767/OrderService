namespace OrderServiceSolution.Application.Interceptors;

public interface IAuditable
{
    DateTime CreatedOn { get; set; }
    DateTime? UpdatedOn { get; set; }
    bool IsDeleted { get; set; }
}