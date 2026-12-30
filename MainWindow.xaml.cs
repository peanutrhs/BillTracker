using BillTracker.Classes;
using BillTracker.ViewModels;
using BillTracker.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BillTracker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
  
    public partial class MainWindow : RibbonWindow,INotifyPropertyChanged
    {
        private LogonWindow _logonWin;

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<string> StatusMessages { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<TreeItem> TreeRoot { get; set; } = new ObservableCollection<TreeItem>();

        public User? CurrentUser { get; set; }
         public MainWindow()
        {
            InitializeComponent();
            _logonWin = new LogonWindow();
            this.DataContext = this;
            System.Windows.Application.Current.MainWindow = this;
            mainDock.Visibility = Visibility.Visible;
            MainContentArea.Content = null;

        }
        public void LoadProjects()
        {
            Project proj = new Project();
            ObservableCollection<Project> projects = proj.GetAllProjects();
            List<TreeItem> years = new List<TreeItem>();
            foreach (Project project in projects)
            {
                // 1. Find or Create the Year Node
                TreeItem yearNode = years.FirstOrDefault(y => y.Name == project.ProjectYear);

                if (yearNode == null)
                {
                    yearNode = new TreeItem { Name = project.ProjectYear };
                    years.Add(yearNode);
                }

                // 2. Create the Project Node
                TreeItem projectNode = new TreeItem { Name = project.ProjectNumber };

                // 3. Add children to Project Node
                projectNode.Children.Add(new TreeItem { Name = "Details" });
                LoadProjectBOMS(projectNode, project);

                // 4. Add the Project Node to the Year Node
                yearNode.Children.Add(projectNode);
            }
            foreach (TreeItem item in years)
            {
                if(!string.IsNullOrWhiteSpace(item.Name))
                    TreeRoot.Add(item);
            }
            AddStatusMessage("Projects loaded successfully.");
        }
        public void LoadCustomerData(Customer customer)
        {
            // 1. Clear the tree so it's ready for new data
            TreeRoot.Clear();

            // 2. Load the specific projects for this customer
            // Assuming your Project class has a method to get filtered results
            var customerProjects = new Project().GetProjectsByCustomerId(customer.ID);

            List<TreeItem> years = new List<TreeItem>();
            foreach (Project project in customerProjects)
            {
                // 1. Find or Create the Year Node
                TreeItem yearNode = years.FirstOrDefault(y => y.Name == project.ProjectYear);

                if (yearNode == null)
                {
                    yearNode = new TreeItem { Name = project.ProjectYear };
                    years.Add(yearNode);
                }

                // 2. Create the Project Node
                TreeItem projectNode = new TreeItem { Name = project.ProjectNumber };

                // 3. Add children to Project Node
                projectNode.Children.Add(new TreeItem { Name = "Details" });
                LoadProjectBOMS(projectNode, project);

                // 4. Add the Project Node to the Year Node
                yearNode.Children.Add(projectNode);
            }
            foreach (TreeItem item in years)
            {
                if (!string.IsNullOrWhiteSpace(item.Name))
                    TreeRoot.Add(item);
            }

            // 3. Load the Customer UserControl into the empty space
            var recordView = new CustomerUserControl();
            var recordVM = new CustomerViewModel();

            recordVM.CurrentCustomer = customer;
            recordVM.IsNewRecord = false;

            recordView.DataContext = recordVM;
            MainContentArea.Content = recordView; // Panel is no longer empty
            btnManageAddresses.Visibility = Visibility.Visible;
        }
        public void ClearMainPanel()
        {
            MainContentArea.Content = null; // Stays visible in layout, but displays nothing
            btnManageAddresses.Visibility = Visibility.Collapsed;
            TreeRoot.Clear(); // Clears the Project Explorer as well
        }

        private void LoadProjectBOMS(TreeItem projectNode, Project project)
        {
            if(project.BillOfMaterials.Count==0)
            {
                projectNode.Children.Add(new TreeItem { Name = "BOM" });
                return;
            }
            foreach(BOM bom in project.BillOfMaterials)
            {
                TreeItem bomNode = new TreeItem {Name=bom.Phase };
                projectNode.Children.Add(bomNode);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _logonWin.Owner = this;
            _logonWin.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            try
            {
                _logonWin.Show();
                _logonWin.Focus();
                _logonWin.Closed += _logonWin_Closed;
                //LoadProjects(); Testing only
                AddStatusMessage("Application started successfully.");
            }
            catch (Exception)
            {

                
            }
        }
        public void AddStatusMessage(string message)
        {
            StatusMessages.Add(message);

            if (OutputMessagesListBox.Items.Count > 0)
            {
                // Ensure the dispatcher is used if this is called from a non-UI thread
                OutputMessagesListBox.ScrollIntoView(OutputMessagesListBox.Items[OutputMessagesListBox.Items.Count - 1]);
            }
        }
        private void _logonWin_Closed(object? sender, EventArgs e)
        {
            _logonWin.Hide();
            mainDock.Visibility = Visibility.Visible;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void BOMMenu_Click(object sender, RoutedEventArgs e)
        {
            BOMWindow bomWin = new BOMWindow();
            bomWin.Owner = this; // Keeps it centered relative to Main Window
            bomWin.Show();
            AddStatusMessage("User clicked the BOM Menu button.");

        }

        private void Ribbon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void openCustomer_Click(object sender, RoutedEventArgs e)
        {
            // 1. Initialize the Search View and ViewModel
            var searchView = new CustomerSearch();
            var searchVM = new CustomerSearchViewModel();

            // 2. Set the DataContext so the bindings work
            searchView.DataContext = searchVM;

            // 3. Put it in the middle of your MainWindow
            MainContentArea.Content = searchView;

            // 4. Ensure the container is visible
            mainDock.Visibility = Visibility.Visible;
        }
        private void openProject_Click(object sender, RoutedEventArgs e)
        {
            // 1. Initialize the Search View and ViewModel
            var searchView = new ProjectSearch();
            var searchVM = new ProjectSearchViewModel();

            // 2. Set the DataContext so the bindings work
            searchView.DataContext = searchVM;

            // 3. Put it in the middle of your MainWindow
            MainContentArea.Content = searchView;

            // 4. Ensure the container is visible
            mainDock.Visibility = Visibility.Visible;
        }
        private void TreeViewItem_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var item = sender as TreeViewItem;
            if (item != null && item.IsSelected && !item.HasItems)
            {
                // Check if it's a leaf node (last child)
                TreeViewItem parent = GetImmediateParent(item);
                string projectName = string.Empty;
                if(parent!=null)
                {
                    projectName = ((TreeItem)parent.Header).Name;
                }

                    var data = item.DataContext;
                    ItemsControl parentContainer = GetSelectedTreeViewItemParent(item);
                    AddStatusMessage($"User clicked the {((TreeItem)item.Header).Name} for Project {projectName}.");

                // Prevent the event from bubbling up to parent nodes
                e.Handled = true;
            }
        }

        public TreeViewItem GetRootParent(TreeViewItem item)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(item);
            TreeViewItem topItem = item;

            while (parent != null && !(parent is TreeView))
            {
                if (parent is TreeViewItem tvi)
                {
                    topItem = tvi; // Keep track of the last TreeViewItem we saw
                }
                parent = VisualTreeHelper.GetParent(parent);
            }
            return topItem;
        }
        public ItemsControl GetSelectedTreeViewItemParent(TreeViewItem item)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(item);
            while (parent != null && !(parent is TreeViewItem || parent is TreeView))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as ItemsControl;
        }
        public TreeViewItem GetImmediateParent(TreeViewItem item)
        {
            // Start looking at the parent of the clicked element
            DependencyObject parent = VisualTreeHelper.GetParent(item);

            while (parent != null)
            {
                // If we find a TreeViewItem, it's the direct parent
                if (parent is TreeViewItem tvi)
                {
                    return tvi;
                }

                // If we hit the TreeView itself, there is no parent TreeViewItem (it's a root node)
                if (parent is TreeView)
                {
                    return null;
                }

                // Keep climbing
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }


        private void newCustomer_Click(object sender, RoutedEventArgs e)
        {
            var view = new BillTracker.Views.CustomerUserControl();
            view.DataContext = new BillTracker.ViewModels.CustomerViewModel();
            MainContentArea.Content = view;
            mainDock.Visibility = Visibility.Visible;
        }
        private void searchCustomer_Click(object sender, RoutedEventArgs e)
        {
            // Create the Search View and its ViewModel
            var searchView = new CustomerSearch();
            searchView.DataContext = new BillTracker.ViewModels.CustomerSearchViewModel();

            // Display it
            ShowView(searchView);
        }

        // Helper to manage visibility and content swapping
        private void ShowView(UserControl view)
        {
            MainContentArea.Content = view;
            mainDock.Visibility = Visibility.Visible;
        }
        private void btnManageAddresses_Click(object sender, RoutedEventArgs e)
        {
            // Extract the customer from the CustomerUserControl currently in MainContentArea
            if (MainContentArea.Content is BillTracker.Views.CustomerUserControl currentView &&
                currentView.DataContext is BillTracker.ViewModels.CustomerViewModel customerVM)
            {
                var activeCustomer = customerVM.CurrentCustomer;

                // Initialize ManageAddresses with the SAME customer object reference
                var manageVM = new BillTracker.ViewModels.ManageAddressesViewModel(activeCustomer);
                var manageView = new BillTracker.Views.ManagedAddressesUserControl { DataContext = manageVM };

                MainContentArea.Content = manageView;
                AddStatusMessage($"Editing addresses for {activeCustomer.FullName}");
            }
            else
            {
                MessageBox.Show("Please load a customer record into the main panel first.", "Navigation Error");
            }
        }
    }
}