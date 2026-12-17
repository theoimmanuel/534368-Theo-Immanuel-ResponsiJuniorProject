namespace responsi534368
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblLogo = new Label();
            lblTitle = new Label();
            lblTracker = new Label();
            lblDataDev = new Label();
            lblPilProyek = new Label();
            lblStatus = new Label();
            lblDataKin = new Label();
            lblFitur = new Label();
            lblBug = new Label();
            lblKetFitur = new Label();
            lblKetBug = new Label();
            lblDaftarTim = new Label();
            dgvData = new DataGridView();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            tbFitur = new TextBox();
            tbBug = new TextBox();
            tbNamaDev = new TextBox();
            cbProyek = new ComboBox();
            cbKontrak = new ComboBox();
            lblNamaDev = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BorderStyle = BorderStyle.FixedSingle;
            lblLogo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.Location = new Point(28, 18);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(55, 23);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "LOGO";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(270, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(106, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "[App Title]";
            // 
            // lblTracker
            // 
            lblTracker.AutoSize = true;
            lblTracker.Font = new Font("Segoe UI", 11F);
            lblTracker.Location = new Point(192, 37);
            lblTracker.Name = "lblTracker";
            lblTracker.Size = new Size(256, 20);
            lblTracker.TabIndex = 2;
            lblTracker.Text = "Developer Team Performance Tracker";
            // 
            // lblDataDev
            // 
            lblDataDev.AutoSize = true;
            lblDataDev.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataDev.Location = new Point(27, 77);
            lblDataDev.Name = "lblDataDev";
            lblDataDev.Size = new Size(114, 17);
            lblDataDev.TabIndex = 3;
            lblDataDev.Text = "DATA DEVELOPER";
            // 
            // lblPilProyek
            // 
            lblPilProyek.AutoSize = true;
            lblPilProyek.Font = new Font("Segoe UI", 10F);
            lblPilProyek.Location = new Point(27, 148);
            lblPilProyek.Name = "lblPilProyek";
            lblPilProyek.Size = new Size(115, 19);
            lblPilProyek.TabIndex = 5;
            lblPilProyek.Text = "Pilih Proyek        :";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(27, 182);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(114, 19);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status Kontrak   :";
            // 
            // lblDataKin
            // 
            lblDataKin.AutoSize = true;
            lblDataKin.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataKin.Location = new Point(27, 221);
            lblDataKin.Name = "lblDataKin";
            lblDataKin.Size = new Size(95, 17);
            lblDataKin.TabIndex = 7;
            lblDataKin.Text = "DATA KINERJA";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Font = new Font("Segoe UI", 10F);
            lblFitur.Location = new Point(27, 256);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(112, 19);
            lblFitur.TabIndex = 8;
            lblFitur.Text = "Fitur Selesai       :";
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Font = new Font("Segoe UI", 10F);
            lblBug.Location = new Point(26, 294);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(111, 19);
            lblBug.TabIndex = 9;
            lblBug.Text = "Jumlah Bug       :";
            // 
            // lblKetFitur
            // 
            lblKetFitur.AutoSize = true;
            lblKetFitur.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblKetFitur.Location = new Point(310, 258);
            lblKetFitur.Name = "lblKetFitur";
            lblKetFitur.Size = new Size(188, 17);
            lblKetFitur.TabIndex = 10;
            lblKetFitur.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // lblKetBug
            // 
            lblKetBug.AutoSize = true;
            lblKetBug.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblKetBug.Location = new Point(310, 296);
            lblKetBug.Name = "lblKetBug";
            lblKetBug.Size = new Size(186, 17);
            lblKetBug.TabIndex = 11;
            lblKetBug.Text = "(Jumlah bug yang ditemukan)";
            // 
            // lblDaftarTim
            // 
            lblDaftarTim.AutoSize = true;
            lblDaftarTim.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaftarTim.Location = new Point(28, 373);
            lblDaftarTim.Name = "lblDaftarTim";
            lblDaftarTim.Size = new Size(156, 17);
            lblDaftarTim.TabIndex = 12;
            lblDaftarTim.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(31, 393);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(458, 150);
            dgvData.TabIndex = 13;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI", 9F);
            btnInsert.Location = new Point(28, 335);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(114, 23);
            btnInsert.TabIndex = 14;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(176, 335);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(116, 23);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(323, 335);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 23);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(171, 256);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(121, 23);
            tbFitur.TabIndex = 17;
            // 
            // tbBug
            // 
            tbBug.Location = new Point(171, 293);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(121, 23);
            tbBug.TabIndex = 18;
            // 
            // tbNamaDev
            // 
            tbNamaDev.Location = new Point(171, 113);
            tbNamaDev.Name = "tbNamaDev";
            tbNamaDev.Size = new Size(121, 23);
            tbNamaDev.TabIndex = 19;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(171, 147);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(121, 23);
            cbProyek.TabIndex = 20;
            cbProyek.SelectedIndexChanged += cbProyek_SelectedIndexChanged;
            // 
            // cbKontrak
            // 
            cbKontrak.FormattingEnabled = true;
            cbKontrak.Location = new Point(171, 179);
            cbKontrak.Name = "cbKontrak";
            cbKontrak.Size = new Size(121, 23);
            cbKontrak.TabIndex = 21;
            cbKontrak.SelectedIndexChanged += cbKontrak_SelectedIndexChanged;
            // 
            // lblNamaDev
            // 
            lblNamaDev.AutoSize = true;
            lblNamaDev.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNamaDev.Location = new Point(27, 114);
            lblNamaDev.Name = "lblNamaDev";
            lblNamaDev.Size = new Size(118, 17);
            lblNamaDev.TabIndex = 4;
            lblNamaDev.Text = "Nama Developer : ";
            lblNamaDev.Click += lblNamaDev_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 573);
            Controls.Add(cbKontrak);
            Controls.Add(cbProyek);
            Controls.Add(tbNamaDev);
            Controls.Add(tbBug);
            Controls.Add(tbFitur);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(dgvData);
            Controls.Add(lblDaftarTim);
            Controls.Add(lblKetBug);
            Controls.Add(lblKetFitur);
            Controls.Add(lblBug);
            Controls.Add(lblFitur);
            Controls.Add(lblDataKin);
            Controls.Add(lblStatus);
            Controls.Add(lblPilProyek);
            Controls.Add(lblNamaDev);
            Controls.Add(lblDataDev);
            Controls.Add(lblTracker);
            Controls.Add(lblTitle);
            Controls.Add(lblLogo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogo;
        private Label lblTitle;
        private Label lblTracker;
        private Label lblDataDev;
        private Label lblPilProyek;
        private Label lblStatus;
        private Label lblDataKin;
        private Label lblFitur;
        private Label lblBug;
        private Label lblKetFitur;
        private Label lblKetBug;
        private Label lblDaftarTim;
        private DataGridView dgvData;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox tbFitur;
        private TextBox tbBug;
        private TextBox tbNamaDev;
        private ComboBox cbProyek;
        private ComboBox cbKontrak;
        private Label lblNamaDev;
    }
}
