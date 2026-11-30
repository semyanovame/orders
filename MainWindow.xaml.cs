using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.Models;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private readonly _30112026zayavkiContext _context = new();
        private readonly ObservableCollection<OrderItem> _cart = new(); 
        public MainWindow()
        {
            InitializeComponent();
            ProductsComboBox.ItemsSource = _context.Products.ToList();
            CartDataGrid.ItemsSource = _cart;
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsComboBox.SelectedItem is not Product p || !int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Выберите товар и введите корректное количество");
                return;
            }

            var item = _cart.FirstOrDefault(i => i.ProductId == p.ProductId);
            if (item != null) { item.Quantity += qty; CartDataGrid.Items.Refresh(); }
            else _cart.Add(new() { ProductId = p.ProductId, Product = p, Quantity = qty, UnitPrice = p.Price });
        }
        

        private void SaveOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = new Order
            {
                CustomerName = CustomerNameBox.Text.Trim(),
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                Status = "Pending"
            };

            foreach (var item in _cart)
                order.OrderItems.Add(new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.UnitPrice });

            _context.Orders.Add(order);
            _context.SaveChanges();

            MessageBox.Show($"Заявка №{order.OrderId} создана");
            CustomerNameBox.Clear();
            _cart.Clear();
        }
    }
}
