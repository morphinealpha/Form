using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AuthApp
{
    public partial class MainWindow : Window
    {
        private List<User> users = new List<User>
        {
            new User { Login = "admin", Password = "admin", Name = "Админ" },
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;


            User foundUser = null;

            foreach (User user in users)
            {
                if (user.Login == login && user.Password == password)
                {
                    foundUser = user;
                    break;
                }
            }

            if (foundUser != null)
            {
                InfoTextBlock.Text = $"Добро пожаловать, {foundUser.Name}!";
            }
            else
            {
                InfoTextBlock.Text = "Ошибка авторизации!\nНеверный логин или пароль.";
            }
        }
    }

    public class User
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}