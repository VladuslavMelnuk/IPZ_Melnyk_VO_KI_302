using System; 
using System.Net.Sockets; 
using System.Text; 
using System.Windows;

namespace CarSeatShop.WpfApp
{
    public partial class RegistrationWindow : Window
    {
        private RegistrationViewModel _viewModel;

        public RegistrationWindow()
        {
            InitializeComponent();
            _viewModel = new RegistrationViewModel();
            this.DataContext = _viewModel;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
          
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Паролі не співпадають. Спробуйте ще раз.");
                return; 
            }

            string login = _viewModel.Login;
            string email = _viewModel.Email;
            string password = PasswordBox.Password; 

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Логін та пароль не можуть бути порожніми.");
                return;
            }

            try
            {
        
                string request = $"REGISTER|{login}|{password}|{email}";


                string response = NetworkClient.SendRequestToServer(request);


                switch (response)
                {
                    case "REGISTER_SUCCESS":
                        MessageBox.Show("Реєстрація успішна! Тепер ви можете увійти.");
                        this.Close(); 
                        break;
                    case "REGISTER_FAIL_LOGIN_TAKEN":
                        MessageBox.Show("Помилка: цей логін вже зайнятий.");
                        break;
                    default:
                        MessageBox.Show("Невідома помилка реєстрації: " + response);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення до сервера: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        
        
    }
}