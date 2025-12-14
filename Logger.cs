using Npgsql;
using System;
using System.Threading.Tasks;

namespace pgSQL
{
    public class Logger
    {
        public async Task LogChangeAsync(
            string tableName,
            string operation,
            string recordId,
            string changedBy,
            object? oldData = null,
            object? newData = null)
        {
            using (NpgsqlConnection conn = Database.GetConnection())
            {
                await conn.OpenAsync();

                NpgsqlCommand cmd = new NpgsqlCommand(@"
                    INSERT INTO public.log (table_name, operation, record_id, changed_by, old_data, new_data)
                    VALUES (@table, @op, @id, @user, @old, @new)", conn);

                cmd.Parameters.AddWithValue("table", tableName);
                cmd.Parameters.AddWithValue("op", operation);
                cmd.Parameters.AddWithValue("id", recordId);
                cmd.Parameters.AddWithValue("user", changedBy);

                // Исправленные тернарные операторы:
                cmd.Parameters.AddWithValue("old", oldData != null ? oldData.ToString() : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("new", newData != null ? newData.ToString() : (object)DBNull.Value);

                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}