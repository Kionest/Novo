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
    /// Логика взаимодействия для Недвижимость.xaml
    /// </summary>
    public partial class Недвижимость : Window
    {
        NovoEntities db;
        public Недвижимость()
        {
            InitializeComponent();
            db = new NovoEntities();
            Недвижимость1.ItemsSource = db.Properties1.ToList();
        }

        private void Button_ClickA(object sender, RoutedEventArgs e)
        {
            Properties1 pro1 = new Properties1();
            pro1.PropertiesID = Convert.ToInt32(tbID.Text);
            pro1.ownerID = Convert.ToInt32(tbN.Text);
            pro1.address = tbA.Text;
            pro1.type = tbC.Text;
            pro1.area = Convert.ToInt32(tbE.Text);
            pro1.rent_price = Convert.ToInt32(tbP.Text);
            pro1.status = tbZ.Text;
            db.Properties1.Add(pro1);
            db.SaveChanges();

            Недвижимость1.ItemsSource = db.Properties1.ToList();
        }

        private void Button_ClickB(object sender, RoutedEventArgs e)
        {
            int sDID = Convert.ToInt32(tbID.Text);
            var selectDID = db.Properties1.Where(w => w.PropertiesID == sDID).FirstOrDefault();
            db.Properties1.Remove(selectDID);
            db.SaveChanges();
            Недвижимость1.ItemsSource = db.Properties1.ToList();
        }

        private void Button_ClickC(object sender, RoutedEventArgs e)
        {
            int sUpID = Convert.ToInt32(tbID.Text);
            var selectUptID = db.Properties1.Where(w => w.PropertiesID == sUpID).FirstOrDefault();
            selectUptID.PropertiesID = Convert.ToInt32(tbID.Text);
            selectUptID.ownerID = Convert.ToInt32(tbN.Text);
            selectUptID.address = tbA.Text;
            selectUptID.type = tbC.Text;
            selectUptID.area = Convert.ToInt32(tbE.Text);
            selectUptID.rent_price = Convert.ToInt32(tbP.Text);
            selectUptID.status = tbZ.Text;
            db.SaveChanges();
            Недвижимость1.ItemsSource = db.Properties1.ToList();
        }

    }
}
