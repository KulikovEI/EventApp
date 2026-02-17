using EventApp.DataLayer;
using EventApp.Models;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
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
using static System.Net.Mime.MediaTypeNames;


namespace EventApp
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        public AddEditPage()
        {
            InitializeComponent();

            cmb.ItemsSource = new List<string> { "концерт", "спорт", "юмор", "цирк", "спектакль", "тренинг", "кино" };
            cmb.SelectedIndex = 0;

            dp.DisplayDateStart = DateTime.Today;
            dp.SelectedDate = DateTime.Today;

            for (int i = 0; i < 24; i++) cbHours.Items.Add(i.ToString("D2"));
            for (int i = 0; i < 60; i++) cbMinutes.Items.Add(i.ToString("D2"));
            cbHours.SelectedIndex = 12;
            cbMinutes.SelectedIndex = 0;
        }

        private async void BtnSave_click(object sender, RoutedEventArgs e)
        {
            int hours = int.Parse(cbHours.SelectedItem.ToString());
            int minutes = int.Parse(cbMinutes.SelectedItem.ToString());
            string Name = tb1.Text;
            string Type = cmb.Text;
            string Country = tb2.Text;
            string City = tb3.Text;
            string Place = tb4.Text;
            DateTime Date = dp.SelectedDate.Value;
            TimeSpan Time= new TimeSpan(hours, minutes, 0);
            byte[] Image_ = ImageSourceToBytes(Pic.Source) ?? (new byte[0]);

            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(tb1.Text)) errors.AppendLine("Укажите название события");
            if (cmb.SelectedItem==null) errors.AppendLine("Выберите тип");
            if (string.IsNullOrEmpty(tb2.Text)) errors.AppendLine("Укажите страну");
            if (string.IsNullOrEmpty(tb3.Text)) errors.AppendLine("Укажите город");
            if (string.IsNullOrEmpty(tb4.Text)) errors.AppendLine("Укажите место");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                try
                {
                    await DL.EventAdd(Name, Type, Image_, City, Place, Country,Date, Time);
                    MessageBox.Show("Новое событие добавлено!");
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка БД: " + ex.Message);
                }
            }
        }

        private void BtnSave_click1(object sender, RoutedEventArgs e)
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

        public void LoadImageFromPath(string imagePath)
        {
            BitmapImage bitmap = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute));
            Pic.Source = bitmap;
        }

        public byte[] ImageSourceToBytes(ImageSource imageSource)
        {
            if (imageSource == null) return null;
            BitmapSource bitmap = (BitmapSource)imageSource;
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (MemoryStream ms = new MemoryStream())
            {
                encoder.Save(ms);
                return ms.ToArray();
            }
        }
    }
}
