using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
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
using System.Windows.Shapes;

namespace Новотек
{
    /// <summary>
    /// Логика взаимодействия для CaptchaWindow.xaml
    /// </summary>
    public partial class CaptchaWindow : Window
    {
        public CaptchaWindow()
        {
            InitializeComponent();
        }

        public CaptchaWindow(Bitmap captchaImage, string correctText)
        {
            InitializeComponent();
            CaptchaImage.Source = ConvertToBitmapImage(captchaImage);
            this.correctText = correctText;
        }

        private string correctText;

        private BitmapImage ConvertToBitmapImage(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, ImageFormat.Png);
                memory.Position = 0;

                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();

                return bitmapImage;
            }
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (InputTextBox.Text.Equals(correctText, StringComparison.OrdinalIgnoreCase))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Неверная капча! Попробуйте снова.");
                InputTextBox.Text = "";
                InputTextBox.Focus();
            }
        }

    }
}

   
    
