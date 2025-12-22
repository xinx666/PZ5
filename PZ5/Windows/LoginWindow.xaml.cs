using System.Linq;
using System.Windows;
using PZ5.Helpers;

namespace PZ5.Windows
{
    public partial class LoginWindow : Window
    {
        private PZ5Entities _db = new PZ5Entities();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валидация
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            string passwordHash = PasswordHelper.Hash(password);

            var user = _db.Users
                .FirstOrDefault(u => u.Username == login && u.PasswordHash == passwordHash);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            Session.Login(user.Id, user.Username);

            this.DialogResult = true;
            this.Close();
        }


        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().ShowDialog();
        }
    }
}
