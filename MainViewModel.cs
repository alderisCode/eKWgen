using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

public class MainViewModel : INotifyPropertyChanged
{
    // Implementacja INotifyPropertyChanged do powiadamiania UI o zmianach właściwości
    public event PropertyChangedEventHandler PropertyChanged;
    
    // Metoda pomocnicza do wywoływania zdarzenia PropertyChanged
    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // Lista kodów sądów do wygenerowania numerów eKW
    public ObservableCollection<string> CourtCodes { get; } = new()
    {
        "OP1O", "OP1B", "OP1N", "OP1P", "OP1S", "OP1T", "OP1K"
    };

    // Wprowadzone cyfry środkowe (do 8 cyfr)
    private string _middleDigits;
    public string MiddleDigits
    {
        get => _middleDigits;
        set
        {
            _middleDigits = value;
            OnPropertyChanged();
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }
    }

    // Wygenerowane numery eKW
    private ObservableCollection<string> _results = new();
    public ObservableCollection<string> Results
    {
        get => _results;
        set { _results = value; OnPropertyChanged(); }
    }

    public ICommand GenerateCommand { get; }

    public MainViewModel()
    {
        GenerateCommand = new RelayCommand(
            execute: GenerateNumbers,
            canExecute: () => !string.IsNullOrWhiteSpace(MiddleDigits) &&
                              MiddleDigits.Length <= 8 &&
                              IsDigitsOnly(MiddleDigits));
    }

    // Metoda generująca numery eKW na podstawie wprowadzonych cyfr środkowych i kodów sądów
    private void GenerateNumbers()
    {
        Results.Clear();
        string paddedId = MiddleDigits.PadLeft(8, '0');

        foreach (var court in CourtCodes)
        {
            try
            {
                int checkDigit = KwCalculator.CalculateCheckDigit(court, paddedId);
                Results.Add($"{court}/{paddedId}/{checkDigit}");
            }
            catch (Exception ex)
            {
                Results.Add($"Błąd dla {court}: {ex.Message}");
            }
        }
    }

    // Pomocnicza metoda do sprawdzania, czy wprowadzony ciąg zawiera tylko cyfry
    private static bool IsDigitsOnly(string str)
    {
        foreach (char c in str)
            if (c < '0' || c > '9') return false;
        return true;
    }
}