using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillTracker.Classes
{
    public class MaterialDetail
    {
        public string MaterialType { get; set; } = "Lumber"; //
        public string Manufacturer { get; set; } = string.Empty; //
        public string Store { get; set; } = "Home Depot"; //
        public string SKU { get; set; } = string.Empty; //

        // Dimensions
        public string Length { get; set; } = "96\"";
        public string Width { get; set; } = "3.5\"";
        public string Height { get; set; } = "1.5\"";

        // Helpful for cloning/informed decisions
        public string FullSpec => $"{Manufacturer} {Length} {Width}x{Height}";
    }
}
