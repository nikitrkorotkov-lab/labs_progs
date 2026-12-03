using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace labs_prog.Services.AirLoggerEf
{
    /// <summary>
    /// Вариант 12: конфигурация подключения к БД хранится в JSON-файле appsettings.json
    /// (рядом с exe), а не в коде. Файл читается при каждом подключении.
    /// </summary>
    [DataContract]
    public class DbConfig
    {
        [DataMember] public string Server { get; set; }
        [DataMember] public string Database { get; set; }
        [DataMember] public bool IntegratedSecurity { get; set; }
        [DataMember] public string UserId { get; set; }
        [DataMember] public string Password { get; set; }
        [DataMember] public int ConnectTimeout { get; set; }

        public DbConfig()
        {
            SetDefaults();
        }

        // DataContractJsonSerializer не вызывает конструктор, поэтому значения по умолчанию задаем здесь
        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            SetDefaults();
        }

        private void SetDefaults()
        {
            Server = @".\SQLEXPRESS";
            Database = "AirLoggerCF";
            IntegratedSecurity = true;
            UserId = "";
            Password = "";
            ConnectTimeout = 5;
        }

        public static string DefaultPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        /// <summary>Читает конфигурацию; если файла нет — создает его со значениями по умолчанию.</summary>
        public static DbConfig Load(string path)
        {
            if (!File.Exists(path))
            {
                var def = new DbConfig();
                def.Save(path);
                return def;
            }

            using (var fs = File.OpenRead(path))
            {
                var cfg = (DbConfig)new DataContractJsonSerializer(typeof(DbConfig)).ReadObject(fs);
                cfg.Validate();
                return cfg;
            }
        }

        public void Save(string path)
        {
            File.WriteAllText(path, ToJson(), new UTF8Encoding(false));
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Server))
                throw new InvalidDataException("В appsettings.json не задан параметр Server.");
            if (string.IsNullOrWhiteSpace(Database))
                throw new InvalidDataException("В appsettings.json не задан параметр Database.");
            if (!IntegratedSecurity && string.IsNullOrWhiteSpace(UserId))
                throw new InvalidDataException("При IntegratedSecurity = false нужно задать UserId и Password.");
        }

        public string BuildConnectionString()
        {
            var b = new SqlConnectionStringBuilder
            {
                DataSource = Server,
                InitialCatalog = Database,
                IntegratedSecurity = IntegratedSecurity,
                ConnectTimeout = ConnectTimeout
            };
            if (!IntegratedSecurity)
            {
                b.UserID = UserId;
                b.Password = Password;
            }
            return b.ConnectionString;
        }

        public string Describe()
        {
            return Server + " / " + Database +
                   (IntegratedSecurity ? " (Windows-аутентификация)" : " (SQL-логин " + UserId + ")");
        }

        public string ToJson()
        {
            return "{\n" +
                   "  \"Server\": " + Q(Server) + ",\n" +
                   "  \"Database\": " + Q(Database) + ",\n" +
                   "  \"IntegratedSecurity\": " + (IntegratedSecurity ? "true" : "false") + ",\n" +
                   "  \"UserId\": " + Q(UserId) + ",\n" +
                   "  \"Password\": " + Q(Password) + ",\n" +
                   "  \"ConnectTimeout\": " + ConnectTimeout + "\n" +
                   "}\n";
        }

        private static string Q(string s)
        {
            return "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
