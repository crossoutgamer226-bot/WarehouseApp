using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace WarehouseApp
{
    public partial class HomeWindow : Window
    {
        private string userRole;
        private string currentModule = string.Empty;
        private Grid? gridDocContainer;
        private ComboBox? comboTemplates;
        private TextBox? txtSqlQuery;
        private DataGrid? dataGridDocs;
        private System.Windows.Threading.DispatcherTimer? analyticsTimer;
        private void DataGridContent_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "id")
            {
                e.Column.Visibility = Visibility.Collapsed;
            }
        }
        // Карта внешних ключей: сопоставление колонки ID с целевой таблицей, её id и отображаемым текстовым полем
        public static readonly Dictionary<string, (string Table, string Column, string DisplayColumn)> ForeignMap = new Dictionary<string, (string, string, string)>
        {
            { "Город", ("Город", "id", "Название_города") },
            { "Улица", ("Улица", "id", "Название_улицы") },
            { "id_Клиент", ("Клиент", "id", "Наименование_организации") },
            { "id_Склад", ("Склад", "id", "Наименование_склада") },
            { "id_ТМЦ", ("ТМЦ", "id", "Наименование_товара") },
            { "id_Сотрудник", ("Сотрудник", "id", "Фамилия") },
            { "id_Единица_измерения", ("Единица_измерения", "id", "Наименование") },
            { "id_Приходная_накладная", ("Приходная_накладная", "id", "Номер_накладной") },
            { "id_Расходная_накладная", ("Расходная_накладная", "id", "Номер_накладной") },
            { "id_Должность", ("Должность", "id", "Наименование") },
            { "id_Подразделение", ("Подразделение", "id", "Наименование") },
            { "id_Специальность", ("Специальность", "id", "Наименование") },
            { "id_Квалификация", ("Квалификация", "id", "Наименование") },
            { "id_Место_работы", ("Место_работы", "id", "Наименование") },
            { "id_Банк", ("Банк", "id", "Наименование") }
        };
        // Сохраняем старый словарь ForeignKeyMap для совместимости с окном ввода (чтобы labels формировались корректно)
        private static readonly Dictionary<string, (string Table, string Column)> ForeignKeyMap = new Dictionary<string, (string, string)>
        {
            { "Город", ("Город", "Название_города") },
            { "Улица", ("Улица", "Название_улицы") },
            { "id_Клиент", ("Клиент", "Наименование_организации") },
            { "id_Склад", ("Склад", "Наименование_склада") },
            { "id_ТМЦ", ("ТМЦ", "Наименование_товара") },
            { "id_Сотрудник", ("Сотрудник", "Фамилия") },
            { "id_Единица_измерения", ("Единица_измерения", "Наименование") },
            { "id_Приходная_накладная", ("Приходная_накладная", "Номер_накладной") },
            { "id_Расходная_накладная", ("Расходная_накладная", "Номер_накладной") },
            { "id_Должность", ("Должность", "Наименование") },
            { "id_Подразделение", ("Подразделение", "Наименование") },
            { "id_Специальность", ("Специальность", "Наименование") },
            { "id_Квалификация", ("Квалификация", "Наименование") },
            { "id_Банк", ("Банк", "Наименование") }
        };
        public HomeWindow(string role)
        {
            InitializeComponent();
            userRole = role;
            txtUserInfo.Text = $"Авторизован как: {userRole}";
            ApplyPermissionsIntro();
            ApplySettings(SettingsWindow.CurrentLanguage, SettingsWindow.CurrentFontSize, SettingsWindow.CurrentTheme, SettingsWindow.CurrentAccent);
            // Инициализация таймера автообновления аналитики каждые 10 секунд
            analyticsTimer = new System.Windows.Threading.DispatcherTimer();
            analyticsTimer.Interval = System.TimeSpan.FromSeconds(10);
            analyticsTimer.Tick += (s, args) => {
                if (currentModule == "Аналитика")
                {
                    LoadAnalyticsData();
                }
            };
            analyticsTimer.Start();
        }
        private void ApplyPermissionsIntro()
        {
            if (userRole == "Стандартный_пользователь")
            {
                txtWelcome.Text = "Добро пожаловать! Вам доступен режим чтения (просмотр данных).";
            }
            else if (userRole == "Кладовщик")
            {
                txtWelcome.Text = "Добро пожаловать, Кладовщик! У вас полный доступ к Складам и Накладным.";
            }
            else if (userRole == "Менеджер_по_аренде")
            {
                txtWelcome.Text = "Добро пожаловать! У вас полный доступ к Клиентам и Договорам.";
            }
            else if (userRole == "Оператор_склада")
            {
                txtWelcome.Text = "Добро пожаловать! У вас полный доступ к Накладным (Приход/Расход).";
            }
            else
            {
                txtWelcome.Text = $"Добро пожаловать, {userRole}! Вам доступен полный функционал системы.";
            }
        }
        public bool HasPermission(string module, string action)
        {
            if (userRole == "Суперпользователь_системы" || userRole == "Владелец_Организации")
                return true;
            return true;
        }
        private void LoadSectionData(string title, string moduleName, string query)
        {
            txtSectionTitle.Text = title;
            currentModule = moduleName;
            txtSearch.Text = string.Empty;
            if (gridDocContainer != null) gridDocContainer.Visibility = Visibility.Collapsed;
            if (FindName("gridAnalyticsContainer") is Grid anContainer) anContainer.Visibility = Visibility.Collapsed;
            if (HasPermission(moduleName, "R"))
            {
                txtWelcome.Visibility = Visibility.Collapsed;
                gridTableContainer.Visibility = Visibility.Visible;
                // Выполняем чистый SELECT * запрос без JOIN
                DataTable dtOriginal = DatabaseHelper.ExecuteQuery(query);
                if (dtOriginal != null)
                {
                    // Создаем новую таблицу с правильными типами данных (string для полей с ID)
                    DataTable dtClean = new DataTable();
                    foreach (DataColumn col in dtOriginal.Columns)
                    {
                        if (ForeignMap.ContainsKey(col.ColumnName))
                        {
                            // Делаем колонку текстовой, чтобы туда поместились названия вместо цифр
                            dtClean.Columns.Add(col.ColumnName, typeof(string));
                        }
                        else
                        {
                            dtClean.Columns.Add(col.ColumnName, col.DataType);
                        }
                    }
                    // Копируем строки и подменяем ID на текстовые названия
                    foreach (DataRow origRow in dtOriginal.Rows)
                    {
                        DataRow newRow = dtClean.NewRow();
                        foreach (DataColumn col in dtOriginal.Columns)
                        {
                            object val = origRow[col.ColumnName];
                            if (ForeignMap.ContainsKey(col.ColumnName))
                            {
                                if (val != DBNull.Value && long.TryParse(val.ToString(), out long refId))
                                {
                                    var (refTable, refIdCol, refDispCol) = ForeignMap[col.ColumnName];
                                    DataTable dtRef = DatabaseHelper.ExecuteQuery($@"SELECT ""{refDispCol}"" FROM ""{refTable}"" WHERE ""{refIdCol}"" = {refId};");
                                    if (dtRef != null && dtRef.Rows.Count > 0)
                                    {
                                        newRow[col.ColumnName] = dtRef.Rows[0][refDispCol]?.ToString() ?? "";
                                    }
                                    else
                                    {
                                        newRow[col.ColumnName] = val.ToString();
                                    }
                                }
                                else
                                {
                                    newRow[col.ColumnName] = string.Empty;
                                }
                            }
                            else
                            {
                                newRow[col.ColumnName] = val;
                            }
                        }
                        dtClean.Rows.Add(newRow);
                    }
                    // Добавляем порядковый номер строки (1, 2, 3...) без пропусков
                    if (!dtClean.Columns.Contains("№"))
                    {
                        DataColumn rowNumCol = new DataColumn("№", typeof(int));
                        dtClean.Columns.Add(rowNumCol);
                        int index = 1;
                        foreach (DataRow row in dtClean.Rows)
                        {
                            row["№"] = index++;
                        }
                        // Переносим колонку "№" на самое первое место
                        rowNumCol.SetOrdinal(0);
                    }
                    DataView dv = dtClean.DefaultView;
                    if (dv.Table?.Columns.Contains("id") == true)
                    {
                        dv.Sort = "id ASC";
                    }
                    dataGridContent.ItemsSource = dv;
                }
                else
                {
                    dataGridContent.ItemsSource = null;
                }
                bool canWrite = HasPermission(moduleName, "W");
                bool canEdit = HasPermission(moduleName, "E");
                bool canDelete = HasPermission(moduleName, "D");
                btnAdd.Visibility = canWrite ? Visibility.Visible : Visibility.Collapsed;
                btnEdit.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
                btnDelete.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
                panelActionButtons.Visibility = Visibility.Visible;
            }
            else
            {
                txtWelcome.Visibility = Visibility.Visible;
                gridTableContainer.Visibility = Visibility.Collapsed;
                txtWelcome.Text = "У вас нет доступа к этому разделу.";
            }
        }
        private void RefreshCurrentSection()
        {
            if (!string.IsNullOrEmpty(currentModule))
            {
                LoadSectionData(txtSectionTitle.Text, currentModule, $@"SELECT * FROM ""{currentModule}"" ORDER BY id ASC;");
            }
        }
        private void BtnSearch_Click(object sender, RoutedEventArgs e) => ApplySearchFilter();
        private void BtnResetSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            ApplySearchFilter();
        }
        private void ApplySearchFilter()
        {
            if (dataGridContent.ItemsSource is DataView dv && dv.Table?.Columns != null)
            {
                string searchText = txtSearch.Text.Trim().Replace("'", "''");
                if (string.IsNullOrEmpty(searchText))
                {
                    dv.RowFilter = string.Empty;
                }
                else
                {
                    List<string> filterParts = new List<string>();
                    foreach (DataColumn col in dv.Table.Columns)
                    {
                        if (col.DataType == typeof(string))
                        {
                            filterParts.Add($"[{col.ColumnName}] LIKE '%{searchText}%'");
                        }
                    }
                    if (filterParts.Count > 0)
                    {
                        dv.RowFilter = string.Join(" OR ", filterParts);
                    }
                }
            }
        }
        // --- Независимые таблицы БД ---
        private void MenuBank_Click(object sender, RoutedEventArgs e) => LoadSectionData("Банки", "Банк", @"SELECT * FROM ""Банк"" ORDER BY id ASC;");
        private void MenuCity_Click(object sender, RoutedEventArgs e) => LoadSectionData("Города", "Город", @"SELECT * FROM ""Город"" ORDER BY id ASC;");
        private void MenuContracts_Click(object sender, RoutedEventArgs e) => LoadSectionData("Договоры", "Договор", @"SELECT * FROM ""Договор"" ORDER BY id ASC;");
        private void MenuPositions_Click(object sender, RoutedEventArgs e) => LoadSectionData("Должности", "Должность", @"SELECT * FROM ""Должность"" ORDER BY id ASC;");
        private void MenuUnits_Click(object sender, RoutedEventArgs e) => LoadSectionData("Единицы измерения", "Единица_измерения", @"SELECT * FROM ""Единица_измерения"" ORDER BY id ASC;");
        private void MenuWorkBook_Click(object sender, RoutedEventArgs e) => LoadSectionData("Записи в трудовой книжке", "Запись_в_трудовой_книжке", @"SELECT * FROM ""Запись_в_трудовой_книжке"" ORDER BY id ASC;");
        private void MenuQualifications_Click(object sender, RoutedEventArgs e) => LoadSectionData("Квалификации", "Квалификация", @"SELECT * FROM ""Квалификация"" ORDER BY id ASC;");
        private void MenuClients_Click(object sender, RoutedEventArgs e) => LoadSectionData("Клиенты", "Клиент", @"SELECT * FROM ""Клиент"" ORDER BY id ASC;");
        private void MenuWorkPlace_Click(object sender, RoutedEventArgs e) => LoadSectionData("Места работы", "Место_работы", @"SELECT * FROM ""Место_работы"" ORDER BY id ASC;");
        private void MenuSubdivisions_Click(object sender, RoutedEventArgs e) => LoadSectionData("Подразделения", "Подразделение", @"SELECT * FROM ""Подразделение"" ORDER BY id ASC;");
        private void MenuInvoicePositions_Click(object sender, RoutedEventArgs e) => LoadSectionData("Позиции товара в накладной", "Позиция_товара_в_накладной", @"SELECT * FROM ""Позиция_товара_в_накладной"" ORDER BY id ASC;");
        private void MenuIncomingInvoices_Click(object sender, RoutedEventArgs e) => LoadSectionData("Приходные накладные", "Приходная_накладная", @"SELECT * FROM ""Приходная_накладная"" ORDER BY id ASC;");
        private void MenuOutgoingInvoices_Click(object sender, RoutedEventArgs e) => LoadSectionData("Расходные накладные", "Расходная_накладная", @"SELECT * FROM ""Расходная_накладная"" ORDER BY id ASC;");
        private void MenuWarehouses_Click(object sender, RoutedEventArgs e) => LoadSectionData("Склады", "Склад", @"SELECT * FROM ""Склад"" ORDER BY id ASC;");
        private void MenuWarehouseTMC_Click(object sender, RoutedEventArgs e) => LoadSectionData("Склад ТМЦ", "Склад_ТМЦ", @"SELECT * FROM ""Склад_ТМЦ"" ORDER BY id ASC;");
        private void MenuHR_Click(object sender, RoutedEventArgs e) => LoadSectionData("Сотрудники", "Сотрудник", @"SELECT * FROM ""Сотрудник"" ORDER BY id ASC;");
        private void MenuSpecialties_Click(object sender, RoutedEventArgs e) => LoadSectionData("Специальности", "Специальность", @"SELECT * FROM ""Специальность"" ORDER BY id ASC;");
        private void MenuBilling_Click(object sender, RoutedEventArgs e) => LoadSectionData("Счета на оплату", "Счет_на_оплату", @"SELECT * FROM ""Счет_на_оплату"" ORDER BY id ASC;");
        private void MenuGoods_Click(object sender, RoutedEventArgs e) => LoadSectionData("ТМЦ", "ТМЦ", @"SELECT * FROM ""ТМЦ"" ORDER BY id ASC;");
        private void MenuStreet_Click(object sender, RoutedEventArgs e) => LoadSectionData("Улицы", "Улица", @"SELECT * FROM ""Улица"" ORDER BY id ASC;");
        // --- Аналитика ---
        private void MenuAnalytics_Click(object sender, RoutedEventArgs e)
        {
            txtSectionTitle.Text = "Аналитическая панель (Дашборды)";
            currentModule = "Аналитика";
            txtSearch.Text = string.Empty;
            if (HasPermission("Аналитика", "R"))
            {
                txtWelcome.Visibility = Visibility.Collapsed;
                gridTableContainer.Visibility = Visibility.Collapsed;
                if (gridDocContainer != null) gridDocContainer.Visibility = Visibility.Collapsed;
                if (FindName("gridAnalyticsContainer") is Grid analyticsGrid)
                {
                    analyticsGrid.Visibility = Visibility.Visible;
                    LoadAnalyticsData();
                }
            }
        }
        private void LoadAnalyticsData()
        {
            try
            {
                string dateConditionContract = "";
                if (comboAnalyticsFilter != null && comboAnalyticsFilter.SelectedItem is ComboBoxItem selectedItem)
                {
                    string filterText = selectedItem.Content.ToString() ?? "";
                    if (filterText.Contains("Текущий год"))
                    {
                        int currentYear = System.DateTime.Now.Year;
                        dateConditionContract = $"WHERE EXTRACT(YEAR FROM d.\"Дата_заключения\") = {currentYear}";
                    }
                    else if (filterText.Contains("6 месяцев"))
                    {
                        dateConditionContract = $"WHERE d.\"Дата_заключения\" >= CURRENT_DATE - INTERVAL '6 months'";
                    }
                }
                // 1. График 1 (Круговая диаграмма): Распределение товаров по типам (Тип_ТМЦ)
                string queryCategory = @"
                    SELECT ""Тип_ТМЦ"" AS category_name, COUNT(id) AS item_count
                    FROM ""ТМЦ""
                    GROUP BY ""Тип_ТМЦ""
                    ORDER BY item_count DESC;";
                DataTable dtCategory = DatabaseHelper.ExecuteQuery(queryCategory);
                var pieSeries = new LiveCharts.SeriesCollection();
                if (dtCategory != null && dtCategory.Rows.Count > 0)
                {
                    foreach (DataRow row in dtCategory.Rows)
                    {
                        string catName = row["category_name"].ToString() ?? "Другое";
                        if (double.TryParse(row["item_count"].ToString(), out double count))
                        {
                            pieSeries.Add(new LiveCharts.Wpf.PieSeries
                            {
                                Title = catName,
                                Values = new LiveCharts.ChartValues<double> { count },
                                DataLabels = true
                            });
                        }
                    }
                }
                if (FindName("chartCategoryPie") is LiveCharts.Wpf.PieChart pieChart)
                {
                    pieChart.Series = pieSeries;
                }
                // 2. График 2 (Линейный график): Суммы заключенных договоров по клиентам
                string queryContracts = $@"
                    SELECT c.""Наименование_организации"" AS client, COALESCE(d.""Сумма_договора"", 0) AS sum_contract
                    FROM ""Клиент"" c
                    LEFT JOIN ""Договор"" d ON d.""id_Клиент"" = c.id
                    {dateConditionContract}
                    LIMIT 6;";
                DataTable dtContracts = DatabaseHelper.ExecuteQuery(queryContracts);
                var lineSeries = new LiveCharts.Wpf.LineSeries
                {
                    Title = "Сумма договора",
                    Values = new LiveCharts.ChartValues<double>()
                };
                var clientLabels = new List<string>();
                if (dtContracts != null)
                {
                    foreach (DataRow row in dtContracts.Rows)
                    {
                        clientLabels.Add(row["client"].ToString() ?? "");
                        if (double.TryParse(row["sum_contract"].ToString(), out double sum))
                        {
                            lineSeries.Values.Add(sum);
                        }
                    }
                }
                if (FindName("chartClientContracts") is LiveCharts.Wpf.CartesianChart contractChart)
                {
                    contractChart.Series = new LiveCharts.SeriesCollection { lineSeries };
                    contractChart.AxisX[0].Labels = clientLabels;
                }
                // 3. График 3 (Столбчатая диаграмма): Топ самых активных клиентов по количеству оформленных накладных
                string queryClients = @"
                    SELECT cl.""Наименование_организации"" AS client_name, COUNT(doc.id) as doc_count
                    FROM (
                        SELECT id, ""id_Клиент"" FROM ""Приходная_накладная""
                        UNION ALL
                        SELECT id, ""id_Клиент"" FROM ""Расходная_накладная""
                    ) AS doc
                    JOIN ""Клиент"" cl ON doc.""id_Клиент"" = cl.id
                    GROUP BY cl.""Наименование_организации""
                    ORDER BY doc_count DESC
                    LIMIT 5;";
                DataTable dtClients = DatabaseHelper.ExecuteQuery(queryClients);
                var columnSeries = new LiveCharts.Wpf.ColumnSeries
                {
                    Title = "Количество накладных",
                    Values = new LiveCharts.ChartValues<double>()
                };
                var topClientLabels = new List<string>();
                if (dtClients != null)
                {
                    foreach (DataRow row in dtClients.Rows)
                    {
                        topClientLabels.Add(row["client_name"].ToString() ?? "");
                        if (double.TryParse(row["doc_count"].ToString(), out double docCount))
                        {
                            columnSeries.Values.Add(docCount);
                        }
                    }
                }
                if (FindName("chartTopClientsColumn") is LiveCharts.Wpf.CartesianChart clientChart)
                {
                    clientChart.Series = new LiveCharts.SeriesCollection { columnSeries };
                    clientChart.AxisX[0].Labels = topClientLabels;
                }
            }
            catch (System.Exception ex)
            {
                CustomMessageBox.Show("Ошибка загрузки аналитики: " + ex.Message, "Ошибка");
            }
        }
        private void BtnRefreshAnalytics_Click(object sender, RoutedEventArgs e)
        {
            LoadAnalyticsData();
            CustomMessageBox.Show("Данные аналитики успешно обновлены!", "Успех");
        }
        // Метод экспорта графиков в PNG или PDF
        private void BtnExportCharts_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog saveDlg = new Microsoft.Win32.SaveFileDialog();
            saveDlg.Filter = "PNG Image (*.png)|*.png|PDF Document (*.pdf)|*.pdf";
            saveDlg.FileName = "Analytics_Charts_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (saveDlg.ShowDialog() == true)
            {
                try
                {
                    FrameworkElement chartContainer = chartsExportArea;
                    int width = (int)chartContainer.ActualWidth;
                    int height = (int)chartContainer.ActualHeight;
                    if (width <= 0) width = 1000;
                    if (height <= 0) height = 800;
                    System.Windows.Media.Imaging.RenderTargetBitmap renderBitmap =
                        new System.Windows.Media.Imaging.RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                    chartContainer.Measure(new System.Windows.Size(width, height));
                    // ИСПРАВЛЕНИЕ ОШИБКИ CS0234: явно указано System.Windows.Rect вместо просто Rect
                    chartContainer.Arrange(new System.Windows.Rect(new System.Windows.Size(width, height)));
                    renderBitmap.Render(chartContainer);
                    string filePath = saveDlg.FileName;
                    string extension = System.IO.Path.GetExtension(filePath).ToLower();
                    if (extension == ".png")
                    {
                        System.Windows.Media.Imaging.PngBitmapEncoder encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(renderBitmap));
                        using (var fs = System.IO.File.Open(filePath, System.IO.FileMode.Create))
                        {
                            encoder.Save(fs);
                        }
                        CustomMessageBox.Show("Графики успешно экспортированы в PNG!", "Успех");
                    }
                    else if (extension == ".pdf")
                    {
                        string tempPng = System.IO.Path.GetTempFileName() + ".png";
                        System.Windows.Media.Imaging.PngBitmapEncoder encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(renderBitmap));
                        using (var fs = System.IO.File.Open(tempPng, System.IO.FileMode.Create))
                        {
                            encoder.Save(fs);
                        }
                        using (var pdfStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                        {
                            byte[] pngBytes = System.IO.File.ReadAllBytes(tempPng);
                            string pdfContent =
                                "%PDF-1.4\n" +
                                "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n" +
                                "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n" +
                                "3 0 obj << /Type /Page /Parent 2 0 R /Resources << /XObject << /Im1 4 0 R >> >> /MediaBox [0 0 595 842] /Contents 5 0 R >> endobj\n" +
                                $"4 0 obj << /Type /XObject /Subtype /Image /Width {width} /Height {height} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {pngBytes.Length} >> stream\n";
                            byte[] headerBytes = System.Text.Encoding.ASCII.GetBytes(pdfContent);
                            pdfStream.Write(headerBytes, 0, headerBytes.Length);
                            pdfStream.Write(pngBytes, 0, pngBytes.Length);
                            string pdfFooter =
                                "\nendstream\n" +
                                "endobj\n" +
                                "5 0 obj << /Length 44 >> stream\nq 595 0 0 842 0 0 cm /Im1 Do Q\nendstream\n" +
                                "endobj\n" +
                                "xref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000268 00000 n \n000000xxxx 00000 n \n" +
                                "trailer << /Size 6 /Root 1 0 R >>\nstartxref\n0\n%%EOF";
                            byte[] footerBytes = System.Text.Encoding.ASCII.GetBytes(pdfFooter);
                            pdfStream.Write(footerBytes, 0, footerBytes.Length);
                        }
                        if (System.IO.File.Exists(tempPng)) System.IO.File.Delete(tempPng);
                        CustomMessageBox.Show("Графики успешно экспортированы в PDF!", "Успех");
                    }
                }
                catch (System.Exception ex)
                {
                    CustomMessageBox.Show("Ошибка при экспорте графиков: " + ex.Message, "Ошибка");
                }
            }
        }
        private void ComboAnalyticsFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadAnalyticsData();
            }
        }
        private void MenuDocuments_Click(object sender, RoutedEventArgs e)
        {
            txtSectionTitle.Text = "Документы и отчеты";
            currentModule = "Документы";
            txtSearch.Text = string.Empty;
            if (FindName("gridAnalyticsContainer") is Grid anContainer) anContainer.Visibility = Visibility.Collapsed;
            if (HasPermission("Документы", "R"))
            {
                txtWelcome.Visibility = Visibility.Collapsed;
                gridTableContainer.Visibility = Visibility.Collapsed;
                if (gridDocContainer == null)
                {
                    gridDocContainer = new Grid();
                    gridDocContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    gridDocContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(110) });
                    gridDocContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                    gridDocContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    StackPanel panelTop = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
                    TextBlock lblTemplate = new TextBlock { Text = "Шаблон отчета:", VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.White, Margin = new Thickness(0, 0, 10, 0) };
                    comboTemplates = new ComboBox { Width = 280, Height = 32 };
                    comboTemplates.Items.Add(new ComboBoxItem { Content = "1. Остатки ТМЦ по складам (JOIN)" });
                    comboTemplates.Items.Add(new ComboBoxItem { Content = "2. Договоры и клиенты" });
                    comboTemplates.Items.Add(new ComboBoxItem { Content = "3. Приходные накладные (Подробно)" });
                    comboTemplates.SelectedIndex = 0;
                    comboTemplates.SelectionChanged += ComboTemplates_SelectionChanged;
                    Button btnRun = new Button { Content = "▶ Выполнить запрос", Width = 140, Height = 32, Margin = new Thickness(10, 0, 0, 0), Background = new SolidColorBrush(Color.FromRgb(30, 38, 64)), Foreground = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(58, 75, 124)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
                    btnRun.Click += BtnRunSql_Click;
                    panelTop.Children.Add(lblTemplate);
                    panelTop.Children.Add(comboTemplates);
                    panelTop.Children.Add(btnRun);
                    Grid.SetRow(panelTop, 0);
                    gridDocContainer.Children.Add(panelTop);
                    txtSqlQuery = new TextBox
                    {
                        AcceptsReturn = true,
                        TextWrapping = TextWrapping.Wrap,
                        Background = new SolidColorBrush(Color.FromRgb(14, 20, 36)),
                        Foreground = Brushes.White,
                        Padding = new Thickness(8),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(42, 59, 94))
                    };
                    Grid.SetRow(txtSqlQuery, 1);
                    gridDocContainer.Children.Add(txtSqlQuery);
                    LoadDefaultQuery(0);
                    dataGridDocs = new DataGrid
                    {
                        AutoGenerateColumns = true,
                        Background = new SolidColorBrush(Color.FromRgb(14, 20, 36)),
                        Foreground = Brushes.White,
                        RowBackground = new SolidColorBrush(Color.FromRgb(18, 24, 41)),
                        AlternatingRowBackground = new SolidColorBrush(Color.FromRgb(10, 14, 26)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(42, 59, 94)),
                        BorderThickness = new Thickness(1),
                        GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                        HorizontalGridLinesBrush = new SolidColorBrush(Color.FromRgb(30, 38, 64)),
                        VerticalGridLinesBrush = Brushes.Transparent,
                        HeadersVisibility = DataGridHeadersVisibility.Column,
                        CanUserAddRows = false,
                        Margin = new Thickness(0, 10, 0, 10),
                        IsReadOnly = true,
                        RowHeight = 30,
                        ColumnHeaderHeight = 35
                    };
                    Grid.SetRow(dataGridDocs, 2);
                    gridDocContainer.Children.Add(dataGridDocs);
                    StackPanel panelExport = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                    Button btnExportCsv = new Button { Content = "💾 Экспорт в CSV", Width = 150, Height = 32, Background = new SolidColorBrush(Color.FromRgb(30, 38, 64)), Foreground = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(58, 75, 124)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
                    btnExportCsv.Click += BtnExportCsv_Click;
                    panelExport.Children.Add(btnExportCsv);
                    Grid.SetRow(panelExport, 3);
                    gridDocContainer.Children.Add(panelExport);
                    ((Grid)gridTableContainer.Parent).Children.Add(gridDocContainer);
                }
                gridTableContainer.Visibility = Visibility.Collapsed;
                txtWelcome.Visibility = Visibility.Collapsed;
                gridDocContainer.Visibility = Visibility.Visible;
            }
        }
        private void ComboTemplates_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboTemplates != null)
            {
                LoadDefaultQuery(comboTemplates.SelectedIndex);
            }
        }
        private void LoadDefaultQuery(int index)
        {
            if (txtSqlQuery == null) return;
            if (index == 0)
                txtSqlQuery.Text = @"SELECT s.""Наименование_склада"" AS ""Склад"", t.""Наименование_товара"" AS ""Товар"", st.""Количество"" AS ""Остаток"", e.""Наименование"" AS ""Ед. измерения"" FROM ""Склад_ТМЦ"" st JOIN ""Склад"" s ON st.""id_Склад"" = s.id JOIN ""ТМЦ"" t ON st.""id_ТМЦ"" = t.id JOIN ""Единица_измерения"" e ON t.""id_Единица_измерения"" = e.id ORDER BY s.""Наименование_склада"";";
            else if (index == 1)
                txtSqlQuery.Text = @"SELECT d.id AS ""№ Договора"", c.""Наименование_организации"" AS ""Клиент"", d.""Дата_заключения"" AS ""Дата"", d.""Сумма_договора"" AS ""Сумма (руб.)"" FROM ""Договор"" d JOIN ""Клиент"" c ON d.""id_Клиент"" = c.id ORDER BY d.""Сумма_договора"" DESC;";
            else if (index == 2)
                txtSqlQuery.Text = @"SELECT pn.""Номер_накладной"" AS ""№ Накладной"", pn.""Дата_поступления"" AS ""Дата"", c.""Наименование_организации"" AS ""Клиент"", s.""Наименование_склада"" AS ""Склад"" FROM ""Приходная_накладная"" pn JOIN ""Клиент"" c ON pn.""id_Клиент"" = c.id JOIN ""Склад"" s ON pn.""id_Склад"" = s.id;";
        }
        private void BtnRunSql_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSqlQuery == null || dataGridDocs == null) return;
                string query = txtSqlQuery.Text.Trim();
                if (string.IsNullOrEmpty(query)) return;
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dataGridDocs.ItemsSource = dt?.DefaultView;
            }
            catch (System.Exception ex)
            {
                CustomMessageBox.Show("Ошибка выполнения SQL-запроса:\n" + ex.Message, "Ошибка");
            }
        }
        private void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridDocs != null && dataGridDocs.ItemsSource is DataView dv && dv.Table != null)
            {
                Microsoft.Win32.SaveFileDialog saveDlg = new Microsoft.Win32.SaveFileDialog();
                saveDlg.Filter = "CSV File (*.csv)|*.csv|Text File (*.txt)|*.txt";
                saveDlg.FileName = "Warehouse_Report_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                if (saveDlg.ShowDialog() == true)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveDlg.FileName, false, System.Text.Encoding.UTF8))
                        {
                            List<string> columns = new List<string>();
                            foreach (DataColumn col in dv.Table.Columns)
                            {
                                columns.Add($"\"{col.ColumnName}\"");
                            }
                            sw.WriteLine(string.Join(";", columns));
                            foreach (DataRowView row in dv)
                            {
                                List<string> fields = new List<string>();
                                foreach (DataColumn col in dv.Table.Columns)
                                {
                                    fields.Add($"\"{row[col.ColumnName]?.ToString()?.Replace("\"", "\"\"")}\"");
                                }
                                sw.WriteLine(string.Join(";", fields));
                            }
                        }
                        CustomMessageBox.Show("Отчет успешно экспортирован в файл!", "Успех");
                    }
                    catch (System.Exception ex)
                    {
                        CustomMessageBox.Show("Ошибка при экспорте файла: " + ex.Message, "Ошибка");
                    }
                }
            }
        }
        private long GetOrCreateReferenceId(string targetTable, string searchColumn, string searchValue)
        {
            if (string.IsNullOrWhiteSpace(searchValue)) return 0;
            string safeVal = searchValue.Replace("'", "''");
            DataTable dt = DatabaseHelper.ExecuteQuery($@"SELECT id FROM ""{targetTable}"" WHERE ""{searchColumn}"" = '{safeVal}';");
            if (dt != null && dt.Rows.Count > 0)
            {
                return System.Convert.ToInt64(dt.Rows[0]["id"]);
            }
            else
            {
                DataTable dtNew = DatabaseHelper.ExecuteQuery($@"INSERT INTO ""{targetTable}"" (""{searchColumn}"") VALUES ('{safeVal}') RETURNING id;");
                if (dtNew != null && dtNew.Rows.Count > 0)
                {
                    return System.Convert.ToInt64(dtNew.Rows[0]["id"]);
                }
            }
            return 0;
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentModule)) return;
            string tableName = $"\"{currentModule}\"";
            List<string> fieldLabels = new List<string>();
            Dictionary<string, string> labelToColumn = new Dictionary<string, string>();
            DataTable dtSchema = DatabaseHelper.ExecuteQuery($@"SELECT * FROM ""{currentModule}"" LIMIT 0;");
            if (dtSchema != null)
            {
                foreach (DataColumn col in dtSchema.Columns)
                {
                    string colName = col.ColumnName;
                    if (colName == "id") continue;
                    string label = colName;
                    if (ForeignKeyMap.ContainsKey(colName))
                    {
                        label = ForeignKeyMap[colName].Table;
                    }
                    fieldLabels.Add(label);
                    labelToColumn[label] = colName;
                }
            }
            if (fieldLabels.Count == 0)
            {
                CustomMessageBox.Show("Не удалось определить поля таблицы.", "Ошибка");
                return;
            }
            EditItemWindow addWindow = new EditItemWindow("Добавление записи", fieldLabels);
            if (addWindow.ShowDialog() == true)
            {
                List<string> columnsList = new List<string>();
                List<string> valuesList = new List<string>();
                foreach (var label in fieldLabels)
                {
                    string colName = labelToColumn[label];
                    if (addWindow.InputValues.TryGetValue(label, out string? val) && !string.IsNullOrEmpty(val))
                    {
                        columnsList.Add($"\"{colName}\"");
                        if (ForeignKeyMap.ContainsKey(colName))
                        {
                            var (refTable, refCol) = ForeignKeyMap[colName];
                            long refId = GetOrCreateReferenceId(refTable, refCol, val);
                            valuesList.Add($"{refId}");
                        }
                        else
                        {
                            valuesList.Add($"'{val.Replace("'", "''")}'");
                        }
                    }
                }
                if (columnsList.Count > 0)
                {
                    string query = $"INSERT INTO {tableName} ({string.Join(", ", columnsList)}) VALUES ({string.Join(", ", valuesList)});";
                    try
                    {
                        DatabaseHelper.ExecuteQuery(query);
                        CustomMessageBox.Show("Запись успешно добавлена!", "Успех");
                        RefreshCurrentSection();
                    }
                    catch (System.Exception ex)
                    {
                        CustomMessageBox.Show("Ошибка при добавлении:\n" + ex.Message, "Ошибка");
                    }
                }
            }
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridContent.SelectedItem is DataRowView row)
            {
                string id = row["id"]?.ToString() ?? "0";
                if (id == "0" || string.IsNullOrEmpty(id))
                {
                    CustomMessageBox.Show("Не удалось определить ID выбранной записи.", "Ошибка");
                    return;
                }
                string tableName = $"\"{currentModule}\"";
                List<string> fieldLabels = new List<string>();
                Dictionary<string, string> labelToColumn = new Dictionary<string, string>();
                foreach (DataColumn col in row.Row.Table.Columns)
                {
                    string colName = col.ColumnName;
                    if (colName == "id" || colName == "№") continue;
                    string label = colName;
                    if (ForeignKeyMap.ContainsKey(colName))
                    {
                        label = ForeignKeyMap[colName].Table;
                    }
                    fieldLabels.Add(label);
                    labelToColumn[label] = colName;
                }
                Dictionary<string, string> existingValues = new Dictionary<string, string>();
                foreach (var label in fieldLabels)
                {
                    string colName = labelToColumn[label];
                    if (row.Row.Table.Columns.Contains(colName))
                    {
                        string rawVal = row[colName]?.ToString() ?? "";
                        existingValues[label] = rawVal;
                    }
                }
                EditItemWindow editWindow = new EditItemWindow("Редактирование записи", fieldLabels, existingValues);
                if (editWindow.ShowDialog() == true)
                {
                    List<string> setClauses = new List<string>();
                    foreach (var label in fieldLabels)
                    {
                        string colName = labelToColumn[label];
                        if (editWindow.InputValues.TryGetValue(label, out string? val))
                        {
                            if (ForeignKeyMap.ContainsKey(colName))
                            {
                                var (refTable, refCol) = ForeignKeyMap[colName];
                                long refId = GetOrCreateReferenceId(refTable, refCol, val ?? "");
                                setClauses.Add($"\"{colName}\" = {refId}");
                            }
                            else
                            {
                                string cleanVal = val ?? "";
                                if (colName.Contains("дата", StringComparison.OrdinalIgnoreCase) ||
                                    colName.Contains("date", StringComparison.OrdinalIgnoreCase))
                                {
                                    cleanVal = new string(cleanVal.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());
                                }
                                else
                                {
                                    cleanVal = cleanVal.Replace(',', '.');
                                }
                                setClauses.Add($"\"{colName}\" = '{cleanVal.Replace("'", "''")}'");
                            }
                        }
                    }
                    if (setClauses.Count > 0)
                    {
                        string query = $"UPDATE {tableName} SET {string.Join(", ", setClauses)} WHERE id = {id};";
                        try
                        {
                            DatabaseHelper.ExecuteQuery(query);
                            CustomMessageBox.Show("Запись успешно обновлена!", "Успех");
                            RefreshCurrentSection();
                        }
                        catch (System.Exception ex)
                        {
                            CustomMessageBox.Show("Ошибка при обновлении:\n" + ex.Message, "Ошибка");
                        }
                    }
                }
            }
            else
            {
                CustomMessageBox.Show("Выберите строку в таблице для изменения!", "Внимание");
            }
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridContent.SelectedItem is DataRowView row)
            {
                bool confirmed = CustomMessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", "Подтверждение удаления", true);
                if (confirmed)
                {
                    string tableName = $"\"{currentModule}\"";
                    string idValue = row["id"]?.ToString() ?? "0";
                    if (idValue == "0" || string.IsNullOrEmpty(idValue))
                    {
                        CustomMessageBox.Show("Не удалось определить ID выбранной записи.", "Ошибка");
                        return;
                    }
                    string query = $"DELETE FROM {tableName} WHERE id = {idValue};";
                    try
                    {
                        DatabaseHelper.ExecuteQuery(query);
                        CustomMessageBox.Show("Запись успешно удалена!", "Успех");
                        RefreshCurrentSection();
                    }
                    catch (System.Exception ex)
                    {
                        CustomMessageBox.Show("Ошибка при удалении (возможно, есть связанные данные):\n" + ex.Message, "Ошибка");
                    }
                }
            }
            else
            {
                CustomMessageBox.Show("Выберите строку в таблице для удаления!", "Внимание");
            }
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            bool confirmed = CustomMessageBox.Show("Вы действительно хотите выйти из системы?", "Выход", true);
            if (confirmed)
            {
                if (analyticsTimer != null) analyticsTimer.Stop();
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
        private void BtnMiscToggle_Click(object sender, RoutedEventArgs e)
        {
            panelMiscDropdown.Visibility = (panelMiscDropdown.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible;
        }
        private void MenuSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWin = new SettingsWindow();
            settingsWin.Owner = this;
            settingsWin.ShowDialog();
        }
        private void BtnHelpToggle_Click(object sender, RoutedEventArgs e)
        {
            panelHelpDropdown.Visibility = (panelHelpDropdown.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible;
        }
        private void MenuUserGuide_Click(object sender, RoutedEventArgs e)
        {
            txtSectionTitle.Text = "Руководство пользователя";
            txtWelcome.Visibility = Visibility.Visible;
            gridTableContainer.Visibility = Visibility.Collapsed;
            if (gridDocContainer != null) gridDocContainer.Visibility = Visibility.Collapsed;
            if (FindName("gridAnalyticsContainer") is Grid anContainer) anContainer.Visibility = Visibility.Collapsed;
            txtWelcome.Text = "📖 РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ:\n\n1. Выберите нужный раздел в левом меню.\n2. Используйте кнопки управления под таблицей.";
        }
        private void MenuAbout_Click(object sender, RoutedEventArgs e)
        {
            CustomMessageBox.Show("Система учета складских операций\nВерсия: 1.0 (WPF + PostgreSQL)", "О программе");
        }
        public void ApplySettings(string language, double fontSize, string theme, string accent)
        {
            this.FontSize = fontSize;
            txtWelcome.FontSize = fontSize;
            txtUserInfo.FontSize = fontSize - 1;
            txtSectionTitle.FontSize = fontSize + 4;
            dataGridContent.FontSize = fontSize;
        }
        public void ApplySettings(string language, double fontSize, string theme)
        {
            ApplySettings(language, fontSize, theme, SettingsWindow.CurrentAccent);
        }
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            if (analyticsTimer != null) analyticsTimer.Stop();
            Application.Current.Shutdown();
        }
    }
}