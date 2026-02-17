using EventApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для ClientsPage.xaml
    /// </summary>
    public partial class ClientsPage : Page
    {
        public static ObservableCollection<VisitorModel> Visitors { get; set; } = new ObservableCollection<VisitorModel>();

        public ClientsPage()
        {
            InitializeComponent();
            DGridClients.ItemsSource = Visitors;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddVisitor());
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DGridClients.SelectedItem is VisitorModel selectedVisitor)
            {
                var result = MessageBox.Show($"Удалить {selectedVisitor.LastName}?","Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    await Task.Run(() => DataLayer.DL.VisitorDelete(selectedVisitor.Id));
                    MessageBox.Show("Клиент удален!","Результат", MessageBoxButton.OK, MessageBoxImage.Information);
                    Visitors.Remove(selectedVisitor);
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента в таблице!");
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DGridClients.SelectedItem is VisitorModel selectedVisitor)
            {
                Manager.MainFrame.Navigate(new EditVisitor(selectedVisitor.Id));
            }
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Visitors.Clear();
            var data = await DataLayer.DL.VisitorsAll();
            foreach (var item in data) Visitors.Add(item);
        }
    }
}
