namespace dziennik_oceny;

//Udostępnia formularz dodania oceny z wartościami plus/minus i wagą 0–5
public partial class dodaj_ocene : ContentPage
{
    private static readonly (string Label, double Value)[] GradeOptions =
    [
        ("1", 1), ("1+", 1.25),
        ("2-", 1.75), ("2", 2), ("2+", 2.25),
        ("3-", 2.75), ("3", 3), ("3+", 3.25),
        ("4-", 3.75), ("4", 4), ("4+", 4.25),
        ("5-", 4.75), ("5", 5), ("5+", 5.25),
        ("6-", 5.75), ("6", 6)
    ];

    public dodaj_ocene()
    {
        InitializeComponent();
        PickerValue.ItemsSource = GradeOptions.Select(option => option.Label).ToList();
        RefreshSubjects();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GradeStore.LoadAsync();
        RefreshSubjects();
    }

    private void RefreshSubjects()
    {
        var selectedSubject = PickerSubject.SelectedItem as string;
        PickerSubject.ItemsSource = GradeStore.Subjects.ToList();
        if (selectedSubject is not null && GradeStore.Subjects.Contains(selectedSubject))
        {
            PickerSubject.SelectedItem = selectedSubject;
        }
    }

    private async void OnAddSubjectClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(dodaj_przedmiot));
    }

    //Sprawdza formularz i zapisuje ocenę do wspólnego magazynu
    private async void OnSaveGradeClicked(object? sender, EventArgs e)
    {
        if (PickerSubject.SelectedItem is not string subject)
        {
            await DisplayAlertAsync("Brak przedmiotu", "Wybierz przedmiot.", "OK");
            return;
        }

        if (PickerValue.SelectedIndex < 0 || PickerValue.SelectedIndex >= GradeOptions.Length)
        {
            await DisplayAlertAsync("Brak oceny", "Wybierz ocenę z listy.", "OK");
            return;
        }

        if (PickerWeight.SelectedIndex < 0 || PickerWeight.SelectedIndex > 5)
        {
            await DisplayAlertAsync("Brak wagi", "Wybierz wagę od 0 do 5.", "OK");
            return;
        }

        var grade = new GradeItem
        {
            Subject = subject,
            Value = GradeOptions[PickerValue.SelectedIndex].Value,
            Weight = PickerWeight.SelectedIndex,
            Title = EntryTitle.Text?.Trim() ?? string.Empty,
            Description = EntryDescription.Text?.Trim() ?? string.Empty
        };

        GradeStore.Grades.Add(grade);
        try
        {
            await GradeStore.SaveAsync();
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            GradeStore.Grades.Remove(grade);
            await DisplayAlertAsync("Błąd zapisu", $"Nie udało się zapisać oceny: {exception.Message}", "OK");
        }
    }
}
