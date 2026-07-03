using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using testApp.Models;
using Microsoft.Win32;
using System.IO;
using System.Windows.Documents;
using System.Collections.Generic;

namespace testApp
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper db;
        private DataTable currentData;
        private string currentTable = "";
        private string userRole;

        private Dictionary<string, string> columnTranslations = new Dictionary<string, string>
        {
            {"seller_tin", "ИНН продавца"},
            {"seller_company", "Компания"},
            {"country_id", "Страна"},
            {"company_director", "Директор"},
            {"city_id", "Город"},
            {"street_id", "Улица"},
            {"house_number", "Дом"},
            {"director_phone", "Телефон директора"},
            {"sales_manager", "Менеджер"},
            {"sales_phone", "Телефон отдела"},
            {"bank_id", "Банк"},
            {"bank_account", "Счёт"},
            {"customer_tin", "ИНН клиента"},
            {"customer_name", "Клиент"},
            {"customer_director", "Директор клиента"},
            {"barcode", "Штрихкод"},
            {"product_name", "Товар"},
            {"category_id", "Категория"},
            {"manufacture_date", "Дата производства"},
            {"manufacturer", "Производитель"},
            {"unit_id", "Единица измерения"},
            {"unit_price", "Цена"},
            {"quantity", "Количество"},
            {"sale_id", "№ продажи"},
            {"sale_date", "Дата продажи"},
            {"sold_quantity", "Кол-во"},
            {"sale_unit_price", "Цена продажи"},
            {"notes", "Примечание"},
            {"product_barcode", "Штрихкод товара"},
            {"country_name", "Страна"},
            {"city_name", "Город"},
            {"street_name", "Улица"},
            {"bank_name", "Банк"},
            {"unit_name", "Единица измерения"},
            {"shelf_life_date", "Срок годности"},
            {"category_name", "Категория"},
            {"login", "Логин"},
            {"password", "Пароль"},
            {"role", "Роль"},
            {"user_id", "ID пользователя"},
            {"product_name_id", "ID_товара"}
        };

        public MainWindow(string role)
        {
            InitializeComponent();
            db = new DatabaseHelper();
            userRole = role;

            MainDataGrid.AutoGeneratingColumn += MainDataGrid_AutoGeneratingColumn;
            MainDataGrid.BeginningEdit += MainDataGrid_BeginningEdit;

            if (role == "admin")
            {
                UserLabel.Text = "Администратор";
                BtnUsers.Visibility = Visibility.Visible;
                BtnAdd.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
                BtnSave.Visibility = Visibility.Visible;
                BtnCategory.Visibility = Visibility.Visible;
                BtnUnit.Visibility = Visibility.Visible;
                MainDataGrid.IsReadOnly = false;
            }
            else if (role == "operator")
            {
                UserLabel.Text = "Специалист";
                BtnUsers.Visibility = Visibility.Collapsed;
                BtnAdd.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Visible;
                BtnCategory.Visibility = Visibility.Visible;
                BtnUnit.Visibility = Visibility.Visible;
                MainDataGrid.IsReadOnly = false;
            }
            else 
            {
                UserLabel.Text = "Оператор";
                BtnUsers.Visibility = Visibility.Collapsed;
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Collapsed;
                BtnCategory.Visibility = Visibility.Visible;
                BtnUnit.Visibility = Visibility.Visible;

                MainDataGrid.IsReadOnly = true;
            }

            LoadStats();
        }

        private void MainDataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (userRole == "viewer")
            {
                e.Cancel = true;
            }
        }

        private string GetRussianColumnName(string englishName)
        {
            if (columnTranslations.ContainsKey(englishName))
                return columnTranslations[englishName];
            return englishName;
        }

        private string GetEnglishColumnName(string russianName)
        {
            foreach (var pair in columnTranslations)
                if (pair.Value == russianName) return pair.Key;
            return russianName;
        }

        private void MainDataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string header = e.Column.Header.ToString();

            if (currentTable == "country" && header == "country_id") e.Cancel = true;
            if (currentTable == "city" && header == "city_id") e.Cancel = true;
            if (currentTable == "street" && header == "street_id") e.Cancel = true;
            if (currentTable == "bank" && header == "bank_id") e.Cancel = true;
            if (currentTable == "product_category" && header == "category_id") e.Cancel = true;
            if (currentTable == "unit_of_measure" && header == "unit_id") e.Cancel = true;
            if (currentTable == "sales" && header == "sale_id") e.Cancel = true;
            if (currentTable == "users" && header == "user_id") e.Cancel = true;

            string rusHeader = GetRussianColumnName(header);
            if (rusHeader != header) e.Column.Header = rusHeader;
            if (header == "product_photo") e.Cancel = true;
            if (header == "password" && userRole != "admin") e.Cancel = true;
        }

        private void LoadStats()
        {
            try
            {
                StatSellers.Text = db.LoadTable("sellers").Rows.Count.ToString();
                StatCustomers.Text = db.LoadTable("customers").Rows.Count.ToString();
                StatProducts.Text = db.LoadTable("products").Rows.Count.ToString();
                StatSales.Text = db.LoadTable("sales").Rows.Count.ToString();
            }
            catch (Exception ex) { StatusText.Text = "Ошибка: " + ex.Message; }
        }

        private void LoadTable(string table, string displayName)
        {
            if (table == "users" && userRole != "admin")
            {
                MessageBox.Show("Доступ запрещён.");
                return;
            }
            try
            {
                currentTable = table;
                currentData = db.LoadTable(table);
                MainDataGrid.ItemsSource = currentData.DefaultView;
                RowCountText.Text = currentData.Rows.Count + " записей";
                StatusText.Text = "Загружено: " + displayName;
                UpdateColumnComboBoxes();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void UpdateColumnComboBoxes()
        {
            if (currentData == null) return;
            SearchColumn.Items.Clear();
            AdvColumn1.Items.Clear();
            AdvColumn2.Items.Clear();

            foreach (DataColumn col in currentData.Columns)
            {
                string rusName = GetRussianColumnName(col.ColumnName);
                SearchColumn.Items.Add(rusName);
                AdvColumn1.Items.Add(rusName);
                AdvColumn2.Items.Add(rusName);
            }
            if (SearchColumn.Items.Count > 0) SearchColumn.SelectedIndex = 0;
            if (AdvColumn1.Items.Count > 0) AdvColumn1.SelectedIndex = 0;
            if (AdvColumn2.Items.Count > 1) AdvColumn2.SelectedIndex = 1;
        }

        private void BtnSellers_Click(object sender, RoutedEventArgs e) { LoadTable("sellers", "Продавцы"); }
        private void BtnCustomers_Click(object sender, RoutedEventArgs e) { LoadTable("customers", "Клиенты"); }
        private void BtnProducts_Click(object sender, RoutedEventArgs e) { LoadTable("products", "Товары"); }
        private void BtnSales_Click(object sender, RoutedEventArgs e) { LoadTable("sales", "Продажи"); }
        private void BtnCountry_Click(object sender, RoutedEventArgs e) { LoadTable("country", "Страны"); }
        private void BtnCity_Click(object sender, RoutedEventArgs e) { LoadTable("city", "Города"); }
        private void BtnStreet_Click(object sender, RoutedEventArgs e) { LoadTable("street", "Улицы"); }
        private void BtnBank_Click(object sender, RoutedEventArgs e) { LoadTable("bank", "Банки"); }
        private void BtnCategory_Click(object sender, RoutedEventArgs e) { LoadTable("product_category", "Категории товаров"); }
        private void BtnUnit_Click(object sender, RoutedEventArgs e) { LoadTable("unit_of_measure", "Единицы измерения"); }
        private void BtnUsers_Click(object sender, RoutedEventArgs e) { LoadTable("users", "Пользователи"); }
        private void BtnProductName_Click(object sender, RoutedEventArgs e) { LoadTable("product_name", "Названия товаров");}
        private void AddRow_Click(object sender, RoutedEventArgs e)
        {
            if (currentData == null) { MessageBox.Show("Выберите таблицу"); return; }
            DataRow newRow = currentData.NewRow();
            for (int i = 0; i < currentData.Columns.Count; i++)
                if (!currentData.Columns[i].AutoIncrement) newRow[i] = DBNull.Value;
            currentData.Rows.Add(newRow);
            MainDataGrid.ScrollIntoView(newRow);
            StatusText.Text = "Добавлена строка. Нажмите Сохранить";
        }

        private void DeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem == null) { MessageBox.Show("Выберите строку"); return; }
            if (MessageBox.Show("Удалить строку?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            ((DataRowView)MainDataGrid.SelectedItem).Row.Delete();
            StatusText.Text = "Строка удалена. Нажмите Сохранить";
            RowCountText.Text = currentData.Rows.Count + " записей";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (currentData == null) return;
            try
            {
                int rows = db.UpdateTable(currentData, currentTable);
                LoadTable(currentTable, "");
                StatusText.Text = "Сохранено! Изменено: " + rows;
                MessageBox.Show("Сохранено!\nИзменено строк: " + rows, "Успех");
                LoadStats();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentTable)) LoadTable(currentTable, "");
        }

        private void SearchValue_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (currentData == null) return;
            if (SearchColumn.SelectedItem == null) return;
            if (string.IsNullOrEmpty(SearchValue.Text))
            {
                MainDataGrid.ItemsSource = currentData.DefaultView;
                RowCountText.Text = currentData.Rows.Count + " записей";
                return;
            }

            string rusColumn = SearchColumn.SelectedItem.ToString();
            string column = GetEnglishColumnName(rusColumn);
            string operation = ((ComboBoxItem)SearchOperation.SelectedItem)?.Content.ToString();
            string value = SearchValue.Text;
            if (string.IsNullOrEmpty(operation)) operation = "=";

            string filter = operation == "LIKE"
                ? "[" + column + "] LIKE '%" + value.Replace("'", "''") + "%'"
                : "[" + column + "] " + operation + " '" + value.Replace("'", "''") + "'";

            try
            {
                DataRow[] rows = currentData.Select(filter);
                DataTable result = currentData.Clone();
                foreach (DataRow row in rows) result.ImportRow(row);
                MainDataGrid.ItemsSource = result.DefaultView;
                RowCountText.Text = "Найдено: " + rows.Length + " записей";
            }
            catch (Exception) { }
        }

        private void SearchClear_Click(object sender, RoutedEventArgs e)
        {
            SearchValue.Text = "";
            MainDataGrid.ItemsSource = currentData.DefaultView;
            RowCountText.Text = currentData.Rows.Count + " записей";
        }

        private void AdvancedSearchMode_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = AdvancedSearchMode.IsChecked == true;
            AdvancedSearchBorder.Visibility = isChecked ? Visibility.Visible : Visibility.Collapsed;
            StatusText.Text = isChecked ? "Расширенный поиск включён" : "Обычный поиск";

            if (isChecked && currentData != null)
            {
                AdvColumn1.Items.Clear();
                AdvColumn2.Items.Clear();
                foreach (DataColumn col in currentData.Columns)
                {
                    string rusName = GetRussianColumnName(col.ColumnName);
                    AdvColumn1.Items.Add(rusName);
                    AdvColumn2.Items.Add(rusName);
                }
                if (AdvColumn1.Items.Count > 0) AdvColumn1.SelectedIndex = 0;
                if (AdvColumn2.Items.Count > 1) AdvColumn2.SelectedIndex = 1;
                AdvValue1.Text = "";
                AdvValue2.Text = "";
            }
        }

        private void AdvSearchBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentData == null) { MessageBox.Show("Сначала выберите таблицу"); return; }

            string rusCol1 = AdvColumn1.SelectedItem?.ToString();
            string rusCol2 = AdvColumn2.SelectedItem?.ToString();
            string op1 = ((ComboBoxItem)AdvOperation1.SelectedItem)?.Content.ToString();
            string op2 = ((ComboBoxItem)AdvOperation2.SelectedItem)?.Content.ToString();
            string val1 = AdvValue1.Text?.Trim();
            string val2 = AdvValue2.Text?.Trim();
            string logic = ((ComboBoxItem)AdvLogic.SelectedItem)?.Content.ToString();

            if (string.IsNullOrEmpty(val1) && string.IsNullOrEmpty(val2))
            {
                MessageBox.Show("Заполните хотя бы одно значение");
                return;
            }

            string column1 = GetEnglishColumnName(rusCol1);
            string column2 = GetEnglishColumnName(rusCol2);
            string filter = "";

            if (!string.IsNullOrEmpty(val1) && !string.IsNullOrEmpty(column1))
            {
                filter = op1 == "LIKE"
                    ? "[" + column1 + "] LIKE '%" + val1.Replace("'", "''") + "%'"
                    : "[" + column1 + "] " + op1 + " '" + val1.Replace("'", "''") + "'";
            }

            if (!string.IsNullOrEmpty(val2) && !string.IsNullOrEmpty(column2))
            {
                string filter2 = op2 == "LIKE"
                    ? "[" + column2 + "] LIKE '%" + val2.Replace("'", "''") + "%'"
                    : "[" + column2 + "] " + op2 + " '" + val2.Replace("'", "''") + "'";
                filter = string.IsNullOrEmpty(filter) ? filter2 : filter + " " + logic + " " + filter2;
            }

            try
            {
                DataRow[] rows = currentData.Select(filter);
                DataTable result = currentData.Clone();
                foreach (DataRow row in rows) result.ImportRow(row);
                MainDataGrid.ItemsSource = result.DefaultView;
                RowCountText.Text = "Найдено: " + rows.Length + " записей";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка поиска: " + ex.Message); }
        }

        private void MainDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            StatusText.Text = "✏️ Ячейка изменена. Нажмите Сохранить";
        }

        private DataTable GetCurrentData() { return currentData; }

        // ОТЧЁТ 1: Лучшие продавцы за период
        private void ReportBestSeller_Click(object sender, RoutedEventArgs e)
        {
            DatePicker startDatePicker = new DatePicker();
            DatePicker endDatePicker = new DatePicker();
            startDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
            endDatePicker.SelectedDate = DateTime.Now;

            StackPanel panel = new StackPanel();
            panel.Children.Add(new TextBlock { Text = "Начальная дата:", Margin = new Thickness(0, 0, 0, 5) });
            panel.Children.Add(startDatePicker);
            panel.Children.Add(new TextBlock { Text = "Конечная дата:", Margin = new Thickness(0, 10, 0, 5) });
            panel.Children.Add(endDatePicker);

            Window inputWin = new Window
            {
                Title = "Выберите период",
                Content = panel,
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            Button okBtn = new Button { Content = "OK", Width = 80, Height = 30, Margin = new Thickness(0, 15, 0, 0) };
            okBtn.Click += (s, args) => inputWin.Close();
            panel.Children.Add(okBtn);
            inputWin.ShowDialog();

            if (startDatePicker.SelectedDate == null || endDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты");
                return;
            }

            DateTime start = startDatePicker.SelectedDate.Value;
            DateTime end = endDatePicker.SelectedDate.Value;

            string query = @"
                SELECT 
                    s.seller_company AS 'Продавец',
                    s.seller_tin AS 'ИНН',
                    COUNT(sa.sale_id) AS 'Кол-во продаж',
                    SUM(sa.sold_quantity * sa.sale_unit_price) AS 'Выручка'
                FROM sellers s
                JOIN products p ON s.seller_tin = p.seller_tin
                JOIN sales sa ON p.barcode = sa.product_barcode
                WHERE sa.sale_date BETWEEN @start AND @end
                GROUP BY s.seller_tin, s.seller_company
                ORDER BY SUM(sa.sold_quantity * sa.sale_unit_price) DESC";

            try
            {
                DataTable result = db.ExecuteQueryDateRange(query, start, end);
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных за выбранный период");
                    return;
                }
                ShowPrintReportDialog(result, $"Лучшие продавцы за {start:dd.MM.yyyy} - {end:dd.MM.yyyy}");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        // ОТЧЁТ 2: Топ товаров
        private void ReportTopProducts_Click(object sender, RoutedEventArgs e)
        {
            DatePicker startDatePicker = new DatePicker();
            DatePicker endDatePicker = new DatePicker();
            startDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
            endDatePicker.SelectedDate = DateTime.Now;

            StackPanel panel = new StackPanel();
            panel.Children.Add(new TextBlock { Text = "Начальная дата:", Margin = new Thickness(0, 0, 0, 5) });
            panel.Children.Add(startDatePicker);
            panel.Children.Add(new TextBlock { Text = "Конечная дата:", Margin = new Thickness(0, 10, 0, 5) });
            panel.Children.Add(endDatePicker);

            Window inputWin = new Window
            {
                Title = "Выберите период",
                Content = panel,
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            Button okBtn = new Button { Content = "OK", Width = 80, Height = 30, Margin = new Thickness(0, 15, 0, 0) };
            okBtn.Click += (s, args) => inputWin.Close();
            panel.Children.Add(okBtn);
            inputWin.ShowDialog();

            if (startDatePicker.SelectedDate == null || endDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты");
                return;
            }

            DateTime start = startDatePicker.SelectedDate.Value;
            DateTime end = endDatePicker.SelectedDate.Value;

            string query = @"
        SELECT 
            pn.product_name AS 'Товар',
            p.barcode AS 'Штрихкод',
            COUNT(sa.sale_id) AS 'Кол-во продаж',
            SUM(sa.sold_quantity) AS 'Кол-во товара',
            SUM(sa.sold_quantity * sa.sale_unit_price) AS 'Выручка'
        FROM products p
        JOIN product_name pn ON p.product_name_id = pn.product_name_id
        JOIN sales sa ON p.barcode = sa.product_barcode
        WHERE sa.sale_date BETWEEN @start AND @end
        GROUP BY p.barcode, pn.product_name
        ORDER BY SUM(sa.sold_quantity * sa.sale_unit_price) DESC";

            try
            {
                DataTable result = db.ExecuteQueryDateRange(query, start, end);
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных за выбранный период");
                    return;
                }
                ShowPrintReportDialog(result, $"Топ товаров за {start:dd.MM.yyyy} - {end:dd.MM.yyyy}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ShowPrintReportDialog(DataTable data, string title)
        {
            Window previewWin = new Window
            {
                Title = title,
                Width = 950,
                Height = 650,
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DataGrid dg = new DataGrid
            {
                ItemsSource = data.DefaultView,
                AutoGenerateColumns = true,
                IsReadOnly = true,
                Margin = new Thickness(15),
                FontSize = 13
            };

            StackPanel btnPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 15)
            };

            Button printBtn = new Button { Content = "️Печать", Width = 100, Height = 35, Margin = new Thickness(5) };
            Button excelBtn = new Button { Content = "Excel", Width = 100, Height = 35, Margin = new Thickness(5), Background = System.Windows.Media.Brushes.LightGreen };
            Button wordBtn = new Button { Content = "Word", Width = 100, Height = 35, Margin = new Thickness(5), Background = System.Windows.Media.Brushes.LightBlue };
            Button closeBtn = new Button { Content = "Закрыть", Width = 100, Height = 35, Margin = new Thickness(5) };

            printBtn.Click += (s, args) => PrintReport(data, title);
            excelBtn.Click += (s, args) => ExportToExcel(data, title);
            wordBtn.Click += (s, args) => ExportToWord(data, title);
            closeBtn.Click += (s, args) => previewWin.Close();

            btnPanel.Children.Add(printBtn);
            btnPanel.Children.Add(excelBtn);
            btnPanel.Children.Add(wordBtn);
            btnPanel.Children.Add(closeBtn);

            grid.Children.Add(dg);
            grid.Children.Add(btnPanel);
            Grid.SetRow(dg, 0);
            Grid.SetRow(btnPanel, 1);

            previewWin.Content = grid;
            previewWin.ShowDialog();
        }

        private void ExportToExcel(DataTable data, string title)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файлы (*.csv)|*.csv";
            sfd.FileName = title.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            sfd.DefaultExt = ".csv";
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            if (sfd.ShowDialog() != true) return;

            try
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                {
                    // Заголовки
                    for (int i = 0; i < data.Columns.Count; i++)
                    {
                        sw.Write("\"" + data.Columns[i].ColumnName + "\"");
                        if (i < data.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();

                    // Данные
                    foreach (DataRow row in data.Rows)
                    {
                        for (int i = 0; i < data.Columns.Count; i++)
                        {
                            string val = row[i]?.ToString() ?? "";
                            if (IsLongNumber(val))
                            {
                                val = "=\"" + val + "\"";
                            }
                            else
                            {
                                val = "\"" + val.Replace("\"", "\"\"") + "\"";
                            }

                            sw.Write(val);
                            if (i < data.Columns.Count - 1) sw.Write(";");
                        }
                        sw.WriteLine();
                    }
                }
                MessageBox.Show($"Файл Excel (CSV) сохранён:\n{sfd.FileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте в Excel: " + ex.Message);
            }
        }

        // Вспомогательный метод для определения длинных чисел 
        private bool IsLongNumber(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;

            bool isAllDigits = true;
            foreach (char c in value)
            {
                if (!char.IsDigit(c))
                {
                    isAllDigits = false;
                    break;
                }
            }

            return isAllDigits && value.Length >= 10 && value.Length <= 20;
        }

        private void ExportToWord(DataTable data, string title)
{
    SaveFileDialog sfd = new SaveFileDialog();
    sfd.Filter = "RTF файлы (*.rtf)|*.rtf";
    sfd.FileName = title.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
    sfd.DefaultExt = ".rtf";
    sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

    if (sfd.ShowDialog() != true) return;

    try
    {
        FlowDocument doc = new FlowDocument();
        doc.PagePadding = new Thickness(40);

        Paragraph header = new Paragraph(new Run(title));
        header.FontSize = 22;
        header.FontWeight = FontWeights.Bold;
        header.TextAlignment = TextAlignment.Center;
        header.Margin = new Thickness(0, 0, 0, 20);
        doc.Blocks.Add(header);

        Paragraph date = new Paragraph(new Run($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}"));
        date.FontSize = 11;
        date.Foreground = System.Windows.Media.Brushes.Gray;
        date.TextAlignment = TextAlignment.Right;
        doc.Blocks.Add(date);

        Table table = new Table();
        for (int i = 0; i < data.Columns.Count; i++)
            table.Columns.Add(new TableColumn());

        TableRow headerRow = new TableRow();
        headerRow.Background = System.Windows.Media.Brushes.LightGray;
        foreach (DataColumn col in data.Columns)
        {
            TableCell cell = new TableCell(new Paragraph(new Run(col.ColumnName)));
            cell.FontWeight = FontWeights.Bold;
            cell.BorderBrush = System.Windows.Media.Brushes.Black;
            cell.BorderThickness = new Thickness(0.5);
            cell.Padding = new Thickness(8, 5, 8, 5);
            headerRow.Cells.Add(cell);
        }
        table.RowGroups.Add(new TableRowGroup());
        table.RowGroups[0].Rows.Add(headerRow);

        foreach (DataRow row in data.Rows)
        {
            TableRow tr = new TableRow();
            foreach (var item in row.ItemArray)
            {
                TableCell cell = new TableCell(new Paragraph(new Run(item?.ToString() ?? "")));
                cell.BorderBrush = System.Windows.Media.Brushes.Black;
                cell.BorderThickness = new Thickness(0.5);
                cell.Padding = new Thickness(8, 5, 8, 5);
                tr.Cells.Add(cell);
            }
            table.RowGroups[0].Rows.Add(tr);
        }
        doc.Blocks.Add(table);

        TextRange range = new TextRange(doc.ContentStart, doc.ContentEnd);
        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
            range.Save(fs, DataFormats.Rtf);

        MessageBox.Show($"Файл Word (RTF) сохранён:\n{sfd.FileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка при экспорте в Word: " + ex.Message);
    }
}

        private void PrintReport(DataTable data, string title)
        {
            PrintDialog pd = new PrintDialog();
            if (pd.ShowDialog() != true) return;

            FlowDocument doc = new FlowDocument();
            doc.PageWidth = pd.PrintableAreaWidth;
            doc.PageHeight = pd.PrintableAreaHeight;
            doc.PagePadding = new Thickness(40);

            Paragraph header = new Paragraph(new Run(title));
            header.FontSize = 22;
            header.FontWeight = FontWeights.Bold;
            header.TextAlignment = TextAlignment.Center;
            header.Margin = new Thickness(0, 0, 0, 20);
            doc.Blocks.Add(header);

            Paragraph date = new Paragraph(new Run($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}"));
            date.FontSize = 11;
            date.Foreground = System.Windows.Media.Brushes.Gray;
            date.TextAlignment = TextAlignment.Right;
            doc.Blocks.Add(date);

            Table table = new Table();
            for (int i = 0; i < data.Columns.Count; i++)
                table.Columns.Add(new TableColumn());

            TableRow headerRow = new TableRow();
            foreach (DataColumn col in data.Columns)
            {
                TableCell cell = new TableCell(new Paragraph(new Run(col.ColumnName)));
                cell.FontWeight = FontWeights.Bold;
                cell.BorderBrush = System.Windows.Media.Brushes.Black;
                cell.BorderThickness = new Thickness(0.5);
                cell.Padding = new Thickness(8, 5, 8, 5);
                headerRow.Cells.Add(cell);
            }
            table.RowGroups.Add(new TableRowGroup());
            table.RowGroups[0].Rows.Add(headerRow);

            foreach (DataRow row in data.Rows)
            {
                TableRow tr = new TableRow();
                foreach (var item in row.ItemArray)
                {
                    TableCell cell = new TableCell(new Paragraph(new Run(item?.ToString() ?? "")));
                    cell.BorderBrush = System.Windows.Media.Brushes.Black;
                    cell.BorderThickness = new Thickness(0.5);
                    cell.Padding = new Thickness(8, 5, 8, 5);
                    tr.Cells.Add(cell);
                }
                table.RowGroups[0].Rows.Add(tr);
            }
            doc.Blocks.Add(table);
            pd.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, title);
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}