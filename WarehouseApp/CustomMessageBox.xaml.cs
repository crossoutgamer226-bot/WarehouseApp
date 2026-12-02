using System.Windows;
using System.Windows.Input;

namespace WarehouseApp
{
    public partial class CustomMessageBox : Window
    {
        public CustomMessageBox(string message, string title = "Уведомление", bool isYesNo = false)
        {
            InitializeComponent();
            txtMessage.Text = message;
            this.Title = title;

            if (isYesNo)
            {
                panelOk.Visibility = Visibility.Collapsed;
                panelYesNo.Visibility = Visibility.Visible;
            }
            else
            {
                panelOk.Visibility = Visibility.Visible;
                panelYesNo.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Позволяет перетаскивать окно мышкой за любую область без рамки
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        // Удобный статический метод для вызова в одну строчку
        public static bool Show(string message, string title = "Подтверждение", bool isYesNo = false)
        {
            CustomMessageBox msgBox = new CustomMessageBox(message, title, isYesNo);
            bool? result = msgBox.ShowDialog();
            return result == true;
        }
    }
}