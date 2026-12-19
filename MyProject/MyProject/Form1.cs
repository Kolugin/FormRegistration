using System;
using System.Windows.Forms;
using MyProject.Services;

namespace MyProject
{
    /// <summary>
    /// Форма входа и регистрации.
    /// Подсказки в полях реализованы через встроенный PlaceholderText вместо «костылей»
    /// с флагами-счетчиками и сменой цвета текста.
    /// </summary>
    public partial class Form1 : Form
    {
        private const string LoginPlaceholder = "Введите логин";
        private const string PasswordPlaceholder = "Введите пароль";
        private const string RepeatPasswordPlaceholder = "Повторите пароль";

        private readonly AccountRepository _accounts = new AccountRepository();

        public Form1()
        {
            InitializeComponent();

            textBox1.PlaceholderText = LoginPlaceholder;
            textBox2.PlaceholderText = PasswordPlaceholder;
            textBox3.PlaceholderText = RepeatPasswordPlaceholder;

            // Стартовый вид: только кнопки, поля скрыты (как в дизайнере).
            ShowLoginFields(visible: false);
            ShowRegisterFields(visible: false);
            checkBox1.Visible = false;
        }

        // ---------------------------------------------------------------- Вход

        private void button2_Click(object sender, EventArgs e)
        {
            ShowLoginFields(visible: true);
            ShowRegisterFields(visible: false);
            checkBox1.Visible = true;

            string login = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (!ValidateCredentials(login, password))
                return;

            try
            {
                string storedHash = _accounts.GetPasswordHash(login);

                if (storedHash != null && PasswordHasher.Verify(password, storedHash))
                {
                    MessageBox.Show("Добро пожаловать!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Неверный логин/пароль!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // -------------------------------------------------------- Регистрация

        private void button1_Click(object sender, EventArgs e)
        {
            ShowRegisterFields(visible: true);
            ShowLoginFields(visible: false);
            checkBox1.Visible = false;

            string login = textBox1.Text.Trim();
            string password = textBox2.Text;
            string repeatPassword = textBox3.Text;

            if (!ValidateCredentials(login, password))
                return;

            if (password != repeatPassword)
            {
                MessageBox.Show("Пароли не совпадают, введите пароль заново!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Clear();
                textBox3.Clear();
                return;
            }

            try
            {
                if (_accounts.GetPasswordHash(login) != null)
                {
                    MessageBox.Show("Логин уже занят, выберите другой!", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Clear();
                    return;
                }

                _accounts.CreateAccount(login, PasswordHasher.Hash(password));

                MessageBox.Show("Регистрация успешна!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowRegisterFields(visible: false);
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // -------------------------------------------------------------- Выход

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти?", "Предупреждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        // ------------------------------------------- Показать/скрыть пароль

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        // ------------------------------------------------------------ Служебное

        private static bool ValidateCredentials(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || login == LoginPlaceholder)
            {
                MessageBox.Show("Введите логин!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(password) || password == PasswordPlaceholder)
            {
                MessageBox.Show("Введите пароль!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.Equals(login, password, StringComparison.Ordinal))
            {
                MessageBox.Show("Логин и пароль не могут совпадать!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ShowLoginFields(bool visible)
        {
            textBox1.Visible = visible;
            textBox2.Visible = visible;
        }

        private void ShowRegisterFields(bool visible)
        {
            textBox1.Visible = visible;
            textBox2.Visible = visible;
            textBox3.Visible = visible;
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private static void ShowDatabaseError(Exception ex)
        {
            // Логируем подробности в Output (для отладки), пользователю показываем только общий текст.
            System.Diagnostics.Debug.WriteLine($"Ошибка БД: {ex}");

            MessageBox.Show("Ошибка соединения с БД!", "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
