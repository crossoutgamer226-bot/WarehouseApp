using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace WarehouseApp
{
    public partial class EditItemWindow : Window
    {
        // Словарь для хранения пар: "Имя поля в БД" -> "Значение из TextBox или ComboBox"
        public Dictionary<string, string> InputValues { get; private set; } = new Dictionary<string, string>();
        private List<string> fieldNames = new List<string>();
        private Dictionary<string, FrameworkElement> inputControls = new Dictionary<string, FrameworkElement>();

        public EditItemWindow(string title, List<string> fields, Dictionary<string, string>? existingValues = null)
        {
            InitializeComponent();
            txtWindowTitle.Text = title;
            fieldNames = fields;

            // Увеличиваем высоту окна, если полей много (например, для сотрудников)
            if (fields.Count > 4)
            {
                this.Height = 580;
            }

            GenerateFields(existingValues);
        }

        private void GenerateFields(Dictionary<string, string>? existingValues)
        {
            Brush? bgBrush = new BrushConverter().ConvertFrom("#0E1424") as Brush;
            Brush? borderBrush = new BrushConverter().ConvertFrom("#2A3B5E") as Brush;

            foreach (var field in fieldNames)
            {
                // Метка для поля
                TextBlock lbl = new TextBlock
                {
                    Text = field,
                    Foreground = Brushes.DarkGray,
                    FontSize = 12,
                    Margin = new Thickness(0, 0, 0, 3)
                };
                panelFields.Children.Add(lbl);

                FrameworkElement inputControl;

                // Гибкий поиск поля в ForeignMap с явным указанием string? для предотвращения CS8600
                string? matchedKey = HomeWindow.ForeignMap.Keys.FirstOrDefault(k =>
                    string.Equals(k, field, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(field, "id_" + k, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(k, "id_" + field, StringComparison.OrdinalIgnoreCase)
                );

                // Если найдено соответствие в карте внешних ключей — создаем ComboBox
                if (matchedKey != null && HomeWindow.ForeignMap.TryGetValue(matchedKey, out var refInfo))
                {
                    string refTable = refInfo.Table;
                    string refDispCol = refInfo.DisplayColumn;

                    // Создаем ComboBox с возможностью выбора или ручного ввода нового значения
                    ComboBox cmb = new ComboBox
                    {
                        Height = 28,
                        IsEditable = true,
                        StaysOpenOnEdit = true,
                        Background = bgBrush ?? Brushes.Black,
                        Foreground = Brushes.White,
                        BorderBrush = borderBrush ?? Brushes.Gray,
                        BorderThickness = new Thickness(1),
                        Tag = field,
                        Margin = new Thickness(0, 0, 0, 10)
                    };

                    // Создаем стильный темный стиль для элементов списка (ComboBoxItem)
                    Style itemStyle = new Style(typeof(ComboBoxItem));
                    itemStyle.Setters.Add(new Setter(ComboBoxItem.BackgroundProperty, Brushes.Transparent));
                    itemStyle.Setters.Add(new Setter(ComboBoxItem.ForegroundProperty, Brushes.White));
                    itemStyle.Setters.Add(new Setter(ComboBoxItem.PaddingProperty, new Thickness(8, 5, 8, 5)));

                    ControlTemplate itemTemplate = new ControlTemplate(typeof(ComboBoxItem));
                    FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border), "Bd");
                    borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(ComboBoxItem.BackgroundProperty));
                    borderFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(ComboBoxItem.PaddingProperty));
                    borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));

                    FrameworkElementFactory contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
                    borderFactory.AppendChild(contentFactory);
                    itemTemplate.VisualTree = borderFactory;

                    // Триггеры для подсветки при наведении и выборе
                    Trigger mouseOverTrigger = new Trigger { Property = ComboBoxItem.IsMouseOverProperty, Value = true };
                    mouseOverTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new BrushConverter().ConvertFrom("#1A2238"), "Bd"));
                    itemTemplate.Triggers.Add(mouseOverTrigger);

                    Trigger selectedTrigger = new Trigger { Property = ComboBoxItem.IsSelectedProperty, Value = true };
                    selectedTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new BrushConverter().ConvertFrom("#2A3B5E"), "Bd"));
                    itemTemplate.Triggers.Add(selectedTrigger);

                    itemStyle.Setters.Add(new Setter(ComboBoxItem.TemplateProperty, itemTemplate));
                    cmb.ItemContainerStyle = itemStyle;

                    // Принудительно настраиваем внутренний текстовый компонент редактируемого ComboBox
                    cmb.Loaded += (s, e) =>
                    {
                        if (cmb.Template.FindName("PART_EditableTextBox", cmb) is TextBox textBox)
                        {
                            textBox.Foreground = Brushes.White;
                            textBox.Background = Brushes.Transparent;
                            textBox.CaretBrush = Brushes.White;
                        }
                    };

                    // Загружаем существующие текстовые названия из справочной таблицы
                    try
                    {
                        DataTable dtRef = DatabaseHelper.ExecuteQuery($@"SELECT ""{refDispCol}"" FROM ""{refTable}"";");
                        if (dtRef != null)
                        {
                            List<string> items = new List<string>();
                            foreach (DataRow r in dtRef.Rows)
                            {
                                if (r[refDispCol] != DBNull.Value)
                                {
                                    items.Add(r[refDispCol].ToString() ?? string.Empty);
                                }
                            }
                            cmb.ItemsSource = items;
                        }
                    }
                    catch (Exception)
                    {
                        // Если таблица пуста или недоступна, оставляем список пустым для ввода вручную
                    }

                    // Подставляем существующее значение, если оно передано
                    if (existingValues != null && existingValues.ContainsKey(field))
                    {
                        cmb.Text = existingValues[field];
                    }

                    inputControl = cmb;
                }
                else
                {
                    // Обычное поле ввода (TextBox) для прочих данных
                    TextBox txt = new TextBox
                    {
                        Text = existingValues != null && existingValues.ContainsKey(field) ? existingValues[field] : string.Empty,
                        Height = 28,
                        Background = bgBrush ?? Brushes.Black,
                        Foreground = Brushes.White,
                        BorderBrush = borderBrush ?? Brushes.Gray,
                        BorderThickness = new Thickness(1),
                        Tag = field,
                        Margin = new Thickness(0, 0, 0, 10),
                        CaretBrush = Brushes.White
                    };

                    // Автоформатирование даты рождения в формат ДД.ММ.ГГГГ при вводе цифр
                    if (field == "Дата_рождения")
                    {
                        txt.MaxLength = 10;
                        txt.TextChanged += (s, e) =>
                        {
                            string text = new string(txt.Text.Where(char.IsDigit).ToArray());
                            if (text.Length > 8) text = text.Substring(0, 8);

                            string formatted = "";
                            if (text.Length > 0)
                                formatted = text.Substring(0, Math.Min(2, text.Length));
                            if (text.Length >= 3)
                                formatted += "." + text.Substring(2, Math.Min(2, text.Length - 2));
                            if (text.Length >= 5)
                                formatted += "." + text.Substring(4, Math.Min(4, text.Length - 4));

                            if (txt.Text != formatted)
                            {
                                int caretIndex = txt.CaretIndex;
                                txt.Text = formatted;
                                txt.CaretIndex = Math.Min(txt.Text.Length, caretIndex + 1);
                            }
                        };
                    }

                    inputControl = txt;
                }

                inputControls[field] = inputControl;
                panelFields.Children.Add(inputControl);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            InputValues.Clear();
            foreach (var pair in inputControls)
            {
                string fieldName = pair.Key;
                FrameworkElement control = pair.Value;

                string val = string.Empty;
                if (control is ComboBox cmb)
                {
                    val = cmb.Text?.Trim() ?? string.Empty;
                }
                else if (control is TextBox txt)
                {
                    val = txt.Text?.Trim() ?? string.Empty;
                }

                InputValues[fieldName] = val;
            }

            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }
    }
}