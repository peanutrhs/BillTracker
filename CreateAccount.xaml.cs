using Org.BouncyCastle.Asn1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security;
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
    /// 
    /// </summary>
    public partial class CreateAccount : Window, INotifyPropertyChanged
    {
        private string? _username { get; set; }
        private string? _password { get; set; }
        private string? _confirmPassword { get; set; }
        private string? _firstName { get; set; }
        private string? _middleInitial { get; set; }
        private string? _lastName { get; set; }

        private string? _errorMessage { get; set; }
        public static RoutedCommand Submit = new RoutedCommand();
       
        public string? UserName
        {
            get { return _username; }
            set
            {
                if (_username != value && value!=null)
                    _username = value;
                OnPropertyChanged("UserName");
            }
        }
        public string? Password
        {
            get {return _password; }
            set
            {
                if(_password != value && value!=null)
                {
                    _password = value;
                    OnPropertyChanged("Password");
                }
            }
        }
        public string? ConfirmPassword
        {
            get { return _confirmPassword; }
            set
            {
                if (_confirmPassword != value && value != null)
                {
                    _confirmPassword = value;
                    OnPropertyChanged("ConfirmPassword");
                }
            }
        }
        public string? FirstName
        {
            get { return _firstName; }
            set
            {
                if(_firstName != value && value != null)
                {
                    _firstName = value;
                    OnPropertyChanged("FirstName");
                }
            }
        }
        public string? MiddleInitial
        {
            get { return _middleInitial; }
            set
            {
                if(_middleInitial != value && value != null)
                {
                    _middleInitial = value;
                    OnPropertyChanged("MiddleInitial");
                }
            }
        }
        public string? LastName
        {
            get { return _lastName; }
            set
            {
                if(_lastName != value && value != null)
                {
                    _lastName = value;
                    OnPropertyChanged("LastName");
                }
            }
        }
       
        public string? ErrorMessage
        {
            set
            {
                if (_errorMessage!=value)
                {
                    _errorMessage = value;
                    OnPropertyChanged("ErrorMessage");
                }
            }
            get { return _errorMessage; }
        }
        public User? CurrentUser { get; set; }
        private bool _isClosed { get; set; }
        private bool _isSuccessful { get; set; }
        public CreateAccount()
        {
            InitializeComponent();
            this.DataContext = this;
            UserNameTxt.Focus();
            this.CommandBindings.Add(new CommandBinding(CreateAccount.Submit, ExecuteSubmit, CanExecuteSubmit));
        }

        private void CanExecuteSubmit(object sender, CanExecuteRoutedEventArgs e)
        {
            bool allowed = e.CanExecute = !string.IsNullOrWhiteSpace(this.UserName) && !string.IsNullOrWhiteSpace(this.Password) && !string.IsNullOrWhiteSpace(this.FirstName)
                && !string.IsNullOrWhiteSpace(this.LastName) && !string.IsNullOrWhiteSpace(this.ConfirmPassword);
            if (allowed)
            {
                SubmitButton.Foreground = Brushes.Purple;
                ErrorMessage = string.Empty;
            }
                
            e.CanExecute = allowed;
        }

        private void ExecuteSubmit(object sender, ExecutedRoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Password))
            {
                if(Password.Equals(ConfirmPassword))
                {
                    User user = new User();
                    if (UserName != null)
                    {
                        user.UserName = UserName;
                        user.FirstName = FirstName;
                        user.MiddleInitial = MiddleInitial;
                        user.LastName = LastName;
                        user.Password = Password;
                    }

                    try
                    {
                        user.CreateAccount();
                        if (user.AccountCreated())
                        {
                            _isSuccessful = true;
                            this.Close();
                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorMessage = ex.Message;
                        UserName = string.Empty;
                        SubmitButton.Foreground = Brushes.LightGray;
                        SubmitButton.IsEnabled = false;

                    }
                }
                else
                {
                    ErrorMessage = "Passwords do not match";
                    ConfirmPassword = string.Empty;

                }

            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            
            User user = new User();
            if (UserName != null)
            {
                user.UserName = UserName;
            }
           
            try
            {
                user.CreateAccount();
                if (user.AccountCreated())
                {
                   
                    
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                UserName = string.Empty;
               
                SubmitButton.Foreground = Brushes.LightGray;
                SubmitButton.IsEnabled = false;
                    
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


      


    

        private void UserName_GotFocus(object sender, RoutedEventArgs e)
        {
            ErrorMessage = string.Empty;
        }

       

        internal bool IsSuccessful()
        {
            return _isSuccessful;
        }
    }
}
