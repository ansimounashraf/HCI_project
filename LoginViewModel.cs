using System.Windows;
using System.Windows.Input;
using try3.Commands;
using try3.Models;
using try3.Repositories;

namespace try3.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly UserRepository repo = new UserRepository();

        public string Username { get; set; }
        public string Password { get; set; }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => Login());
        }

        void Login()
        {
            User user = repo.Login(Username, Password);

            if (user != null)
            {
                MessageBox.Show("Login Success!");

                // هنا تفتحي Dashboard
                var dashboard = new Views.Dashboard();
                dashboard.Show();

                // تقفلي Login Window
                Application.Current.Windows[0].Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }
    }
}