using Application.DTOs;
using Application.Ports;
using TaskStatus = Domain.ValueObjects.TaskStatus;

namespace Application.UseCases
{
    public sealed class GetTasksByStatusUseCase
    {
        private readonly ITaskRepository _repository;

        public GetTasksByStatusUseCase(ITaskRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public List<TaskResponse> Execute(GetTasksByStatusRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var status = TaskStatus.From(request.Status);

            var tasks = _repository.FindByStatus(status);

            return tasks.Select(TaskResponse.FromEntity).ToList();
        }
    }
}
