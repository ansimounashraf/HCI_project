using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using try3.Models;
using try3.Repositories;
using try3.ViewModels;
using try3.Commands;

namespace try3.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private readonly ProductRepository _repository;

        public ObservableCollection<Product> Products
        {
            get;
            set;
        } = new ObservableCollection<Product>();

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

        public ICommand LoadProductsCommand { get; }

        public ICommand AddProductCommand { get; }

        public ICommand UpdateProductCommand { get; }

        public ICommand DeleteProductCommand { get; }

        public InventoryViewModel()
        {
            _repository = new ProductRepository();

            LoadProductsCommand =
                new RelayCommand(async x =>
                    await LoadProductsAsync());

            AddProductCommand =
                new RelayCommand(async x =>
                    await AddProductAsync());

            UpdateProductCommand =
                new RelayCommand(async x =>
                    await UpdateProductAsync());

            DeleteProductCommand =
                new RelayCommand(async x =>
                    await DeleteProductAsync());

            Task.Run(async () =>
                await LoadProductsAsync());
        }

        public async Task LoadProductsAsync()
        {
            Products =
                await _repository.GetAllProductsAsync();

            OnPropertyChanged(nameof(Products));
        }

        private async Task AddProductAsync()
        {
            if (SelectedProduct == null)
                return;

            await _repository.AddProductAsync(
                SelectedProduct);

            await LoadProductsAsync();
        }

        private async Task UpdateProductAsync()
        {
            if (SelectedProduct == null)
                return;

            await _repository.UpdateProductAsync(
                SelectedProduct);
        }

        private async Task DeleteProductAsync()
        {
            if (SelectedProduct == null)
                return;

            await _repository.DeleteProductAsync(
                SelectedProduct);

            await LoadProductsAsync();
        }
    }
}