using EventApp.DataLayer;
using EventApp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using static System.Net.Mime.MediaTypeNames;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для AddTicket.xaml
    /// </summary>
    public partial class AddTicket : Page
    {
        public AddTicket()
        {
            InitializeComponent();
            using (var db = new Model1Container())
            {
                var scheduleData = db.Schedules.Join(db.Locations,s => s.LocationId,l => l.Id,(s, l) => new { s, l }).Join(db.Events_,combined => combined.l.Event_Id,e => e.Id,(combined, e) => new
          {
              Id = combined.s.Id,
              Name = e.Name_,
              Date = combined.s.Date_
          }).AsEnumerable() .Select(x => new{x.Id,DisplayName = $"{x.Name} ({x.Date:dd.MM.yyyy})" }).ToList();
                cmb.ItemsSource = scheduleData;
                cmb.SelectedValuePath = "Id";
                cmb.DisplayMemberPath = "DisplayName";
            }
        }

        private async void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private async void BtnSaveTicket_Click(object sender, RoutedEventArgs e)
        {
            if (cmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите номер мероприятия!");
                return;
            }
            int scheduleId = Convert.ToInt32(cmb.SelectedValue);
            decimal price = decimal.Parse(tbPrice1.Text);
            int count = int.Parse(tbCount.Text);

            if (price < 200)
            {
                MessageBox.Show("Минимальная цена билета — 200 руб.");
                return;
            }
            bool isAdded =DL.AddTicket(scheduleId, price, count);

            if (isAdded)
            {
                MessageBox.Show("Новый билет с новой ценой добавлен!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show("Текущий билет изменён!","Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            NavigationService.GoBack();
        }
        
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }
    }
}
