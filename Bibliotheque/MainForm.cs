using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ProjetCsharp
{
    public partial class MainForm : Form
    {
        private string? _connectionString;
        List<Book> books = new List<Book>();
        private bool _isPushingCellChange;

        public MainForm()
        {
            InitializeComponent();
            _connectionString = $"Server=127.0.0.1;Port=3306;Database=library;Uid=root;Pwd=;";

            Aisle aisle1 = new Aisle(1, "Aisle 1");
            Shelf shelf1 = new Shelf(1, aisle1, 1);
            FillBooks();
            BooksDataGrid.DataSource = books;
        }

        public MainForm(string connectionString) : this()
        {
            _connectionString = connectionString;
        }

        public void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                using var dbConnectForm = new DBConnectForm();
                dbConnectForm.ShowDialog(this);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        public void FillBooks(string? query = null, string? queryType = null)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Connection string not set.");
            }

            var csb = new global::MySql.Data.MySqlClient.MySqlConnectionStringBuilder(_connectionString);
            var dbMgr = new DBManager(
                csb.Server,
                csb.Port.ToString(),
                csb.Database,
                csb.UserID,
                csb.Password);

            var all = dbMgr.GetBooks();
            IEnumerable<Book> filtered = all;

            string q = (query ?? string.Empty).Trim();
            string qt = (queryType ?? string.Empty).Trim().ToLowerInvariant();

            if (!string.IsNullOrWhiteSpace(q))
            {
                static bool ContainsCI(string? s, string q) =>
                    s != null && s.Contains(q, StringComparison.OrdinalIgnoreCase);

                // Default behavior: search across name/title, author name, or genre (type name)
                if (string.IsNullOrWhiteSpace(qt) || qt is "all" or "global" or "multi")
                {
                    filtered = all.Where(b =>
                        ContainsCI(b.Name, q) ||
                        ContainsCI(b.Author?.Name, q) ||
                        ContainsCI(b.Genre?.Name, q));
                }
                else
                {
                    switch (qt)
                    {
                        case "name":
                        case "title":
                            filtered = all.Where(b => ContainsCI(b.Name, q));
                            break;
                        case "author":
                            filtered = all.Where(b => ContainsCI(b.Author?.Name, q));
                            break;
                        case "type":
                        case "genre":
                            filtered = all.Where(b => ContainsCI(b.Genre?.Name, q));
                            break;
                        default:
                            filtered = all.Where(b =>
                                ContainsCI(b.Name, q) ||
                                ContainsCI(b.Author?.Name, q) ||
                                ContainsCI(b.Genre?.Name, q));
                            break;
                    }
                }
            }

            books = filtered.ToList();
            BooksDataGrid.DataSource = null;
            BooksDataGrid.DataSource = books;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (TitleRadioButton.Checked)
            {
                FillBooks(SearchTextBox.Text, "title");
            }
            else if (AuthorRadioButton.Checked)
            {
                FillBooks(SearchTextBox.Text, "author");
            }
            else if (ISBNRadioButton.Checked)
            {
                FillBooks(SearchTextBox.Text, "isbn");
            }
            else if (GenreRadioButton.Checked)
            {
                FillBooks(SearchTextBox.Text, "genre");
            }
        }

        private void TitleRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void BookDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string url;
                if (BooksDataGrid.Rows[e.RowIndex].Cells["CoverUrl"].Value == null)
                {
                    url = "https://images.isbndb.com/covers/9782010112942.jpg";
                    FillBooks();
                }
                else
                {
                    url = BooksDataGrid.Rows[e.RowIndex].Cells["CoverUrl"].Value.ToString();
                }

                CoverPictureBox.Load(url);
                CoverPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void BooksDataGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isPushingCellChange) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (string.IsNullOrWhiteSpace(_connectionString)) return;

            var row = BooksDataGrid.Rows[e.RowIndex];
            if (row?.DataBoundItem is not Book book) return;

            string columnName = BooksDataGrid.Columns[e.ColumnIndex].DataPropertyName;
            object? value = row.Cells[e.ColumnIndex].Value;

            try
            {
                _isPushingCellChange = true;

                switch (columnName)
                {
                    case nameof(Book.Name):
                        book.Name = value?.ToString() ?? string.Empty;
                        break;
                    case nameof(Book.Isbn):
                        book.Isbn = value?.ToString() ?? string.Empty;
                        break;
                    case nameof(Book.PublishYear):
                        if (value != null && int.TryParse(value.ToString(), out int year))
                            book.PublishYear = year;
                        break;
                    case nameof(Book.Available):
                        if (value is bool b) book.Available = b;
                        else if (value != null && bool.TryParse(value.ToString(), out bool pb)) book.Available = pb;
                        else if (value != null && int.TryParse(value.ToString(), out int ib)) book.Available = ib != 0;
                        break;
                    case nameof(Book.CoverURL):
                        book.CoverURL = value?.ToString();
                        break;
                    default:
                        // Les colonnes liées à Author/Type sont des objets: on ne tente pas de les pousser ici.
                        return;
                }

                var csb = new global::MySql.Data.MySqlClient.MySqlConnectionStringBuilder(_connectionString);
                var dbMgr = new DBManager(
                    csb.Server,
                    csb.Port.ToString(),
                    csb.Database,
                    csb.UserID,
                    csb.Password);

                dbMgr.UpdateBook(book);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur mise à jour", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isPushingCellChange = false;
            }
        }

        private void BooksDataGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (BooksDataGrid.IsCurrentCellDirty)
            {
                BooksDataGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void AddBookButton_Click(object sender, EventArgs e)
        {
            using var addBookForm = new AddBook(_connectionString);
            addBookForm.ShowDialog();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                MessageBox.Show("Connection string not set.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (BooksDataGrid.CurrentRow?.DataBoundItem is not Book book)
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le livre '{book.Name}' (Id={book.Id}) ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var csb = new global::MySql.Data.MySqlClient.MySqlConnectionStringBuilder(_connectionString);
                var dbMgr = new DBManager(csb.Server, csb.Port.ToString(), csb.Database, csb.UserID, csb.Password);
                dbMgr.DeleteBook(book.Id);

                FillBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
