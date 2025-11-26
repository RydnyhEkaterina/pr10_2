using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace pr7.pages
{
    public partial class CreatePatient : Page, INotifyPropertyChanged
    {
        private MainWindow mainWindow;
        private Doctor currentDoctor;

        private Patient _currentPatient;
        public Patient CurrentPatient
        {
            get => _currentPatient;
            set
            {
                _currentPatient = value;
                OnPropertyChanged();
            }
        }

        private readonly Random _random = new Random();

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public CreatePatient(MainWindow mainWindow, Doctor doctor)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.currentDoctor = doctor;

            int newId;
            do
            {
                newId = _random.Next(1000000, 9999999);
            }
            while (mainWindow.Patients.Any(p => p.Id == newId));

            this.CurrentPatient = new Patient { Id = newId };
            this.DataContext = this;

            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();
        }

        private void ValidateAllFields()
        {
            nameTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            lastNameTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            middleNameTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            birthdayTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            phoneTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            diagnosisTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            recommendationsTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private void SavePatientButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();

            bool hasErrors = Validation.GetHasError(nameTextBox) ||
                            Validation.GetHasError(lastNameTextBox) ||
                            Validation.GetHasError(middleNameTextBox) ||
                            Validation.GetHasError(birthdayTextBox) ||
                            Validation.GetHasError(phoneTextBox) ||
                            Validation.GetHasError(diagnosisTextBox) ||
                            Validation.GetHasError(recommendationsTextBox);

            if (hasErrors)
            {
                MessageBox.Show("Исправьте ошибки в форме");
                return;
            }

            CurrentPatient.AddCurrentAppointmentToHistory(currentDoctor.Id);

            try
            {
                mainWindow.SavePatient(CurrentPatient);
                MessageBox.Show($"Пациент {CurrentPatient.LastName} {CurrentPatient.Name} успешно создан!");
                NavigationService.Navigate(new MainScreen(mainWindow, currentDoctor));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении пациента:\n{ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainScreen(mainWindow, currentDoctor));
        }
    }
}