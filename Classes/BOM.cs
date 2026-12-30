using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BillTracker.Classes
{
    public partial class BOM: INotifyPropertyChanged
    {
        public int Id { get; set; } // Primary Key
        public string ProjectNumber { get; set; } = string.Empty;
        public string ProjectName { get; set; } = "Construction Project";
        private string _phase = "Construction Project";
        public  int ProjectId { get; set; }
        public string Phase
        {
            get => _phase;
            set { _phase = value; OnPropertyChanged(); }
        }
        public ObservableCollection<BOMItem> Items { get; set; } = new ObservableCollection<BOMItem>();
        public string SummaryText => $"Items: {Items.Count}";
        public double TotalProjectCost => Items.Sum(i => i.LineTotal);
        public double TotalWasteCost => Items.Sum(i => i.WasteQuantity * i.UnitPrice);
        public double TotalWasteQuantity => Items.Sum(i => i.WasteQuantity);
        public void RefreshTotals()
        {
            OnPropertyChanged(nameof(TotalProjectCost));
            OnPropertyChanged(nameof(SummaryText));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
