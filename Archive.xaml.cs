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
using EventApp.DataLayer;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для Archive.xaml
    /// </summary>
    public partial class Archive : Page
    {
        public  static ObservableCollection<EventArchiveModel> ArchiveList { get; set; } = new ObservableCollection<EventArchiveModel>();
        public Archive()
        {
            InitializeComponent();
            archiveGrid.ItemsSource = ArchiveList;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ArchiveList.Clear();
            var data = await DL.LoadArchive();
            foreach (var item in data) ArchiveList.Add(item);
        }

        private async void BtnClearArchive_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите БЕЗВОЗВРАТНО удалить весь архив?",
                                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                await DL.ArchiveClear();
                ArchiveList.Clear();
                MessageBox.Show("Архив полностью очищен.");
            }
        }
    }
}
    
