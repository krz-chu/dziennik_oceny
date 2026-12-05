using System.Collections.ObjectModel;
using System.Text.Json;

namespace dziennik_oceny;

//Przechowuje oceny w pamięci i w pliku oceny.JSON katalogu danych aplikacji
public static class GradeStore
{
    private static readonly SemaphoreSlim FileLock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };
    private static bool _isLoaded;

    private static string FilePath => Path.Combine(FileSystem.AppDataDirectory, "oceny.JSON");

    public static ObservableCollection<string> Subjects { get; } = new()
    {
        "Matematyka",
        "Język Polski",
        "J. Angielski",
        "Informatyka"
    };

    public static ObservableCollection<GradeItem> Grades { get; } = new()
    {
        //Przykładowe oceny, aby aplikacja nie była pusta przy pierwszym uruchomieniu
        new GradeItem { Subject = "Matematyka", Value = 2.0, Weight = 3, Title = "Ocena początkowa", Description = "Przykładowa ocena" },
        new GradeItem { Subject = "Język Polski", Value = 4.0, Weight = 2, Title = "Ocena początkowa", Description = "Przykładowa ocena" },
        new GradeItem { Subject = "Informatyka", Value = 5.0, Weight = 3, Title = "Ocena początkowa", Description = "Przykładowa ocena" }
    };

    //Wczytuje oceny z pliku raz na uruchomienie aplikacji
    public static async Task LoadAsync()
    {
        await FileLock.WaitAsync();
        try
        {
            if (_isLoaded)
            {
                return;
            }

            if (File.Exists(FilePath))
            {
                using var document = JsonDocument.Parse(await File.ReadAllTextAsync(FilePath));
                List<GradeItem> loadedGrades;
                List<string> loadedSubjects;

                if (document.RootElement.ValueKind == JsonValueKind.Array)
                {
                    loadedGrades = JsonSerializer.Deserialize<List<GradeItem>>(document.RootElement.GetRawText(), JsonOptions) ?? [];
                    loadedSubjects = [];
                }
                else
                {
                    var data = JsonSerializer.Deserialize<GradeData>(document.RootElement.GetRawText(), JsonOptions) ?? new GradeData();
                    loadedGrades = data.Grades ?? [];
                    loadedSubjects = data.Subjects ?? [];
                }

                Grades.Clear();
                foreach (var grade in loadedGrades)
                {
                    Grades.Add(grade);
                }

                var allSubjects = Subjects
                    .Concat(loadedSubjects)
                    .Concat(loadedGrades.Select(grade => grade.Subject))
                    .Where(subject => !string.IsNullOrWhiteSpace(subject))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                Subjects.Clear();
                foreach (var subject in allSubjects)
                {
                    Subjects.Add(subject);
                }
            }

            _isLoaded = true;
        }
        finally
        {
            FileLock.Release();
        }
    }

    //Zapisuje aktualną listę ocen do pliku JSON
    public static async Task SaveAsync()
    {
        await FileLock.WaitAsync();
        try
        {
            Directory.CreateDirectory(FileSystem.AppDataDirectory);
            var temporaryPath = FilePath + ".tmp";
            var data = new GradeData
            {
                Grades = Grades.ToList(),
                Subjects = Subjects.ToList()
            };
            var json = JsonSerializer.Serialize(data, JsonOptions);
            await File.WriteAllTextAsync(temporaryPath, json);
            File.Move(temporaryPath, FilePath, overwrite: true);
        }
        finally
        {
            FileLock.Release();
        }
    }

    //Dodaje nowy przedmiot i zapisuje zaktualizowaną listę do pliku
    public static async Task<bool> AddSubjectAsync(string subject)
    {
        var normalizedSubject = subject.Trim();
        if (string.IsNullOrWhiteSpace(normalizedSubject))
        {
            throw new ArgumentException("Nazwa przedmiotu nie może być pusta.", nameof(subject));
        }

        if (Subjects.Contains(normalizedSubject, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        Subjects.Add(normalizedSubject);
        try
        {
            await SaveAsync();
            return true;
        }
        catch
        {
            Subjects.Remove(normalizedSubject);
            throw;
        }
    }

    private sealed class GradeData
    {
        public List<GradeItem> Grades { get; set; } = [];
        public List<string> Subjects { get; set; } = [];
    }
}
