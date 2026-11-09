using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    
    public static class Db
    {
        public static readonly string FilePath = @"C:\Users\student-niu\Downloads\АИС ЖК tap\БД\БД ЖК.accdb";

        public static string ConnectionString
        {
            get { return "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + FilePath; }
        }

        private static void AddParams(OleDbCommand cmd, object[] args)
        {
            // в OleDb параметры подставляются по порядку знаков ?
            foreach (object a in args)
                cmd.Parameters.AddWithValue("@p", a ?? DBNull.Value);
        }

        public static DataTable Query(string sql, params object[] args)
        {
            using (OleDbConnection db = new OleDbConnection(ConnectionString))
            using (OleDbCommand cmd = new OleDbCommand(sql, db))
            using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
            {
                AddParams(cmd, args);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Exec(string sql, params object[] args)
        {
            using (OleDbConnection db = new OleDbConnection(ConnectionString))
            using (OleDbCommand cmd = new OleDbCommand(sql, db))
            {
                AddParams(cmd, args);
                db.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static string Str(object o)
        {
            return (o == null || o == DBNull.Value) ? "" : o.ToString();
        }

        // Если Sales.mdb нет — создаём базу, таблицы и тестовые данные.
        // Своя база: положите Sales.mdb в bin\Debug с теми же таблицами/столбцами.
        public static void EnsureDatabase()
        {
            if (File.Exists(FilePath)) return;

            object catalog = Activator.CreateInstance(Type.GetTypeFromProgID("ADOX.Catalog"));
            try { ((dynamic)catalog).Create(ConnectionString); }
            finally { Marshal.ReleaseComObject(catalog); }

            Exec("CREATE TABLE [Clients] ([ID] COUNTER PRIMARY KEY, [FIO] TEXT(100), [Pasport] TEXT(30), " +
                 "[Phone] TEXT(30), [Source] TEXT(30), [Stage] TEXT(30), [Manager] TEXT(50))");
            Exec("CREATE TABLE [Apartments] ([AptNo] LONG PRIMARY KEY, [FloorNo] LONG, [AreaM2] DOUBLE, " +
                 "[StatusName] TEXT(20), [ClientID] LONG)");
            Exec("CREATE TABLE [Notes] ([ID] COUNTER PRIMARY KEY, [ClientID] LONG, [NoteDate] TEXT(20), [NoteText] TEXT(255))");

            string ins = "INSERT INTO [Clients] ([FIO], [Pasport], [Phone], [Source], [Stage], [Manager]) VALUES (?, ?, ?, ?, ?, ?)";
            Exec(ins, "Петров Алексей Сергеевич", "2214 123456", "+7 900 111-22-33", "Сайт", "Бронь", "Иванов И.");
            Exec(ins, "Смирнова Ольга Викторовна", "2215 654321", "+7 900 444-55-66", "Телефон", "Оформление", "Иванов И.");
            Exec(ins, "Кузнецов Дмитрий", "2216 111222", "+7 900 777-88-99", "Сайт", "Лид", "Сидоров П.");

            string insNote = "INSERT INTO [Notes] ([ClientID], [NoteDate], [NoteText]) VALUES (?, ?, ?)";
            Exec(insNote, 1, "12.10.2026", "Звонок, обсудили планировки");
            Exec(insNote, 2, "10.10.2026", "Просмотр в офисе продаж");
            Exec(insNote, 3, "15.10.2026", "Заявка с сайта");

            Random rnd = new Random(7);
            string[] statuses = { "Free", "Free", "Booked", "Process", "Sold" };
            double[] areas = { 32, 38, 45, 52, 64, 78 };
            int n = 1;
            for (int floor = 5; floor >= 1; floor--)
            {
                for (int i = 0; i < 6; i++)
                {
                    string st = statuses[rnd.Next(statuses.Length)];
                    object clientId = (st == "Free") ? null : (object)rnd.Next(1, 4);
                    Exec("INSERT INTO [Apartments] ([AptNo], [FloorNo], [AreaM2], [StatusName], [ClientID]) VALUES (?, ?, ?, ?, ?)",
                         n++, floor, areas[rnd.Next(areas.Length)], st, clientId);
                }
            }
        }
    }
}
