using Microsoft.Data.SqlClient;
using ToDoWebAPI.Data;
using ToDoWebAPI.Model;


namespace ToDoWebAPI.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly DBContext _dbContext;

        public TodoRepository(DBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Todo>> GetAllTodoAsync()
        {
            var query = "SELECT Id, Title, IsCompleted, CreatedAt, UpdatedAt FROM Todos ORDER BY CreatedAt DESC";
            return await _dbContext.ExecuteQueryListAsync(query, MapTodo);
        }

        public async Task<Todo> GetTodoByIdAsync(int id)
        {
            var query = "SELECT Id, Title, IsCompleted, CreatedAt, UpdatedAt FROM Todos WHERE Id = @Id";
            var parameters = new[] { new SqlParameter("@Id", id) };
            return await _dbContext.ExecuteQueryAsync(query, MapTodo, parameters);
        }

        public async Task<int> CreateTodoAsync(Todo todo)
        {
            var query = @"
                INSERT INTO Todos (Title, IsCompleted, CreatedAt, UpdatedAt) 
                VALUES (@Title, @IsCompleted, @CreatedAt, @UpdatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            var parameters = new[]
            {
                new SqlParameter("@Title", todo.Title),
                new SqlParameter("@IsCompleted", todo.IsCompleted),
                new SqlParameter("@CreatedAt", todo.CreatedAt),
                new SqlParameter("@UpdatedAt", todo.UpdatedAt)
            };

            return await _dbContext.ExecuteQueryAsync(query, reader => reader.GetInt32(0), parameters);
        }

        public async Task<int> UpdateTodoAsync(Todo todo)
        {
            var query = @"
                UPDATE Todos 
                SET Title = @Title, IsCompleted = @IsCompleted, UpdatedAt = @UpdatedAt 
                WHERE Id = @Id";

            var parameters = new[]
            {
                new SqlParameter("@Id", todo.Id),
                new SqlParameter("@Title", todo.Title),
                new SqlParameter("@IsCompleted", todo.IsCompleted),
                new SqlParameter("@UpdatedAt", DateTime.Now)
            };

            return await _dbContext.ExecuteNonQueryAsync(query, parameters);
        }

        public async Task<int> DeleteTodoAsync(int id)
        {
            var query = "DELETE FROM Todos WHERE Id = @Id";
            var parameters = new[] { new SqlParameter("@Id", id) };
            return await _dbContext.ExecuteNonQueryAsync(query, parameters);
        }

        private Todo MapTodo(SqlDataReader reader)
        {
            return new Todo
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                IsCompleted = reader.GetBoolean(2),
                CreatedAt = reader.GetDateTime(3),
                UpdatedAt = reader.GetDateTime(4)
            };
        }

      

        
    }
}