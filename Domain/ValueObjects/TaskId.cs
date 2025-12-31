namespace Domain.ValueObjects
{
    public sealed class TaskId : IEquatable<TaskId>
    {
        public Guid Value { get; }

        private TaskId(Guid value)
        {
            Value = value;
        }

        public static TaskId Create() => new(Guid.NewGuid());

        public static TaskId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("TaskId cannot be empty", nameof(value));

            return new TaskId(value);
        }

        public bool Equals(TaskId? other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value);
        }

        public override bool Equals(object? obj) => Equals(obj as TaskId);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value.ToString();
    }
}
