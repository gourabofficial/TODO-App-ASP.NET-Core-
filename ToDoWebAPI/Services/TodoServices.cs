using ToDoWebAPI.Model;
using ToDoWebAPI.Repositories;

namespace ToDoWebAPI.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<object> CreateTodoAsync(Todo todo, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
                return new { success = false, message = "Title is required" };

            todo.CreatedAt = DateTime.Now;
            todo.UpdatedAt = DateTime.Now;

            var id = await _repository.CreateTodoAsync(todo);
            return new { success = true, message = "Todo created successfully", id };
        }

        public async Task<object> GetFilteredTodosAsync(TodoFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var todos = await _repository.GetAllTodoAsync();

            if (filter?.IsCompleted.HasValue == true)
                todos = todos.Where(t => t.IsCompleted == filter.IsCompleted).ToList();

            return new { success = true, data = todos, count = todos.Count };
        }

        public async Task<object> UpdateTodoAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return new { success = false, message = "Invalid ID" };

            if (string.IsNullOrWhiteSpace(request.Title))
                return new { success = false, message = "Title is required" };

            var todo = new Todo { Id = id, Title = request.Title, IsCompleted = request.IsCompleted, UpdatedAt = DateTime.Now };
            var result = await _repository.UpdateTodoAsync(todo);

            return result > 0
                ? new { success = true, message = "Todo updated successfully" }
                : new { success = false, message = "Todo not found" };
        }

        public async Task<object> DeleteTodoAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return new { success = false, message = "Invalid ID" };

            var result = await _repository.DeleteTodoAsync(id);

            return result > 0
                ? new { success = true, message = "Todo deleted successfully" }
                : new { success = false, message = "Todo not found" };
        }
    }
}
