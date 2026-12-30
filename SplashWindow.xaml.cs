using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BillTracker
{
    /// <summary>
    /// Interaction logic for SplashWindow.xaml
    /// </summary>
    
    public partial class SplashWindow : Window
    {
        //public event UpdateProgressEventHandler Worker_UpdateProgress;

    
        public SplashWindow()
        {
            
            InitializeComponent();
            this.DataContext = this;
        }
      
   
 
    }
}
