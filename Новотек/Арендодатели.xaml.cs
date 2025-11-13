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
    /// Логика взаимодействия для Арендодатели.xaml
    /// </summary>
    public partial class Арендодатели : Window
    {
        NovoEntities db;
        public Арендодатели()
        {
            InitializeComponent();
            db = new NovoEntities();
            Арендадатель.ItemsSource = db.Tenants.ToList();
        }

        private void Button_ClickA(object sender, RoutedEventArgs e)
        {
            Tenants te = new Tenants();
            te.TenantsID = Convert.ToInt32(tbID.Text);
            te.name = tbN.Text;
            te.phone = tbC.Text;
            te.email = tbE.Text;
            te.passport = tbP.Text;
            db.Tenants.Add(te);
            db.SaveChanges();
            Арендадатель.ItemsSource = db.Tenants.ToList();
        }

        private void Button_ClickB(object sender, RoutedEventArgs e)
        {
            int sDID = Convert.ToInt32(tbID.Text);
            var selectDID = db.Tenants.Where(w => w.TenantsID == sDID).FirstOrDefault();
            db.Tenants.Remove(selectDID);
            db.SaveChanges();
            Арендадатель.ItemsSource = db.Tenants.ToList();
        }

        private void Button_ClickC(object sender, RoutedEventArgs e)
        {
            int sUpID = Convert.ToInt32(tbID.Text);
            var selectUptID = db.Tenants.Where(w => w.TenantsID == sUpID).FirstOrDefault();
            selectUptID.TenantsID = Convert.ToInt32(tbID.Text);
            selectUptID.name = tbN.Text;
            selectUptID.phone = tbC.Text;
            selectUptID.email = tbE.Text;
            selectUptID.passport = tbP.Text;
            db.SaveChanges();
            Арендадатель.ItemsSource = db.Tenants.ToList();
        }
    }
}
