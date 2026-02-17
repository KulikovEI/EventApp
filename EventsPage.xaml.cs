using EventApp.Models;
using Microsoft.SqlServer.Server;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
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
    /// Логика взаимодействия для EventsPage.xaml
    /// </summary>
    
    public partial class EventsPage : Page
    {
        public static ObservableCollection<EventModel> Events { get; set; } = new ObservableCollection<EventModel>();

        public EventsPage()
        {
            InitializeComponent();
            DGridEvents.ItemsSource = Events;
        }

        private  void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private  void BtnEdit_Click(object sender, RoutedEventArgs e)
        {

            if (DGridEvents.SelectedItem is EventModel selected)
            {
                Manager.MainFrame.Navigate(new EditPage(selected.Id));
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DGridEvents.SelectedItem is EventModel selectedEvent)
            {
                var result = MessageBox.Show("Переместить в архив и удалить?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    await DataLayer.DL.ArchiveSelectedEvent(selectedEvent.ScheduleId);
                    await DataLayer.DL.EventDelete(selectedEvent.ScheduleId);
                    MessageBox.Show("Событие удалено и перемещено в архив!", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
                    Events.Remove(selectedEvent);
                }
            }
            else
            {
                MessageBox.Show("Выберите событие в таблице!");
            }
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Events.Clear();
            var data = await DataLayer.DL.EventsAll();
            foreach (var item in data) Events.Add(item);
        }
    }
}
