using BillTracker.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BillTracker.ViewModels
{
    class ProjectSearchViewModel :INotifyPropertyChanged
    {
        private string _searchTerm;
        private ICollectionView _searchResultsView;
        public ProjectSearchViewModel() 
        {
            var allProjects= new Project().GetAllProjects();
            _searchResultsView = CollectionViewSource.GetDefaultView(allProjects);
            _searchResultsView.Filter = FilterProjectLogic;
        }
        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                _searchTerm = value;
                OnPropertyChanged();
                // 3. Refresh the filter whenever the text changes
                _searchResultsView.Refresh();
            }
        }
        public ICollectionView SearchResults => _searchResultsView;
        private bool FilterProjectLogic(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchTerm)) return true;

            var project = obj as Project;
            if (project == null) return false;

            // Search across multiple fields
            return project.ProjectName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                   project.ProjectNumber.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                   project.ProjectYear.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
