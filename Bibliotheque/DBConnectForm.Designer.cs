namespace ProjetCsharp
{
    partial class DBConnectForm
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
            ConnectButton = new Button();
            IPLabel = new Label();
            IPTextBox = new TextBox();
            UsernameLabel = new Label();
            UserTextBox = new TextBox();
            PasswordLabel = new Label();
            PasswordTextBox = new TextBox();
            PortTextBox = new TextBox();
            PortLabel = new Label();
            DatabaseTextBox = new TextBox();
            DatabaseLabel = new Label();
            SuspendLayout();
            // 
            // ConnectButton
            // 
            ConnectButton.Location = new Point(101, 184);
            ConnectButton.Name = "ConnectButton";
            ConnectButton.Size = new Size(93, 29);
            ConnectButton.TabIndex = 0;
            ConnectButton.Text = "Connecter";
            ConnectButton.UseVisualStyleBackColor = true;
            ConnectButton.Click += button1_Click;
            // 
            // IPLabel
            // 
            IPLabel.AutoSize = true;
            IPLabel.Location = new Point(64, 20);
            IPLabel.Name = "IPLabel";
            IPLabel.Size = new Size(21, 20);
            IPLabel.TabIndex = 1;
            IPLabel.Text = "IP";
            // 
            // IPTextBox
            // 
            IPTextBox.Location = new Point(14, 43);
            IPTextBox.Name = "IPTextBox";
            IPTextBox.PlaceholderText = "127.0.0.1";
            IPTextBox.Size = new Size(125, 27);
            IPTextBox.TabIndex = 2;
            // 
            // UsernameLabel
            // 
            UsernameLabel.AutoSize = true;
            UsernameLabel.Location = new Point(14, 73);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(123, 20);
            UsernameLabel.TabIndex = 3;
            UsernameLabel.Text = "Nom d'utilisateur";
            // 
            // UserTextBox
            // 
            UserTextBox.Location = new Point(12, 96);
            UserTextBox.Name = "UserTextBox";
            UserTextBox.Size = new Size(125, 27);
            UserTextBox.TabIndex = 4;
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Location = new Point(171, 73);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(98, 20);
            PasswordLabel.TabIndex = 5;
            PasswordLabel.Text = "Mot de passe";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(159, 96);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(125, 27);
            PasswordTextBox.TabIndex = 6;
            // 
            // PortTextBox
            // 
            PortTextBox.Location = new Point(191, 43);
            PortTextBox.Name = "PortTextBox";
            PortTextBox.PlaceholderText = "3306";
            PortTextBox.Size = new Size(55, 27);
            PortTextBox.TabIndex = 7;
            // 
            // PortLabel
            // 
            PortLabel.AutoSize = true;
            PortLabel.Location = new Point(200, 20);
            PortLabel.Name = "PortLabel";
            PortLabel.Size = new Size(35, 20);
            PortLabel.TabIndex = 8;
            PortLabel.Text = "Port";
            // 
            // DatabaseTextBox
            // 
            DatabaseTextBox.Location = new Point(85, 151);
            DatabaseTextBox.Name = "DatabaseTextBox";
            DatabaseTextBox.Size = new Size(125, 27);
            DatabaseTextBox.TabIndex = 9;
            // 
            // DatabaseLabel
            // 
            DatabaseLabel.AutoSize = true;
            DatabaseLabel.Location = new Point(51, 128);
            DatabaseLabel.Name = "DatabaseLabel";
            DatabaseLabel.Size = new Size(195, 20);
            DatabaseLabel.TabIndex = 10;
            DatabaseLabel.Text = "Nom de la base de données";
            // 
            // DBConnectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(297, 225);
            Controls.Add(DatabaseLabel);
            Controls.Add(DatabaseTextBox);
            Controls.Add(PortLabel);
            Controls.Add(PortTextBox);
            Controls.Add(PasswordTextBox);
            Controls.Add(PasswordLabel);
            Controls.Add(UserTextBox);
            Controls.Add(UsernameLabel);
            Controls.Add(IPTextBox);
            Controls.Add(IPLabel);
            Controls.Add(ConnectButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "DBConnectForm";
            Text = "Connexion à la base de données";
            Load += DBConnectForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ConnectButton;
        private Label IPLabel;
        private TextBox IPTextBox;
        private Label UsernameLabel;
        private TextBox UserTextBox;
        private Label PasswordLabel;
        private TextBox PasswordTextBox;
        private TextBox PortTextBox;
        private Label PortLabel;
        private TextBox DatabaseTextBox;
        private Label DatabaseLabel;
    }
}