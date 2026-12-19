using System;
using System.Configuration;
using System.Data.OleDb;

namespace MyProject.Services
{
    /// <summary>
    /// Репозиторий аккаунтов: доступ к таблице accounts в Access-БД (DBY.mdb).
    /// Все запросы параметризованы — SQL-инъекции исключены.
    /// </summary>
    public class AccountRepository
    {
        private readonly string _connectionString;

        public AccountRepository()
            : this(GetConnectionStringFromAppConfig())
        {
        }

        public AccountRepository(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString));
        }

        private static string GetConnectionStringFromAppConfig()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["MyProject.Properties.Settings.DBConStr"];

            if (settings == null || string.IsNullOrEmpty(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "Строка подключения \"MyProject.Properties.Settings.DBConStr\" не найдена в App.config.");
            }

            return settings.ConnectionString;
        }

        /// <summary>Создаёт новый аккаунт. Пароль хранится только в виде хэша (PBKDF2).</summary>
        public void CreateAccount(string login, string passwordHash)
        {
            const string query = "INSERT INTO [accounts] ([login], [pass]) VALUES (?, ?)";

            using (var connection = new OleDbConnection(_connectionString))
            using (var command = new OleDbCommand(query, connection))
            {
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@pass", passwordHash);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Возвращает сохранённый хэш пароля для логина или null, если аккаунт не найден.</summary>
        public string GetPasswordHash(string login)
        {
            const string query = "SELECT [pass] FROM [accounts] WHERE [login] = ?";

            using (var connection = new OleDbConnection(_connectionString))
            using (var command = new OleDbCommand(query, connection))
            {
                command.Parameters.AddWithValue("@login", login);

                connection.Open();
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? null : Convert.ToString(result);
            }
        }
    }
}
