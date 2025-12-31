using Domain.ValueObjects;
using TaskStatus = Domain.ValueObjects.TaskStatus;
using Task = Domain.Entities.Task;

namespace Infrastructure.Persistence
{
    public sealed class InMemoryDatabase
    {
        private static InMemoryDatabase? _instance;
        private static readonly object _lock = new();

        private readonly Dictionary<TaskId, Task> _tasks = new();

        private InMemoryDatabase() { }

        public static InMemoryDatabase Instance
        {
            get
            {
                if (_instance is null)
                {
                    lock (_lock)
                    {
                        _instance ??= new InMemoryDatabase();
                    }
                }
                return _instance;
            }
        }

        public void Add(Task task)
        {
            if (task is null)
                throw new ArgumentNullException(nameof(task));

            _tasks[task.Id] = task;
        }

        public void Update(Task task)
        {
            if (task is null)
                throw new ArgumentNullException(nameof(task));

            if (!_tasks.ContainsKey(task.Id))
                throw new InvalidOperationException($"Task {task.Id} does not exist");

            _tasks[task.Id] = task;
        }

        public Task? GetById(TaskId id)
        {
            return _tasks.TryGetValue(id, out var task) ? task : null;
        }

        public List<Task> GetAll()
        {
            return _tasks.Values.ToList();
        }

        public List<Task> GetByStatus(TaskStatus status)
        {
            return _tasks.Values
                .Where(t => t.Status.Equals(status))
                .ToList();
        }

        public void Remove(TaskId id)
        {
            _tasks.Remove(id);
        }

        public void Clear()
        {
            _tasks.Clear();
        }
    }
}
