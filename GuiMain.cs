using System.Diagnostics;
using Color = System.Drawing.Color;

namespace PromTrainer
{
    public partial class GuiMain : Form
    {
        private const bool Dbg = true; // mother of all settings

        private const double RequiredPercent = 82d;
        private static readonly FolderBrowserDialog _folderBrDia = new FolderBrowserDialog();
        private readonly Properties.Settings _settings; // C:\Users\urbanoit\AppData\Local\Promi-Trainer
        private readonly Color _colorBgGreen;
        private readonly Color _colorStatus;
        private List<Person> _allPersons;
        private Game _game;
        private int _jokers = 3;

        public GuiMain()
        {
            InitializeComponent();

            _settings = Properties.Settings.Default;
            _colorBgGreen = Color.Black;// ColorTranslator.FromHtml("#0C2F06");
            _colorStatus = Color.Black; // ColorTranslator.FromHtml("#011530");
            l_WerIstDas.BackColor = _colorBgGreen;
            l_BottomResult.BackColor = _colorBgGreen;
            l_GameStatus.ForeColor = _colorStatus;

            var dataFolder = _settings.DataFolder;

            if (!Directory.Exists(dataFolder))
            {
                MessageBox.Show($"Der Daten-Ordner '{dataFolder}' ist nicht vorhanden!\r\nDaten-Ordner jetzt bitte wählen.", "Ui, ein Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (_folderBrDia.ShowDialog() == DialogResult.OK)
                {
                    _settings.DataFolder = _folderBrDia.SelectedPath;
                    _settings.Save();

                    MessageBox.Show($"Daten-Ordner '{_settings.DataFolder}' gespeichert, jetzt bitte neu starten.", "Gut gemacht!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Environment.Exit(0); // -> close/restart
                }
                else
                {
                    MessageBox.Show($"Irgendwie haste was falsch gemacht!", "Ui, ein Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Environment.Exit(1); // -> close                 
                }
            }

            Text += $" • [{dataFolder}]";

            KeyPreview = true; // Wichtig!
            KeyDown += MainForm_KeyDown;

            // the big LOAD everything (TODO: make it DF
            LoadData();

            if (Dbg)
            {
                var all2Images = _allPersons.TrueForAll(img => img.Image1 != null && img.Image2 != null);
                Text += $" • |P| {_allPersons.Count} • 2IMG = {all2Images}";
            }
        }

        private void LoadData()
        {
            // reading the promis

            var personReader = new PersonReader();
            var persons = personReader.Load(_settings.DataFolder);
            Trace.WriteLine($"Loaded {persons.Count} persons.");
            var errorMsg = personReader.Validate(persons);
            if (errorMsg != string.Empty)
            {
                MessageBox.Show("Ungültige (Excel)Daten:\r\n\r\n" + errorMsg, "Ui, ein Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                Close();
            }

            // associonating the promis with their images

            var imgReader = new ImageReader();
            imgReader.SearchImages(persons, _settings.DataFolder + "\\" + "Images");
            errorMsg = string.Empty;                 //  imgReader.Validate(persons);
            if (errorMsg != string.Empty)
            {
                MessageBox.Show("Ungültige (Foto)Daten:\r\n\r\n" + errorMsg, "Ui, ein Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                Application.Exit();
            }

            // enable gaming
            _allPersons = persons;
            var stdImg = Properties.Resources.img_not_found;
            //_allPersons = persons.Take(5).ToList();
            _allPersons = persons.Where(p => p.Image1 != null && p.Image2 != null).ToList();
            btn_NewGame.Enabled = true;
        }

        private void MakeAguess()
        {
            if (txtBox_AnswerInput.Text.Length < 5)
            {
                l_BottomResult.ForeColor = Color.OrangeRed;
                l_BottomResult.Text = "Hmm, du hast dich offenbar vertippt";

                return;
            }

            var result = CompareNameAndGuess(_game.Current.Name, txtBox_AnswerInput.Text.Trim());
            _game.Played++;
            if (result)
            {
                _game.CorrecOnes++;
                l_BottomResult.ForeColor = Color.FloralWhite;
                l_BottomResult.Text = $"Korrekt: {_game.Current.UiString()}";
            }
            else
            {
                l_BottomResult.ForeColor = Color.OrangeRed;
                l_BottomResult.Text = $"Leider nein, das war: {_game.Current.UiString()}";
            }

            StatusUpdate();
            NextPerson();
        }

        private void NextPerson()
        {
            txtBox_AnswerInput.Text = string.Empty;
            if (_game.Next())
            {
                pbox_Promi.Image = _game.Current.Image1;
            }
            else
            {
                // game is done - show results!
                EndGame();
            }
        }

        private void EndGame()
        {
            var msg = $"Spiel beendet - dein Ergebnis:" + Environment.NewLine + Environment.NewLine +
            $"Promis: {_game.Size}" + Environment.NewLine +
            $"Gespielt: {_game.Played}" + Environment.NewLine +
            $"Korrekt: {_game.CorrecOnes} = {_game.CorrectQuote}%" + Environment.NewLine + Environment.NewLine +
            "  Bis zum nächsten Mal! 😉✌️";

            MessageBox.Show(msg, "Spiel beendet 🖐🏻", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _game.Running = false;
            btn_NewGame.Enabled = true;
            btn_StopGame.Enabled = false;
            btn_GiveAnswer.Enabled = false;
            btn_ImageSwap.Enabled = false;
            l_GameStatus.Visible = false;
            l_BottomResult.Text = string.Empty;
            txtBox_AnswerInput.Text = string.Empty;
            txtBox_AnswerInput.Enabled = false;
            pbox_Promi.Image = Properties.Resources._0_ClarkG;
            pbox_Joker.Visible = false;
        }

        private bool CompareNameAndGuess(string personName, string userAnswer)
        {
            if (string.IsNullOrWhiteSpace(personName) || string.IsNullOrWhiteSpace(userAnswer))
                return false;

            // Normalisieren
            personName = personName.Replace(" ", "").ToLowerInvariant();
            userAnswer = userAnswer.Replace(" ", "").ToLowerInvariant();

            int distance = LevenshteinDistance(personName, userAnswer);
            int maxLength = Math.Max(personName.Length, userAnswer.Length);

            if (maxLength == 0)
                return true;

            double similarityPercent = (1.0 - (double)distance / maxLength) * 100.0;


            return similarityPercent >= RequiredPercent;
        }

        private int LevenshteinDistance(string s, string t)
        {
            int[,] d = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                d[i, 0] = i;
            for (int j = 0; j <= t.Length; j++)
                d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = s[i - 1] == t[j - 1] ? 0 : 1;

                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }

            return d[s.Length, t.Length];
        }

        private string ReplaceWithStars(string input, float rate) // mix-up-rate
        {
            int s = (int)(input.Length * rate);

            if (input == null) throw new ArgumentNullException(nameof(input));
            if (s < 0 || s > input.Length)
                throw new ArgumentOutOfRangeException(nameof(s), "S muss zwischen 0 und Länge des Strings liegen.");

            char[] chars = input.ToCharArray();

            // Nur Zeichen als Kandidaten zulassen, die KEIN Whitespace sind
            var candidates = Enumerable.Range(0, chars.Length)
                                       .Where(i => !char.IsWhiteSpace(chars[i]))
                                       .ToList();

            // Falls S größer ist als die Anzahl ersetzbarer Zeichen, auf Maximum begrenzen
            if (s > candidates.Count) s = candidates.Count;

            var rnd = new Random();
            for (int i = 0; i < s; i++)
            {
                int pos = rnd.Next(candidates.Count);
                int indexToReplace = candidates[pos];
                candidates.RemoveAt(pos); // sicherstellen, dass kein Index doppelt gewählt wird
                chars[indexToReplace] = '?';
            }

            return new string(chars);
        }

        private void SwapImages()
        {
            if (pbox_Promi.Image.Equals(_game.Current.Image1))
                pbox_Promi.Image = _game.Current.Image2;
            else
                pbox_Promi.Image = _game.Current.Image1;
        }

        private void StatusUpdate()
        {
            l_GameStatus.Text =
                    $"Spielstatus" + Environment.NewLine +
                    $"Promis: {_game.Size}" + Environment.NewLine +
                    $"Gespielt: {_game.Played}" + Environment.NewLine +
                    $"Korrekt: {_game.CorrecOnes} = {_game.CorrectQuote}%" + Environment.NewLine;
        }

        private static void Shuffle<T>(List<T> list)
        {
            var rng = new Random();

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private void Btn_GiveAnswer_Click(object sender, EventArgs e)
        {
            MakeAguess();
        }

        private void Btn_NewGame_Click(object sender, EventArgs e)
        {
            // all filtering steps...
            Shuffle(_allPersons);
            _game = new Game(_allPersons);
            _game.Running = true;
            //_attempts = 0;
            txtBox_AnswerInput.Enabled = true;
            btn_ImageSwap.Enabled = true;
            l_GameStatus.Text = string.Empty;
            l_GameStatus.Visible = true;
            StatusUpdate();
            pbox_Promi.Image = _game.Current.Image1;
            pbox_Joker.Visible = true;
            _jokers = 3;
            btn_GiveAnswer.Enabled = true;
            btn_NewGame.Enabled = false;
            btn_StopGame.Enabled = true;            
        }

        private void Btn_StopGame_Click(object sender, EventArgs e)
        {
            if (!_game.Running)
                return;

            var endGame = MessageBox.Show($"Spiel wirklich beenden?", "Echt?!?!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            if (endGame)
            {
                EndGame();
            }
        }

        private void Btn_ImageSwap_Click(object sender, EventArgs e)
        {
            SwapImages();
        }

        private void Pbox_Joker_Click(object sender, EventArgs e)
        {
            if (_jokers > 0)
            {
                txtBox_AnswerInput.Text = ReplaceWithStars(_game.Current.Name, 0.5f);
                _jokers--;
            }

            if (_jokers == 0)
                pbox_Joker.Visible = false;          
        }

        private void TxtBoxAnswerInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                MakeAguess();
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (btn_ImageSwap.Enabled && (e.Control && e.KeyCode == Keys.ControlKey))
            {
                e.Handled = true;          // Event als verarbeitet markieren
                e.SuppressKeyPress = true; // optional: unterbindet Ding-Ton / Default-Verhalten
                SwapImages();
            }
        }
    }

    public class Game
    {
        private int _idxCurrent;
        private List<Person> _persons;

        public Game(List<Person> persons)
        {
            _persons = persons;
            _idxCurrent = 0;
            Current = _persons[_idxCurrent];
            Size = _persons.Count;
        }

        public bool Running { get; set; } = false;

        public int Size { get; } = 0;

        public int Played { get; set; } = 0;

        public int CorrecOnes { get; set; } = 0;

        public string CorrectQuote => ((double)CorrecOnes / Played * 100).ToString("N1");

        public Person Current { get; private set; }

        public bool Next()
        {
            if (_idxCurrent != _persons.Count - 1)
            {
                _idxCurrent++;
                Current = _persons[_idxCurrent];

                return true;
            }

            return false;
        }

    } // Game

} // Ns