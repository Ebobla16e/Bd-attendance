using Npgsql;
using pgSQL;

public class RoleChecker
{
    private readonly int _userId;

    public RoleChecker(int userId)
    {
        _userId = userId;
    }

    public string? GetUserRole()
    {
        using var conn = Database.GetConnection();
        conn.Open();

        string query = @"
            SELECT ""Roles"".""Name""
            FROM ""Users""
            JOIN ""Roles"" ON ""Users"".""RoleID"" = ""Roles"".""RoleID""
            WHERE ""Users"".""UserID"" = @userId;
        ";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("userId", _userId);
        object? result = cmd.ExecuteScalar();

        return result?.ToString();
    }

    public bool IsRole(string roleName)
    {
        return string.Equals(GetUserRole(), roleName, StringComparison.OrdinalIgnoreCase);
    }
}
