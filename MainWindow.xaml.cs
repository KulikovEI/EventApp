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
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_admin_Click(object sender, RoutedEventArgs e)
        {
            PanelChoice.Visibility = Visibility.Collapsed;
            PanelPassword.Visibility = Visibility.Visible;
            pbAdmin.Focus();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            PanelPassword.Visibility = Visibility.Collapsed;
            PanelChoice.Visibility = Visibility.Visible;
            pbAdmin.Clear();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (pbAdmin.Password == "123") 
            {
                FirstWindow fw = new FirstWindow();
                fw.ShowDialog();
            }
            else
            {
                MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                pbAdmin.Clear();
            }
        }

        private void btn_user_Click(object sender, RoutedEventArgs e)
        {
            SecondWindow fw = new SecondWindow();
            fw.ShowDialog(); 
        }
    }
}
