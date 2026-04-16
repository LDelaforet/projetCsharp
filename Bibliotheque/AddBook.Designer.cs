namespace ProjetCsharp
{
    partial class AddBook
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AddButton = new Button();
            NameLabel = new Label();
            AuthorComboBox = new ComboBox();
            NameTextBox = new TextBox();
            AuthorLabel = new Label();
            ISBNTextBox = new TextBox();
            PublishYearTextBox = new TextBox();
            ISBNLabel = new Label();
            PublishYearLabel = new Label();
            TypeComboBox = new ComboBox();
            TypeLabel = new Label();
            AisleComboBox = new ComboBox();
            AisleLabel = new Label();
            PictureURLTextBox = new TextBox();
            PictureURLLabel = new Label();
            SuspendLayout();
            // 
            // AddButton
            // 
            AddButton.Location = new Point(568, 64);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(94, 29);
            AddButton.TabIndex = 0;
            AddButton.Text = "Ajouter";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(12, 9);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(42, 20);
            NameLabel.TabIndex = 1;
            NameLabel.Text = "Nom";
            // 
            // AuthorComboBox
            // 
            AuthorComboBox.FormattingEnabled = true;
            AuthorComboBox.Location = new Point(154, 31);
            AuthorComboBox.Name = "AuthorComboBox";
            AuthorComboBox.Size = new Size(151, 28);
            AuthorComboBox.TabIndex = 2;
            AuthorComboBox.SelectedIndexChanged += AuthorComboBox_SelectedIndexChanged;
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(12, 32);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(136, 27);
            NameTextBox.TabIndex = 3;
            // 
            // AuthorLabel
            // 
            AuthorLabel.AutoSize = true;
            AuthorLabel.Location = new Point(154, 8);
            AuthorLabel.Name = "AuthorLabel";
            AuthorLabel.Size = new Size(53, 20);
            AuthorLabel.TabIndex = 4;
            AuthorLabel.Text = "Auteur";
            // 
            // ISBNTextBox
            // 
            ISBNTextBox.Location = new Point(311, 31);
            ISBNTextBox.Name = "ISBNTextBox";
            ISBNTextBox.Size = new Size(181, 27);
            ISBNTextBox.TabIndex = 5;
            // 
            // PublishYearTextBox
            // 
            PublishYearTextBox.Location = new Point(498, 31);
            PublishYearTextBox.Name = "PublishYearTextBox";
            PublishYearTextBox.Size = new Size(64, 27);
            PublishYearTextBox.TabIndex = 6;
            // 
            // ISBNLabel
            // 
            ISBNLabel.AutoSize = true;
            ISBNLabel.Location = new Point(311, 8);
            ISBNLabel.Name = "ISBNLabel";
            ISBNLabel.Size = new Size(41, 20);
            ISBNLabel.TabIndex = 7;
            ISBNLabel.Text = "ISBN";
            // 
            // PublishYearLabel
            // 
            PublishYearLabel.AutoSize = true;
            PublishYearLabel.Location = new Point(498, 9);
            PublishYearLabel.Name = "PublishYearLabel";
            PublishYearLabel.Size = new Size(51, 20);
            PublishYearLabel.TabIndex = 8;
            PublishYearLabel.Text = "Année";
            // 
            // TypeComboBox
            // 
            TypeComboBox.FormattingEnabled = true;
            TypeComboBox.Location = new Point(568, 30);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(115, 28);
            TypeComboBox.TabIndex = 9;
            TypeComboBox.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;
            // 
            // TypeLabel
            // 
            TypeLabel.AutoSize = true;
            TypeLabel.Location = new Point(568, 7);
            TypeLabel.Name = "TypeLabel";
            TypeLabel.Size = new Size(48, 20);
            TypeLabel.TabIndex = 10;
            TypeLabel.Text = "Genre";
            // 
            // AisleComboBox
            // 
            AisleComboBox.FormattingEnabled = true;
            AisleComboBox.Location = new Point(689, 30);
            AisleComboBox.Name = "AisleComboBox";
            AisleComboBox.Size = new Size(140, 28);
            AisleComboBox.TabIndex = 11;
            // 
            // AisleLabel
            // 
            AisleLabel.AutoSize = true;
            AisleLabel.Location = new Point(689, 7);
            AisleLabel.Name = "AisleLabel";
            AisleLabel.Size = new Size(35, 20);
            AisleLabel.TabIndex = 12;
            AisleLabel.Text = "Aile";
            // 
            // PictureURLTextBox
            // 
            PictureURLTextBox.Location = new Point(835, 30);
            PictureURLTextBox.Name = "PictureURLTextBox";
            PictureURLTextBox.Size = new Size(196, 27);
            PictureURLTextBox.TabIndex = 13;
            // 
            // PictureURLLabel
            // 
            PictureURLLabel.AutoSize = true;
            PictureURLLabel.Location = new Point(835, 7);
            PictureURLLabel.Name = "PictureURLLabel";
            PictureURLLabel.Size = new Size(110, 20);
            PictureURLLabel.TabIndex = 14;
            PictureURLLabel.Text = "Lien de l'image";
            // 
            // AddBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1043, 104);
            Controls.Add(PictureURLLabel);
            Controls.Add(PictureURLTextBox);
            Controls.Add(AisleLabel);
            Controls.Add(AisleComboBox);
            Controls.Add(TypeLabel);
            Controls.Add(TypeComboBox);
            Controls.Add(PublishYearLabel);
            Controls.Add(ISBNLabel);
            Controls.Add(PublishYearTextBox);
            Controls.Add(ISBNTextBox);
            Controls.Add(AuthorLabel);
            Controls.Add(NameTextBox);
            Controls.Add(AuthorComboBox);
            Controls.Add(NameLabel);
            Controls.Add(AddButton);
            Name = "AddBook";
            Text = "Ajouter un nouveau livre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddButton;
        private Label NameLabel;
        private ComboBox AuthorComboBox;
        private TextBox NameTextBox;
        private Label AuthorLabel;
        private TextBox ISBNTextBox;
        private TextBox PublishYearTextBox;
        private Label ISBNLabel;
        private Label PublishYearLabel;
        private ComboBox TypeComboBox;
        private Label TypeLabel;
        private ComboBox AisleComboBox;
        private Label AisleLabel;
        private TextBox PictureURLTextBox;
        private Label PictureURLLabel;
    }
}