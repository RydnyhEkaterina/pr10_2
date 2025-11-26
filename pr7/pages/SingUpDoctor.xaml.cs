using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace pr7.pages
{
    public partial class SingUpDoctor : Page, INotifyPropertyChanged
    {
        private MainWindow mainWindow;

        private string _doctorId;
        public string DoctorId
        {
            get => _doctorId;
            set
            {
                _doctorId = value;
                OnPropertyChanged();
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ValidatePassword();
            }
        }

        private List<string> _passwordErrors = new List<string>();
        public List<string> PasswordErrors
        {
            get => _passwordErrors;
            set
            {
                _passwordErrors = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SingUpDoctor(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.DataContext = this;

            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();
        }

        private void ValidateAllFields()
        {
            LoginIdTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            ValidatePassword();
        }

        private void ValidatePassword()
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(Password))
            {
                errors.Add("Обязательное поле");
            }
            else if (Password.Length < 6)
            {
                errors.Add("Пароль должен содержать минимум 6 символов");
            }

            PasswordErrors = errors;
        }

        private void LoginPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            Password = ((PasswordBox)sender).Password;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();

            bool hasErrors = Validation.GetHasError(LoginIdTextBox) ||
                            (PasswordErrors != null && PasswordErrors.Any());

            if (hasErrors)
            {
                MessageBox.Show("Исправьте ошибки в форме");
                return;
            }

            if (!int.TryParse(DoctorId, out int inputId))
            {
                MessageBox.Show("Неверный формат ID");
                return;
            }

            Doctor foundDoctor = mainWindow.Doctors.FirstOrDefault(d => d.Id == inputId);

            if (foundDoctor == null)
            {
                MessageBox.Show("Пользователь с таким ID не найден");
                return;
            }

            if (foundDoctor.Password != Password)
            {
                MessageBox.Show("Неверный пароль");
                return;
            }

            MessageBox.Show($"Добро пожаловать, {foundDoctor.Name} {foundDoctor.LastName}!");

            var mainScreen = new MainScreen(mainWindow, foundDoctor);
            NavigationService.Navigate(mainScreen);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var signInPage = new SingInDoctor(mainWindow);
            NavigationService.Navigate(signInPage);
        }
    }
}