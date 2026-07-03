using System;
using System.Windows;
using System.Windows.Controls;
using testApp.Models;

namespace testApp
{
    public partial class RegisterWindow : Window
    {
        private DatabaseHelper dbHelper;

        public RegisterWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }

            if (password != confirmPassword)
            {
                ErrorText.Text = "Пароли не совпадают";
                return;
            }

            if (RoleBox.SelectedItem == null)
            {
                ErrorText.Text = "Выберите роль";
                return;
            }

            ComboBoxItem selected = (ComboBoxItem)RoleBox.SelectedItem;
            string role = selected.Tag.ToString();

            if (dbHelper.RegisterUser(login, password, role))
            {
                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoginWindow loginWin = new LoginWindow();
                loginWin.Show();
                this.Close();
            }
            else
            {
                ErrorText.Text = "Ошибка: такой логин уже существует";
            }
        }
    }
}