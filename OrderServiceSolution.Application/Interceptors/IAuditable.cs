namespace OrderServiceSolution.Application.Interceptors;

public interface IAuditable
{
    public DateTime CreatedOn { set; }
    public DateTime? UpdatedOn { set; }
    public bool IsDeleted { get; set; }
}