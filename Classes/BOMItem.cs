using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BillTracker.Classes
{
    public class BOMItem : INotifyPropertyChanged
    {
        private double _netQuantity = 50;
        private double _unitPrice = 8.5;

        // Backing fields for new properties
        private string _materialType = "Lumber";
        private double _length;
        private double _width;
        private double _height;
        private string _manufacturer = "";
        private string _storeName = "";
        private string _rawSku = "";

        public int Id { get; set; }
        public int BomId { get; set; }
        public int MaterialId { get; set; }

        public double NetQuantity
        {
            get => _netQuantity;
            set
            {
                if (_netQuantity == value) return;
                _netQuantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
                OnPropertyChanged(nameof(WasteQuantity));
                OnPropertyChanged(nameof(TotalOrderQuantity));
            }
        }

        public double UnitPrice
        {
            get => _unitPrice;
            set
            {
                _unitPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        // --- New Properties for XAML Binding ---

        public string MaterialType
        {
            get => _materialType;
            set { _materialType = value; OnPropertyChanged(); }
        }

        public double Length
        {
            get => _length;
            set { _length = value; OnPropertyChanged(); }
        }

        public double Width
        {
            get => _width;
            set { _width = value; OnPropertyChanged(); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; OnPropertyChanged(); }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set { _manufacturer = value; OnPropertyChanged(); }
        }

        public string StoreName
        {
            get => _storeName;
            set { _storeName = value; OnPropertyChanged(); }
        }

        public string RawSku
        {
            get => _rawSku;
            set
            {
                _rawSku = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FormattedIdentifier));
            }
        }

        // Logic for the barcode display in the UI
        public string FormattedIdentifier => string.IsNullOrEmpty(RawSku) ? "0000-0000" : RawSku.ToUpper();

        // --- End New Properties ---

        public MaterialMaster Product { get; set; } = new MaterialMaster();

        public string Description
        {
            get => Product?.Description ?? "New Item";
            set
            {
                if (Product != null && Product.Description != value)
                {
                    Product.Description = value;
                    OnPropertyChanged();
                }
            }
        }

        public override string ToString() => Description;

        public double WasteQuantity => NetQuantity * 0.10;
        public double TotalOrderQuantity => Math.Ceiling(NetQuantity + WasteQuantity);
        public double LineTotal => TotalOrderQuantity * UnitPrice;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}