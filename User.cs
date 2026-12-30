using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MySql.Data.MySqlClient;

namespace BillTracker
{
    public class User
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        public string? MiddleInitial { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public bool IsLocked { get; set; }
        public string? UserName { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool Created { get; set; }

        public bool LogonSuccessful()
        {
            if (!string.IsNullOrWhiteSpace(Id)) return true;
            else
                return false;
        }

        internal void Logon()
        {

            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty: ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string rtn = "Login";
                        string result = string.Empty;
                        MySqlCommand cmd = new MySqlCommand(rtn, conn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("pUserName",this.UserName);
                        cmd.Parameters.AddWithValue("pPassword",this.Password);
                        MySqlDataReader rdr = cmd.ExecuteReader();
                        DataTable dataTable = new DataTable();
                        dataTable.Load(rdr);
                        foreach(DataRow row in dataTable.Rows)
                        {
                            Id = row["ID"].ToString();
                            FirstName = row["FirstName"].ToString();
                            MiddleInitial = row["MiddleInitial"].ToString();
                            LastName = row["LastName"].ToString();
                            IsActive = Convert.ToBoolean(row["IsActive"]);
                            IsLocked = Convert.ToBoolean(row["IsLocked"]);

                        }
                        this.Password = string.Empty;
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
            }
        }
        internal void ClearAttempts()
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string rtn = "ClearAttempts";
                        string result = string.Empty;
                        MySqlCommand cmd = new MySqlCommand(rtn, conn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("pId", this.Id);
                        MySqlDataReader rdr = cmd.ExecuteReader();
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
            }
        }

        internal void CreateAccount()
        {
            string? connectionString = string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["Connection"].ConnectionString) ? string.Empty : ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string rtn = "CreateAccount";
                        string result = string.Empty;
                        MySqlCommand cmd = new MySqlCommand(rtn, conn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("pUserName", this.UserName);
                        cmd.Parameters.AddWithValue("pPassword", this.Password);
                        cmd.Parameters.AddWithValue("pFirstName", this.FirstName);
                        cmd.Parameters.AddWithValue("pMiddleInitial", this.MiddleInitial);
                        cmd.Parameters.AddWithValue("pLastName", this.LastName);
                        MySqlDataReader rdr = cmd.ExecuteReader();
                        rdr.Close();
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    finally
                    {
                        conn.Close();
                        Created = true;

                    }
                }
            }
        }

        internal bool AccountCreated()
        {
            return Created;
        }
    }
}
