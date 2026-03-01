using aplikacja_sklepowa.Models;
using aplikacja_sklepowa.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace aplikacja_sklepowa.VIews
{
    /// <summary>
    /// Logika interakcji dla klasy CashWindow.xaml
    /// </summary>
    public partial class CashWindow : Window
    {
        private ProductService _service = new ProductService();

        private ObservableCollection<Product> cart = new ObservableCollection<Product>();

        public CashWindow()
        {
            InitializeComponent();
            CartList.ItemsSource = cart;
        }

        private async void BarcodeInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string barcode = BarcodeInput.Text;

                try
                {
                    var product = await _service.GetByBarcode(barcode);

                    if (product != null)
                    {
                        cart.Add(product);
                        UpdateTotal();
                    }
                }
                catch
                {
                    MessageBox.Show("Nie znaleziono produktu");
                }

                BarcodeInput.Clear();
            }
        }

        private void UpdateTotal()
        {
            decimal total = cart.Sum(p => p.price);
            TotalText.Text = $"Suma: {total} zł";
        }
    }
}
