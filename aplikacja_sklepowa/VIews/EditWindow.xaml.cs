using aplikacja_sklepowa.Models;
using aplikacja_sklepowa.Services;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.WebRequestMethods;

namespace aplikacja_sklepowa.VIews
{
    /// <summary>
    /// Logika interakcji dla klasy EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        private ProductService _service = new ProductService();

        public EditWindow()
        {
            InitializeComponent();
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var product = new Product
            {
                barcode = BarcodeBox.Text,
                name = NameBox.Text,
                description = DescBox.Text,
                price = decimal.Parse(PriceBox.Text),
                stockQuantity = int.Parse(StockBox.Text)
            };

            await _service.AddProduct(product);


            MessageBox.Show("Dodano produkt!");
        }
    }
}
