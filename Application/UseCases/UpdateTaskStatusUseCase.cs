using Application.DTOs;
using Application.Ports;
using Domain.Exceptions;
using Domain.ValueObjects;
using TaskStatus = Domain.ValueObjects.TaskStatus;

namespace Application.UseCases
{
    public sealed class UpdateTaskStatusUseCase
    {
        private readonly ITaskRepository _repository;

        public UpdateTaskStatusUseCase(ITaskRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public TaskResponse Execute(UpdateTaskStatusRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var taskId = TaskId.From(request.TaskId);
            var task = _repository.FindById(taskId);

            if (task is null)
                throw new DomainException($"Task with ID {request.TaskId} not found");

            var newStatus = TaskStatus.From(request.NewStatus);

            task.UpdateStatus(newStatus);

            _repository.Save(task);

            return TaskResponse.FromEntity(task);
        }
    }
}
