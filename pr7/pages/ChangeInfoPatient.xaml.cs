using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace pr7.pages
{
    public partial class ChangeInfoPatient : Page, INotifyPropertyChanged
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ChangeInfoPatient(MainWindow mainWindow, Doctor doctor, Patient patient)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.currentDoctor = doctor;
            this.CurrentPatient = patient;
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
        }

        private void SavePatientButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();

            bool hasErrors = Validation.GetHasError(nameTextBox) ||
                            Validation.GetHasError(lastNameTextBox) ||
                            Validation.GetHasError(middleNameTextBox) ||
                            Validation.GetHasError(birthdayTextBox) ||
                            Validation.GetHasError(phoneTextBox);

            if (hasErrors)
            {
                MessageBox.Show("Исправьте ошибки в форме");
                return;
            }


            CurrentPatient.AddCurrentAppointmentToHistory(currentDoctor.Id);

            try
            {
                mainWindow.SavePatient(CurrentPatient);
                MessageBox.Show("Информация о пациенте сохранена");
                NavigationService.Navigate(new MainScreen(mainWindow, currentDoctor));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainScreen(mainWindow, currentDoctor));
        }
    }
}