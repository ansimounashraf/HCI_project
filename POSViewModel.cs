using Microsoft.EntityFrameworkCore.Migrations;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using try3.Models;
using try3.ViewModels;
using try3.Commands;

namespace try3.ViewModels
{
    public class POSViewModel : BaseViewModel
    {
        public ObservableCollection<CartItem> CartItems
        {
            get;
            set;
        } = new ObservableCollection<CartItem>();

        private Product _selectedProduct;

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
            }
        }

        public decimal Subtotal =>
            CartItems.Sum(c => c.TotalPrice);

        public decimal VAT =>
            Subtotal * 0.14m;

        public decimal FinalTotal =>
            Subtotal + VAT;

        public ICommand AddToCartCommand { get; }

        public ICommand RemoveFromCartCommand { get; }

        public POSViewModel()
        {
            AddToCartCommand =
                new RelayCommand(AddToCart);

            RemoveFromCartCommand =
                new RelayCommand(RemoveFromCart);
        }

        private void AddToCart(object obj)
        {
            if (SelectedProduct == null)
                return;

            if (SelectedProduct.StockQuantity <= 0)
                return;

            CartItems.Add(new CartItem
            {
                Product = SelectedProduct,
                Quantity = 1
            });

            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(VAT));
            OnPropertyChanged(nameof(FinalTotal));
        }

        private void RemoveFromCart(object obj)
        {
            if (obj is CartItem item)
            {
                CartItems.Remove(item);

                OnPropertyChanged(nameof(Subtotal));
                OnPropertyChanged(nameof(VAT));
                OnPropertyChanged(nameof(FinalTotal));
            }
        }
    }
}