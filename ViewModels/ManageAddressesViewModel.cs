using BillTracker.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BillTracker.ViewModels
{
    public class ManageAddressesViewModel : INotifyPropertyChanged
    {
        public Customer SelectedCustomer { get; set; }
        public ICommand AddAddressCommand { get; }
        public ICommand UpdateAddressCommand { get; }
        public ICommand DeleteAddressCommand { get; }
        public ICommand BackCommand { get; }

        public ManageAddressesViewModel(Customer customer)
        {
            SelectedCustomer = customer;

            // Adds a blank address to the existing ObservableCollection
            AddAddressCommand = new RelayCommand(_ => {
                SelectedCustomer.Addresses.Add(new Address { AddressLine1 = "New Entry" });
            });

            // Trigger the Address.Save method using the Customer ID
            UpdateAddressCommand = new RelayCommand(param => {
                if (param is Address addr)
                {
                    addr.Save(SelectedCustomer.ID);
                    SelectedCustomer.RefreshMainAddress();
                    PostStatus($"Updated address for {SelectedCustomer.FullName}");
                }
            });

            DeleteAddressCommand = new RelayCommand(param => {
                if (param is Address addr)
                {
                    SelectedCustomer.Addresses.Remove(addr);
                    SelectedCustomer.RefreshMainAddress();
                    PostStatus("Address removed.");
                }
            });

            // Navigates back using the existing MainWindow logic
            BackCommand = new RelayCommand(_ => {
                // Access the existing MainWindow instance
                if (Application.Current.MainWindow is BillTracker.MainWindow mainWin)
                {
                    // Use your existing method to reload the CustomerUserControl
                    mainWin.LoadCustomerData(SelectedCustomer);
                    mainWin.AddStatusMessage($"Returned to record for {SelectedCustomer.FullName}");
                }
            });
        }

        private void PostStatus(string msg)
        {
            if (Application.Current.MainWindow is MainWindow mainWin) mainWin.AddStatusMessage(msg);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
