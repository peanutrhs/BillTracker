using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BillTracker.Views
{
    /// <summary>
    /// Interaction logic for CustomerUserControl.xaml
    /// </summary>
    public partial class CustomerUserControl : UserControl
    {
        public CustomerUserControl()
        {
            InitializeComponent();
        }

        private void AddressListView_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ListView listView = sender as ListView;
            GridView gridView = listView.View as GridView;

            // Calculate total width of all columns EXCEPT the one you want to stretch (e.g., Street)
            double workingWidth = listView.ActualWidth - 35; // Account for scrollbar/border padding

            // Fixed columns: Default(60), Type(100), City(100), State(100), Zip(100), Country(100), Actions(120) = 680
            double fixedWidths = 680;

            if (workingWidth > fixedWidths)
            {
                // Set the Street column (Index 2) to take the remaining space
                gridView.Columns[2].Width = workingWidth - fixedWidths;
            }
        }
    }
}
