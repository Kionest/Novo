using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Переходный.xaml
    /// </summary>
    public partial class Переходный : Window
    {
        NovoEntities db;
        public Переходный()
        {
            InitializeComponent();
            db = new NovoEntities();
            User.ItemsSource = db.Users.ToList();
        }

        private void Button_ClickA(object sender, RoutedEventArgs e)
        {
            Users pro = new Users();
            pro.UserID = Convert.ToInt32(tbID.Text);
            pro.Login = tbN.Text;
            pro.Password = tbC.Text;
            pro.RoleID = Convert.ToInt32(tbP.Text);
            db.Users.Add(pro);
            db.SaveChanges();

            User.ItemsSource = db.Users.ToList();

        }

        private void Button_ClickB(object sender, RoutedEventArgs e)
        {
            int sDID = Convert.ToInt32(tbID.Text);
            var selectDID = db.Users.Where(w => w.UserID == sDID).FirstOrDefault();
            db.Users.Remove(selectDID);
            db.SaveChanges();
            User.ItemsSource = db.Users.ToList();
        }

        private void Button_ClickC(object sender, RoutedEventArgs e)
        {
            int sUpID = Convert.ToInt32(tbID.Text);
            var selectUptID = db.Users.Where(w => w.UserID == sUpID).FirstOrDefault();
            selectUptID.UserID = Convert.ToInt32(tbID.Text);
            selectUptID.Login = tbN.Text;
            selectUptID.Password = tbC.Text;
            selectUptID.RoleID = Convert.ToInt32(tbP.Text);
            db.SaveChanges();
            User.ItemsSource = db.Users.ToList();
        }


    }
}
