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
    /// Логика взаимодействия для Контракты.xaml
    /// </summary>
    public partial class Контракты : Window
    {
        NovoEntities db;
        public Контракты()
        {
            InitializeComponent();
            db = new NovoEntities();
            Контракт.ItemsSource = db.Contracts.ToList();
        }
    }
}
