// Patient.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr7
{
    public class AppointmentStory
    {
        public string Date { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; }
        public string Recommendations { get; set; }
    }

    public class Patient : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _lastName;
        private string _middleName;
        private string _birthday;
        private string _phoneNumber;
        private List<AppointmentStory> _appointmentStories;

        public string CurrentDiagnosis { get; set; }
        public string CurrentRecommendations { get; set; }

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }
        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(); }
        }
        public string Birthday
        {
            get => _birthday;
            set { _birthday = value; OnPropertyChanged(); }
        }
        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(); }
        }
        public List<AppointmentStory> AppointmentStories
        {
            get => _appointmentStories;
            set { _appointmentStories = value; OnPropertyChanged(); }
        }


        public Patient()
        {
            AppointmentStories = new List<AppointmentStory>();
        }

        public Patient CreateCopy()
        {
            var copy = new Patient
            {
                Id = this.Id,
                Name = this.Name,
                LastName = this.LastName,
                MiddleName = this.MiddleName,
                Birthday = this.Birthday,
                PhoneNumber = this.PhoneNumber,
                CurrentDiagnosis = this.CurrentDiagnosis,
                CurrentRecommendations = this.CurrentRecommendations
            };
            copy.AppointmentStories = this.AppointmentStories?.Select(a => new AppointmentStory
            {
                Date = a.Date,
                DoctorId = a.DoctorId,
                Diagnosis = a.Diagnosis,
                Recommendations = a.Recommendations
            }).ToList() ?? new List<AppointmentStory>();

            return copy;
        }
        public string FormattedBirthday
        {
            get
            {
                if (DateTime.TryParse(Birthday, out DateTime date))
                {
                    return date.ToString("dd.MM.yyyy");
                }
                return Birthday;
            }
        }

        public string FormattedPhoneNumber
        {
            get
            {
                if (string.IsNullOrWhiteSpace(PhoneNumber)) return string.Empty;

                string digits = new string(PhoneNumber.Where(char.IsDigit).ToArray());

                if (digits.Length == 11 && digits.StartsWith("8"))
                    return $"8 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)} {digits.Substring(7, 2)} {digits.Substring(9, 2)}";

                return PhoneNumber;
            }
        }

        public void AddCurrentAppointmentToHistory(int doctorId)
        {
            if (!string.IsNullOrWhiteSpace(CurrentDiagnosis) || !string.IsNullOrWhiteSpace(CurrentRecommendations))
            {
                var newAppointment = new AppointmentStory
                {
                    Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                    DoctorId = doctorId,
                    Diagnosis = CurrentDiagnosis,
                    Recommendations = CurrentRecommendations
                };
                AppointmentStories.Add(newAppointment);

                CurrentDiagnosis = "";
                CurrentRecommendations = "";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}