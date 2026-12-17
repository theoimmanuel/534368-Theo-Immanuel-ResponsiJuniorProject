using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace responsi534368
{
    public partial class Form1 : Form // Inheritance
    {
        private readonly Repository _repo = new Repository();
        private int _selectedDevId = -1;
        public Form1()
        {
            InitializeComponent();
        }
        private void LoadProyek()
        {
            
            using var conn = _repo.CreateOpenConnection();
            using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek, client, budget", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                new Repository.Proyek
                {
                    ProyekId = r.GetInt32(0),
                    ProyekName = r.GetString(1)
                };
            }
        }
        private void RefreshGrid(int ProyekId)
        {
            using var conn = _repo.CreateOpenConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM developer WHERE developer.id_proyek = {ProyekId}", conn);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            dgvData.DataSource = dt;
            if (dgvData.Columns.Contains("id_proyek")) dgvData.Columns["id_proyek"].Visible = false;
            _selectedDevId = -1;
            tbNamaDev.Clear(); tbFitur.Clear(); tbBug.Clear();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _repo.EstablishConn();
            LoadProyek();
            RefreshGrid(0);
        }
        private void ExecuteSqlFunc(string sql, Action <NpgsqlCommand> addParams, string successMsg)
        {
            try
            {
                using var conn = _repo.CreateOpenConnection();
                using var cmd = new NpgsqlCommand(sql, conn);
                addParams(cmd);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                {
                    MessageBox.Show(successMsg, "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid((int)cbProyek.SelectedValue!);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblNamaDev_Click(object sender, EventArgs e)
        {

        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            _selectedDevId = Convert.ToInt32(row.Cells["id_proyek"].Value);
            tbNamaDev.Text = row.Cells["nama_dev"].Value.ToString();
            tbFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
            tbBug.Text = row.Cells["jumlah_bug"].Value.ToString();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void cbProyek_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProyek.SelectedIndex is int proyekId) RefreshGrid(proyekId);
        }

        private void cbKontrak_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
