using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Doctor : INotifyPropertyChanged
{
    private string name;
    private string lastName;
    private string middleName;
    private string specialisation;
    private string password;
    private string passwordConfirm;

    public int Id { get; set; }

    public string Name
    {
        get => name;
        set { name = value; OnPropertyChanged(); }
    }

    public string LastName
    {
        get => lastName;
        set { lastName = value; OnPropertyChanged(); }
    }

    public string MiddleName
    {
        get => middleName;
        set { middleName = value; OnPropertyChanged(); }
    }

    public string Specialisation
    {
        get => specialisation;
        set { specialisation = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => password;
        set { password = value; OnPropertyChanged(); }
    }

    public string PasswordConfirm
    {
        get => passwordConfirm;
        set { passwordConfirm = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}