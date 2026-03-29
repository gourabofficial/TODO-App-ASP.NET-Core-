using ToDoWebAPI.Model;

namespace ToDoWebAPI.Services
{
    public interface ITodoService
    {
        Task<object> CreateTodoAsync(Todo todo, CancellationToken cancellationToken = default);
        Task<object> GetFilteredTodosAsync(TodoFilterRequest filter, CancellationToken cancellationToken = default);
        Task<object> UpdateTodoAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default);
        Task<object> DeleteTodoAsync(int id, CancellationToken cancellationToken = default);
    }
}
