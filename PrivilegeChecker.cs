using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pgSQL
{
    public class PrivilegeChecker
    {
        private readonly int _userId;

        public PrivilegeChecker(int userId)
        {
            _userId = userId;
        }

        public List<string> GetUserPrivileges()
        {
            List<string> privileges = new List<string>();
            using var conn = Database.GetConnection();
            conn.Open();

            string query = @"
            SELECT ""Priveleges"".""PrivilegeType""
            FROM ""Users_Priveleges""
            JOIN ""Priveleges"" ON ""Users_Priveleges"".""Priveleges_PrivilegeID"" = ""Priveleges"".""PrivilegeID""
                WHERE ""Users_Priveleges"".""Users_UserID"" = @userId;
            ";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("userId", _userId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                privileges.Add(reader.GetString(0));
            }

            return privileges;
        }

        public bool HasPrivilege(string requiredPrivilege)
        {
            return GetUserPrivileges().Contains(requiredPrivilege);
        }
    }
}