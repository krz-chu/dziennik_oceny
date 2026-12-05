namespace dziennik_oceny;

/// <summary>Umożliwia dopisanie własnego przedmiotu do listy ocen.</summary>
public partial class dodaj_przedmiot : ContentPage
{
    public dodaj_przedmiot()
    {
        InitializeComponent();
        CvSubjects.ItemsSource = GradeStore.Subjects;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GradeStore.LoadAsync();
        CvSubjects.ItemsSource = null;
        CvSubjects.ItemsSource = GradeStore.Subjects;
    }

    private async void OnSaveSubjectClicked(object? sender, EventArgs e)
    {
        var subject = EntrySubject.Text?.Trim();
        if (string.IsNullOrWhiteSpace(subject))
        {
            await DisplayAlertAsync("Brak nazwy", "Wpisz nazwę przedmiotu.", "OK");
            return;
        }

        try
        {
            var added = await GradeStore.AddSubjectAsync(subject);
            if (!added)
            {
                await DisplayAlertAsync("Przedmiot już istnieje", "Taki przedmiot znajduje się już na liście.", "OK");
                return;
            }

            EntrySubject.Text = string.Empty;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            await DisplayAlertAsync("Błąd zapisu", $"Nie udało się zapisać przedmiotu: {exception.Message}", "OK");
        }
    }
}
