using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для EditVisitor.xaml
    /// </summary>
    public partial class EditVisitor : Page
    {
        private readonly int _visitorId;

        public EditVisitor(int id)
        {
            InitializeComponent();
            LoadGroups();
            _visitorId = id;
            this.Loaded += Page_Loaded;
        }


        private void LoadGroups()
        {
            using (var db = new Model1Container())
            {
                var groups = db.Groups.ToList();
                cmb.ItemsSource = groups;
                cmb.SelectedValuePath = "Id";
                cmb.DisplayMemberPath = "Name_";
                cmb1.ItemsSource = Enumerable.Range(1, 10).ToList();
                var tickets = db.Tickets.ToList().Select(t => new {t.Id,DisplayText = $"Билет №{t.Id} ({t.Price:C})"}).ToList();
                cmb2.ItemsSource = tickets;
            }
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new Model1Container())
                {
                    var v = await db.Visitors.FindAsync(_visitorId);
                    var ot = await db.OrderTickets.FirstOrDefaultAsync(l => l.VisitorId == _visitorId);

                    if (v != null)
                    {
                        Tb1.Text = v.FirstName;
                        Tb2.Text = v.LastName;
                        slider.Value = v.Age;
                        Tb4.Text = v.Email;
                        cmb.SelectedValue = v.GroupId;

                        if (ot != null)
                        {
                            cmb1.SelectedValue = ot.Count_;
                            cmb2.SelectedValue = ot.TicketId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private async void BtnSave_click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(Tb1.Text)) errors.AppendLine("Укажите имя");
            if (string.IsNullOrEmpty(Tb2.Text)) errors.AppendLine("Выберите фамилию");
            if (string.IsNullOrEmpty(Tb4.Text)) errors.AppendLine("Укажите почту");

            using (var db = new Model1Container())
            {
                var visitorToUpdate = await db.Visitors.FindAsync(_visitorId);
                var ticketsToUpdate = await db.OrderTickets.FirstOrDefaultAsync(l => l.VisitorId == _visitorId);

                if (errors.Length > 0)
                {
                    MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    visitorToUpdate.FirstName = Tb1.Text;
                    visitorToUpdate.LastName = Tb2.Text;
                    visitorToUpdate.Age = Convert.ToInt32(slider.Value);
                    visitorToUpdate.Email = Tb4.Text;
                    visitorToUpdate.GroupId = Convert.ToInt32(cmb.SelectedValue);
                    ticketsToUpdate.Count_ = Convert.ToInt32(cmb1.SelectedValue);
                    ticketsToUpdate.TicketId = Convert.ToInt32(cmb2.SelectedValue);
                }

                await db.SaveChangesAsync();
                MessageBox.Show("Данные клиента обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
        }
    }
}
    

