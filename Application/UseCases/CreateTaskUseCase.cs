using Application.DTOs;
using Application.Ports;
using Task = Domain.Entities.Task;

namespace Application.UseCases
{
    public sealed class CreateTaskUseCase
    {
        private readonly ITaskRepository _repository;

        public CreateTaskUseCase(ITaskRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public TaskResponse Execute(CreateTaskRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var task = Task.Create(
                title: request.Title,
                description: request.Description
            );

            _repository.Save(task);

            return TaskResponse.FromEntity(task);
        }
    }
}
