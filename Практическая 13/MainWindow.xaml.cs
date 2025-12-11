using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Calculator;
using Microsoft.Win32;
using ArrayManager;
using static Практическая_13.SettingsWindow;

namespace Практическая_13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
         private int[,] matrix;

        public MainWindow()
        {
            InitializeComponent();
            tbRows.Text = datal.RowCount.ToString();
            tbCols.Text = datal.CulumnCount.ToString();
            this.Loaded += MainWindow_Loaded;
        }
            private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PasswordWindow pas = new PasswordWindow();
            pas.Owner = this;
            pas.ShowDialog();

            if (!pas.IsAuthorized)
            {
                MessageBox.Show("Доступ запрещён.", "Авторизация");
                this.Close();
            }
            else
            {
                UpdateStatus();
            }
        }
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            // Сохраняем текущие значения из UI в datal
            if (int.TryParse(tbRows.Text, out int rows))
                datal.RowCount = rows;

            if (int.TryParse(tbCols.Text, out int cols))
                datal.CulumnCount = cols;

            // Открываем окно настроек
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();

            // После закрытия обновляем UI главного окна
            tbRows.Text = datal.RowCount.ToString();
            tbCols.Text = datal.CulumnCount.ToString();
                }
        private void btn_Close_Click(object sender, RoutedEventArgs e) => Close();

        private void btn_inf_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Анисимов Егор ИСП-21\nЗадача: Создать матрицу M×N. Найти номера строки и столбца для элемента матрицы, наиболее близкого к среднему значению всех её элементов.",
                "О программе");
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            // Создать пустую матрицу MxN
            if (!int.TryParse(tbRows.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное количество строк (M).");
                return;
            }
            if (!int.TryParse(tbCols.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное количество столбцов (N).");
                return;
            }

            matrix = new int[rows, cols];

            // редактирование и автоматическое изменение колонок
            DataGrid.ItemsSource = ArrayManager.ArrayManager.ToDataTable(matrix).DefaultView;

            // очистить результат при изменении исходных данных
            tb_rez.Clear();

            UpdateStatus();
        }

        private void btnFull_Click(object sender, RoutedEventArgs e)
        {
            // Заполнить матрицу случайными числами в диапазоне -50..50
            if (!int.TryParse(tbRows.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное количество строк (M).");
                return;
            }
            if (!int.TryParse(tbCols.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное количество столбцов (N).");
                return;
            }

            matrix = new int[rows, cols];
            ArrayManager.ArrayManager.Fill(matrix, -50, 50);
            DataGrid.ItemsSource = ArrayManager.ArrayManager.ToDataTable(matrix).DefaultView;

            tb_rez.Clear();
            UpdateStatus();
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Матрица пуста. Нечего сохранять.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt",
                FileName = "matrix"
            };

            bool? result = saveDialog.ShowDialog();
            if (result == true)
            {
                ArrayManager.ArrayManager.SaveToFile(matrix, saveDialog.FileName);
            }
        }

        private void btn_open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt"
            };

            bool? result = openDialog.ShowDialog();
            if (result == true)
            {
                int[,] loaded = ArrayManager.ArrayManager.LoadFromFile(openDialog.FileName);
                if (loaded != null)
                {
                    matrix = loaded;
                    DataGrid.ItemsSource = ArrayManager.ArrayManager.ToDataTable(matrix).DefaultView;

                    // Обновим поля размеров
                    tbRows.Text = matrix.GetLength(0).ToString();
                    tbCols.Text = matrix.GetLength(1).ToString();
                }
                else
                {
                    MessageBox.Show("Ошибка загрузки файла. Проверьте формат.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            tb_rez.Clear();
            UpdateStatus();
        }

        private void tbcalc_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем наличие данных
            if (matrix == null || matrix.Length == 0)
            {
                MessageBox.Show("Матрица пуста. Сначала создайте или загрузите матрицу.", "Ошибка");
                return;
            }

            // Вызов вычислительного метода.
            var result = CalculatorMath.FindClosestToAverage(matrix);
            // Формируем результат
            tb_rez.Clear();
            tb_rez.Text += $"Среднее значение всех элементов: {result.Average:F4}" + Environment.NewLine;
            tb_rez.Text += $"Наиболее близкий элемент: значение = {result.Value}" + Environment.NewLine;
            tb_rez.Text += $"Его позиция: строка = {result.Row + 1}, столбец = {result.Col + 1}" + Environment.NewLine;
            UpdateStatus();
        }

        private void btn_Clearrez_Click_1(object sender, RoutedEventArgs e)
        {
            tb_rez.Clear();
        }

        private void miCleanAll_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matrix = null;
            tbRows.Clear();
            tbCols.Clear();
            tb_rez.Clear();
            UpdateStatus();
        }

        private void miCleanSource_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matrix = null;
            tb_rez.Clear();
            UpdateStatus();
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // Обновляем внутренний массив matrix при редактировании ячейки.
            if (matrix == null || e?.Row == null || e?.Column == null)
                return;

            int rowIndex = e.Row.GetIndex();
            int colIndex = e.Column.DisplayIndex;

            // EditingElement 
            TextBox editingElement = e.EditingElement as TextBox;
            if (editingElement == null)
                return;

            string newValue = editingElement.Text;

            if (!int.TryParse(newValue, out int value))
            {
                MessageBox.Show("Введите корректное целое число!", "Ошибка ввода" );
                e.Cancel = true;
                return;
            }

            // Проверяем границы индексов перед записью
            if (rowIndex >= 0 && rowIndex < matrix.GetLength(0) &&
                colIndex >= 0 && colIndex < matrix.GetLength(1))
            {
                matrix[rowIndex, colIndex] = value;
                // При изменении исходных данных — очищаем результат 
                tb_rez.Clear();
            }

            UpdateStatus();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Обновляем статус: номер выделенной ячейки (строка:столбец)
            UpdateStatus();
        }

        /// <summary>
        /// Обновляет строку состояния: размер матрицы и номер выделенной ячейки.
        /// </summary>
        private void UpdateStatus()
        {
            if (matrix == null)
            {
                tbStatus_Size.Text = "Размер: —";
            }
            else
            {
                tbStatus_Size.Text = $"Размер: {matrix.GetLength(0)} × {matrix.GetLength(1)}";
            }

            // Проверяем  текущую ячейку
            if (DataGrid == null ||   DataGrid.CurrentCell.Column == null || !DataGrid.CurrentCell.IsValid)
            {
                tbStatus_Selected.Text = "Выделено: —";
                return;
            }

            int row = DataGrid.Items.IndexOf(DataGrid.CurrentItem);
            int col = DataGrid.CurrentCell.Column.DisplayIndex;

            if (row >= 0 && col >= 0)
                tbStatus_Selected.Text = $"Выделено: строка {row + 1}, столбец {col + 1}";
            else
                tbStatus_Selected.Text = "Выделено: —";
        }

        private void miCopyResult_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_rez.Text))
            {
                Clipboard.SetText(tb_rez.Text);
            }
        }
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение", MessageBoxButton.YesNo);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }
    }
}