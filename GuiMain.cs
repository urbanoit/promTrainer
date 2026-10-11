using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Color = System.Drawing.Color;

namespace PromTrainer
{
    public partial class GuiMain : Form
    {
        private const bool Dbg = true; // mother of all settings
        private const double RequiredPercent = 0.82d;

        private static readonly FolderBrowserDialog _folderBrDia = new FolderBrowserDialog();
        private readonly Properties.Settings _settings;

        private readonly List<CheckBox> _cbBoxes = new List<CheckBox>();

        private readonly Color _colorBgGreen;
        private readonly Color _colorStatus;

        private List<Person> _allPersons;
        private List<Person> _allPersonsFiltered = new List<Person>();
        private Game _game;
        private int _jokers = 5;

        // ✅ verhindert rekursive CheckedChanged-Aufrufe
        private bool _suppressCbEvents = false;

        public GuiMain()
        {
            InitializeComponent();

            _settings = Properties.Settings.Default;

            _colorBgGreen = Color.Black;
            _colorStatus = Color.Black;

            l_WerIstDas.BackColor = _colorBgGreen;
            l_BottomResult.BackColor = _colorBgGreen;
            l_GameStatus.ForeColor = _colorStatus;

            _cbBoxes.Add(cb_de_tv);
            _cbBoxes.Add(cb_de_pol);
            _cbBoxes.Add(cb_de_world);
            _cbBoxes.ForEach(cb => cb.Enabled = true);
            _cbBoxes.ForEach(cb => cb.CheckedChanged += CheckedChangedHandler);

            var dataFolder = _settings.DataFolder;

            if (!Directory.Exists(dataFolder))
            {
                MessageBox.Show(
                    $"Der Daten-Ordner '{dataFolder}' ist nicht vorhanden!\r\nDaten-Ordner jetzt bitte wählen.",
                    "Ui, ein Fehler!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                if (_folderBrDia.ShowDialog() == DialogResult.OK)
                {
                    _settings.DataFolder = _folderBrDia.SelectedPath;
                    _settings.Save();
                    MessageBox.Show(
                        $"Daten-Ordner '{_settings.DataFolder}' gespeichert, jetzt bitte neu starten.",
                        "Gut gemacht!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Environment.Exit(0);
                }
                else
                {
                    MessageBox.Show(
                        "Irgendwie haste was falsch gemacht!",
                        "Ui, ein Fehler!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    Environment.Exit(1);
                }
            }

            Text += $" • [{dataFolder}]";

            KeyPreview = true;
            KeyDown += MainForm_KeyDown;

            LoadData();

            if (Dbg)
            {
                var all2Images = _allPersons.TrueForAll(p => p.Image1 != null && p.Image2 != null);
                Text += $" • |P| {_allPersons.Count} • 2IMG = {all2Images}";
            }
        }

        private void LoadData()
        {
            var personReader = new PersonReader();
            _allPersons = personReader.Load(_settings.DataFolder);

            var errorMsg = personReader.Validate(_allPersons);
            if (!string.IsNullOrEmpty(errorMsg))
            {
                MessageBox.Show(errorMsg, "Ui, ein Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }

            var imgReader = new ImageReader();
            imgReader.SearchImages(_allPersons, Path.Combine(_settings.DataFolder, "Images"));

            _allPersons.RemoveAll(p => p.Image1 == null || p.Image2 == null);

            btn_NewGame.Enabled = true;
        }

        private void Btn_NewGame_Click(object sender, EventArgs e)
        {
            _allPersonsFiltered.Clear();
            _allPersonsFiltered.AddRange(_allPersons);

            ApplyTypeSelector(_allPersonsFiltered);
            Shuffle(_allPersonsFiltered);

            _game = new Game(_allPersonsFiltered);
            _game.Running = true;

            txtBox_AnswerInput.Enabled = true;
            btn_ImageSwap.Enabled = true;
            btn_GiveAnswer.Enabled = true;

            StatusUpdate();
            l_GameStatus.Visible = true;

            pbox_Promi.Image = _game.Current.Image1;

            _jokers = 5;
            l_jokerCnt.Text = _jokers.ToString();
            l_jokerCnt.Visible = true;
            pbox_Joker.Visible = true;

            btn_NewGame.Enabled = false;
            btn_StopGame.Enabled = true;

            // all boxes active!
            _cbBoxes.ForEach(cb => cb.Enabled = true);
        }

        private void EndGame()
        {
            MessageBox.Show("Spiel beendet!", "Fertig", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _game.Running = false;

            btn_NewGame.Enabled = true;
            btn_StopGame.Enabled = false;
            btn_GiveAnswer.Enabled = false;
            btn_ImageSwap.Enabled = false;
            txtBox_AnswerInput.Enabled = false;

            pbox_Joker.Visible = false;
            l_jokerCnt.Visible = false;
            l_GameStatus.Visible = false;
            l_BottomResult.Text = string.Empty;

            // ✅ Checkboxen sauber zurücksetzen
            _suppressCbEvents = true;
            _cbBoxes.ForEach(cb =>
            {
                cb.Enabled = true;
                cb.Checked = true;
            });
            _suppressCbEvents = false;
        }

        private void ApplyTypeSelector(List<Person> list)
        {
            if (!cb_de_tv.Checked)
                list.RemoveAll(p => p.PromClass == PromClass.GermanTv);
            if (!cb_de_pol.Checked)
                list.RemoveAll(p => p.PromClass == PromClass.GermaPolitics);
            if (!cb_de_world.Checked)
                list.RemoveAll(p => p.PromClass == PromClass.Hollywood);
        }

        private static void Shuffle<T>(List<T> list)
        {
            var rng = new Random();
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        private void CheckedChangedHandler(object? sender, EventArgs e)
        {
            if (_suppressCbEvents)
                return;

            if (_cbBoxes.All(cb => !cb.Checked))
            {
                _suppressCbEvents = true;
                ((CheckBox)sender!).Checked = true;
                _suppressCbEvents = false;
            }
        }

        private void Btn_StopGame_Click(object sender, EventArgs e)
        {
            if (_game != null && _game.Running)
                EndGame();
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (btn_ImageSwap.Enabled && e.Control && e.KeyCode == Keys.ControlKey)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                SwapImages();
            }
        }

        private void SwapImages()
        {
            if (pbox_Promi.Image == _game.Current.Image1)
                pbox_Promi.Image = _game.Current.Image2;
            else
                pbox_Promi.Image = _game.Current.Image1;
        }

        private void StatusUpdate()
        {
            l_GameStatus.Text =
                $"Promis: {_game.Size}\r\n" +
                $"Gespielt: {_game.Played}\r\n" +
                $"Korrekt: {_game.CorrecOnes}";
        }

        ///////////////////////////////////////
        ///////////////////////////////////////
        ///////////////////////////////////////
        ///////////////////////////////////////
        ///////////////////////////////////////
        ///

        // ====== Designer-Event-Handler (benötigt, auch wenn leer) ======

        private void TxtBoxAnswerInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                MakeAguess();
        }

        private void Btn_GiveAnswer_Click(object sender, EventArgs e)
        {
            MakeAguess();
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
                l_jokerCnt.Text = _jokers.ToString();
            }

            if (_jokers == 0)
                pbox_Joker.Visible = false;
        }

        private void Cb_de_tv_1_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChangedHandler(sender, e);
        }

        private void Cb_de_pol_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChangedHandler(sender, e);
        }

        private void cb_de_world_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChangedHandler(sender, e);
        }

        private void MakeAguess()
        {
            if (_game == null || !_game.Running)
                return;

            if (txtBox_AnswerInput.Text.Length < 3)
            {
                l_BottomResult.ForeColor = Color.OrangeRed;
                l_BottomResult.Text = "Hmm, das sieht nach einem Tippfehler aus …";
                return;
            }

            bool result = CompareNameAndGuess(
                _game.Current.Name,
                txtBox_AnswerInput.Text.Trim());

            _game.Played++;

            if (result)
            {
                _game.CorrecOnes++;
                l_BottomResult.ForeColor = Color.FloralWhite;
                l_BottomResult.Text = $"✅ Korrekt: {_game.Current.UiString()}";
            }
            else
            {
                l_BottomResult.ForeColor = Color.OrangeRed;
                l_BottomResult.Text = $"❌ Leider nein – das war: {_game.Current.UiString()}";
            }

            StatusUpdate();
            NextPerson();
        }

        private string ReplaceWithStars(string input, float rate)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            if (rate <= 0f)
                return input;

            if (rate > 1f)
                rate = 1f;

            char[] chars = input.ToCharArray();

            // nur ersetzbare Zeichen (keine Leerzeichen)
            var indices = Enumerable.Range(0, chars.Length)
                                    .Where(i => !char.IsWhiteSpace(chars[i]))
                                    .ToList();

            int replaceCount = (int)(indices.Count * rate);

            var rnd = new Random();

            for (int i = 0; i < replaceCount && indices.Count > 0; i++)
            {
                int pos = rnd.Next(indices.Count);
                int index = indices[pos];
                indices.RemoveAt(pos);
                chars[index] = '?';
            }

            return new string(chars);
        }


        private void NextPerson()
        {
            txtBox_AnswerInput.Text = string.Empty;

            if (_game.Next())
            {
                // nächste Person vorhanden
                pbox_Promi.Image = _game.Current.Image1;
            }
            else
            {
                // Spiel ist zu Ende
                EndGame();
            }
        }

        private bool CompareNameAndGuess(string personName, string userAnswer)
        {
            if (string.IsNullOrWhiteSpace(personName) ||
                string.IsNullOrWhiteSpace(userAnswer))
                return false;

            // Normalisieren: Leerzeichen entfernen, klein machen
            personName = personName.Replace(" ", "").ToLowerInvariant();
            userAnswer = userAnswer.Replace(" ", "").ToLowerInvariant();

            // Ähnlichkeitsvergleich (Levenshtein)
            return Levenshtein.IsSimilarityAtMost(
                personName,
                userAnswer,
                RequiredPercent);
        }

    }
}