using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using BillTracker.Classes;
using System.Collections.ObjectModel;

namespace BillTracker.ViewModels
{
    // Implement INotifyPropertyChanged to ensure the UI updates when properties change
    public class CustomerViewModel : INotifyPropertyChanged
    {
        private Customer _currentCustomer;
        public ICommand SetDefaultAddressCommand { get; private set; }
        private bool _isDirty;
        private List<string> _leadSourcesList = new List<string> { "Website", "Referral", "Walk-in" };
        private bool _isNewRecord;
        public bool IsDirty
        {
            get => _isDirty;
            set { _isDirty = value; OnPropertyChanged(); }
        }
        public string ViewHeader => IsNewRecord ? "New Customer Record" : "Customer Record";
        public bool IsNewRecord
        {
            get => _isNewRecord;
            set { _isNewRecord = value;  OnPropertyChanged(); OnPropertyChanged(nameof(ViewHeader)); }
        }
        // Constructor
        public CustomerViewModel()
        {
            // Initialize data (in a real app, this would load data from a database)
            CurrentCustomer = new Customer
            {
                // Initialize nested objects to avoid NullReferenceExceptions with XAML bindings
                CustomerAddress = new Address()
            };
            _currentCustomer = CurrentCustomer;
            // Example data for the Lead Source ComboBox/TextBox
            LeadSourcesList = new List<string> { "Website", "Referral", "Walk-in" };

            // Initialize commands
            SaveCustomerCommand = new RelayCommand(SaveCustomer, CanSaveCustomer);
            LoadAddressTypes();
            CancelCommand = new RelayCommand(Cancel);
            SetDefaultAddressCommand = new RelayCommand(SetDefaultAddress);
        }
        public ICommand CancelCommand { get; private set; }
        private ObservableCollection<AddressTypeLookup> _addressTypes = new ObservableCollection<AddressTypeLookup>();
        public ObservableCollection<AddressTypeLookup> AddressTypesLookup 
        {
            get => _addressTypes;
            set
            {
                if (value != _addressTypes)
                {
                    _addressTypes = value;
                    OnPropertyChanged();
                }
            }
        }
        private void Cancel(object parameter)
        {
            // We find the parent window and clear the ContentArea
            if (Application.Current.MainWindow is BillTracker.MainWindow mainWin)
            {
                mainWin.MainContentArea.Content = null;
                mainWin.TreeRoot.Clear();
                mainWin.btnManageAddresses.Visibility = Visibility.Collapsed;
            }
        }
        // Property bound to the XAML fields
        public Customer CurrentCustomer
        {
            get => _currentCustomer;
            set
            {
                // Unsubscribe from old customer if exists
                if (_currentCustomer != null)
                {
                    _currentCustomer.PropertyChanged -= OnCustomerChanged;
                    if (_currentCustomer.CustomerAddress != null)
                        _currentCustomer.CustomerAddress.PropertyChanged -= OnCustomerChanged;
                }

                _currentCustomer = value;

                // Subscribe to new customer
                if (_currentCustomer != null)
                {
                    _currentCustomer.PropertyChanged += OnCustomerChanged;
                    if (_currentCustomer.CustomerAddress != null)
                        _currentCustomer.CustomerAddress.PropertyChanged += OnCustomerChanged;
                }
                OnPropertyChanged();
            }
        }

        private void OnCustomerChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
            CommandManager.InvalidateRequerySuggested();
        }

        // Property for the Lead Source selection list
        public List<string> LeadSourcesList
        {
            get => _leadSourcesList;
            set
            {
                _leadSourcesList = value;
                OnPropertyChanged();
            }
        }

        // ICommand implementation for the Save button
        public ICommand SaveCustomerCommand { get; private set; }
        public static ObservableCollection<AddressTypeLookup> StaticAddressTypes { get; internal set; } = BuildAddressTypes();

        private void SaveCustomer(object parameter)
        {
            // Logic to save CurrentCustomer details to your database goes here
            MessageBox.Show($"Saving customer: {CurrentCustomer.FullName}");
            if(parameter is DependencyObject uiElement)
            {
                var mainWin = Window.GetWindow(uiElement) as MainWindow;
                Customer customer = new Customer();
                try
                {
                    customer.Save(CurrentCustomer);
                }
                catch(Exception ex)
                {
                    PostStatusMessage(ex.Message);
                }
                _isDirty = false;
                PostStatusMessage($"Saved Customer {CurrentCustomer.FullName}");
            }
            
         

        }
   
        private void SetDefaultAddress(object parameter)
        {
            if (parameter is Address targetAddress)
            {
               
                // Uncheck everyone else
                foreach (var addr in CurrentCustomer.Addresses)
                {
                    addr.IsDefault = (addr == targetAddress);
                }

                // Refresh the Top "Main Address" form fields
                CurrentCustomer.RefreshMainAddress();
                IsDirty = true;
            }
        }

        private void PostStatusMessage(string message) 
        {
           if(System.Windows.Application.Current.MainWindow is BillTracker.MainWindow mainWin)
            {
                mainWin.AddStatusMessage(message);
            }
        }

        private bool CanSaveCustomer(object parameter)
        {
            bool isValid = !string.IsNullOrEmpty(CurrentCustomer.FirstName) &&
                         !string.IsNullOrEmpty(CurrentCustomer.LastName) &&
                         !string.IsNullOrEmpty(CurrentCustomer.EmailAddress) &&
                         !string.IsNullOrEmpty(CurrentCustomer.PhoneNumber);

            return isValid && _isDirty;
        }
        private void LoadAddressTypes()
        {
            _addressTypes = new ObservableCollection<AddressTypeLookup>
        {
            new AddressTypeLookup { Id = 1, Name = "Billing" },
            new AddressTypeLookup { Id = 2, Name = "Site" },
            new AddressTypeLookup { Id = 3, Name = "Shipping" }
        };
        }
        private static ObservableCollection<AddressTypeLookup> BuildAddressTypes()
        {
            return new ObservableCollection<AddressTypeLookup>()
            {
                 new AddressTypeLookup { Id = 1, Name = "Billing" },
                 new AddressTypeLookup { Id = 2, Name = "Site" },
                 new AddressTypeLookup { Id = 3, Name = "Shipping" }
            };
        }
       
        // Boilerplate INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
