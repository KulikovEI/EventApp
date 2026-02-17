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
using System.Xml.Linq;
using EventApp.Models;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для AddVisitor.xaml
    /// </summary>
    public partial class AddVisitor : Page
    {
        public AddVisitor()
        {
            InitializeComponent();
            LoadGroups();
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
                var tickets = db.Tickets.ToList().Select(t => new { t.Id, DisplayText = $"Билет №{t.Id} ({t.Price:C})" }).ToList();
                cmb2.ItemsSource = tickets;
            }
        }

        private async void BtnSave_click(object sender, RoutedEventArgs e)
        {
            string name = Tb1.Text;
            string surname = Tb2.Text;
            int age = Convert.ToInt32(slider.Value);
            string email = Tb4.Text;
            int ticket= Convert.ToInt32(cmb2.SelectedValue);
            int group = Convert.ToInt32(cmb.SelectedValue);
            int count = Convert.ToInt32(cmb1.SelectedValue);

            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(Tb1.Text)) errors.AppendLine("Укажите имя");
            if (string.IsNullOrEmpty(Tb2.Text)) errors.AppendLine("Выберите фамилию");
            if (string.IsNullOrEmpty(Tb4.Text)) errors.AppendLine("Укажите почту");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                try
                {
                    int newId = DataLayer.DL.VisitorAdd(name, surname, age, email, ticket, group, count);
                    var newVisitor = new VisitorModel
                    {
                        Id = newId,
                        FirstName = name,
                        LastName = surname,
                        Age = age,
                        Email = email,
                        Ticket = ticket,
                        GroupId = group,
                        TotalTickets = count
                    };
                    ClientsPage.Visitors.Add(newVisitor);
                    MessageBox.Show("Новый клиент добавлен!");
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка БД: " + ex.Message);
                }
            }
        }
    }
}
 


    

