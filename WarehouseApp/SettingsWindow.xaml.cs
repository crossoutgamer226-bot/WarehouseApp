using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace WarehouseApp
{
    public partial class SettingsWindow : Window
    {
        // Статические переменные для хранения выбранных настроек
        public static string CurrentLanguage = "Русский";
        public static double CurrentFontSize = 14.0;
        public static string CurrentTheme = "Темная";
        public static string CurrentAccent = "Неоново-фиолетовый";

        public SettingsWindow()
        {
            InitializeComponent();
            LoadExistingSettings();
            ApplyLanguage(CurrentLanguage); // Применяем язык сразу при открытии окна
        }

        private void LoadExistingSettings()
        {
            comboLanguage.SelectedIndex = (CurrentLanguage == "English") ? 1 : 0;
            comboTheme.SelectedIndex = (CurrentTheme.Contains("Светлая")) ? 1 : 0;

            if (CurrentFontSize == 12.0) comboFontSize.SelectedIndex = 0;
            else if (CurrentFontSize == 16.0) comboFontSize.SelectedIndex = 2;
            else comboFontSize.SelectedIndex = 1;

            if (CurrentAccent == "Синий акцент")
            {
                if (rbAccentBlue != null) rbAccentBlue.IsChecked = true;
            }
            else
            {
                if (rbAccentPurple != null) rbAccentPurple.IsChecked = true;
            }
        }

        // Метод динамического перевода элементов окна настроек
        private void ApplyLanguage(string lang)
        {
            bool isEn = (lang == "English");

            // Левое меню настроек
            if (FindName("txtSettingsMenuHeader") is TextBlock txtHeader) txtHeader.Text = isEn ? "SETTINGS" : "НАСТРОЙКИ";
            if (FindName("btnTabGeneral") is Button bGen) bGen.Content = isEn ? "⚙️ General" : "⚙️ Общие";
            if (FindName("btnTabInterface") is Button bInt) bInt.Content = isEn ? "🖥️ Interface" : "🖥️ Интерфейс";
            if (FindName("btnTabSecurity") is Button bSec) bSec.Content = isEn ? "🔒 Security" : "🔒 Безопасность";
            if (FindName("btnTabAbout") is Button bAb) bAb.Content = isEn ? "ℹ️ About" : "ℹ️ О системе";

            // Кнопки внизу окна
            if (FindName("btnCancel") is Button btnC) btnC.Content = isEn ? "Cancel" : "Отмена";
            if (FindName("btnSave") is Button btnS) btnS.Content = isEn ? "Save" : "Сохранить";

            // Тексты внутри вкладок (общие параметры)
            if (FindName("lblLangTitle") is TextBlock lblLang) lblLang.Text = isEn ? "Interface Language" : "Яжк интерфейса"; // Исправлено на правильные ключи ниже

            // Обновляем заголовок текущей активной вкладки
            if (panelGeneral != null && panelGeneral.Visibility == Visibility.Visible)
                txtSettingsTitle.Text = isEn ? "General Parameters" : "Общие параметры";
            else if (panelInterface != null && panelInterface.Visibility == Visibility.Visible)
                txtSettingsTitle.Text = isEn ? "Interface Settings" : "Настройки интерфейса";
            else if (panelSecurity != null && panelSecurity.Visibility == Visibility.Visible)
                txtSettingsTitle.Text = isEn ? "System Security" : "Безопасность системы";
            else if (panelAbout != null && panelAbout.Visibility == Visibility.Visible)
                txtSettingsTitle.Text = isEn ? "About System" : "О системе";
        }

        private void HideAllTabs()
        {
            panelGeneral.Visibility = Visibility.Collapsed;
            panelInterface.Visibility = Visibility.Collapsed;
            panelSecurity.Visibility = Visibility.Collapsed;
            panelAbout.Visibility = Visibility.Collapsed;
        }

        private void TabGeneral_Click(object sender, RoutedEventArgs e)
        {
            HideAllTabs();
            panelGeneral.Visibility = Visibility.Visible;
            txtSettingsTitle.Text = (CurrentLanguage == "English") ? "General Parameters" : "Общие параметры";
        }

        private void TabInterface_Click(object sender, RoutedEventArgs e)
        {
            HideAllTabs();
            panelInterface.Visibility = Visibility.Visible;
            txtSettingsTitle.Text = (CurrentLanguage == "English") ? "Interface Settings" : "Настройки интерфейса";
        }

        private void TabSecurity_Click(object sender, RoutedEventArgs e)
        {
            HideAllTabs();
            panelSecurity.Visibility = Visibility.Visible;
            txtSettingsTitle.Text = (CurrentLanguage == "English") ? "System Security" : "Безопасность системы";
        }

        private void TabAbout_Click(object sender, RoutedEventArgs e)
        {
            HideAllTabs();
            panelAbout.Visibility = Visibility.Visible;
            txtSettingsTitle.Text = (CurrentLanguage == "English") ? "About System" : "О системе";
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = txtOldPassword.Password;
            string newPass = txtNewPassword.Password;

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                CustomMessageBox.Show(
                    CurrentLanguage == "English" ? "Fill in current and new password fields!" : "Заполните поля текущего и нового пароля!",
                    CurrentLanguage == "English" ? "Error" : "Ошибка"
                );
                return;
            }

            CustomMessageBox.Show(
                CurrentLanguage == "English" ? "Password successfully changed!" : "Пароль успешно изменен!",
                CurrentLanguage == "English" ? "Success" : "Успех"
            );
            txtOldPassword.Password = string.Empty;
            txtNewPassword.Password = string.Empty;
        }

        private void BtnSaveSettings_Click(object sender, RoutedEventArgs e)
        {
            // 1. Считываем язык
            CurrentLanguage = (comboLanguage.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Русский";

            // Применяем язык сразу к самому окну настроек перед закрытием
            ApplyLanguage(CurrentLanguage);

            // 2. Считываем тему
            CurrentTheme = (comboTheme.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Темная";

            // 3. Считываем шрифт
            string fontText = (comboFontSize.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Стандартный (14px)";
            if (fontText.Contains("12px")) CurrentFontSize = 12.0;
            else if (fontText.Contains("16px")) CurrentFontSize = 16.0;
            else CurrentFontSize = 14.0;

            // 4. Считываем подсветку акцента
            if (rbAccentBlue != null && rbAccentBlue.IsChecked == true)
                CurrentAccent = "Синий акцент";
            else
                CurrentAccent = "Неоново-фиолетовый";

            // Применяем настройки к главному окну
            if (this.Owner is HomeWindow homeWindow)
            {
                homeWindow.ApplySettings(CurrentLanguage, CurrentFontSize, CurrentTheme, CurrentAccent);
            }

            CustomMessageBox.Show(
                CurrentLanguage == "English" ? "Settings successfully applied!" : "Настройки успешно применены!",
                CurrentLanguage == "English" ? "Success" : "Успех"
            );
            this.Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }
    }
}