using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using BillTracker.Classes;

namespace BillTracker.Classes
{
    public partial class BOMWindow : Window
    {
        // This is the object currently being edited in your screen
        public ObservableCollection<Project> Projects { get; set; } = new ObservableCollection<Project>();
        public BOM CurrentBOM { get; set; }

        public BOMWindow()
        {
            InitializeComponent();
            GetAllProjects();
            // 2. Setup the BOM
            if(Projects.Count > 0)
            {
                if (Projects.First().BillOfMaterials != null && Projects.First().BillOfMaterials.Count > 0)
                    CurrentBOM = Projects.First().BillOfMaterials.First();
                else
                    CurrentBOM = new BOM { Phase = "NO BOMS AVAILABLE" };
            }
            else
                CurrentBOM = new BOM();

            
            // 3. Setup the Project for the Sidebar
            /*var mainProject = new Project { ProjectName = "Northside Remodel" };
            mainProject.BillOfMaterials.Add(CurrentBOM);
            Projects.Add(mainProject);*/
            // 4. Set DataContext to the Window so it can see 'Projects'
            this.DataContext = this;

            // 5. Auto-select the BOM so the screen isn't white
            Loaded += (s, e) => {
                if (ProjectTree.Items.Count > 0)
                {
                    // Logic to expand and select the BOM within the tree
                }
            };
        }

        private void GetAllProjects()
        {
            Project project = new Project();
            Projects = project.GetAllProjects();
        }

        private void LoadSampleData()
        {
            var foundationPhase = new BOM { Phase = "Foundation Phase" };
            var deckPhase = new BOM { Phase = "Deck Board Phase" };
            var railPhase = new BOM { Phase = "Railing Phase" };

            var material = new MaterialMaster
            {
                Description = "2x4 Lumber Studs",
                Manufacturer = "Weyerhaeuser",
                RawSku = "123456789012"
            };
            var railingMaterial = new MaterialMaster
            {
                Description = "2x2 Western Red Cedar",
                Manufacturer = "McFarland Cascade",
                RawSku = "728484"
            };
            var railings = new BOMItem
            {
                Product = railingMaterial,
                NetQuantity = 40,
                UnitPrice = 4.98,
                StoreName = "Home Depot",
                Height = 36,
                Length = 48,
                MaterialType = "Lumber",
                Width = 24
            };

            var item = new BOMItem
            {
                Product = material,
                NetQuantity = 50,
                UnitPrice = 8.5
            };
            var decks = new BOMItem
            {
                Product = material,
                NetQuantity = 50,
                UnitPrice = 8.5
            };
            foundationPhase.Items.Add(item);
            deckPhase.Items.Add(decks);
            railPhase.Items.Add(railings);
            Project project = new Project
            {
                ProjectName = "Smith's Back Deck",
                Location = "Miami",
                ProjectNumber = "S2026-01",
                BillOfMaterials = new List<BOM>()
            };
            project.BillOfMaterials.Add(foundationPhase);
            project.BillOfMaterials.Add(deckPhase);
            project.BillOfMaterials.Add(railPhase);
            Projects.Add(project);
            // Wire up totals calculation
            item.PropertyChanged += (s, e) => foundationPhase.RefreshTotals();
            railings.PropertyChanged += (s, e) => railPhase.RefreshTotals();
            decks.PropertyChanged += (s, e) => deckPhase.RefreshTotals();
        }
        private void AddDefaultItem()
        {
            var item = new BOMItem
            {
                NetQuantity = 50,
                UnitPrice = 8.5,
                Product = new MaterialMaster { Description = "2x4 Lumber Studs" }
            };

            // Wire up the child property change to the parent total
            item.PropertyChanged += (s, e) => CurrentBOM.RefreshTotals();
            CurrentBOM.Items.Add(item);
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            // 1. Get the currently selected BOM from the TreeView
            if (ProjectTree.SelectedItem is BOM selectedBom)
            {
                // 2. Create the new row (e.g., a new Lumber entry)
                var newItem = new BOMItem();

                // 3. Add to the collection (ObservableCollection will auto-refresh the UI)
                selectedBom.Items.Add(newItem);
                selectedBom.RefreshTotals();
            }
            else
            {
                MessageBox.Show("Please select a Phase (like 'Foundation Phase') in the sidebar first.");
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Exporting {CurrentBOM.Items.Count} items to Excel...");
        }
        private void Print_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Printing Bill Of Materials {CurrentBOM.ProjectName}...");
        }
    }
}