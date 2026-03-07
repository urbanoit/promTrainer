using System.Diagnostics;
using System.Globalization;

public static class Levenshtein
{
    /// <summary>
    /// Prüft, ob die Ähnlichkeit zwischen <paramref name="eingabe"/> und <paramref name="ausgabe"/>
    /// höchstens der angegebenen Toleranz entspricht (z. B. toleranz = 0.8 = max. 80%).
    /// Rückgabewert: true, wenn similarity <= toleranz.
    /// </summary>
    /// <param name="eingabe">Die Eingabezeichenfolge.</param>
    /// <param name="ausgabe">Die Ausgabezeichenfolge.</param>
    /// <param name="toleranz">Maximale erlaubte Ähnlichkeit in [0,1].</param>
    /// <param name="ignoreCase">Case-insensitive vergleichen (Default: true).</param>
    /// <param name="culture">Kultur für Case-Konvertierung (Default: InvariantCulture).</param>
    public static bool IsSimilarityAtMost(
        this string eingabe,
        string ausgabe,
        double toleranz,
        bool ignoreCase = true,
        CultureInfo? culture = null)
    {
        if (eingabe is null) throw new ArgumentNullException(nameof(eingabe));
        if (ausgabe is null) throw new ArgumentNullException(nameof(ausgabe));
        if (double.IsNaN(toleranz) || toleranz < 0.0 || toleranz > 1.0)
            throw new ArgumentOutOfRangeException(nameof(toleranz), "toleranz muss in [0,1] liegen.");

        culture ??= CultureInfo.InvariantCulture;

        string a = ignoreCase ? eingabe.ToLower(culture) : eingabe;
        string b = ignoreCase ? ausgabe.ToLower(culture) : ausgabe;

        if (a.Length == 0 && b.Length == 0) return 0.0 <= toleranz;   // similarity = 1, aber Bedingung ist ≤ toleranz
        if (a.Length == 0 || b.Length == 0)
        {
            // Distanz = maxLen → similarity = 0
            double simEmpty = 0.0;
            return simEmpty <= toleranz;
        }

        int dist = LevenshteinDistance(a, b);
        int maxLen = Math.Max(a.Length, b.Length);
        double similarity = 1.0 - (double)dist / maxLen;

        Trace.WriteLine($"Similarity: {similarity:N2}");

        return similarity >= toleranz;
    }

    /// <summary>
    /// Liefert die Levenshtein-Distanz (Edit-Distanz) zwischen zwei Strings.
    /// Speicheroptimiert O(min(n,m)).
    /// </summary>
    private static int LevenshteinDistance(string a, string b)
    {
        // Garantiert: a und b nicht null
        if (a == b) return 0;
        if (a.Length == 0) return b.Length;
        if (b.Length == 0) return a.Length;

        // Sicherstellen, dass 'a' die kürzere Zeichenfolge ist
        if (a.Length > b.Length)
            (a, b) = (b, a);

        int n = a.Length;
        int m = b.Length;

        int[] prev = new int[n + 1];
        int[] curr = new int[n + 1];

        for (int i = 0; i <= n; i++)
            prev[i] = i;

        for (int j = 1; j <= m; j++)
        {
            curr[0] = j;
            char bj = b[j - 1];

            for (int i = 1; i <= n; i++)
            {
                int cost = (a[i - 1] == bj) ? 0 : 1;
                curr[i] = Math.Min(
                    Math.Min(
                        curr[i - 1] + 1,      // Einfügen
                        prev[i] + 1),         // Löschen
                    prev[i - 1] + cost);     // Ersetzen/Match
            }

            // Tauschen der Zeilen
            (prev, curr) = (curr, prev);
        }

        return prev[n];
    }
}