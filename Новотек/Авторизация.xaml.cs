using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для Авторизация.xaml
    /// </summary>
    public partial class Авторизация : Window
    {
        private readonly NovoEntities db;
        public Авторизация()
        {
            InitializeComponent();
            db = new NovoEntities();
        }

        public static class PasswordHelper
        {
            public static string GenerateSalt(int size = 16)
            {
                byte[] salt = new byte[size];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }
                return Convert.ToBase64String(salt);
            }

            public static string HashPassword(string password, string salt)
            {
                using (var sha256 = SHA256.Create())
                {
                    var saltedPassword = $"{salt}{password}";
                    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                    return Convert.ToBase64String(hashedBytes);
                }
            }

            public static bool VerifyPassword(string enteredPassword, string storedHash, string storedSalt)
            {
                var hashOfInput = HashPassword(enteredPassword, storedSalt);
                return hashOfInput == storedHash;
            }
        }


        private int failedAttempts = 0;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = tbLogin.Text;
                string password = tbPassword.Password;

                var user = db.Users.Where(d => (d.Login == tbLogin.Text && d.Password == tbPassword.Password)).FirstOrDefault();
                if (user != null)
                {
                    if (user.RoleID == 1)
                    {
                        failedAttempts = 0;
                        WindowAdmin windowAdmin = new WindowAdmin();
                        windowAdmin.Show();
                        this.Close();
                    }

                    else if (user.RoleID == 2)
                    {
                        WindowBugal windowBugal = new WindowBugal();
                        windowBugal.Show();
                        this.Close();
                    }
                }
                else
                {
                    failedAttempts++;
                    if (failedAttempts >= 3)
                    {
                        ShowSimpleCaptcha();
                    }
                    MessageBox.Show("Неверный пароль!");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }

        private void ShowSimpleCaptcha()
        {
            string captchaText = GenerateRandomText(4, 7);

            Bitmap captchaImage = CreateSimpleCaptchaImage(captchaText, 200, 80);

            var captchaWindow = new CaptchaWindow(captchaImage, captchaText);
            if (captchaWindow.ShowDialog() == true)
            {
                failedAttempts = 0;
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        private string GenerateRandomText(int minLength, int maxLength)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijklmopqrstwxwz123456789";
            Random random = new Random();
            int length = random.Next(minLength, maxLength + 1);
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private Bitmap CreateSimpleCaptchaImage(string text, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(System.Drawing.Color.LightGray);

                Random rand = new Random();
                for (int i = 0; i < 100; i++)
                {
                    int x = rand.Next(width);
                    int y = rand.Next(height);
                    bmp.SetPixel(x, y, System.Drawing.Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256)));
                }

                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Gray, 1))
                {
                    g.DrawLine(pen, 0, height / 2, width, height / 2);
                    g.DrawLine(pen, width / 2, 0, width / 2, height);
                }

                int xPos = 10;
                for (int i = 0; i < text.Length; i++)
                {
                    int fontSize = rand.Next(18, 24);
                    float angle = rand.Next(-10, 10);
                    System.Drawing.Color color = System.Drawing.Color.FromArgb(rand.Next(100, 200), rand.Next(50, 150), 0, 0);

                    using (System.Drawing.FontFamily fontFamily = new System.Drawing.FontFamily("Arial"))
                    using (Font font = new Font(fontFamily, fontSize, GraphicsUnit.Pixel))
                    using (System.Drawing.Brush brush = new SolidBrush(color))
                    {
                        g.TranslateTransform(xPos, height / 2);
                        g.RotateTransform(angle);
                        g.DrawString(text[i].ToString(), font, brush, 0, -fontSize / 2);
                        g.ResetTransform();

                        xPos += fontSize - 5;
                    }
                }

                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(150, System.Drawing.Color.White), 1))
                {
                    g.DrawLine(pen, 0, height / 3, width, height / 3);
                    g.DrawLine(pen, width / 3, 0, width / 3, height);
                }
            }
            return bmp;
        }
    }
}
