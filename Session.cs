using System;
using System.Data;
using System.Security.Cryptography;

namespace WindowsFormsApplication1
{
    public class StaffUser
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }

    // Текущий вошедший сотрудник + проверка пароля (пароли в базе хранятся как PBKDF2-хэш с солью)
    public static class Session
    {
        public static StaffUser Current { get; set; }

        public static readonly string[] Roles = { "Менеджер", "Руководитель", "Юрист", "Администратор" };

        public static bool IsAdmin
        {
            get { return Current != null && Current.Role == "Администратор"; }
        }

        // менеджер видит только свои сделки, остальные роли — все
        public static bool SeesAllDeals
        {
            get { return Current != null && Current.Role != "Менеджер"; }
        }

        public static string NewSalt()
        {
            byte[] b = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider()) rng.GetBytes(b);
            return Convert.ToBase64String(b);
        }

        public static string Hash(string password, string salt)
        {
            using (Rfc2898DeriveBytes d = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 20000))
                return Convert.ToBase64String(d.GetBytes(32));
        }

        private static bool SameText(string a, string b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // Возвращает сотрудника или null (неверный логин/пароль либо учётка заблокирована)
        public static StaffUser TryLogin(string login, string password)
        {
            DataTable t = Db.Query("SELECT * FROM [Users] WHERE [Login] = ?", login);
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            if (!Convert.ToBoolean(r["IsActive"])) return null;
            if (!SameText(Hash(password, Db.Str(r["PassSalt"])), Db.Str(r["PassHash"]))) return null;
            return new StaffUser
            {
                Id = Convert.ToInt32(r["ID"]),
                Login = Db.Str(r["Login"]),
                FullName = Db.Str(r["FullName"]),
                Role = Db.Str(r["RoleName"])
            };
        }
    }
}
