using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Практическая_13
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();

            this.Activated += Settings_Activated;
        }

        public static class datal
        {
            public static int RowCount = 2  ;    // Количество строк по умолчанию
            public static int CulumnCount = 2 ; // Количество столбцов по умолчанию
        }

        private void Settings_Activated(object sender, EventArgs e)
        {
            txtRows.Focus();
            txtRows.Text = datal.RowCount.ToString();
            txtColumn.Text = datal.CulumnCount.ToString();
        }

        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtRows.Text, out int rowCount))
            {
                MessageBox.Show("Ошибка в количестве строк");
                txtRows.Focus();
                return;
            }

            if (!int.TryParse(txtColumn.Text, out int columnCount))
            {
                MessageBox.Show("Ошибка в количестве столбцов");
                txtColumn.Focus();
                return;
            }

            datal.RowCount = rowCount;
            datal.CulumnCount = columnCount;

            this.Close();
        }

    }
}

