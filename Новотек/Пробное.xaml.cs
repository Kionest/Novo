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
    /// Логика взаимодействия для Пробное.xaml
    /// </summary>
    public partial class Пробное : Window
    {
        public Пробное()
        {
            InitializeComponent();
        }

        private void LoadDataButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new NovoEntities())
                {
                  
                    

                    
                     var products = context.Payments.OrderByDescending(p => p.amount).ToList();

                    // ЗАПРОС 3: Фильтрация (товары дороже 1000)
                    // var products = context.Products.Where(p => p.Price > 1000).ToList();

                    // ЗАПРОС 4: Выборка определенных полей
                    // var products = context.Products
                    //     .Select(p => new { p.Name, p.Price })
                    //     .ToList();

                    // Присваиваем данные DataGrid
                    ProductsDataGrid.ItemsSource = products;

                    MessageBox.Show($"Загружено записей: {products.Count}", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

