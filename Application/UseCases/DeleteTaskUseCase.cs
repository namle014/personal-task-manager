using Application.DTOs;
using Application.Ports;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Application.UseCases
{
    public sealed class DeleteTaskUseCase
    {
        private readonly ITaskRepository _repository;

        public DeleteTaskUseCase(ITaskRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public void Execute(DeleteTaskRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var taskId = TaskId.From(request.TaskId);

            var task = _repository.FindById(taskId);
            if (task is null)
                throw new DomainException($"Task with ID {request.TaskId} not found");

            _repository.Delete(taskId);
        }
    }
}
