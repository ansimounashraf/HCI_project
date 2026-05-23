using System.Collections.ObjectModel;
using try3.Models;
using try3.Repositories;

namespace try3.ViewModels
{
    public class TransactionHistoryViewModel : BaseViewModel
    {
        private readonly TransactionRepository repo = new TransactionRepository();

        public ObservableCollection<Transaction> Transactions { get; set; }

        private Transaction _selectedTransaction;
        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                _selectedTransaction = value;
                OnPropertyChanged();
            }
        }

        public TransactionHistoryViewModel()
        {
            Load();
        }

        void Load()
        {
            Transactions = repo.GetAll();
            OnPropertyChanged(nameof(Transactions));
        }
    }
}