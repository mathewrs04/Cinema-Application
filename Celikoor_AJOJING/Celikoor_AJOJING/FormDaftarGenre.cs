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
    public partial class FormDaftarGenre : Form
    {
        List<Genre> listGenre = new List<Genre>();
        public FormDaftarGenre()
        {
            InitializeComponent();
        }

        public void FormDaftarGenre_Load(object sender, EventArgs e)
        {
            listGenre = Genre.BacaData("", "");

            FormatDataGrid();

            TampilDataGrid();
            if (dataGridViewGenre.ColumnCount == 3)
            {
                DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                bcol2.HeaderText = "Aksi";
                bcol2.Text = "hapus";
                bcol2.Name = "btnHapusGrid";
                bcol2.UseColumnTextForButtonValue = true;
                dataGridViewGenre.Columns.Add(bcol2);
            }
        }
        private void FormatDataGrid()
        {
            dataGridViewGenre.Columns.Clear();

            dataGridViewGenre.Columns.Add("Id", "Id");
            dataGridViewGenre.Columns.Add("Nama", "Nama");
            dataGridViewGenre.Columns.Add("Deskripsi", "Deskripsi");

            dataGridViewGenre.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewGenre.Columns["Nama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewGenre.Columns["Deskripsi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;


            dataGridViewGenre.AllowUserToAddRows = false;
            dataGridViewGenre.ReadOnly = true;
        }
        private void TampilDataGrid()
        {
            dataGridViewGenre.Rows.Clear();

            if (listGenre.Count > 0)
            {
                foreach (Genre gen in listGenre)
                {
                    dataGridViewGenre.Rows.Add(gen.Id, gen.Nama, gen.Deskripsi);
                }
            }
            else
            {
                dataGridViewGenre.DataSource = null;
            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahGenre frmTmbh = new FormTambahGenre();
            frmTmbh.Owner = this;
            frmTmbh.ShowDialog();
        }

        private void dataGridViewGenre_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

             if (e.ColumnIndex == dataGridViewGenre.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
             {
                string kodeHapus = dataGridViewGenre.CurrentRow.Cells["Id"].Value.ToString();
                string namaHapus = dataGridViewGenre.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + kodeHapus + " - " + namaHapus + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


                if (hasil == DialogResult.Yes)
                {
                    Boolean hapus = Genre.HapusData(int.Parse(kodeHapus));
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarGenre_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
             }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
