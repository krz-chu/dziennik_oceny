using System.Globalization;
using System.Text.Json.Serialization;

namespace dziennik_oceny;

public sealed class GradeItem
{
    public string Subject { get; set; } = string.Empty;
    public double Value { get; set; }
    public int Weight { get; set; } = 1;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [JsonIgnore]
    public string ValueFormatted => $"Ocena: {FormatValue(Value)}";

    [JsonIgnore]
    public string WeightFormatted => $"Waga: {Weight}";

    public static string FormatValue(double value)
    {
        var whole = Math.Floor(value);
        var fraction = value - whole;
        if (Math.Abs(fraction - 0.25) < 0.001)
        {
            return $"+{whole.ToString("0", CultureInfo.CurrentCulture)}";
        }

        if (Math.Abs(fraction - 0.75) < 0.001)
        {
            return $"-{(whole + 1).ToString("0", CultureInfo.CurrentCulture)}";
        }

        return value.ToString("0.##", CultureInfo.CurrentCulture);
    }
    [JsonIgnore]
    public string HistoryTitle => $"{FormatValue(Value)} · {Title}";

    [JsonIgnore]
    public string HistoryDetails => WeightFormatted + (string.IsNullOrWhiteSpace(Description) ? string.Empty : $" · {Description}");
}
