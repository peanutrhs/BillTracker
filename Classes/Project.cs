using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace BillTracker.Classes
{
    public class Project :INotifyPropertyChanged
    {
        // The unique ID used by accounting/field teams
        private int _id { get; set; }
        private string _projectNumber { get; set; } = "PRJ-2026-001";
        private string _projectName { get; set; } = string.Empty;
        private string _location { get; set; } = string.Empty;
        private string _projectYear { get; set; } = string.Empty;
        public string ProjectNumber
        {
            get => _projectNumber;
            set {  _projectNumber = value; OnPropertyChanged(); }
        }
        public string ProjectName
        {
            get => _projectName;
            set { _projectName = value; OnPropertyChanged(); }
        }
        public int GetID()
        {
            return _id;
        }
        public string Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(); }
        }

        public string ProjectYear
        {
            get => _projectYear;
            set { _projectYear = value; OnPropertyChanged(); }
        }
        public double TotalProjectCost => BillOfMaterials.Sum(i => i.TotalProjectCost);
        // A project can have multiple BOMs (Framing, Electrical, etc.)
        public List<BOM> BillOfMaterials { get; set; } = new List<BOM>();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        internal ObservableCollection<Project> GetAllProjects()
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            ObservableCollection<Project> projects = new ObservableCollection<Project>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string rtn = "GetAllProjects";
                    string result = string.Empty;
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(rdr);
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Project project = new Project
                        {
                            _id = Convert.ToInt32(row["ID"]),
                            ProjectName = row["Project_Name"].ToString(),
                            ProjectNumber = row["Project_Number"].ToString(),
                            Location = row["Location"].ToString(),
                            ProjectYear = row["Project_year"].ToString()
                        };
                        projects.Add(project);
                      

                    }
                    rdr.Close();

                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    conn.Close();
                }
            }
            LoadBOMS(projects);
            LoadBOMDetails(projects);
            return projects;
        }

        private void LoadBOMDetails(ObservableCollection<Project> projects)
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            foreach (Project project in projects)
            {
                
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            string rtn = "GetBOMDetail";
                            string result = string.Empty;
                            MySqlCommand cmd = null;
                            foreach(BOM bom in project.BillOfMaterials)
                            {
                                cmd = new MySqlCommand(rtn, conn);
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("pBOM_Master_id", bom.ProjectId);
                                MySqlDataReader rdr = cmd.ExecuteReader();
                                DataTable dataTable = new DataTable();
                                dataTable.Load(rdr);
                                foreach (DataRow row in dataTable.Rows)
                                {
                                BOMItem item = new BOMItem
                                {
                                    NetQuantity = Convert.ToDouble(row["NET_QUANTITY"]),
                                    UnitPrice = Convert.ToDouble(row["UNIT_PRICE"]),
                                    MaterialType = row["MATERIAL_TYPE"].ToString(),
                                    Length = Convert.ToDouble(row["LENGTH"]),
                                    Width = Convert.ToDouble(row["WIDTH"]),
                                    Height = Convert.ToDouble(row["HEIGHT"]),
                                    Manufacturer = row["MANUFACTURER"].ToString(),
                                    StoreName = row["STORE_NAME"].ToString(),
                                    RawSku = row["RAWSKU"].ToString(),
                                    Description = row["DESCRIPTION"].ToString()
                                };
                                bom.Items.Add(item);
                                }
                                rdr.Close();
                            }
                            
                        }
                        catch(Exception ex)
                        {

                        }
                        finally
                        {
                            conn.Close();
                        }

                   }
                }
        }

        private void LoadBOMS(ObservableCollection<Project> projects)
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string rtn = "GetProjectBOM";
                    string result = string.Empty;
                    MySqlCommand cmd = null;
                    
                    foreach(Project project in projects)
                    {
                        cmd = new MySqlCommand(rtn, conn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("pID", project._id);
                        MySqlDataReader rdr = cmd.ExecuteReader();
                        DataTable dataTable = new DataTable();
                        dataTable.Load(rdr);
                        foreach (DataRow row in dataTable.Rows)
                        {
                            BOM bom = new BOM
                            {
                                Id = Convert.ToInt32(row["ID"]),
                                Phase = row["Phase"].ToString(),
                                ProjectId = Convert.ToInt32(row["PROJECT_ID"])
                            };
                            project.BillOfMaterials.Add(bom);
                          
                        }
                        rdr.Close();

                    }


                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        internal IEnumerable<Project> GetProjectsByCustomerId(Int32 customerId)
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            ObservableCollection<Project> projects = new ObservableCollection<Project>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string rtn = "GetProjectsByCustomerId";
                    string result = string.Empty;
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.Parameters.AddWithValue("pCust_id", customerId);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(rdr);
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Project project = new Project
                        {
                            _id = Convert.ToInt32(row["ID"]),
                            ProjectName = row["Project_Name"].ToString(),
                            ProjectNumber = row["Project_Number"].ToString(),
                            Location = row["Location"].ToString(),
                            ProjectYear = row["Project_year"].ToString()
                        };
                        projects.Add(project);


                    }
                    rdr.Close();

                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    conn.Close();
                }
            }
            LoadBOMS(projects);
            LoadBOMDetails(projects);
            return projects;
        }
    }
}
