using Microsoft.AspNetCore.Mvc;
using ToDoWebAPI.Model;
using ToDoWebAPI.Services;

namespace ToDoWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpPost]
        public async Task<IActionResult> AddTodo([FromBody] CreateTodoRequest request, CancellationToken cancellationToken)
        {
            var result = await _todoService.CreateTodoAsync(new Todo { Title = request.Title }, cancellationToken);
            return Ok(result);
        }

        [HttpPost("filter")]
        public async Task<IActionResult> FilterTodo([FromBody] TodoFilterRequest filter, CancellationToken cancellationToken)
        {
            var result = await _todoService.GetFilteredTodosAsync(filter, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] UpdateTodoRequest request, CancellationToken cancellationToken)
        {
            var result = await _todoService.UpdateTodoAsync(id, request, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id, CancellationToken cancellationToken)
        {
            var result = await _todoService.DeleteTodoAsync(id, cancellationToken);
            return Ok(result);
        }
    }
}
