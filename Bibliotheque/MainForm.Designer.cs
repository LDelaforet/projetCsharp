namespace ProjetCsharp
{
    partial class MainForm
    {
        /// <summary>
        /// Variable requise par le concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            BooksDataGrid = new DataGridView();
            FooterPanel = new Panel();
            DeleteButton = new Button();
            AddBookButton = new Button();
            ISBNRadioButton = new RadioButton();
            GenreRadioButton = new RadioButton();
            AuthorRadioButton = new RadioButton();
            TitleRadioButton = new RadioButton();
            SearchLabel = new Label();
            SearchTextBox = new TextBox();
            SearchButton = new Button();
            CoverPictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)BooksDataGrid).BeginInit();
            FooterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CoverPictureBox).BeginInit();
            SuspendLayout();
            // 
            // BooksDataGrid
            // 
            BooksDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BooksDataGrid.Dock = DockStyle.Top;
            BooksDataGrid.Location = new Point(0, 0);
            BooksDataGrid.Name = "BooksDataGrid";
            BooksDataGrid.RowHeadersWidth = 51;
            BooksDataGrid.Size = new Size(1192, 303);
            BooksDataGrid.TabIndex = 0;
            BooksDataGrid.CellContentClick += BookDataGrid_CellContentClick;
            BooksDataGrid.CellValueChanged += BooksDataGrid_CellValueChanged;
            // 
            // FooterPanel
            // 
            FooterPanel.Controls.Add(DeleteButton);
            FooterPanel.Controls.Add(AddBookButton);
            FooterPanel.Controls.Add(ISBNRadioButton);
            FooterPanel.Controls.Add(GenreRadioButton);
            FooterPanel.Controls.Add(AuthorRadioButton);
            FooterPanel.Controls.Add(TitleRadioButton);
            FooterPanel.Controls.Add(SearchLabel);
            FooterPanel.Controls.Add(SearchTextBox);
            FooterPanel.Controls.Add(SearchButton);
            FooterPanel.Controls.Add(CoverPictureBox);
            FooterPanel.Dock = DockStyle.Bottom;
            FooterPanel.Location = new Point(0, 300);
            FooterPanel.Name = "FooterPanel";
            FooterPanel.Size = new Size(1192, 220);
            FooterPanel.TabIndex = 1;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(1040, 18);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(140, 29);
            DeleteButton.TabIndex = 10;
            DeleteButton.Text = "Supprimer ce livre";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddBookButton
            // 
            AddBookButton.Location = new Point(1055, 179);
            AddBookButton.Name = "AddBookButton";
            AddBookButton.Size = new Size(125, 29);
            AddBookButton.TabIndex = 9;
            AddBookButton.Text = "Ajouter un livre";
            AddBookButton.UseVisualStyleBackColor = true;
            AddBookButton.Click += AddBookButton_Click;
            // 
            // ISBNRadioButton
            // 
            ISBNRadioButton.AutoSize = true;
            ISBNRadioButton.Location = new Point(428, 62);
            ISBNRadioButton.Name = "ISBNRadioButton";
            ISBNRadioButton.Size = new Size(62, 24);
            ISBNRadioButton.TabIndex = 8;
            ISBNRadioButton.TabStop = true;
            ISBNRadioButton.Text = "ISBN";
            ISBNRadioButton.UseVisualStyleBackColor = true;
            // 
            // GenreRadioButton
            // 
            GenreRadioButton.AutoSize = true;
            GenreRadioButton.Location = new Point(353, 62);
            GenreRadioButton.Name = "GenreRadioButton";
            GenreRadioButton.Size = new Size(69, 24);
            GenreRadioButton.TabIndex = 7;
            GenreRadioButton.TabStop = true;
            GenreRadioButton.Text = "Genre";
            GenreRadioButton.UseVisualStyleBackColor = true;
            // 
            // AuthorRadioButton
            // 
            AuthorRadioButton.AutoSize = true;
            AuthorRadioButton.Location = new Point(273, 62);
            AuthorRadioButton.Name = "AuthorRadioButton";
            AuthorRadioButton.Size = new Size(74, 24);
            AuthorRadioButton.TabIndex = 6;
            AuthorRadioButton.TabStop = true;
            AuthorRadioButton.Text = "Auteur";
            AuthorRadioButton.UseVisualStyleBackColor = true;
            // 
            // TitleRadioButton
            // 
            TitleRadioButton.AutoSize = true;
            TitleRadioButton.Location = new Point(207, 62);
            TitleRadioButton.Name = "TitleRadioButton";
            TitleRadioButton.Size = new Size(60, 24);
            TitleRadioButton.TabIndex = 5;
            TitleRadioButton.TabStop = true;
            TitleRadioButton.Text = "Titre";
            TitleRadioButton.UseVisualStyleBackColor = true;
            TitleRadioButton.CheckedChanged += TitleRadioButton_CheckedChanged;
            // 
            // SearchLabel
            // 
            SearchLabel.AutoSize = true;
            SearchLabel.Location = new Point(207, 6);
            SearchLabel.Name = "SearchLabel";
            SearchLabel.Size = new Size(77, 20);
            SearchLabel.TabIndex = 3;
            SearchLabel.Text = "Recherche";
            // 
            // SearchTextBox
            // 
            SearchTextBox.Location = new Point(207, 29);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.PlaceholderText = "Texte a rechercher...";
            SearchTextBox.Size = new Size(283, 27);
            SearchTextBox.TabIndex = 2;
            SearchTextBox.TextChanged += textBox1_TextChanged;
            // 
            // SearchButton
            // 
            SearchButton.Location = new Point(496, 29);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(94, 29);
            SearchButton.TabIndex = 1;
            SearchButton.Text = "Rechercher";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += button1_Click;
            // 
            // CoverPictureBox
            // 
            CoverPictureBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CoverPictureBox.Location = new Point(0, 0);
            CoverPictureBox.Name = "CoverPictureBox";
            CoverPictureBox.Size = new Size(201, 220);
            CoverPictureBox.TabIndex = 0;
            CoverPictureBox.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 520);
            Controls.Add(FooterPanel);
            Controls.Add(BooksDataGrid);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Gestion de la bibliothèque";
            ((System.ComponentModel.ISupportInitialize)BooksDataGrid).EndInit();
            FooterPanel.ResumeLayout(false);
            FooterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CoverPictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView BooksDataGrid;
        private Panel FooterPanel;
        private PictureBox CoverPictureBox;
        private TextBox SearchTextBox;
        private Button SearchButton;
        private Label SearchLabel;
        private RadioButton ISBNRadioButton;
        private RadioButton GenreRadioButton;
        private RadioButton AuthorRadioButton;
        private RadioButton TitleRadioButton;
        private Button AddBookButton;
        private Button DeleteButton;
    }
}