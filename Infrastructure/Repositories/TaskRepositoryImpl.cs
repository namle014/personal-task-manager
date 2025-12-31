using Domain.ValueObjects;
using Application.Ports;
using Infrastructure.Persistence;
using TaskStatus = Domain.ValueObjects.TaskStatus;
using Task = Domain.Entities.Task;

namespace Infrastructure.Repositories
{
    public sealed class TaskRepositoryImpl : ITaskRepository
    {
        private readonly InMemoryDatabase _database;

        public TaskRepositoryImpl()
        {
            _database = InMemoryDatabase.Instance;
        }

        public void Save(Task task)
        {
            if (task is null)
                throw new ArgumentNullException(nameof(task));

            // Nếu task đã tồn tại thì update, không thì add
            var existing = _database.GetById(task.Id);
            if (existing is not null)
            {
                _database.Update(task);
            }
            else
            {
                _database.Add(task);
            }
        }

        public Task? FindById(TaskId id)
        {
            if (id is null)
                throw new ArgumentNullException(nameof(id));

            return _database.GetById(id);
        }

        public List<Task> FindByStatus(TaskStatus status)
        {
            if (status is null)
                throw new ArgumentNullException(nameof(status));

            return _database.GetByStatus(status);
        }

        public List<Task> FindAll()
        {
            return _database.GetAll();
        }

        public void Delete(TaskId id)
        {
            if (id is null)
                throw new ArgumentNullException(nameof(id));

            _database.Remove(id);
        }
    }
}
