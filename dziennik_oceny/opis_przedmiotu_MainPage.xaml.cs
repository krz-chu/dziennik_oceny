using System.Globalization;
using System.Linq;

namespace dziennik_oceny;

//Wyświetla szczegółowe oceny i średnie dla przedmiotu przekazanego w nawigacji
public partial class opis_przedmiotu_MainPage : ContentPage, IQueryAttributable
{
    private string _subject = string.Empty;

    public opis_przedmiotu_MainPage()
    {
        InitializeComponent();
    }

    //Odczytuje nazwę przedmiotu przekazaną przez trasę Shell
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _subject = query.TryGetValue("subject", out var subject)
            ? subject?.ToString() ?? string.Empty
            : string.Empty;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSubject();
    }

    //Ładuje oceny przedmiotu i oblicza średnie, pomijając oceny z wagą zero
    private void RefreshSubject()
    {
        LblSubject.Text = _subject;
        Title = _subject;

        var grades = GradeStore.Grades
            .Where(grade => string.Equals(grade.Subject, _subject, StringComparison.Ordinal))
            .ToList();
        CvSubjectGrades.ItemsSource = grades;

        var countedGrades = grades.Where(grade => grade.Weight > 0).ToList();
        var average = countedGrades.Count == 0 ? 0 : countedGrades.Average(grade => grade.Value);
        var totalWeight = countedGrades.Sum(grade => grade.Weight);
        var weightedAverage = totalWeight == 0
            ? 0
            : countedGrades.Sum(grade => grade.Value * grade.Weight) / totalWeight;

        LblAverage.Text = average.ToString("F2", CultureInfo.CurrentCulture);
        LblWeightedAverage.Text = weightedAverage.ToString("F2", CultureInfo.CurrentCulture);
    }
}
