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
    /// Логика взаимодействия для PasswordWindow.xaml
    /// </summary>
    public partial class PasswordWindow : Window
    {
        public bool IsAuthorized { get; private set; } = false;

        public PasswordWindow()
        {
            InitializeComponent();
            PBPassword.Focus();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (PBPassword.Password == "123")
            {
                IsAuthorized = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пароль неверен. Повторите ввод.", "Ошибка");
                PBPassword.Clear();
                PBPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

