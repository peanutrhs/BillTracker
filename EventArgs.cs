using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BillTracker
{
    public class UpdateProgressEventArg : EventArgs
    {
        public ProgressBar progressBar { get; set; }
        public UpdateProgressEventArg(ProgressBar progress)
        {
            progressBar = progress;
        }
    }
}
