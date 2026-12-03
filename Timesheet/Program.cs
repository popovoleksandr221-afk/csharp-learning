using System.Globalization;
using System.Text;
using Timesheet;


var inv = CultureInfo.InvariantCulture;

string[] lines =
{
    "  2026-12-01 ; Novak ; 8,5 ; backend  ",
    "2026-12-01;Svoboda;7;qa",
    "02.12.2026;Novak;6,25;backend",
    "2026-12-02;   ;4;qa",
    "2026-12-02;Svoboda;abc;qa",
    "2026-12-03;Dvorak;12;devops",
    "2026-12-03;nOVAK;0,5;BACKEND",
    "",
    "2026-12-04;Dvorak;0;devops",
    "2026-12-04;Dvorak;12,25;devops",
    "2026-12-04;Svoboda;5",
    "2026-12-05;Svoboda;3,75;qa",
};



static string NormalizeName(string raw)
{
    if(string.IsNullOrWhiteSpace(raw)) return "";
    string res  = raw.Trim();
    string firstPart =char.ToUpperInvariant(res[0]).ToString();
    string secondPart = res.Substring(1).ToLowerInvariant();
    return firstPart+secondPart;
}

static bool TryParseEntry(string line, out TimeEntry? entry, out string error)
{
    var cz  = CultureInfo.GetCultureInfo("cs-CZ");
    string[] parts = line.Split(';', StringSplitOptions.TrimEntries);
    if (parts.Length != 4)
    {
        entry = null;
        error = $"expected 4 fields, got {parts.Length}";
        return false;
    }
    if(!DateTime.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, 
           DateTimeStyles.None, out DateTime date)){
        entry = null;
        error = $"bad date '{parts[0]}'";
        return false;
    }
    if (string.IsNullOrEmpty(NormalizeName(parts[1])))
    {
        entry = null;
        error = $"Empty name";
        return false;
    }

    if (!decimal.TryParse(parts[2], NumberStyles.Number,
            cz, out decimal hours))
    {
        entry = null;
        error = $"bad hours '{parts[2]}'";
        return false;
    }
    if(hours <= 0 || hours > 12)
    {
        error = $"ours out of range '{hours}' ";
        entry = null;
        return false;
    }
    string project = parts[3].ToLowerInvariant();
    entry = new TimeEntry
    {
        Date =  date,
        Name =  NormalizeName(parts[1]),
        Hours = hours,
        Project = project
    };
    error="";
    return true;
}

static string BuildReport(List<TimeEntry> entries, List<string> errors)
{
    Dictionary<string, decimal> totals = new Dictionary<string, decimal>();
    var sb = new StringBuilder();
    foreach (var entry in entries)
    {
        if (!totals.ContainsKey(entry.Name))
        {
            totals[entry.Name] = 0;
        }
        totals[entry.Name] += entry.Hours;
    }
    var names = new List<string>(totals.Keys); names.Sort(StringComparer.Ordinal);
    sb.AppendLine("=== Timesheet report ===");
    sb.AppendLine($"Valid entries: {entries.Count}");
    sb.AppendLine($"Errors: {errors.Count}");
    sb.AppendLine("");
    sb.AppendLine("Hours by person:");
    decimal sum = 0;
    foreach (var name in names)
    {
        sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-8}{1,6:F2}", name, totals[name]));
        sum += totals[name];
    }
    sum = Math.Round(sum, 2);
    sb.AppendLine($"TOTAL {sum}");
    sb.AppendLine("");
    sb.AppendLine("Weekend work:");
    foreach (var entry in entries)
    {
        if (entry.Date.DayOfWeek == DayOfWeek.Saturday ||entry.Date.DayOfWeek == DayOfWeek.Sunday)
        {
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "{0:yyyy-MM-dd} ({1}) {2} {3:F2} {4}",
                entry.Date, entry.Date.DayOfWeek,
                entry.Name, entry.Hours, entry.Project));
        }
    }
    sb.AppendLine("");
    sb.AppendLine("Errors:");
    foreach (var error in errors)
    {
        sb.AppendLine(error);
    }
    return sb.ToString();
}