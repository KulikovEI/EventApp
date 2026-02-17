using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using EventApp.DataLayer;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для AddGroup.xaml
    /// </summary>
    public partial class AddGroup : Page
    {
        public AddGroup()
        {
            InitializeComponent();
            LoadEvents();
        }
        private void LoadEvents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=EUGENE\SQLEXPRESS;Initial Catalog=EventApp;Integrated Security=True;"))
                {
                    string query = "SELECT Id, Name_ FROM Events_";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbEvents.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки событий: " + ex.Message); }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbEvents.SelectedValue == null || string.IsNullOrEmpty(txtGroupName.Text))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Введите корректные данные!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DL.AddNewGroup(txtGroupName.Text, decimal.Parse(txtPrice.Text), (int)cbEvents.SelectedValue);
            MessageBox.Show("Новый группа добавлена!");
            NavigationService.GoBack();
        }
    }
}
