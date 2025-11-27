using System;
using System.Net.Sockets;
using System.Text;
using System.Windows;

namespace CarSeatShop.WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginTextBox.Text;
                string password = PasswordBox.Password;

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Логін та пароль не можуть бути порожніми.");
                    return;
                }

                string request = $"LOGIN|{login}|{password}";
                string response = NetworkClient.SendRequestToServer(request); ;

                switch (response)
                {
                    case "LOGIN_SUCCESS":
                     
                        CatalogWindow catalogWindow = new CatalogWindow();
                        
                        catalogWindow.Show();
                        
                        this.Close();
                        
                        break;

                    case "LOGIN_FAIL":
                        MessageBox.Show("Невірний логін або пароль.");
                        break;
                    default:
                        MessageBox.Show("Невідома відповідь від сервера: " + response);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення до сервера: " + ex.Message);
            }
        }

        
    }
}