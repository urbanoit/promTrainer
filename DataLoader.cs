using ClosedXML.Excel;
using System.Diagnostics;
using System.Globalization;

namespace PromTrainer
{
    public class PersonReader
    {
        public List<Person> Load(string excelPath)
        {
            if (string.IsNullOrWhiteSpace(excelPath))
                throw new ArgumentException("Data-Pfad darf nicht leer sein.", nameof(excelPath));
            if (!Directory.Exists(excelPath))
                throw new DirectoryNotFoundException($"Data-Pfad {excelPath} nicht gefunden!");

            Trace.WriteLine($"Data-Path: {excelPath.Normalize()}");

            var files = new DirectoryInfo(excelPath).GetFiles().Where(f => f.Extension == ".xlsx").ToList();
            Trace.WriteLine("Data files found: " + files.Count);
            files.ForEach(f => Trace.WriteLine($"File: {f.FullName}"));

            var allPersons = new List<Person>();

            foreach (var dataFile in files)
            {
                var filePersons = new List<Person>();

                // temp. use, no changes etc...
                using var stream = new FileStream(
                    dataFile.FullName,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read);

                using var wb = new XLWorkbook(stream);
                {
                    // Blattnamen aus deiner Datei:
                    var ws = wb.Worksheet("Prominente");
                    if (ws == null)
                        throw new InvalidOperationException("Arbeitsblatt 'Prominente' wurde nicht gefunden.");

                    // Kopfzeile lokalisieren
                    var header = ws.FirstRowUsed();
                    var firstDataRow = header.RowBelow();

                    // Spalten-Index anhand Überschriften ermitteln (robust gegenüber Spaltenreihenfolge)
                    int colId = FindColumn(ws, header, "ID");
                    int colGeschlecht = FindColumn(ws, header, "Geschlecht");
                    int colName = FindColumn(ws, header, "Name");
                    int colBirthday = FindColumn(ws, header, "Birthday");
                    int colNationalitaet = FindColumn(ws, header, "Nationalität");
                    int promType = FindColumn(ws, header, "Type");

                    // Alle gefüllten Datenzeilen iterieren
                    foreach (var row in ws.RangeUsed().RowsUsed().Skip(1)) // Skip Header
                    {
                        // Leere Zeilen defensiv überspringen
                        if (row.Cell(colId).IsEmpty() && row.Cell(colName).IsEmpty())
                            continue;

                        var p = new Person
                        {
                            Id = TryGetInt(row.Cell(colId).GetValue<string>()),
                            Sex = row.Cell(colGeschlecht).GetValue<string>()?.Trim(),
                            Name = row.Cell(colName).GetValue<string>()?.Trim(),
                            Birthday = TryGetDate(row.Cell(colBirthday)),
                            Nationality = row.Cell(colNationalitaet).GetValue<string>()?.Trim(),
                            PromClass = (PromClass)row.Cell(promType).GetValue<int>()
                        };

                        filePersons.Add(p);
                        //Trace.WriteLine($"P: {p.Name}'s nat.: '{p.Nationality}'");

                    }// new persons
                }

                allPersons.InsertRange(allPersons.Count, filePersons);

                Trace.WriteLine($"\nAdd from {dataFile.Name} {filePersons.Count} persons to global list.");

            }// single file

            return allPersons;
        }

        public string Validate(List<Person> persons)
        {
            int n = persons.Count;
            var uniqueIds = persons.Select(p => p.Id).Distinct().Count();
            if (n != uniqueIds)
                return $"Unique-Id error: n is {n}, unique Ids is {uniqueIds}";

            foreach (var p in persons)
            {
                if (string.IsNullOrEmpty(p.Name) || p.Name.Length < 4)
                    return $"Person's name invalid: {p}";

                if (string.IsNullOrEmpty(p.Sex) || p.Sex.Length < 4)
                    return $"Person's sex invalid: {p}";

                if (p.Sex != "male" && p.Sex != "female")
                    return $"Person's sex invalid: {p}";

                if (string.IsNullOrEmpty(p.Nationality) || p.Nationality.Length < 4)
                    return $"Person's nationalität invalid: {p}";

                double age = (DateTime.Now - p.Birthday).Value.Days / 356d;
                if (age > 10000 || age < 5)
                    return $"Person's age invalid: {p}";
                p.Age = (int)age;

                p.MakeGerman();
            }

            return string.Empty;
        }

        // Hilfsfunktion: Spalte anhand Header-Text finden
        private int FindColumn(IXLWorksheet ws, IXLRow headerRow, string expectedHeader)
        {
            foreach (var cell in headerRow.Cells())
            {
                var text = cell.GetValue<string>().Trim();
                if (string.Equals(text, expectedHeader, StringComparison.OrdinalIgnoreCase))
                    return cell.Address.ColumnNumber;
            }
            throw new InvalidOperationException($"Spalte '{expectedHeader}' wurde nicht gefunden.");
        }

        // Hilfsfunktion: Int konvertieren (leer -> 0)
        private int TryGetInt(string s)
        {
            if (int.TryParse(s?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
                return v;
            return 0;
        }

        // Hilfsfunktion: Datum robust lesen (Excel-Serienzahl, ISO-String, lokales Datum)
        private DateTime? TryGetDate(IXLCell cell)
        {
            // 1) Falls Zelle vom Typ DateTime formatiert ist
            if (cell.DataType == XLDataType.DateTime)
            {
                return cell.GetDateTime();
            }

            // 2) Serienzahl (Excel speichert häufig als Zahl)
            if (cell.DataType == XLDataType.Number)
            {
                // ClosedXML konvertiert Number->DateTime mit GetDateTime(), wenn Zelle als Datum formatiert ist.
                // Falls nicht, versuchen wir explicit:
                try
                {
                    return cell.GetDateTime(); // wir lassen ClosedXML die Arbeit machen
                }
                catch
                {
                    // Fallback: selbst rechnen (vorsichtig – meist unnötig)
                    // Excel-Nullpunkt: 1899-12-30 (Windows), aber Unterschiede je nach 1900/1904 System.
                    // Wir vertrauen hier GetDateTime(); bei Fehler geben wir null zurück.
                    return null;
                }
            }

            // 3) String-Parsing (ISO, D/M/Y, etc.)
            var raw = cell.GetValue<string>()?.Trim();
            if (string.IsNullOrEmpty(raw))
                return null;

            // Versuche ISO und landestypische Formate
            var styles = DateTimeStyles.AssumeLocal;
            if (DateTime.TryParse(raw, CultureInfo.GetCultureInfo("de-DE"), styles, out var dtDe))
                return dtDe;
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, styles, out var dtInv))
                return dtInv;

            return null; // konnte nicht geparst werden
        }
    }
}