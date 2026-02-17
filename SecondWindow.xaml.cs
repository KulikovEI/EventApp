using EventApp.DataLayer;
using EventApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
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
using System.Xml.Linq;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для SecondWindow.xaml
    /// </summary>

    public partial class SecondWindow : Window
    {
        public static ObservableCollection<TicketView> Tickets { get; set; } = new ObservableCollection<TicketView>();
        private ICollectionView ticketsView;
        private int Count;
        public SecondWindow()
        {
            InitializeComponent();
            DGridTickets.ItemsSource = Tickets;
            dpSearchDate.DisplayDateStart = DateTime.Today; 
        }

        private async void OnBuyTicketClick(object sender, RoutedEventArgs e)
        {
            if (!(DGridTickets.SelectedItem is TicketView selectedTicket))
            {
                MessageBox.Show("Пожалуйста, выберите билет в списке!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Введите корректный возраст цифрами.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int count))
            {
                MessageBox.Show("Введите корректное количество билетов.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            bool success = DL.PurchaseTicket(txtFirstName.Text, txtLastName.Text, age, txtEmail.Text, selectedTicket.TicketId, count);

            if (success)
            {
                await SendTicketEmail(txtEmail.Text, txtFirstName.Text, Convert.ToInt32(txtQuantity.Text), Convert.ToDecimal(tblTotalSum.Text));
                Tickets.Clear();
                var data = DL.GetTickets();
                foreach (var item in data) Tickets.Add(item);
            }
        }

        private async Task SendTicketEmail(string recipientEmail, string fName, int qty, decimal totalSum)
        {
            try
            {
                Count = 0;

                var row = DGridTickets.SelectedItem as TicketView;
                if (row == null)
                {
                    MessageBox.Show("Ошибка: выберите билет в списке перед покупкой!");
                    return;
                }

                string eventName = row.EventName;
                string eventType = row.EventType;
                DateTime date = row.Date_;
                TimeSpan time= row.Time_;

                string fromMail = "eugene020292@mail.ru";
                string fromPassword = "HjM6KroJlWHP4TIr7GHW";

                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromMail, "Ticket Service");
                message.Subject = $"Билет на мероприятие: {eventName}";
                message.To.Add(new MailAddress(recipientEmail));
                message.IsBodyHtml = true;

                message.Body = $@"
            <div style='font-family: Arial, sans-serif; border: 1px solid #ccc; padding: 20px; border-radius: 10px;'>
            <h2 style='color: #2c3e50;'>Здравствуйте, {fName}!</h2>
            <p>Вы успешно приобрели билеты на мероприятие.</p>
            <hr/>
            <p><b>Событие:</b> {eventName} ({eventType})</p>
            <p><b>Дата:</b> {date.ToShortDateString()} ({time})</p>
            <p><b>Количество билетов:</b> {qty}</p>
            <p><b>К оплате:</b> {totalSum} ₽</p>
            <hr/>
            <p style='font-size: 12px; color: #7f8c8d;'>Пожалуйста, сохраните это письмо для входа.</p>
            </div>";

                if (row.Image is byte[] image && image.Length > 0)
                {
                    Attachment attachment = new Attachment(new MemoryStream(image), "poster.jpg", "image/jpeg");
                    message.Attachments.Add(attachment);
                }

                using (SmtpClient smtp = new SmtpClient("smtp.mail.ru", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromMail, fromPassword);
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    await smtp.SendMailAsync(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Покупка успешна, но письмо не отправлено: " + ex.Message);
                Count++;
            }
            if (Count == 0) MessageBox.Show($"Покупка успешно завершена!Письмо отправлено на {txtEmail.Text}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool FilterTickets(object obj)
        {
            if (!(obj is TicketView ticket)) return false;

            bool matchEvent = string.IsNullOrEmpty(txtSearchEvent.Text) ||
                              ticket.EventName.ToLower().Contains(txtSearchEvent.Text.ToLower());

            bool matchDate = !dpSearchDate.SelectedDate.HasValue ||
                             ticket.Date_.Date == dpSearchDate.SelectedDate.Value.Date;

            bool matchPrice = true;
            if (decimal.TryParse(txtSearchPrice.Text, out decimal maxPrice))
            {
                matchPrice = ticket.Price <= maxPrice;
            }

            return matchEvent && matchDate && matchPrice;
        }

        private void FilterChanged(object sender, TextChangedEventArgs e)
        {
            ticketsView?.Refresh();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            ticketsView?.Refresh();
        }

        private void UpdateTotalSum()
        {
            var selectedTicket = DGridTickets.SelectedItem as TicketView;

            if (selectedTicket != null && int.TryParse(txtQuantity.Text, out int qty))
            {
                if (qty > 0)
                {
                    decimal total = selectedTicket.Price * qty;
                    tblTotalSum.Text = total.ToString("N2");
                }
                else
                {
                    tblTotalSum.Text = "0";
                }
            }
        }
        private void tbQuantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTotalSum();
        }

        private void DGridTickets_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateTotalSum();
        }

        private void BtnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearchEvent.Text = string.Empty;
            txtSearchPrice.Text = string.Empty;
            dpSearchDate.SelectedDate = null;
            ticketsView?.Refresh();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Tickets.Clear();
            var data = DL.GetTickets();
            foreach (var item in data) Tickets.Add(item);
            ticketsView = CollectionViewSource.GetDefaultView(Tickets);
            ticketsView.Filter = FilterTickets;
        }
    }
}


    
