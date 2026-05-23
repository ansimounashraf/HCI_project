using try3.ViewModels;
using try3.Models;

namespace try3.Models
{
    public class CartItem : BaseViewModel
    {
        private int _quantity;

        public Product Product { get; set; }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public decimal TotalPrice =>
            Product.Price * Quantity;
    }
}