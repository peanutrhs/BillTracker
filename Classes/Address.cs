using BillTracker.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BillTracker
{
    public class Address: INotifyPropertyChanged
    {
        private int _id { get; set; } = -1;
        private int? _customerId { get; set; } = -1;
        private int? _addressTypeId { get; set; } = 1;
        private string _addresLine1 { get; set; } = string.Empty;
        private string _addressLine2 { get; set; } = string.Empty;
        private string _city { get; set; } = string.Empty;
        private string _state { get; set; } = string.Empty;
        private string _postalCode { get; set; } = string.Empty;
        private string _country { get; set; } = string.Empty;
        private bool _isDirty { get; set; } = false;
        private bool _isDefault { get; set; } = false;
        public int ID 
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public bool IsDefault
        {
            get => _isDefault;
            set
            {
                if(_isDefault!=value)
                {
                    _isDefault = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string AddressTypeName
        {
            get
            {
                // You can reference a static list or a collection in your ViewModel
                var lookup = BillTracker.ViewModels.CustomerViewModel.StaticAddressTypes;
                return lookup.FirstOrDefault(x => x.Id == AddressTypeId)?.Name ?? "Unknown";
            }
        }
        public int? CustomerID 
        {
            get => _customerId;
            set
            {
                if (_customerId != value)
                {
                    _customerId = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }

        } 
        public int? AddressTypeId 
        {
            get => _addressTypeId;
            set
            {
                if(value != _addressTypeId)
                {
                    _addressTypeId = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string AddressLine1 
        {
            get => _addresLine1;
            set
            {
                if (_addresLine1 != value)
                {
                    _addresLine1 = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string AddressLine2 
        {
            get => _addressLine2;
            set
            {
                if(value != _addressLine2)
                {
                    _addressLine2 = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string City 
        {
            get => _city;
            set
            {
                if (_city != value)
                {
                    _city = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string State 
        {
            get => _state;
            set
            {
                if(value != _state)
                {
                    _state = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string PostalCode 
        {
            get => _postalCode;
            set
            {
                if(_postalCode != value)
                {
                    _postalCode = value;
                    _isDirty = true;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public string Country 
        { 
            get => _country;
            set
            {
                if(value != _country)
                {
                    _country = value;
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

        internal int Save(int customerId)
        {
            if (customerId == 0)
                customerId = -1;
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ?
                string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string rtn = "SaveAddress";
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlParameter param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_address_id",
                        Value = ID
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_customer_id",
                        Value = customerId
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_address_type_id",
                        Value = AddressTypeId
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_address_line_1",
                        Value = AddressLine1
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_address_line_2",
                        Value = AddressLine2
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_city",
                        Value = City
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_state",
                        Value = State
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_postal_code",
                        Value = PostalCode
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.String,
                        ParameterName = "p_country",
                        Value = Country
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
                        ParameterName = "p_insert_user",
                        Value = 1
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
                        ParameterName = "p_modified_by",
                        Value = 1
                    };
                    cmd.Parameters.Add(param);
                    param = new MySqlParameter
                    {
                        Direction = ParameterDirection.Input,
                        DbType = DbType.Int32,
                        ParameterName = "p_is_default",
                        Value = IsDefault
                    };
                    cmd.Parameters.Add(param);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        int newId = Convert.ToInt32(result);
                       this.ID = newId;
                    }
                }
                catch(Exception ex)
                {
                    throw ex;
                }
            }
            _isDirty = false;
            return ID;
        }

        internal Address GetAddressByAddressId(int? addressID)
        {
            if (addressID == 0)
                addressID = -1;
            
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ?
                string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            Address address = new Address();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string rtn = "GetAddressByAddressId";
                    string result = string.Empty;
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.Parameters.AddWithValue("pAddressId", addressID);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(rdr);
                   
                    foreach (DataRow row in dataTable.Rows)
                    {
                        address = new Address
                        {
                            ID = Convert.ToInt32(row["ID"]),
                            CustomerID = Convert.ToInt32(row["CUSTOMER_ID"]),
                            AddressTypeId = Convert.ToInt32(row["ADDRESS_TYPE_ID"]),
                            AddressLine1 = row["address_line_1"].ToString(),
                            AddressLine2 = row["address_line_2"].ToString(),
                            City = row["city"].ToString(),
                            State = row["state"].ToString(),
                            PostalCode = row["postal_code"].ToString(),
                            Country = row["country"].ToString(),
                            IsDefault = Convert.ToBoolean(row["is_default"])
                        };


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
                return address;
            }
        }

        internal ObservableCollection<Address> GetAddressesByCustomerId(int customerId)
        {
            ObservableCollection<Address> addresses = new ObservableCollection<Address>();
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ?
                string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            Address address = new Address();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string rtn = "GetAddressesByCustomerId";
                    string result = string.Empty;
                    MySqlCommand cmd = new MySqlCommand(rtn, conn);
                    cmd.Parameters.AddWithValue("pCustomerId", customerId);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(rdr);

                    foreach (DataRow row in dataTable.Rows)
                    {
                        address = new Address
                        {
                            ID = Convert.ToInt32(row["ID"]),
                            CustomerID = Convert.ToInt32(row["CUSTOMER_ID"]),
                            AddressTypeId = Convert.ToInt32(row["ADDRESS_TYPE_ID"]),
                            AddressLine1 = row["address_line_1"].ToString(),
                            AddressLine2 = row["address_line_2"].ToString(),
                            City = row["city"].ToString(),
                            State = row["state"].ToString(),
                            PostalCode = row["postal_code"].ToString(),
                            Country = row["country"].ToString(),
                            IsDefault = Convert.ToBoolean(row["is_default"])
                        };

                        addresses.Add(address);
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
                return addresses;
            }
        }
    }
}
