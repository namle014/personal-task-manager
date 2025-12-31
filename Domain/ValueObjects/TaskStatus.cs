namespace Domain.ValueObjects
{
    public sealed class TaskStatus : IEquatable<TaskStatus>
    {
        public string Value { get; }

        public static readonly TaskStatus Todo = new("TODO");
        public static readonly TaskStatus Doing = new("DOING");
        public static readonly TaskStatus Done = new("DONE");

        private static readonly List<TaskStatus> ValidStatuses = new() { Todo, Doing, Done };

        private TaskStatus(string value)
        {
            Value = value;
        }

        public static TaskStatus From(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Status cannot be empty", nameof(value));

            var status = ValidStatuses.FirstOrDefault(s =>
                s.Value.Equals(value, StringComparison.OrdinalIgnoreCase));

            if (status is null)
                throw new ArgumentException($"Invalid status: {value}. Valid values: TODO, DOING, DONE");

            return status;
        }

        public bool CanTransitionTo(TaskStatus newStatus)
        {
            if (this.Equals(Done) && newStatus.Equals(Todo))
                return false;

            return true;
        }

        public bool Equals(TaskStatus? other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object? obj) => Equals(obj as TaskStatus);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value;
    }
}
