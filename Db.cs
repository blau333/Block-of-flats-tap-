using System;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Data.Sqlite;

// admin admin123 Администратор ivanov ivanov123 Менеджер sidorov sidorov123 Руководитель

namespace WindowsFormsApplication1
{
    public static class Db
    {
        private const string DbFileName = "БД ЖК.sqlite";
        private static string _filePath;

        public static string FilePath
        {
            get
            {
                if (_filePath == null) _filePath = FindDbFile();
                return _filePath;
            }
        }

        private static string FindDbFile()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string existingDatabaseFolder = null;
            for (int i = 0; i < 8 && dir != null; i++)
            {
                string adjacentPath = Path.Combine(dir, DbFileName);
                if (File.Exists(adjacentPath)) return adjacentPath;

                string databaseFolder = Path.Combine(dir, "БД");
                string nestedPath = Path.Combine(databaseFolder, DbFileName);
                if (File.Exists(nestedPath)) return nestedPath;
                if (existingDatabaseFolder == null && Directory.Exists(databaseFolder))
                    existingDatabaseFolder = nestedPath;

                DirectoryInfo parent = Directory.GetParent(dir);
                dir = parent == null ? null : parent.FullName;
            }

            if (existingDatabaseFolder != null) return existingDatabaseFolder;

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(localAppData))
                return Path.Combine(Path.Combine(localAppData, "AisProdazhi"), DbFileName);

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);
        }

        public static string ConnectionString
        {
            get { return new SqliteConnectionStringBuilder { DataSource = FilePath }.ToString(); }
        }

        private static void AddParams(SqliteCommand cmd, string sql, params object[] args)
        {
            StringBuilder commandText = new StringBuilder(sql.Length);
            int parameterIndex = 0;
            foreach (char character in sql)
            {
                if (character != '?')
                {
                    commandText.Append(character);
                    continue;
                }

                if (parameterIndex >= args.Length)
                    throw new ArgumentException("Для SQL-запроса передано недостаточно параметров.", "args");

                string name = "$p" + parameterIndex;
                commandText.Append(name);
                cmd.Parameters.AddWithValue(name, args[parameterIndex] ?? DBNull.Value);
                parameterIndex++;
            }

            if (parameterIndex != args.Length)
                throw new ArgumentException("Число параметров не совпадает с числом маркеров в SQL-запросе.", "args");

            cmd.CommandText = commandText.ToString();
        }

        public static DataTable Query(string sql, params object[] args)
        {
            using (SqliteConnection db = new SqliteConnection(ConnectionString))
            {
                db.Open();
                using (SqliteCommand cmd = db.CreateCommand())
                {
                    AddParams(cmd, sql, args);
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        return table;
                    }
                }
            }
        }

        public static int Exec(string sql, params object[] args)
        {
            using (SqliteConnection db = new SqliteConnection(ConnectionString))
            {
                db.Open();
                using (SqliteCommand cmd = db.CreateCommand())
                {
                    AddParams(cmd, sql, args);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Insert(string sql, params object[] args)
        {
            using (SqliteConnection db = new SqliteConnection(ConnectionString))
            {
                db.Open();
                using (SqliteCommand cmd = db.CreateCommand())
                {
                    AddParams(cmd, sql, args);
                    cmd.ExecuteNonQuery();
                }

                using (SqliteCommand idCmd = db.CreateCommand())
                {
                    idCmd.CommandText = "SELECT last_insert_rowid()";
                    return Convert.ToInt32(idCmd.ExecuteScalar());
                }
            }
        }

        public static void Transaction(Action<DbTx> work)
        {
            using (SqliteConnection db = new SqliteConnection(ConnectionString))
            {
                db.Open();
                using (SqliteTransaction tx = db.BeginTransaction())
                {
                    try
                    {
                        work(new DbTx(db, tx));
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public class DbTx
        {
            private readonly SqliteConnection _db;
            private readonly SqliteTransaction _tx;

            public DbTx(SqliteConnection db, SqliteTransaction tx)
            {
                _db = db;
                _tx = tx;
            }

            public int Exec(string sql, params object[] args)
            {
                using (SqliteCommand cmd = _db.CreateCommand())
                {
                    cmd.Transaction = _tx;
                    AddParams(cmd, sql, args);
                    return cmd.ExecuteNonQuery();
                }
            }

            public int Insert(string sql, params object[] args)
            {
                Exec(sql, args);
                using (SqliteCommand idCmd = _db.CreateCommand())
                {
                    idCmd.Transaction = _tx;
                    idCmd.CommandText = "SELECT last_insert_rowid()";
                    return Convert.ToInt32(idCmd.ExecuteScalar());
                }
            }
        }

        public static string Str(object value)
        {
            return (value == null || value == DBNull.Value) ? "" : value.ToString();
        }

        public static double Dbl(object value)
        {
            return (value == null || value == DBNull.Value) ? 0 : Convert.ToDouble(value);
        }

        public static bool TableExists(string name)
        {
            using (SqliteConnection db = new SqliteConnection(ConnectionString))
            {
                db.Open();
                using (SqliteCommand cmd = db.CreateCommand())
                {
                    AddParams(cmd, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = ?", name);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public static void EnsureDatabase()
        {
            string directory = Path.GetDirectoryName(FilePath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            using (SqliteConnection db = new SqliteConnection(ConnectionString))
                db.Open();

            bool seedDemoData = !TableExists("Clients");
            EnsureCoreSchema();
            EnsureSchema();
            if (seedDemoData) SeedBaseData();
        }

        private static void EnsureCoreSchema()
        {
            Exec("CREATE TABLE IF NOT EXISTS [Clients] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [FIO] TEXT, " +
                 "[Pasport] TEXT, [Phone] TEXT, [Source] TEXT, [Stage] TEXT, [Manager] TEXT)");
            Exec("CREATE TABLE IF NOT EXISTS [Apartments] ([AptNo] INTEGER PRIMARY KEY, [FloorNo] INTEGER, " +
                 "[AreaM2] REAL, [StatusName] TEXT, [ClientID] INTEGER, [HouseID] INTEGER)");
            Exec("CREATE TABLE IF NOT EXISTS [Notes] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [ClientID] INTEGER, " +
                 "[NoteDate] TEXT, [NoteText] TEXT)");
            Exec("CREATE TABLE IF NOT EXISTS [Houses] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [Name] TEXT UNIQUE, [FloorsCount] INTEGER)");

            bool hasHouseId = false;
            foreach (DataRow r in Query("PRAGMA table_info([Apartments])").Rows)
                if (Str(r["name"]) == "HouseID") hasHouseId = true;

            if (!hasHouseId)
                Exec("ALTER TABLE [Apartments] ADD COLUMN [HouseID] INTEGER");

           
            if (Convert.ToInt32(Query("SELECT COUNT(*) FROM [Houses]").Rows[0][0]) == 0)
                Exec("INSERT INTO [Houses] ([Name], [FloorsCount]) VALUES (?, ?)", "Дом 1", 5);

           
            Exec("UPDATE [Apartments] SET [HouseID] = (SELECT MIN([ID]) FROM [Houses]) WHERE [HouseID] IS NULL");
        }

        private static void SeedBaseData()
        {
            int defaultHouseId = Convert.ToInt32(Query("SELECT MIN([ID]) FROM [Houses]").Rows[0][0]);

            Transaction(delegate (DbTx tx)
            {
                string clientInsert = "INSERT INTO [Clients] ([FIO], [Pasport], [Phone], [Source], [Stage], [Manager]) VALUES (?, ?, ?, ?, ?, ?)";
                tx.Exec(clientInsert, "Петров Алексей Сергеевич", "2214 123456", "+7 900 111-22-33", "Сайт", "Бронь", "Иванов И.");
                tx.Exec(clientInsert, "Смирнова Ольга Викторовна", "2215 654321", "+7 900 444-55-66", "Телефон", "Оформление", "Иванов И.");
                tx.Exec(clientInsert, "Кузнецов Дмитрий", "2216 111222", "+7 900 777-88-99", "Сайт", "Лид", "Сидоров П.");

                string noteInsert = "INSERT INTO [Notes] ([ClientID], [NoteDate], [NoteText]) VALUES (?, ?, ?)";
                tx.Exec(noteInsert, 1, "12.10.2026", "Звонок, обсудили планировки");
                tx.Exec(noteInsert, 2, "10.10.2026", "Просмотр в офисе продаж");
                tx.Exec(noteInsert, 3, "15.10.2026", "Заявка с сайта");

                Random random = new Random(7);
                string[] statuses = { "Free", "Free", "Booked", "Process", "Sold" };
                double[] areas = { 32, 38, 45, 52, 64, 78 };
                int apartmentNumber = 1;
                for (int floor = 5; floor >= 1; floor--)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        string status = statuses[random.Next(statuses.Length)];
                        object clientId = (status == "Free") ? null : (object)random.Next(1, 4);
                        tx.Exec("INSERT INTO [Apartments] ([AptNo], [FloorNo], [AreaM2], [StatusName], [ClientID], [HouseID]) VALUES (?, ?, ?, ?, ?, ?)",
                            apartmentNumber++, floor, areas[random.Next(areas.Length)], status, clientId, defaultHouseId);
                    }
                }
            });
        }

        public static void EnsureSchema()
        {
            if (!TableExists("Users"))
            {
                Exec("CREATE TABLE [Users] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [Login] TEXT, [FullName] TEXT, " +
                     "[RoleName] TEXT, [PassSalt] TEXT, [PassHash] TEXT, [IsActive] INTEGER)");
                Exec("CREATE UNIQUE INDEX [ix_users_login] ON [Users] ([Login])");
                SeedUsers();
            }

            Exec("CREATE TABLE IF NOT EXISTS [Deals] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [AptNo] INTEGER, " +
                 "[ClientID] INTEGER, [ManagerID] INTEGER, [DealDate] TEXT, [PayType] TEXT, [TotalSum] REAL, " +
                 "[DownSum] REAL, [Months] INTEGER, [DealState] TEXT)");
            Exec("CREATE TABLE IF NOT EXISTS [Payments] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [DealID] INTEGER, " +
                 "[Kind] TEXT, [DueDate] TEXT, [PaySum] REAL, [PaidDate] TEXT, [PayMethod] TEXT)");
            Exec("CREATE TABLE IF NOT EXISTS [Messages] ([ID] INTEGER PRIMARY KEY AUTOINCREMENT, [ClientID] INTEGER, " +
                 "[FromClient] INTEGER, [ManagerID] INTEGER, [MsgText] TEXT, [SentAt] TEXT, [IsRead] INTEGER)");
            Exec("CREATE TABLE IF NOT EXISTS [ChatTokens] ([Token] TEXT PRIMARY KEY, [ClientID] INTEGER)");
        }

        private static void SeedUsers()
        {
            AddUser("admin", "Администратор системы", "Администратор", "admin123");
            AddUser("ivanov", "Иванов И. И.", "Менеджер", "ivanov123");
            AddUser("sidorov", "Сидоров П. П.", "Руководитель", "sidorov123");
        }

        public static void AddUser(string login, string fullName, string role, string password)
        {
            string salt = Session.NewSalt();
            Exec("INSERT INTO [Users] ([Login], [FullName], [RoleName], [PassSalt], [PassHash], [IsActive]) VALUES (?, ?, ?, ?, ?, ?)",
                 login, fullName, role, salt, Session.Hash(password, salt), true);
        }
    }
}