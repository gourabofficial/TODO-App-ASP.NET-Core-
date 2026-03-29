using Microsoft.Data.SqlClient;

namespace ToDoWebAPI.Data
{
    public class DBContext
    {
        private readonly string _connectionString;

        public DBContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<T> ExecuteQueryAsync<T>(string query, Func<SqlDataReader, T> map, SqlParameter[] parameters = null)
        {
            using (var connection = GetConnection() as SqlConnection)
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                            return map(reader);
                    }
                }
            }
            return default;
        }

        public async Task<List<T>> ExecuteQueryListAsync<T>(string query, Func<SqlDataReader, T> map, SqlParameter[] parameters = null)
        {
            var results = new List<T>();
            using (var connection = GetConnection() as SqlConnection)
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            results.Add(map(reader));
                    }
                }
            }
            return results;
        }

        public async Task<int> ExecuteNonQueryAsync(string query, SqlParameter[] parameters = null)
        {
            using (var connection = GetConnection() as SqlConnection)
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
