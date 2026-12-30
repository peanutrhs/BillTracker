using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BillTracker.ViewModels
{
    public class CustomerSearchViewModel : INotifyPropertyChanged
    {
        private string _searchTerm;
        private ICollectionView _searchResultsView;

        public CustomerSearchViewModel()
        {
            // 1. Fetch your data (Replace with your actual data access)
            var allCustomers = new Customer().GetAllCustomers();

            // 2. Initialize the CollectionView for filtering
            _searchResultsView = CollectionViewSource.GetDefaultView(allCustomers);
            _searchResultsView.Filter = FilterCustomerLogic;
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                _searchTerm = value;
                OnPropertyChanged();
                // 3. Refresh the filter whenever the text changes
                _searchResultsView.Refresh();
            }
        }

        // This is what the ListView/GridView binds to
        public ICollectionView SearchResults => _searchResultsView;

        private bool FilterCustomerLogic(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchTerm)) return true;

            var customer = obj as Customer;
            if (customer == null) return false;

            // Search across multiple fields
            return customer.FirstName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                   customer.LastName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                   (customer.EmailAddress != null && customer.EmailAddress.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
