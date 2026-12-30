using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillTracker.Classes
{
    public class BOMGroupSummary
    {
        public string MaterialType { get; set; } = string.Empty; // e.g. "Lumber"
        public double SubTotal { get; set; }
        public double WasteCost { get; set; }
    }
}
