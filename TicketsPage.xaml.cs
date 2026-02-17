using EventApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для TicketsPage.xaml
    /// </summary>
    public partial class TicketsPage : Page
    {
        public static ObservableCollection<TicketModel> Tickets { get; set; } = new ObservableCollection<TicketModel>();

        public TicketsPage()
        {
            InitializeComponent();
            DGridTickets.ItemsSource = Tickets;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddTicket());
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DGridTickets.SelectedItem is TicketModel selectedTicket)
            {
                var result = MessageBox.Show("Удалить этот билет?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    await Task.Run(() => DataLayer.DL.DeleteTicket(selectedTicket.Id)); ;
                    MessageBox.Show("Билет удален!", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
                    Tickets.Remove(selectedTicket);
                }
            }
            else
            {
                MessageBox.Show("Выберите билет в таблице!");
            }
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Tickets.Clear();
            var data = await DataLayer.DL.TicketsAll();
            foreach (var item in data) Tickets.Add(item);
        }
    }
}
