using Celikoor_LIB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Celikoor_AJOJING
{
    public partial class FormDaftarAktor : Form
    {
        List<Aktor> listAktor = new List<Aktor>();
        
        public FormDaftarAktor()
        {
            InitializeComponent();
        }

        private void FormatDataGrid()
        {
            dataGridViewAktor.Columns.Clear();

            dataGridViewAktor.Columns.Add("Id", "Id");
            dataGridViewAktor.Columns.Add("Nama", "Nama");
            dataGridViewAktor.Columns.Add("TglLahir", "Tanggal Lahir");
            dataGridViewAktor.Columns.Add("Gender", "Gender");
            dataGridViewAktor.Columns.Add("NegaraAsal", "Negara Asal");

            dataGridViewAktor.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewAktor.Columns["Nama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewAktor.Columns["TglLahir"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewAktor.Columns["Gender"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewAktor.Columns["NegaraAsal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewAktor.AllowUserToAddRows = false;
            dataGridViewAktor.ReadOnly = true;
        }

        private void TampilDataGrid()
        {
            dataGridViewAktor.Rows.Clear();

            if (listAktor.Count > 0)
            {
                foreach (Aktor aktor in listAktor)
                {
                    dataGridViewAktor.Rows.Add(aktor.Id, aktor.Nama, aktor.TglLahir, aktor.Gender, aktor.NegaraAsal);
                }
            }
            else
            {
                dataGridViewAktor.DataSource = null;
            }
        }

        public void FormDaftarAktor_Load(object sender, EventArgs e)
        {
            listAktor = Aktor.BacaData("", "");

            FormatDataGrid();

            TampilDataGrid();

            if (listAktor.Count > 0)
            {
                
                

                if (dataGridViewAktor.ColumnCount == 5)
                {
                    //Inisiasi object dengan tipe DataGridViewButtonColumn untuk membuat tombol pada kolom datagrid
                    DataGridViewButtonColumn bcol = new DataGridViewButtonColumn();
                    //Tentukan judul header dari kolom tombol
                    bcol.HeaderText = "Aksi";
                    //Tentukan text dari tombol yang dibuat
                    bcol.Text = "ubah";
                    //Tentukan nama dari tombol yang dibuat
                    bcol.Name = "btnUbahGrid";
                    bcol.UseColumnTextForButtonValue = true;
                    dataGridViewAktor.Columns.Add(bcol);

                    DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                    bcol2.HeaderText = "Aksi";
                    bcol2.Text = "hapus";
                    bcol2.Name = "btnHapusGrid";
                    bcol2.UseColumnTextForButtonValue = true;
                    dataGridViewAktor.Columns.Add(bcol2);
                }
            }
            else
            {
                dataGridViewAktor.DataSource = null;
            }
        }

        private void textBoxAtribut_TextChanged(object sender, EventArgs e)
        {
            string namaAttribute = "";
            if (comboBoxCari.Text == "Nama")
            {
                namaAttribute = "nama";
            }
            else if (comboBoxCari.Text == "TglLahir")
            {
                namaAttribute = "tgl_lahir";
            }
            else if (comboBoxCari.Text == "Gender")
            {
                namaAttribute = "gender";
            }
            else if (comboBoxCari.Text == "NegaraAsal")
            {
                namaAttribute = "negara_asal";
            }

            listAktor = Aktor.BacaData(namaAttribute, textBoxAtribut.Text);

            TampilDataGrid();
        }

        private void dataGridViewAktor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewAktor.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                int IdHapus = int.Parse(dataGridViewAktor.CurrentRow.Cells["Id"].Value.ToString());
                string nama = dataGridViewAktor.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + nama + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = Pegawai.HapusData(IdHapus);
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarAktor_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
            }
            if (e.ColumnIndex == dataGridViewAktor.Columns["btnUbahGrid"].Index && e.RowIndex >= 0)
            {
                string id = dataGridViewAktor.CurrentRow.Cells["Id"].Value.ToString();

                Aktor aktor = Aktor.AmbilDataByKode(id);

                FormUbahAktor frmAktor = new FormUbahAktor();
                frmAktor.Owner = this;
                
                frmAktor.id = (aktor.Id).ToString();
                frmAktor.textBoxNama.Text = aktor.Nama;
                frmAktor.dateTimePickerTglLahir.Value = aktor.TglLahir;

                string gender = aktor.Gender;
                if (gender == "L")
                {
                    frmAktor.radioButtonLaki.Checked = true;
                }
                else if (gender == "P")
                {
                    frmAktor.radioButtonPerempuan.Checked = true;
                }
                frmAktor.textBoxNegaraAsal.Text = aktor.NegaraAsal;
                frmAktor.ShowDialog();


            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahAktor frm = new FormTambahAktor();
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
