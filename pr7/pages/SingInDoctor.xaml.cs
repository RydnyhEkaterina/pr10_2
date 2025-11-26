using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.IO;

namespace pr7.pages
{
    public partial class SingInDoctor : Page, INotifyPropertyChanged
    {
        private MainWindow mainWindow;
        private Doctor CurrentDoctor = new Doctor();
        private Random _random = new Random();

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                CurrentDoctor.Name = value;
                OnPropertyChanged();
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                CurrentDoctor.LastName = value;
                OnPropertyChanged();
            }
        }

        private string _middleName;
        public string MiddleName
        {
            get => _middleName;
            set
            {
                _middleName = value;
                CurrentDoctor.MiddleName = value;
                OnPropertyChanged();
            }
        }

        private string _specialisation;
        public string Specialisation
        {
            get => _specialisation;
            set
            {
                _specialisation = value;
                CurrentDoctor.Specialisation = value;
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
                CurrentDoctor.Password = value;
                OnPropertyChanged();
                ValidatePassword();
                ValidateConfirmPassword();
            }
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                CurrentDoctor.PasswordConfirm = value;
                OnPropertyChanged();
                ValidateConfirmPassword();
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

        private List<string> _confirmPasswordErrors = new List<string>();
        public List<string> ConfirmPasswordErrors
        {
            get => _confirmPasswordErrors;
            set
            {
                _confirmPasswordErrors = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SingInDoctor(MainWindow mainWindow)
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
            nameTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            lastNameTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            middleNameTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            specialisationTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private void ValidatePassword()
        {
            var errors = new List<string>();
            var minLengthRule = new pr7.ValidationRules.MinLengthRule();
            var minLengthResult = minLengthRule.Validate(Password, System.Globalization.CultureInfo.CurrentCulture);
            if (!minLengthResult.IsValid)
            {
                errors.Add(minLengthResult.ErrorContent.ToString());
            }

            PasswordErrors = errors;
        }

        private void ValidateConfirmPassword()
        {
            var errors = new List<string>();

            var passwordMatchRule = new pr7.ValidationRules.PasswordMatchRule
            {
                ComparePassword = Password
            };
            var matchResult = passwordMatchRule.Validate(ConfirmPassword, System.Globalization.CultureInfo.CurrentCulture);
            if (!matchResult.IsValid)
            {
                errors.Add(matchResult.ErrorContent.ToString());
            }

            ConfirmPasswordErrors = errors;
        }

        private void SaveDoctor(Doctor doctor)
        {
            string fileName = $"D_{doctor.Id:D5}.json";
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(doctor, options);
            File.WriteAllText(fileName, json);
        }

        private void RegPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            Password = ((PasswordBox)sender).Password;
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ConfirmPassword = ((PasswordBox)sender).Password;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();
            ValidatePassword();
            ValidateConfirmPassword();

            bool hasErrors = Validation.GetHasError(nameTextBox) ||
                            Validation.GetHasError(lastNameTextBox) ||
                            Validation.GetHasError(middleNameTextBox) ||
                            Validation.GetHasError(specialisationTextBox) ||
                            (PasswordErrors != null && PasswordErrors.Any()) ||
                            (ConfirmPasswordErrors != null && ConfirmPasswordErrors.Any());

            if (hasErrors)
            {
                MessageBox.Show("Исправьте ошибки в форме");
                return;
            }

            try
            {
                int newId;
                do
                {
                    newId = _random.Next(10000, 99999);
                }
                while (mainWindow.Doctors.Any(d => d.Id == newId));

                CurrentDoctor.Id = newId;
                SaveDoctor(CurrentDoctor);
                mainWindow.LoadData();

                MessageBox.Show($"Доктор {CurrentDoctor.LastName} {CurrentDoctor.Name} зарегистрирован! ID: {CurrentDoctor.Id}");

                var loginPage = new SingUpDoctor(mainWindow);
                NavigationService.Navigate(loginPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var loginPage = new SingUpDoctor(mainWindow);
            NavigationService.Navigate(loginPage);
        }
    }
}