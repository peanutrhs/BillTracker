using BillTracker.Classes;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BillTracker.ViewModels
{
    public sealed class MainWindowViewModel : INotifyPropertyChanged
    {
        // 1. Data Collections
        public ObservableCollection<BOMItem> Items { get; set; } = new ObservableCollection<BOMItem>();

        // 2. View Switching Properties
        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        // 3. Command & UI Properties
        public RelayCommand DeleteItemCommand { get; }
        public string? Title { get; set; }

        public MainWindowViewModel()
        {
            // Initialize Title
            Title = "Bill of Materials - Construction Project";

            // Initialize Delete Command
            DeleteItemCommand = new RelayCommand(item =>
            {
                if (item is BOMItem bomItem)
                {
                    Items.Remove(bomItem);
                }
            });
        }

        // 4. Navigation Logic
        public void OpenBOM(BOM selectedBOM)
        {
            CurrentView = selectedBOM;
        }

        // 5. Notification Logic (Required for CurrentView to update the UI)
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}