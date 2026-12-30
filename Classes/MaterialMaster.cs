using System;
using System.Text.RegularExpressions;

namespace BillTracker.Classes
{
    public class MaterialMaster
    {
        public int Id { get; set; }

        // Changed 'Name' to 'Description' to match your BOMItem binding
        public string Description { get; set; } = "2x4 Lumber Studs";

        public string MaterialType { get; set; } = "Lumber";
        public string Manufacturer { get; set; } = "Weyerhaeuser";
        public string Store { get; set; } = "Home Depot";
        public string RawSku { get; set; } = "123456789012";

        // Dimensions as seen in your Detail View
        public string Length { get; set; } = "96\"";
        public string Width { get; set; } = "3.5\"";
        public string Height { get; set; } = "1.5\"";

        public string FormattedIdentifier
        {
            get
            {
                if (string.IsNullOrWhiteSpace(RawSku)) return "N/A";

                // Standard UPC-A Formatting (e.g., "0 70552 22068 3")
                if (Regex.IsMatch(RawSku, @"^\d{12}$"))
                {
                    string formatted = Regex.Replace(RawSku, @"(\d{1})(\d{5})(\d{5})(\d{1})", "$1 $2 $3 $4");

                    // To match the wide spacing in your screenshot, we add extra spaces between every character
                    return string.Join("  ", formatted.ToCharArray());
                }

                return RawSku;
            }
        }
    }
}