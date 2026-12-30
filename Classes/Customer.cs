using BillTracker.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BillTracker
{
    public class Customer : IPerson, INotifyPropertyChanged // Added IPerson
    {
        private Customer currentCustomer;

        public Customer(Customer currentCustomer)
        {
            this.currentCustomer = currentCustomer;
        }
        public Customer()
        {
           
        }

        // Properties required by IPerson interface and database table
        private string _firstName { get; set; } = string.Empty;
        private string _lastName { get; set; } = string.Empty;
        private string _email { get; set; } = String.Empty;
        private string _phone { get; set; } = string.Empty;
        private Address _address { get; set; } = new Address();
        private string _city { get; set; }= string.Empty;
        private string _state { get; set; } = string.Empty;
        private string _zip { get; set; } = string.Empty;
        private string _country { get; set; } = string.Empty;

        private string _leadSource { get; set; } = string.Empty;
        private bool _isActive { get; set; } = true;
        private string _notes { get; set; } = string.Empty;
        private int _id { get; set; } = -1;
        private bool _isDirty { get; set; }
        public string FirstName 
        {
            get => _firstName;
            set {
                if (_firstName != value)
                {
                    _firstName = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        private ObservableCollection<Address> _addresses { get; set; } = new ObservableCollection<Address>();
        public ObservableCollection<Address> Addresses 
        {
            get { return _addresses; }
            set
            {
                if(_addresses!=value)
                {
                    _addresses = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        } 
        public Address MainAddress => Addresses.FirstOrDefault(a => a.IsDefault)
                                  ?? Addresses.FirstOrDefault(); // Fallback to first if none mark

        public void RefreshMainAddress()
        {
            OnPropertyChanged(nameof(MainAddress));
        }
        public string LastName 
        { get => _lastName;
            set 
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            } 
        }
        

        // FullName property definition from the interface
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

        // Other existing Customer properties
        public int ID 
        {
            get => _id;
            set
            {
                if (value != _id)
                {
                    _id = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            } 
        }
        public string PhoneNumber 
        { get => _phone; 
          set
          {
                if (_phone != value)
                {
                    _phone = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
          } 
        }
        public string EmailAddress 
        {
            get => _email;
            set
            {
                if (value != _email)
                {
                    _email = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            } 
        }
        public string LeadSource 
        {
            get => _leadSource;
            set
            {
                if (value !=_leadSource)
                {
                    _leadSource = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }

            }
        }
        public bool IsActive 
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string Notes 
        {
            get => _notes;
            set
            {
                if(value != _notes)
                {
                    _notes = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public int? AddressID { get; set; }
        public Address CustomerAddress 
        {
            get => _address;
            set
            {
                if (value != _address)
                {
                    _address = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        internal void Save(Customer customer)
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? 
                string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {

                    customer.AddressID = customer._address.Save(customer.ID);
                    conn.Open();

                    string rtn = "SaveCustomer";
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlParameter param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_id",
                        Value = customer.ID
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_first_name",
                        Value = customer.FirstName
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_last_name",
                        Value = customer.LastName
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_address_id",
                        Value = customer.AddressID
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_is_active",
                        Value = Convert.ToInt32(customer.IsActive)
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_phone_number",
                        Value = customer.PhoneNumber
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_email_address",
                        Value = customer.EmailAddress
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_lead_source",
                        Value = customer.LeadSource
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_notes",
                        Value = customer.Notes
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_contact_method_id",
                        Value = 1 //Need to update to class with this
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_referred_by",
                        Value = "NA" //Need to update to class with this
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Date,
                        ParameterName = "p_insert_d",
                        Value = DateTime.Now
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_insert_user_id",
                        Value = 1 //Need to update 
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Date,
                        ParameterName = "p_modified_d",
                        Value = DateTime.Now
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_last_modified_by",
                        Value = 1 //Need to update this as well
                    };
                    cmd.Parameters.Add(param);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        int newId = Convert.ToInt32(result);
                        customer.ID = newId;
                      }
                    customer._address.Save(customer.ID);//need to update the customerId
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                    _isDirty = false;
                }
            }

        }

        internal List<Customer> GetAllCustomers()
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ?
                string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            List<Customer> customers = new List<Customer>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string rtn = "GetAllCustomers";
                string result = string.Empty;
                MySqlCommand cmd = new MySqlCommand(rtn, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rdr = cmd.ExecuteReader();
                DataTable dataTable = new DataTable();
                dataTable.Load(rdr);
                foreach (DataRow row in dataTable.Rows)
                {
                    Customer customer = new Customer()
                    {
                        ID = Convert.ToInt32(row["ID"]),
                        FirstName = row["FIRST_NAME"].ToString(),
                        LastName = row["Last_NAME"].ToString(),
                        PhoneNumber = row["PHONE_NUMBER"].ToString(),
                        AddressID = Convert.ToInt32(row["ADDRESS_ID"]),
                        EmailAddress = row["EMAIL_ADDRESS"].ToString(),
                        LeadSource = row["LEAD_SOURCE"].ToString(),
                        Notes = row["NOTES"].ToString(),
                        IsActive = Convert.ToBoolean(row["IS_ACTIVE"])
                    };
                    customer.CustomerAddress = new Address().GetAddressByAddressId(customer.AddressID);
                    GetAddresses(customer);
                    customers.Add(customer);


                }
                rdr.Close();

            }
            return customers;
        }

        internal void GetAddresses(Customer customer)
        {
             customer.Addresses = _address.GetAddressesByCustomerId(customer.ID);

        }
    }
}
