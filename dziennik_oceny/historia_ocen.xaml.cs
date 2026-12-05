namespace dziennik_oceny;

//Pokazuje historię ocen i umożliwia usuwanie wybranych wpisów
public partial class historia_ocen : ContentPage
{
    public historia_ocen()
    {
        InitializeComponent();
        CvHistory.ItemsSource = GradeStore.Grades;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CvHistory.ItemsSource = null;
        CvHistory.ItemsSource = GradeStore.Grades;
    }

    //Pyta o potwierdzenie, a następnie usuwa wskazaną ocenę
    private async void OnDeleteGradeClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: GradeItem grade })
        {
            return;
        }

        var confirmed = await DisplayAlertAsync("Usuń ocenę", $"Usunąć ocenę {GradeItem.FormatValue(grade.Value)} z przedmiotu {grade.Subject}?", "Usuń", "Anuluj");
        if (confirmed)
        {
            var index = GradeStore.Grades.IndexOf(grade);
            GradeStore.Grades.Remove(grade);
            try
            {
                await GradeStore.SaveAsync();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                GradeStore.Grades.Insert(index, grade);
                await DisplayAlertAsync("Błąd zapisu", $"Nie udało się zapisać zmian: {exception.Message}", "OK");
            }
        }
    }
}
