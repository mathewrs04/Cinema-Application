using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Celikoor_LIB;

namespace Celikoor_AJOJING
{
    public partial class FormDaftarPegawai : Form
    {
        public List<Pegawai> listPegawai = new List<Pegawai>();
        public FormDaftarPegawai()
        {
            InitializeComponent();
        }

        public void FormDaftarPegawai_Load(object sender, EventArgs e)
        {
            
            listPegawai = Pegawai.BacaData("", "");
            FormatDataGrid();
            TampilDataGrid();

            if (dataGridViewPegawai.ColumnCount == 5)
            {
                DataGridViewButtonColumn bcol = new DataGridViewButtonColumn();
                bcol.HeaderText = "Aksi";
                bcol.Text = "hapus";
                bcol.Name = "btnHapusGrid";
                bcol.UseColumnTextForButtonValue = true;
                dataGridViewPegawai.Columns.Add(bcol);
            }
        }

        private void dataGridViewPegawai_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewPegawai.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                int IdHapus = int.Parse(dataGridViewPegawai.CurrentRow.Cells["Id"].Value.ToString());
                string nama = dataGridViewPegawai.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + nama + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = Pegawai.HapusData(IdHapus);
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarPegawai_Load(buttonKeluar, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
            }
        }

        private void textBoxAtribut_TextChanged(object sender, EventArgs e)
        {
            string namaAttribute = "";
            if (comboBoxCari.Text == "Id")
            {
                namaAttribute = "id";
            }
            if (comboBoxCari.Text == "Nama")
            {
                namaAttribute = "nama";
            }
            else if (comboBoxCari.Text == "Email")
            {
                namaAttribute = "email";
            }
            else if (comboBoxCari.Text == "Username")
            {
                namaAttribute = "username";
            }
            else if (comboBoxCari.Text == "Roles")
            {
                namaAttribute = "roles";
            }

            listPegawai = Pegawai.BacaData(namaAttribute, textBoxAtribut.Text);

            TampilDataGrid();
        }
        private void FormatDataGrid()
        {
            dataGridViewPegawai.Columns.Clear();

            dataGridViewPegawai.Columns.Add("Id", "Id");
            dataGridViewPegawai.Columns.Add("Nama", "Nama Pegawai");
            dataGridViewPegawai.Columns.Add("Email", "Email");
            dataGridViewPegawai.Columns.Add("Username", "Username");
            dataGridViewPegawai.Columns.Add("Roles", "Roles");

            dataGridViewPegawai.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewPegawai.Columns["Nama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewPegawai.Columns["Username"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewPegawai.Columns["Roles"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewPegawai.AllowUserToAddRows = false;
            dataGridViewPegawai.ReadOnly = true;
        }
        private void TampilDataGrid()
        {
            dataGridViewPegawai.Rows.Clear();

            if (listPegawai.Count > 0)
            {
                foreach (Pegawai peg in listPegawai)
                {
                    dataGridViewPegawai.Rows.Add(peg.Id, peg.Nama, peg.Email, peg.Username, peg.Roles);
                }
            }
            else
            {
                dataGridViewPegawai.DataSource = null;
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahPegawai frm = new FormTambahPegawai();
            frm.Owner = this;
            frm.ShowDialog();
        }
    }
}
