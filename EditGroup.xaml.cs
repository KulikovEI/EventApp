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
    /// Логика взаимодействия для EditGroup.xaml
    /// </summary>
    public partial class EditGroup : Page
    {
        private readonly int _groupId;

        readonly string connString = @"Data Source=EUGENE\SQLEXPRESS;Initial Catalog=EventApp;Integrated Security=True;";

        public EditGroup(int id, string name, decimal price, string eventName)
        {
            InitializeComponent();
            LoadEvents();
            _groupId = id;
            txtGroupName.Text = name;
            txtPrice.Text = price.ToString();
            cbEvents.SelectedValue = eventName;
        }
        private void LoadEvents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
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

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if(txtGroupName.Text==null|| string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Введите корректные данные!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (var db = new Model1Container())
            {
                DL.SaveGroupChanges(_groupId, txtGroupName.Text, decimal.Parse(txtPrice.Text), cbEvents.SelectedValue.ToString());
                await db.SaveChangesAsync();
                MessageBox.Show("Данные группы успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
        }
    }
}
