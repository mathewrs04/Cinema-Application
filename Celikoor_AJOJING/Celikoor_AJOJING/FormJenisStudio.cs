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
    public partial class FormJenisStudio : Form
    {
        public List<JenisStudio> listJenisStud = new List<JenisStudio>();
        public FormJenisStudio()
        {
            InitializeComponent();
        }

        public void FormJenisStudio_Load(object sender, EventArgs e)
        {
            listJenisStud = JenisStudio.BacaData();

            if (listJenisStud.Count > 0)
            {

                dataGridViewJenisStudio.DataSource = listJenisStud;

                if (dataGridViewJenisStudio.ColumnCount == 3)
                {
                    DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                    bcol2.HeaderText = "Aksi";
                    bcol2.Text = "hapus";
                    bcol2.Name = "btnHapusGrid";
                    bcol2.UseColumnTextForButtonValue = true;
                    dataGridViewJenisStudio.Columns.Add(bcol2);
                }
            }
            else
            {
                dataGridViewJenisStudio.DataSource = null;
            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahJenisStudio frmJS = new FormTambahJenisStudio();
            frmJS.Owner = this;
            frmJS.ShowDialog();
        }

        private void dataGridViewJenisStudio_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewJenisStudio.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                int IdHapus = int.Parse(dataGridViewJenisStudio.CurrentRow.Cells["Id"].Value.ToString());
                string nama = dataGridViewJenisStudio.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + nama + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = JenisStudio.HapusData(IdHapus);
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormJenisStudio_Load(sender, e);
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
