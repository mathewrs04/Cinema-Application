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
    public partial class FormDaftarKelompok : Form
    {
        
        public FormDaftarKelompok()
        {
            InitializeComponent();
        }
        List<Kelompok> listKelompok = new List<Kelompok>();

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahKelompok frm = new FormTambahKelompok();
            frm.Owner = this;
            frm.Show();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void FormDaftarKelompok_Load(object sender, EventArgs e)
        {
            listKelompok = Kelompok.BacaData();
            dataGridViewKelompok.Columns.Clear();
            if (listKelompok.Count > 0)
            {
                dataGridViewKelompok.DataSource   = listKelompok;
                if (dataGridViewKelompok.ColumnCount == 2)
                {
                    DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                    bcol2.HeaderText = "Aksi";
                    bcol2.Text = "hapus";
                    bcol2.Name = "btnHapusGrid";
                    bcol2.UseColumnTextForButtonValue = true;
                    dataGridViewKelompok.Columns.Add(bcol2);
                }
            }
            else
            {
                dataGridViewKelompok.DataSource = null;
            }
        }

        private void dataGridViewKelompok_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewKelompok.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                string kodeHapus = dataGridViewKelompok.CurrentRow.Cells["Id"].Value.ToString();
                string namaHapus = dataGridViewKelompok.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + kodeHapus + " - " + namaHapus + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                Kelompok kel = Kelompok.AmbilDataByKode(int.Parse(kodeHapus));

                if (hasil == DialogResult.Yes)
                {
                    Boolean hapus = Kelompok.HapusData(kel);
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarKelompok_Load(sender, e);
                        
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
