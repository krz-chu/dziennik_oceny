using System.Globalization;
using System.Linq;

namespace dziennik_oceny
{
    //Strona główna z podsumowaniem średnich i ocenami pogrupowanymi według przedmiotu
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                await GradeStore.LoadAsync();
                RefreshPage();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                await DisplayAlertAsync("Błąd odczytu", $"Nie udało się wczytać ocen: {exception.Message}", "OK");
                RefreshPage();
            }
        }
        private async void OnAddGradePageClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(dodaj_ocene));
        }

        private async void OnHistoryPageClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(historia_ocen));
        }

        //Odświeża grupy ocen, średnie oraz kolor kafla zależnie od wyników
        private void RefreshPage()
        {
            var grades = GradeStore.Grades;
            var subjectSummaries = grades
                .GroupBy(grade => grade.Subject)
                .Select(group => new SubjectSummary(group.Key, group.ToList()))
                .ToList();
            CvSubjects.ItemsSource = subjectSummaries;

            var countedGrades = grades.Where(grade => grade.Weight > 0).ToList();
            var unweightedAverage = countedGrades.Count == 0 ? 0 : countedGrades.Average(grade => grade.Value);
            var totalWeight = countedGrades.Sum(grade => grade.Weight);
            var weightedAverage = totalWeight == 0
                ? 0
                : countedGrades.Sum(grade => grade.Value * grade.Weight) / totalWeight;

            LblAverage.Text = unweightedAverage.ToString("F2", CultureInfo.CurrentCulture);
            LblWeightedAverage.Text = weightedAverage.ToString("F2", CultureInfo.CurrentCulture);
            AverageBorder.BackgroundColor = countedGrades.Count == 0
                ? Color.FromArgb("#1F2937")
                : weightedAverage < 1.75 && unweightedAverage < 1.75
                    ? Color.FromArgb("#7F1D1D")
                    : weightedAverage < 1.75 || unweightedAverage < 1.75
                        ? Color.FromArgb("#713F12")
                        : Color.FromArgb("#1F2937");
        }

        //Otwiera szczegóły przedmiotu wybranego przez użytkownika
        private async void OnSubjectTapped(object? sender, TappedEventArgs e)
        {
            if (sender is Border { BindingContext: SubjectSummary summary })
            {
                await Shell.Current.GoToAsync($"{nameof(opis_przedmiotu_MainPage)}?subject={Uri.EscapeDataString(summary.Subject)}");
            }
        }


    }

    //Przygotowuje tekst wiersza przedmiotu oraz stan ostrzeżenia na podstawie ocen
    public sealed class SubjectSummary
    {
        //Tworzy podsumowanie przedmiotu; oceny z wagą zero pomija w średniej
        public SubjectSummary(string subject, IReadOnlyCollection<GradeItem> grades)
        {
            Subject = subject;
            Grades = grades;
            SummaryText = $"{subject} {string.Join(", ", grades.Select(grade => GradeItem.FormatValue(grade.Value)))}";
            var countedGrades = grades.Where(grade => grade.Weight > 0).ToList();
            var totalWeight = countedGrades.Sum(grade => grade.Weight);
            var average = totalWeight == 0 ? 0 : countedGrades.Sum(grade => grade.Value * grade.Weight) / totalWeight;
            IsThreatened = countedGrades.Count > 0 && average < 1.75;
            RowColor = IsThreatened ? Color.FromArgb("#7F1D1D") : Color.FromArgb("#1F2937");
        }

        public string Subject { get; }
        public IReadOnlyCollection<GradeItem> Grades { get; }
        public string SummaryText { get; }
        public bool IsThreatened { get; }
        public Color RowColor { get; }
    }
}
