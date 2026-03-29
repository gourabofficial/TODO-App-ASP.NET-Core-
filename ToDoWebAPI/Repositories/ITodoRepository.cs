using ToDoWebAPI.Model;

namespace ToDoWebAPI.Repositories
{
    public interface ITodoRepository
    {
        Task<List<Todo>> GetAllTodoAsync();
        Task<Todo> GetTodoByIdAsync(int id);
        Task<int> CreateTodoAsync(Todo todo);
        Task<int> UpdateTodoAsync(Todo todo);
        Task<int> DeleteTodoAsync(int id);

    }
}
