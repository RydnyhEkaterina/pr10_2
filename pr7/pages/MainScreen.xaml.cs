using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr7.pages
{
    /// <summary>
    /// Логика взаимодействия для MainScreen.xaml
    /// </summary>
    public partial class MainScreen : Page
    {
        private MainWindow mainWindow;
        private Doctor currentDoctor;
        private Patient selectedPatient;

        public List<Patient> Patients { get; set; }
        public Patient SelectedPatient
        {
            get => selectedPatient;
            set
            {
                selectedPatient = value;
            }
        }

        public MainScreen(MainWindow mainWindow, Doctor doctor)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.currentDoctor = doctor;
            DoctorNameTextBlock.Text = $"{doctor.LastName} {doctor.Name} {doctor.MiddleName}";
            Patients = mainWindow.Patients;
            this.DataContext = this;
        }

        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            var createPage = new CreatePatient(mainWindow, currentDoctor);
            NavigationService.Navigate(createPage);
        }

        private void StartReceptionButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента для начала приема.");
                return;
            }
            var receptionPage = new Reception(mainWindow, currentDoctor, SelectedPatient.CreateCopy());
            NavigationService.Navigate(receptionPage);
        }

        private void ChangeInfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента для изменения информации.");
                return;
            }
            var changePage = new ChangeInfoPatient(mainWindow, currentDoctor, SelectedPatient.CreateCopy());
            NavigationService.Navigate(changePage);
        }

    }
}
