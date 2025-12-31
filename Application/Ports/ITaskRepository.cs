using Domain.ValueObjects;
using TaskStatus = Domain.ValueObjects.TaskStatus;
using Task = Domain.Entities.Task;

namespace Application.Ports
{
    public interface ITaskRepository
    {
        void Save(Task task);
        Task? FindById(TaskId id);
        List<Task> FindByStatus(TaskStatus status);
        List<Task> FindAll();
        void Delete(TaskId id);
    }
}
