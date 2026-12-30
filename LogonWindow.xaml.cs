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
    /// Interaction logic for LogonWindow.xaml
    /// </summary>
    public partial class LogonWindow : Window, INotifyPropertyChanged
    {
        private string? _username { get; set; }
        private string? _errorMessage { get; set; }
        private string? _successMessage { get; set; }
        private SecureString? _securePassword { get; set; }
        public bool ClearSecurePassword { get; set; }
        public bool AccountCreated { get; set; }
        private CreateAccount? _createAccount { get; set; }
        public SecureString? SecurePassword 
        {
            get { return _securePassword; }
            set
            {
                if(_securePassword!=value && value != null)
                {
                    _securePassword = value;
                    OnPropertyChanged("SecurePassword");
                    if (!string.IsNullOrWhiteSpace(UserName)) 
                    {
                        LogonButton.IsEnabled = true;
                        LogonButton.Foreground = Brushes.Purple;
                    }

                }
                if (ClearSecurePassword)
                {
                    {
                        SecurePassword = null;
                    }
                }
            }
        }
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

        public string? SuccessMessage
        {
            get { return _successMessage; }
            set
            {
                if(_successMessage!=value)
                {
                    _successMessage = value;
                    OnPropertyChanged("SuccessMessage");
                }
            }
        }
        public User? CurrentUser { get; set; }
        private bool _isClosed { get; set; }
        public LogonWindow()
        {
            
            InitializeComponent();
            this.DataContext = this;
            UserNameTxt.Focus();
        }
     

        public event PropertyChangedEventHandler? PropertyChanged;

        private void LogonButton_Click(object sender, RoutedEventArgs e)
        {
           
            User user = new User();
            if(UserName != null)
            {
                user.UserName = UserName;
                if(SecurePassword!=null)
                user.Password = string.IsNullOrWhiteSpace(ConvertToUnsecureString(SecurePassword))?string.Empty: ConvertToUnsecureString(SecurePassword);
            }
           
            try
            {
                user.Logon();
                if (user.LogonSuccessful())
                {
                    CurrentUser = user;
                    user.ClearAttempts();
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
                if (SecurePassword != null)
                {

                    SecurePassword = new SecureString();
                    PasswordTxt.Clear();
                }
                LogonButton.Foreground = Brushes.LightGray;
                LogonButton.IsEnabled = false;
                    
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private void PasswordTxt_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                ((dynamic)this.DataContext).SecurePassword = ((PasswordBox)sender).SecurePassword;
            }
        }
        public static string? ConvertToUnsecureString(SecureString secureString)
        {
            if (secureString == null)
                throw new ArgumentNullException(nameof(secureString));

            IntPtr unmanagedString = IntPtr.Zero;
            try
            {
                unmanagedString = System.Runtime.InteropServices.Marshal.SecureStringToGlobalAllocUnicode(secureString);
                return System.Runtime.InteropServices.Marshal.PtrToStringUni(unmanagedString);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
            }
        }

        internal User? GetUserInfo()
        {
            return CurrentUser;
        }

        internal bool IsClosed()
        {
            return _isClosed;
        }

        private void UserName_GotFocus(object sender, RoutedEventArgs e)
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;
        }

        private void CreateAccount_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ErrorMessage = string.Empty;
             _createAccount = new CreateAccount();
            _createAccount.Closed += CreateAccount_Closed;
            _createAccount.Owner  = Application.Current.MainWindow;
            _createAccount.Show();
   
          
        }

        private void CreateAccount_Closed(object? sender, EventArgs e)
        {
            if (_createAccount!=null && _createAccount.IsSuccessful())
            {
                ErrorMessage = string.Empty;
                SuccessMessage = "Account Created!";
               
            }
            else
            {
                ErrorMessage = "Account Creation Unsuccessful!";
                
            }
           
        }

    }
}
