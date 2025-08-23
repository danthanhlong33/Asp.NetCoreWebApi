namespace Ordering.Domain.SeedWork
{
    public abstract class Entity
    {
        int? _requestHashCode;
        public virtual int Id { get; protected set; }

        public bool IsTransient() => Id == default;

        public override int GetHashCode()
        {
            if (!IsTransient())
            {
                if (!_requestHashCode.HasValue)
                {
                    _requestHashCode = Id.GetHashCode() ^ 31;
                }

                return _requestHashCode.Value;
            }

            return base.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is Entity)) return false;

            if (ReferenceEquals(this, obj)) return true;

            if (IsTransient() || ((Entity)obj).IsTransient()) return false;

            return this.Id == ((Entity)obj).Id;
        }

        public static bool operator ==(Entity left, Entity right)
        {
            if (right.Equals(null)) return left.Equals(null);

            return left.Equals(right);
        }

        public static bool operator !=(Entity left, Entity right)
        {
            return !(left == right);
        }
    }
}
