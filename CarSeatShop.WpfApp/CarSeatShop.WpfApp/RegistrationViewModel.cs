using System.ComponentModel; 

namespace CarSeatShop.WpfApp
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        
        private string _login = ""; 
        public string Login
        {
            get { return _login; }
            set { _login = value; OnPropertyChanged("Login"); }
        }

        
        private string _email = ""; 
        public string Email
        {
            get { return _email; }
            set { _email = value; OnPropertyChanged("Email"); }
        }

        
        public event PropertyChangedEventHandler? PropertyChanged; 
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}