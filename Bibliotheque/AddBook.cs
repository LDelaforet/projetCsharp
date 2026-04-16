using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetCsharp
{
    public partial class AddBook : Form
    {
        public List<Author> authorList = new List<Author>();
        public List<Shelf> shelfList = new List<Shelf>();
        public List<Genre> genreList = new List<Genre>();
        public List<Aisle> aisleList = new List<Aisle>();
        public DBManager dbMgr;

        private string? _connectionString;

        public AddBook()
        {
            InitializeComponent();
        }

        public AddBook(string connectionString) : this()
        {
            _connectionString = connectionString;
            dbMgr = CreateDbManager();
            UpdateAllLists();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (Controls["TypeComboBox"] is ComboBox typeCb)
            {
                typeCb.SelectedIndexChanged -= TypeComboBox_SelectedIndexChanged;
                typeCb.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;
            }

            if (Controls["AisleComboBox"] is ComboBox aisleCb)
            {
                aisleCb.SelectedIndexChanged -= AisleComboBox_SelectedIndexChanged;
                aisleCb.SelectedIndexChanged += AisleComboBox_SelectedIndexChanged;
            }
        }

        public void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }

        private DBManager CreateDbManager()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Connection string not set.");
            }

            var csb = new global::MySql.Data.MySqlClient.MySqlConnectionStringBuilder(_connectionString);
            return new DBManager(csb.Server, csb.Port.ToString(), csb.Database, csb.UserID, csb.Password);
        }

        public void UpdateAuthorList()
        {
            authorList = dbMgr.GetAuthors();
            authorList.Add(new Author(999, "Ajouter un nouvel auteur"));
            ApplyDataSourceIfExists("AuthorComboBox", authorList);
        }

        public void UpdateGenreList()
        {
            genreList = dbMgr.GetGenres();
            genreList.Add(new Genre(999, "Ajouter un nouveau genre"));
            ApplyDataSourceIfExists("TypeComboBox", genreList);
        }

        public void UpdateAisleList()
        {
            aisleList = dbMgr.GetAisles();
            aisleList.Add(new Aisle(999, "Ajouter une nouvelle aile"));
            ApplyDataSourceIfExists("AisleComboBox", aisleList);
        }

        public void UpdateAllLists()
        {
            UpdateAuthorList();
            UpdateGenreList();
            UpdateAisleList();
        }

        private void AuthorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (AuthorComboBox.SelectedItem is not Author selected) return;
            if (!string.Equals(selected.Name, "Ajouter un nouvel auteur", StringComparison.OrdinalIgnoreCase)) return;
            if (dbMgr == null) return;

            string? name = PromptForText("Ajouter un auteur", "Nom de l'auteur :");
            if (string.IsNullOrWhiteSpace(name))
            {
                AuthorComboBox.SelectedIndex = 0;
                return;
            }

            try
            {
                int newId = dbMgr.InsertAuthor(name.Trim());
                UpdateAuthorList();
                var idx = authorList.FindIndex(a => a.Id == newId);
                if (idx >= 0) AuthorComboBox.SelectedIndex = idx;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur ajout auteur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AuthorComboBox.SelectedIndex = 0;
            }
        }

        private void TypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Controls["TypeComboBox"] is not ComboBox cb) return;
            if (cb.SelectedItem is not Genre selected) return;
            if (!string.Equals(selected.Name, "Ajouter un nouveau genre", StringComparison.OrdinalIgnoreCase)) return;
            if (dbMgr == null) return;

            string? name = PromptForText("Ajouter un genre", "Nom du genre :");
            if (string.IsNullOrWhiteSpace(name))
            {
                cb.SelectedIndex = 0;
                return;
            }

            try
            {
                int newId = dbMgr.InsertGenre(name.Trim());
                UpdateGenreList();
                var idx = genreList.FindIndex(t => t.Id == newId);
                if (idx >= 0) cb.SelectedIndex = idx;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur ajout genre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cb.SelectedIndex = 0;
            }
        }

        private void AisleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Controls["AisleComboBox"] is not ComboBox cb) return;
            if (cb.SelectedItem is not Aisle selected) return;
            if (!string.Equals(selected.Name, "Ajouter une nouvelle aile", StringComparison.OrdinalIgnoreCase)) return;
            if (dbMgr == null) return;

            string? name = PromptForText("Ajouter une aile", "Nom de l'aile :");
            if (string.IsNullOrWhiteSpace(name))
            {
                cb.SelectedIndex = 0;
                return;
            }

            try
            {
                int newId = dbMgr.InsertAisle(name.Trim());
                UpdateAisleList();
                var idx = aisleList.FindIndex(a => a.Id == newId);
                if (idx >= 0) cb.SelectedIndex = idx;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur ajout aile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cb.SelectedIndex = 0;
            }
        }



        private static string? PromptForText(string title, string label)
        {
            using var form = new Form();
            form.Text = title;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.ShowInTaskbar = false;
            form.ClientSize = new Size(420, 140);

            var lbl = new Label { Left = 12, Top = 12, Width = 396, Text = label };
            var tb = new TextBox { Left = 12, Top = 40, Width = 396 };
            var ok = new Button { Text = "OK", Left = 252, Width = 75, Top = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Annuler", Left = 333, Width = 75, Top = 80, DialogResult = DialogResult.Cancel };

            form.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            return form.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                MessageBox.Show("Connexion non configurée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dbMgr == null)
            {
                MessageBox.Show("DBManager non initialisé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = (NameTextBox.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Veuillez entrer un nom/titre.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AuthorComboBox.SelectedItem is not Author author || author.Id == 999)
            {
                MessageBox.Show("Veuillez sélectionner un auteur.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Genre? genre = null;
            if (Controls["TypeComboBox"] is ComboBox typeCb && typeCb.SelectedItem is Genre t && t.Id != 999)
            {
                genre = t;
            }

            if (genre == null)
            {
                MessageBox.Show("Veuillez sélectionner un genre.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? shelfId = null;
                try
                {
                    var shelves = dbMgr?.GetShelves();
                    if (shelves != null && shelves.Count > 0)
                    {
                        var rnd = Random.Shared;
                        shelfId = shelves[rnd.Next(shelves.Count)].Id;
                    }
                }
                catch
                {
                    // ignore: shelf optionnel
                }

              string isbn = (ISBNTextBox.Text ?? string.Empty).Trim();
                int publishYear = DateTime.Now.Year;
                if (!string.IsNullOrWhiteSpace(PublishYearTextBox.Text) && int.TryParse(PublishYearTextBox.Text.Trim(), out int py))
                {
                    publishYear = py;
                }
                string? coverUrl = (PictureURLTextBox.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(coverUrl)) coverUrl = null;

                dbMgr.InsertBook(title, author.Id, genre.Id, isbn, publishYear, shelfId, coverUrl);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur ajout livre", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ApplyDataSourceIfExists<T>(string controlName, List<T> data)
        {
            if (!this.Controls.ContainsKey(controlName)) return;
            if (this.Controls[controlName] is not ComboBox cb) return;

            cb.DataSource = null;
            cb.DisplayMember = "Name";
            cb.ValueMember = "Id";
            cb.DataSource = data;
        }
    }
}
