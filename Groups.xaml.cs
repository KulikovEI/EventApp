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
    /// Логика взаимодействия для Groups.xaml
    /// </summary>
    public partial class Groups : Page
    {
        public static ObservableCollection<GroupModel> Groups_ { get; set; } = new ObservableCollection<GroupModel>();
        public Groups()
        {
            InitializeComponent();
            myDataGrid.ItemsSource = Groups_;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Groups_.Clear();
            var data = await DataLayer.DL.GetGroups();
            foreach (var item in data) Groups_.Add(item);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is GroupModel selectedGroup)
            {
                Manager.MainFrame.Navigate(new EditGroup(selectedGroup.Id, selectedGroup.GroupName, selectedGroup.Price, selectedGroup.EventName));
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddGroup());
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedValue == null)
            {
                MessageBox.Show("Выберите группу для удаления!");
                return;
            }
            var result = MessageBox.Show("Вы уверены? Удалить выбранную группу?","Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (myDataGrid.SelectedItem is GroupModel selectedGroup)
                    {
                        DataLayer.DL.DeleteGroup(selectedGroup.Id);
                        Groups_.Remove(selectedGroup);
                    }
                    MessageBox.Show("Группа удалена. Участники (если были) переведены в группу №4.", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }
    }
}
