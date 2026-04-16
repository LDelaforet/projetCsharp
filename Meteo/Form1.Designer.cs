namespace ProjetCsharp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnAddFavorite = new Button();
            btnSearch = new Button();
            txtCity = new TextBox();
            lblCurrent = new Label();
            lblDescription = new Label();
            lblStatus = new Label();
            dgvForecast = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colMinTemp = new DataGridViewTextBoxColumn();
            colMaxTemp = new DataGridViewTextBoxColumn();
            colHumidity = new DataGridViewTextBoxColumn();
            colCloud = new DataGridViewTextBoxColumn();
            colWind = new DataGridViewTextBoxColumn();
            colIcon = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            pnlRight = new Panel();
            dgvFavoritesWeather = new DataGridView();
            colFavCity = new DataGridViewTextBoxColumn();
            colFavTemp = new DataGridViewTextBoxColumn();
            colFavHumidity = new DataGridViewTextBoxColumn();
            colFavCloud = new DataGridViewTextBoxColumn();
            colFavWind = new DataGridViewTextBoxColumn();
            colFavIcon = new DataGridViewTextBoxColumn();
            colFavDesc = new DataGridViewTextBoxColumn();
            lstFavorites = new ListBox();
            pnlFavoriteActions = new Panel();
            btnRefreshFavoritesWeather = new Button();
            btnRemoveFavorite = new Button();
            lblFavorites = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvForecast).BeginInit();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFavoritesWeather).BeginInit();
            pnlFavoriteActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTop.Controls.Add(btnAddFavorite);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(txtCity);
            pnlTop.Location = new Point(12, 12);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(723, 42);
            pnlTop.TabIndex = 0;
            // 
            // btnAddFavorite
            // 
            btnAddFavorite.Location = new Point(379, 8);
            btnAddFavorite.Name = "btnAddFavorite";
            btnAddFavorite.Size = new Size(140, 27);
            btnAddFavorite.TabIndex = 2;
            btnAddFavorite.Text = "Ajouter aux favoris";
            btnAddFavorite.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(273, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 27);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Rechercher";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(3, 10);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(264, 23);
            txtCity.TabIndex = 0;
            // 
            // lblCurrent
            // 
            lblCurrent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCurrent.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCurrent.Location = new Point(12, 57);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(723, 46);
            lblCurrent.TabIndex = 1;
            lblCurrent.Text = "-";
            // 
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDescription.Font = new Font("Segoe UI Emoji", 14F);
            lblDescription.Location = new Point(12, 103);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(723, 35);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "-";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.Location = new Point(12, 138);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(723, 23);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Prêt";
            // 
            // dgvForecast
            // 
            dgvForecast.AllowUserToAddRows = false;
            dgvForecast.AllowUserToDeleteRows = false;
            dgvForecast.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvForecast.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvForecast.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvForecast.Columns.AddRange(new DataGridViewColumn[] { colDate, colMinTemp, colMaxTemp, colHumidity, colCloud, colWind, colIcon, colDescription });
            dgvForecast.Location = new Point(12, 164);
            dgvForecast.Name = "dgvForecast";
            dgvForecast.ReadOnly = true;
            dgvForecast.RowHeadersVisible = false;
            dgvForecast.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvForecast.Size = new Size(723, 385);
            dgvForecast.TabIndex = 4;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colMinTemp
            // 
            colMinTemp.HeaderText = "Temp. min (°C)";
            colMinTemp.Name = "colMinTemp";
            colMinTemp.ReadOnly = true;
            // 
            // colMaxTemp
            // 
            colMaxTemp.HeaderText = "Temp. max (°C)";
            colMaxTemp.Name = "colMaxTemp";
            colMaxTemp.ReadOnly = true;
            // 
            // colHumidity
            // 
            colHumidity.HeaderText = "Humidité (%)";
            colHumidity.Name = "colHumidity";
            colHumidity.ReadOnly = true;
            // 
            // colCloud
            // 
            colCloud.HeaderText = "Nuages (%)";
            colCloud.Name = "colCloud";
            colCloud.ReadOnly = true;
            // 
            // colWind
            // 
            colWind.HeaderText = "Vent max (km/h)";
            colWind.Name = "colWind";
            colWind.ReadOnly = true;
            // 
            // colIcon
            // 
            colIcon.HeaderText = "Icône";
            colIcon.Name = "colIcon";
            colIcon.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // pnlRight
            // 
            pnlRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlRight.Controls.Add(dgvFavoritesWeather);
            pnlRight.Controls.Add(lstFavorites);
            pnlRight.Controls.Add(pnlFavoriteActions);
            pnlRight.Controls.Add(lblFavorites);
            pnlRight.Location = new Point(741, 12);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(247, 537);
            pnlRight.TabIndex = 5;
            // 
            // dgvFavoritesWeather
            // 
            dgvFavoritesWeather.AllowUserToAddRows = false;
            dgvFavoritesWeather.AllowUserToDeleteRows = false;
            dgvFavoritesWeather.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavoritesWeather.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFavoritesWeather.Columns.AddRange(new DataGridViewColumn[] { colFavCity, colFavTemp, colFavHumidity, colFavCloud, colFavWind, colFavIcon, colFavDesc });
            dgvFavoritesWeather.Dock = DockStyle.Bottom;
            dgvFavoritesWeather.Location = new Point(0, 322);
            dgvFavoritesWeather.Name = "dgvFavoritesWeather";
            dgvFavoritesWeather.ReadOnly = true;
            dgvFavoritesWeather.RowHeadersVisible = false;
            dgvFavoritesWeather.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavoritesWeather.Size = new Size(247, 215);
            dgvFavoritesWeather.TabIndex = 3;
            // 
            // colFavCity
            // 
            colFavCity.HeaderText = "Ville";
            colFavCity.Name = "colFavCity";
            colFavCity.ReadOnly = true;
            // 
            // colFavTemp
            // 
            colFavTemp.HeaderText = "Temp (°C)";
            colFavTemp.Name = "colFavTemp";
            colFavTemp.ReadOnly = true;
            // 
            // colFavHumidity
            // 
            colFavHumidity.HeaderText = "Humidité (%)";
            colFavHumidity.Name = "colFavHumidity";
            colFavHumidity.ReadOnly = true;
            // 
            // colFavCloud
            // 
            colFavCloud.HeaderText = "Nuages (%)";
            colFavCloud.Name = "colFavCloud";
            colFavCloud.ReadOnly = true;
            // 
            // colFavWind
            // 
            colFavWind.HeaderText = "Vent (km/h)";
            colFavWind.Name = "colFavWind";
            colFavWind.ReadOnly = true;
            // 
            // colFavIcon
            // 
            colFavIcon.HeaderText = "Icône";
            colFavIcon.Name = "colFavIcon";
            colFavIcon.ReadOnly = true;
            // 
            // colFavDesc
            // 
            colFavDesc.HeaderText = "Description";
            colFavDesc.Name = "colFavDesc";
            colFavDesc.ReadOnly = true;
            // 
            // lstFavorites
            // 
            lstFavorites.Dock = DockStyle.Fill;
            lstFavorites.FormattingEnabled = true;
            lstFavorites.ItemHeight = 15;
            lstFavorites.Location = new Point(0, 28);
            lstFavorites.Name = "lstFavorites";
            lstFavorites.Size = new Size(247, 259);
            lstFavorites.TabIndex = 1;
            // 
            // pnlFavoriteActions
            // 
            pnlFavoriteActions.Controls.Add(btnRefreshFavoritesWeather);
            pnlFavoriteActions.Controls.Add(btnRemoveFavorite);
            pnlFavoriteActions.Dock = DockStyle.Bottom;
            pnlFavoriteActions.Location = new Point(0, 287);
            pnlFavoriteActions.Name = "pnlFavoriteActions";
            pnlFavoriteActions.Size = new Size(247, 35);
            pnlFavoriteActions.TabIndex = 2;
            // 
            // btnRefreshFavoritesWeather
            // 
            btnRefreshFavoritesWeather.Location = new Point(107, 5);
            btnRefreshFavoritesWeather.Name = "btnRefreshFavoritesWeather";
            btnRefreshFavoritesWeather.Size = new Size(120, 25);
            btnRefreshFavoritesWeather.TabIndex = 1;
            btnRefreshFavoritesWeather.Text = "Météo favoris";
            btnRefreshFavoritesWeather.UseVisualStyleBackColor = true;
            // 
            // btnRemoveFavorite
            // 
            btnRemoveFavorite.Location = new Point(3, 5);
            btnRemoveFavorite.Name = "btnRemoveFavorite";
            btnRemoveFavorite.Size = new Size(98, 25);
            btnRemoveFavorite.TabIndex = 0;
            btnRemoveFavorite.Text = "Supprimer";
            btnRemoveFavorite.UseVisualStyleBackColor = true;
            // 
            // lblFavorites
            // 
            lblFavorites.Dock = DockStyle.Top;
            lblFavorites.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFavorites.Location = new Point(0, 0);
            lblFavorites.Name = "lblFavorites";
            lblFavorites.Size = new Size(247, 28);
            lblFavorites.TabIndex = 0;
            lblFavorites.Text = "Favoris";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 561);
            Controls.Add(pnlRight);
            Controls.Add(dgvForecast);
            Controls.Add(lblStatus);
            Controls.Add(lblDescription);
            Controls.Add(lblCurrent);
            Controls.Add(pnlTop);
            MinimumSize = new Size(900, 560);
            Name = "Form1";
            Text = "Application météo";
            ((System.ComponentModel.ISupportInitialize)dgvForecast).EndInit();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFavoritesWeather).EndInit();
            pnlFavoriteActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAddFavorite;
        private Button btnSearch;
        private TextBox txtCity;
        private Label lblCurrent;
        private Label lblDescription;
        private Label lblStatus;
        private DataGridView dgvForecast;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colMinTemp;
        private DataGridViewTextBoxColumn colMaxTemp;
        private DataGridViewTextBoxColumn colHumidity;
        private DataGridViewTextBoxColumn colCloud;
        private DataGridViewTextBoxColumn colWind;
        private DataGridViewTextBoxColumn colIcon;
        private DataGridViewTextBoxColumn colDescription;
        private Panel pnlRight;
        private DataGridView dgvFavoritesWeather;
        private DataGridViewTextBoxColumn colFavCity;
        private DataGridViewTextBoxColumn colFavTemp;
        private DataGridViewTextBoxColumn colFavHumidity;
        private DataGridViewTextBoxColumn colFavCloud;
        private DataGridViewTextBoxColumn colFavWind;
        private DataGridViewTextBoxColumn colFavIcon;
        private DataGridViewTextBoxColumn colFavDesc;
        private ListBox lstFavorites;
        private Panel pnlFavoriteActions;
        private Button btnRefreshFavoritesWeather;
        private Button btnRemoveFavorite;
        private Label lblFavorites;
    }
}
