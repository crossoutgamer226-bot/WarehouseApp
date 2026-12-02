using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Npgsql;

namespace WarehouseApp
{
    public partial class RegisterWindow : Window
    {
        // Строка подключения к базе данных PostgreSQL
        private string connString = "Host=localhost;Port=5432;Database=WarehouseDB;Username=postgres;Password=Qwerty123";

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowCustomMessage("Заполните все поля!", "Ошибка");
                return;
            }

            // Проверяем, выбрана ли роль в ComboBox
            if (cmbRole.SelectedItem is ComboBoxItem selectedItem && selectedItem.Content != null)
            {
                string roleName = selectedItem.Content.ToString() ?? string.Empty;

                // Переводим пароль в MD5-хеш
                string passwordHash = GetMD5Hash(password);

                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        string query = "INSERT INTO app_users (username, password_hash, role_name) VALUES (@username, @hash, @role)";

                        using (var cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("username", username);
                            cmd.Parameters.AddWithValue("hash", passwordHash);
                            cmd.Parameters.AddWithValue("role", roleName);

                            cmd.ExecuteNonQuery();

                            ShowCustomMessage("Регистрация прошла успешно!", "Успех");

                            // Возвращаемся к окну авторизации
                            LoginWindow login = new LoginWindow();
                            login.Show();
                            this.Close();
                        }
                    }
                }
                catch (NpgsqlException ex) when (ex.SqlState == "23505" || ex.Message.Contains("app_users_username_key"))
                {
                    // Выводим понятную ошибку, если логин уже занят в базе данных
                    ShowCustomMessage("Данный пользователь уже зарегистрирован!", "Ошибка регистрации");
                }
                catch (Exception ex)
                {
                    ShowCustomMessage($"Ошибка при регистрации: {ex.Message}", "Ошибка");
                }
            }
            else
            {
                ShowCustomMessage("Выберите роль в списке!", "Ошибка");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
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

        // Вспомогательный метод для вызова кастомного темного MessageBox
        private void ShowCustomMessage(string message, string title)
        {
            CustomMessageBox msgBox = new CustomMessageBox(message, title);
            msgBox.Owner = this;
            msgBox.ShowDialog();
        }

        // Метод генерации MD5-хеша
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