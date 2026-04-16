using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetCsharp {
    public partial class DBConnectForm : Form
    {
        public DBConnectForm() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (IPTextBox.Text == "") {
                System.Windows.Forms.MessageBox.Show("Veuillez entrer une IP", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (PortTextBox.Text == "") {
                System.Windows.Forms.MessageBox.Show("Veuillez entrer un port", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (UserTextBox.Text == "") {
                System.Windows.Forms.MessageBox.Show("Veuillez entrer un nom d'utilisateur", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (DatabaseTextBox.Text == "") {
                System.Windows.Forms.MessageBox.Show("Veuillez entrer un nom de base de données", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DBManager dbMgr = new DBManager(IPTextBox.Text, PortTextBox.Text, DatabaseTextBox.Text, UserTextBox.Text, PasswordTextBox.Text);
                if (dbMgr.TestConnection()) {
                    string connectionString = $"Server={IPTextBox.Text};Port={PortTextBox.Text};User Id={UserTextBox.Text};Password={PasswordTextBox.Text};Database={DatabaseTextBox.Text};";

                    if (this.Owner is MainForm mainForm)
                    {
                        mainForm.SetConnectionString(connectionString);
                    }

                    this.Close();
                } else {
                    System.Windows.Forms.MessageBox.Show("Connexion impossible, veuillez vérifier les identifants.", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void DBConnectForm_Load(object sender, EventArgs e)
        {

        }
    }
}