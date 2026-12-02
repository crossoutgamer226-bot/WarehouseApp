using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Npgsql;

namespace WarehouseApp
{
    public partial class LoginWindow : Window
    {
        // Строка подключения к вашей базе данных PostgreSQL
        private string connString = "Host=localhost;Port=5432;Database=WarehouseDB;Username=postgres;Password=Qwerty123";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowCustomMessage("Введите логин и пароль!", "Ошибка");
                return;
            }

            // Переводим введенный пароль в MD5-хэш
            string inputHash = GetMD5Hash(password);

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT role_name FROM app_users WHERE username = @username AND password_hash = @hash";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("username", username);
                        cmd.Parameters.AddWithValue("hash", inputHash);

                        var role = cmd.ExecuteScalar() as string;

                        if (role != null)
                        {
                            ShowCustomMessage($"Успешный вход!\nВаша роль: {role}", "Добро пожаловать");

                            // Открываем главное окно приложения и передаем ему роль
                            HomeWindow homeWindow = new HomeWindow(role);
                            homeWindow.Show();
                            this.Close(); // Закрываем окно авторизации
                        }
                        else
                        {
                            ShowCustomMessage("Неверный логин или пароль!", "Ошибка входа");
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                ShowCustomMessage($"Ошибка подключения к БД: {ex.Message}", "Ошибка");
            }
        }

        // Обработчик нажатия на кнопку перехода к регистрации
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow regWindow = new RegisterWindow();
            regWindow.Show();
            this.Close();
        }

        // Позволяет перетаскивать окно без стандартной рамки
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        // Закрытие окна по кнопке-крестику
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Вспомогательный метод для вызова кастомного MessageBox
        private void ShowCustomMessage(string message, string title)
        {
            CustomMessageBox msgBox = new CustomMessageBox(message, title);
            msgBox.Owner = this;
            msgBox.ShowDialog();
        }

        // Метод генерации MD5-хэша
        private string GetMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}