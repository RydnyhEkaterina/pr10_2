using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace pr7.pages
{
    public partial class Reception : Page, INotifyPropertyChanged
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
                OnPropertyChanged(nameof(PatientAge));
                OnPropertyChanged(nameof(PatientStatus));
                OnPropertyChanged(nameof(DaysSinceLastAppointment));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Reception(MainWindow mainWindow, Doctor doctor, Patient patient)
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
            diagnosisTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            recommendationsTextBox?.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private void SaveReceptionButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateAllFields();

            bool hasErrors = Validation.GetHasError(diagnosisTextBox) ||
                            Validation.GetHasError(recommendationsTextBox);

            if (hasErrors)
            {
                MessageBox.Show("Заполните диагноз и рекомендации для приема");
                return;
            }

            CurrentPatient.AddCurrentAppointmentToHistory(currentDoctor.Id);
            try
            {
                mainWindow.SavePatient(CurrentPatient);
                MessageBox.Show("Прием сохранен");

                OnPropertyChanged(nameof(DaysSinceLastAppointment));
                HistoryListView.ItemsSource = null;
                HistoryListView.ItemsSource = CurrentPatient.AppointmentStories;

                ClearCurrentFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void ClearCurrentFields()
        {
            CurrentPatient.CurrentDiagnosis = string.Empty;
            CurrentPatient.CurrentRecommendations = string.Empty;

            diagnosisTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            recommendationsTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        public string DaysSinceLastAppointment
        {
            get
            {
                if (CurrentPatient?.AppointmentStories == null || CurrentPatient.AppointmentStories.Count == 0)
                    return "Первый прием в клинике";

                var lastAppointment = CurrentPatient.AppointmentStories
                    .Where(a => DateTime.TryParse(a.Date, out _))
                    .OrderByDescending(a => DateTime.Parse(a.Date))
                    .FirstOrDefault();

                if (lastAppointment != null && DateTime.TryParse(lastAppointment.Date, out DateTime lastDate))
                {
                    int days = (DateTime.Now - lastDate).Days;
                    return days == 0 ? "Сегодня" : $"{days} дней назад";
                }

                return "Первый прием в клинике";
            }
        }

        public string PatientAge
        {
            get
            {
                if (DateTime.TryParse(CurrentPatient.Birthday, out DateTime birthDate))
                {
                    int age = DateTime.Now.Year - birthDate.Year;
                    if (DateTime.Now < birthDate.AddYears(age)) age--;
                    return $"{age} лет";
                }
                return "Не указан";
            }
        }

        public string PatientStatus
        {
            get
            {
                if (DateTime.TryParse(CurrentPatient.Birthday, out DateTime birthDate))
                {
                    int age = DateTime.Now.Year - birthDate.Year;
                    if (DateTime.Now < birthDate.AddYears(age)) age--;
                    return age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";
                }
                return "Неизвестно";
            }
        }

        private void ChangePatientInfoButton_Click(object sender, RoutedEventArgs e)
        {
            var changePage = new ChangeInfoPatient(mainWindow, currentDoctor, CurrentPatient.CreateCopy());
            NavigationService.Navigate(changePage);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainScreen(mainWindow, currentDoctor));
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearCurrentFields();
        }
    }
}