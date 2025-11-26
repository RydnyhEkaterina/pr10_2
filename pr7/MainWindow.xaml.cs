using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using pr7.pages;

namespace pr7
{
    public partial class MainWindow : Window
    {
        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public List<Patient> Patients { get; set; } = new List<Patient>();

        public MainWindow()
        {
            InitializeComponent();
            DoctorFrame.Navigate(new SingUpDoctor(this));
            LoadData();
        }

        public void LoadData()
        {
            Doctors = LoadAllDoctors();
            Patients = LoadAllPatients();
        }

        public List<Doctor> LoadAllDoctors()
        {
            var doctors = new List<Doctor>();
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "D_*.json");
                foreach (var file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var doctor = JsonSerializer.Deserialize<Doctor>(json);
                        if (doctor != null)
                        {
                            doctors.Add(doctor);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка загрузки файла {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при поиске файлов докторов: {ex.Message}");
            }
            return doctors;
        }

        public List<Patient> LoadAllPatients()
        {
            var patients = new List<Patient>();
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "P_*.json");
                foreach (var file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var patient = JsonSerializer.Deserialize<Patient>(json);
                        if (patient != null)
                        {
                            patients.Add(patient);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка загрузки файла {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при поиске файлов пациентов: {ex.Message}");
            }
            return patients;
        }

        public void SavePatient(Patient patient)
        {
            string fileName = $"P_{patient.Id:D7}.json";
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(patient, options);
            File.WriteAllText(fileName, json);
            LoadData();
        }

        public Patient FindPatientById(int id)
        {
            string fileName = $"P_{id:D7}.json";
            if (File.Exists(fileName))
            {
                try
                {
                    string json = File.ReadAllText(fileName);
                    return JsonSerializer.Deserialize<Patient>(json);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пациента {id}: {ex.Message}");
                }
            }
            return null;
        }

        public int GetNextPatientId()
        {
            var patients = LoadAllPatients();
            if (patients.Count == 0) return 1000000;
            return patients.Max(p => p.Id) + 1;
        }

        private void ToggleThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }
    }
}