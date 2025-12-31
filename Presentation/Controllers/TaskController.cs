using Application.DTOs;
using Application.UseCases;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Presentation.DTOs;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly CreateTaskUseCase _createTaskUseCase;
        private readonly UpdateTaskStatusUseCase _updateTaskStatusUseCase;
        private readonly GetTasksByStatusUseCase _getTasksByStatusUseCase;
        private readonly DeleteTaskUseCase _deleteTaskUseCase;

        public TaskController(
            CreateTaskUseCase createTaskUseCase,
            UpdateTaskStatusUseCase updateTaskStatusUseCase,
            GetTasksByStatusUseCase getTasksByStatusUseCase,
            DeleteTaskUseCase deleteTaskUseCase)
        {
            _createTaskUseCase = createTaskUseCase ?? throw new ArgumentNullException(nameof(createTaskUseCase));
            _updateTaskStatusUseCase = updateTaskStatusUseCase ?? throw new ArgumentNullException(nameof(updateTaskStatusUseCase));
            _getTasksByStatusUseCase = getTasksByStatusUseCase ?? throw new ArgumentNullException(nameof(getTasksByStatusUseCase));
            _deleteTaskUseCase = deleteTaskUseCase ?? throw new ArgumentNullException(nameof(deleteTaskUseCase));
        }

        [HttpPost]
        [ProducesResponseType(typeof(TaskHttpResponse), StatusCodes.Status201Created)]
        public IActionResult CreateTask([FromBody] CreateTaskHttpRequest httpRequest)
        {
            try
            {
                var request = new CreateTaskRequest
                {
                    Title = httpRequest.Title,
                    Description = httpRequest.Description
                };

                var result = _createTaskUseCase.Execute(request);

                var response = TaskHttpResponse.FromApplicationDto(result);

                return CreatedAtAction(nameof(GetTaskById), new { id = response.Id }, response);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TaskHttpResponse), StatusCodes.Status200OK)]
        public IActionResult GetTaskById(Guid id)
        {
            try
            {
                var taskId = Domain.ValueObjects.TaskId.From(id);
                var repository = HttpContext.RequestServices
                    .GetRequiredService<Application.Ports.ITaskRepository>();

                var task = repository.FindById(taskId);
                if (task is null)
                    return NotFound(new { error = $"Task {id} not found" });

                var dto = Application.DTOs.TaskResponse.FromEntity(task);
                var response = TaskHttpResponse.FromApplicationDto(dto);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        [ProducesResponseType(typeof(TaskHttpResponse), StatusCodes.Status200OK)]
        public IActionResult UpdateTaskStatus(Guid id, [FromBody] UpdateTaskStatusHttpRequest httpRequest)
        {
            try
            {
                var request = new UpdateTaskStatusRequest
                {
                    TaskId = id,
                    NewStatus = httpRequest.Status
                };

                var result = _updateTaskStatusUseCase.Execute(request);

                var response = TaskHttpResponse.FromApplicationDto(result);

                return Ok(response);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(List<TaskHttpResponse>), StatusCodes.Status200OK)]
        public IActionResult GetTasksByStatus(string status)
        {
            try
            {
                var request = new GetTasksByStatusRequest
                {
                    Status = status
                };

                var results = _getTasksByStatusUseCase.Execute(request);

                var responses = results
                    .Select(TaskHttpResponse.FromApplicationDto)
                    .ToList();

                return Ok(responses);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult DeleteTask(Guid id)
        {
            try
            {
                var request = new DeleteTaskRequest
                {
                    TaskId = id
                };

                _deleteTaskUseCase.Execute(request);

                return NoContent();
            }
            catch (DomainException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
