using Npgsql;
using System.Data;
using System.Windows.Forms;

namespace pgSQL
{
    public static class Database
    {
        public static readonly string ConnectionString = "Server=localhost;Port=5432;UserID=postgres;Password=1234;Database=kibirev;";
        static Dictionary<string, NpgsqlDataAdapter> dataAdapters = new Dictionary<string, NpgsqlDataAdapter>();
        static Dictionary<string, DataTable> dataTables = new Dictionary<string, DataTable>();

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        private static readonly Dictionary<string, Dictionary<string, string>> ColumnHeaders =
            new()
            {
                ["Person"] = new Dictionary<string, string>
                {
                    ["PersonID"] = "ID",
                    ["FirstName"] = "Имя",
                    ["MiddleName"] = "Отчество",
                    ["LastName"] = "Фамилия",
                    ["Birth"] = "Дата рождения",
                    ["Place"] = "Место рождения",
                    ["Address"] = "Адрес",
                    ["Phone"] = "Телефон",
                    ["Picture"] = "Фото",
                    ["Passport"] = "Паспорт",
                    ["PassportDate"] = "Дата выдачи паспорта",
                    ["Region"] = "Кем выдан",
                    ["DocNumber"] = "№ приказа",
                    ["Enter"] = "№ студ. билета",
                    ["ISBN"] = "№ чит. билета",
                    ["Comment"] = "Комментарий",
                    ["GroupID"] = "Группа",
                    ["SpecialtyID"] = "Специальность"
                },

                ["Attestation"] = new Dictionary<string, string>
                {
                    ["AttestationID"] = "ID",
                    ["PersonID"] = "Студент",
                    ["CourseWork"] = "Курсовая",
                    ["DateWork"] = "Дата курсовой",
                    ["Examination"] = "Экзамен",
                    ["DateExam"] = "Дата экзамена",
                    ["SubjectID"] = "Дисциплина"
                },

                ["Attendance"] = new Dictionary<string, string>
                {
                    ["AttendanceID"] = "ID",
                    ["Document"] = "Дата пропуска",
                    ["Out"] = "Кол-во пропущенных часов",
                    ["PersonID"] = "Студент",
                    ["SubjectID"] = "Дисциплина",
                },

                ["Group"] = new Dictionary<string, string>
                {
                    ["GroupID"] = "ID",
                    ["Department"] = "Номер учебной группы",
                },

                ["Specialty"] = new Dictionary<string, string>
                {
                    ["SpecialtyID"] = "ID",
                    ["NameID"] = "Код специальности",
                    ["Sign"] = "Уровень подготовки",
                },

                ["Subject"] = new Dictionary<string, string>
                {
                    ["SubjectID"] = "ID",
                    ["Code"] = "Код дисциплины",
                    ["CountHours"] = "Кол-во часов",
                },
            };



        public static void LoadData(NpgsqlConnection connection, string tableName, DataGridView dataGridView)
        {
            using (NpgsqlConnection conn = connection)
            {
                var da = new NpgsqlDataAdapter($@"SELECT * FROM ""{tableName}""", conn);
                var cmdBuilder = new NpgsqlCommandBuilder(da);

                var dt = new DataTable();
                da.Fill(dt);

                dataAdapters[tableName] = da;
                dataTables[tableName] = dt;

                dataGridView.AutoGenerateColumns = true;
                dataGridView.DataSource = dt;

                // Применяем русские заголовки, не меняя имен столбцов DataTable
                if (ColumnHeaders.TryGetValue(tableName, out var map))
                {
                    foreach (DataGridViewColumn col in dataGridView.Columns)
                    {
                        // Важно: используем DataPropertyName (это имя столбца в DataTable)
                        var key = col.DataPropertyName;
                        if (map.TryGetValue(key, out var header))
                            col.HeaderText = header;
                    }
                }
            }
        }


        public static void AddComboBoxColumn(DataGridView dgv, string columnName, string foreignTable, string valueMember, string displayMember)
        {
            // Загрузка данных справочника
            using var conn = Database.GetConnection();
            conn.Open();
            var da = new NpgsqlDataAdapter($"SELECT \"{valueMember}\", \"{displayMember}\" FROM \"{foreignTable}\"", conn);
            var dt = new DataTable();
            da.Fill(dt);

            // Создание ComboBox-колонки
            var combo = new DataGridViewComboBoxColumn
            {
                DataPropertyName = columnName,
                HeaderText = columnName,
                Name = columnName,
                DataSource = dt,
                ValueMember = valueMember,
                DisplayMember = displayMember,
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
            };

            // Заменяем колонку
            int colIndex = dgv.Columns[columnName]?.Index ?? -1;
            if (colIndex >= 0)
            {
                dgv.Columns.RemoveAt(colIndex);
                dgv.Columns.Insert(colIndex, combo);
            }
        }


        public static void ApplyComboBoxes(DataGridView dgv, string tableName)
        {
            if (tableName == "Object")
            {
                // ComboBox для CommunicationType
                AddComboBoxColumn(dgv, "CommunicationTypeID", "CommunicationType", "CommunicationTypeID", "Name");

                // ComboBox для HouseType
                AddComboBoxColumn(dgv, "TypeHouseID", "HouseType", "TypeHouseID", "Name");
            }
            else if (tableName == "Action")
            {
                AddComboBoxColumn(dgv, "IncidentTypeID", "IncidentType", "IncidentTypeID", "Name");
                AddComboBoxColumn(dgv, "ObjectID", "Object", "ObjectID", "AddressFlat");
                AddComboBoxColumn(dgv, "PatrolID", "Patrol", "PatrolID", "PatrolName");
            }
            else if (tableName == "Treaty")
            {
                AddComboBoxColumn(dgv, "ClientID", "Client", "ClientID", "LastName");
                AddComboBoxColumn(dgv, "ObjectID", "Object", "ObjectID", "AddressFlat");
            }
            else if (tableName == "Transaction")
            {
                AddComboBoxColumn(dgv, "TreatyID", "Treaty", "TreatyID", "TreatyID"); // Можно заменить на дату, если хочешь
                AddComboBoxColumn(dgv, "ActionID", "Action", "ActionID", "ActionID");
            }
            else if (tableName == "Users")
            {
                AddComboBoxColumn(dgv, "RoleID", "Roles", "RoleID", "Name");
            }
            else if (tableName == "Users_Priveleges")
            {
                AddComboBoxColumn(dgv, "Users_UserID", "Users", "UserID", "LastName");
                AddComboBoxColumn(dgv, "Priveleges_PrivilegeID", "Priveleges", "PrivilegeID", "PrivilegeType");
            }
            else if (tableName == "Attestation" || tableName == "Attendance")
            {
                AddComboBoxColumn(dgv, "PersonID", "Person", "PersonID", "LastName");
                AddComboBoxColumn(dgv, "SubjectID", "Subject", "SubjectID", "Code");
            }
            else if (tableName == "Person")
            {
                AddComboBoxColumn(dgv, "GroupID", "Group", "GroupID", "Department");
                AddComboBoxColumn(dgv, "SpecialtyID", "Specialty", "SpecialtyID", "NameID");
            }

        }

    }
}
