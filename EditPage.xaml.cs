using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Xml.Linq;

namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private readonly int _eventId;

        public EditPage(int id)
        {
            InitializeComponent();
            _eventId = id;

            cmb.ItemsSource = new List<string> { "концерт","выставка", "спорт", "юмор", "цирк", "спектакль", "тренинг", "кино" };
            dp.DisplayDateStart = DateTime.Today;
            for (int i = 0; i < 24; i++) cbHours.Items.Add(i.ToString("D2"));
            for (int i = 0; i < 60; i++) cbMinutes.Items.Add(i.ToString("D2"));

            this.Loaded += EditPage_Loaded;
        }

        private async void EditPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new Model1Container())
                {
                    var ev = await db.Events_.FindAsync(_eventId);
                    var loc = await db.Locations.FirstOrDefaultAsync(l => l.Event_Id == _eventId);

                    if (ev != null && loc != null)
                    {
                        var sh = await db.Schedules.FirstOrDefaultAsync(s => s.LocationId == loc.Id);
                        tb1.Text = ev.Name_;
                        cmb.SelectedItem = ev.Type_;
                        tb2.Text = loc.Country;
                        tb3.Text = loc.City;
                        tb4.Text = loc.Place;

                        if (ev.Image_ != null)
                            Pic.Source = BytesToImage(ev.Image_);

                        if (sh != null)
                        {
                            dp.SelectedDate = sh.Date_;
                            cbHours.SelectedItem = sh.Time_.Hours.ToString("D2");
                            cbMinutes.SelectedItem = sh.Time_.Minutes.ToString("D2");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private async void BtnSave_click1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files(*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string filePath = openFileDialog.FileName;
                    byte[] imageData = File.ReadAllBytes(filePath);
                    string imageName = System.IO.Path.GetFileName(filePath);
                    LoadImageFromPath(filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void BtnSave_click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(tb1.Text)) errors.AppendLine("Укажите название события");
            if (cmb.SelectedItem == null) errors.AppendLine("Выберите тип");
            if (string.IsNullOrEmpty(tb2.Text)) errors.AppendLine("Укажите страну");
            if (string.IsNullOrEmpty(tb3.Text)) errors.AppendLine("Укажите город");
            if (string.IsNullOrEmpty(tb4.Text)) errors.AppendLine("Укажите место");

            try
            {
                string name = tb1.Text;
                string type = cmb.Text;
                string country = tb2.Text;
                string city = tb3.Text;
                string place = tb4.Text;
                DateTime? date = dp.SelectedDate;
                int h = int.Parse(cbHours.SelectedItem?.ToString() ?? "0");
                int m = int.Parse(cbMinutes.SelectedItem?.ToString() ?? "0");
                ImageSource imgSource = Pic.Source;

                using (var db = new Model1Container())
                {
                    var ev = await db.Events_.FindAsync(_eventId);
                    var loc = await db.Locations.FirstOrDefaultAsync(l => l.Event_Id == _eventId);
                    var sh = loc != null ? await db.Schedules.FirstOrDefaultAsync(s => s.LocationId == loc.Id) : null;

                    if (ev != null && loc != null && sh != null)
                    {
                        ev.Name_ = name;
                        ev.Type_ = type;
                        ev.Image_ = await Task.Run(() => BitmapSourceToBytes(imgSource));
                        loc.Country = country;
                        loc.City = city;
                        loc.Place = place;

                        if (date.HasValue) sh.Date_ = date.Value;
                        sh.Time_ = new TimeSpan(h, m, 0);

                        await db.SaveChangesAsync();
                        MessageBox.Show("Данные успешно изменены!");
                        NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        public void LoadImageFromPath(string imagePath)
        {
            BitmapImage bitmap = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute));
            Pic.Source = bitmap;
        }

        private ImageSource BytesToImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var biImg = new BitmapImage();
            using (var ms = new MemoryStream(imageData))
            {
                biImg.BeginInit();
                biImg.CacheOption = BitmapCacheOption.OnLoad; 
                biImg.StreamSource = ms;
                biImg.EndInit();
            }
            biImg.Freeze(); 
            return biImg;
        }

        private byte[] BitmapSourceToBytes(ImageSource source)
        {
            if (source is BitmapSource bitmapSource)
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                using (var ms = new MemoryStream())
                {
                    encoder.Save(ms);
                    return ms.ToArray();
                }
            }
            return null;
        }
    }
}
