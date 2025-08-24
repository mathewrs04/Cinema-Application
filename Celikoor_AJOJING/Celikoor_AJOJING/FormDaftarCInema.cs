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
    public partial class FormDaftarCInema : Form
    {
        public List<Cinema> listCinema = new List<Cinema>();
        public FormDaftarCInema()
        {
            InitializeComponent();
        }

       public void FormDaftarCInema_Load(object sender, EventArgs e)
        {
            listCinema = Cinema.BacaData();
            FormatDataGrid();
            TampilDataGrid();

            if (dataGridViewCinema.ColumnCount == 5)
            {
                DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                bcol2.HeaderText = "Aksi";
                bcol2.Text = "hapus";
                bcol2.Name = "btnHapus";
                bcol2.UseColumnTextForButtonValue = true;
                dataGridViewCinema.Columns.Add(bcol2);
            }
        }
        
        private void TampilDataGrid()
        {
            dataGridViewCinema.Rows.Clear();
            if (listCinema.Count > 0)
            {
                foreach (Cinema cin in listCinema)
                {
                    dataGridViewCinema.Rows.Add(cin.Id, cin.NamaCabang, cin.Alamat, cin.Tgl, cin.Kota);
                }

            }
            else
            {
                dataGridViewCinema.DataSource = null;
            }
        }
        private void FormatDataGrid()
        {
            dataGridViewCinema.Columns.Clear();

            dataGridViewCinema.Columns.Add("Id", "Id");
            dataGridViewCinema.Columns.Add("NamaCabang", "Nama Cabang");
            dataGridViewCinema.Columns.Add("Alamat", "Alamat");
            dataGridViewCinema.Columns.Add("TanggalDibuka", "Tanggal Dibuka");
            dataGridViewCinema.Columns.Add("Kota", "Kota");

            dataGridViewCinema.Columns["NamaCabang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCinema.Columns["Alamat"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCinema.Columns["TanggalDibuka"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCinema.Columns["Kota"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewCinema.AllowUserToAddRows = false;
            dataGridViewCinema.ReadOnly = true;
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahCinema frm = new FormTambahCinema();
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void dataGridViewCinema_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewCinema.Columns["btnHapus"].Index && e.RowIndex >= 0)
            {
                string IdHapus = dataGridViewCinema.CurrentRow.Cells["Id"].Value.ToString();
                string nama = dataGridViewCinema.CurrentRow.Cells["NamaCabang"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + nama + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = Cinema.HapusData(IdHapus);
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarCInema_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
            }
        }
    }
}
