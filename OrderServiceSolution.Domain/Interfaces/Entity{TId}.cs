namespace OrderServiceSolution.Domain.Interfaces;

public abstract class Entity<TId> : IEquatable<Entity<TId>>
{
    protected Entity() : this(default)
    {
        
    }
    
    protected Entity(TId? id)
    {
        Id = id;
    }
    
    public TId? Id { get; }

    public bool Equals(Entity<TId>? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        
        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (GetType() != obj.GetType()) return false;

        var otherEntity = (Entity<TId>)obj;
        return Id != null && Id.Equals(otherEntity.Id);
    }

    public override int GetHashCode()
    {
        if (Id != null) return Id.GetHashCode();
        return 0;
    }
}