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
    public partial class FormDaftarKonsumen : Form
    {
        List<Konsumen> listKonsumen = new List<Konsumen>();
        
        public FormDaftarKonsumen()
        {
            InitializeComponent();
        }

        public void FormDaftarKonsumen_Load(object sender, EventArgs e)
        {
            listKonsumen = Konsumen.BacaData("", "");
            FormatDataGrid();

            TampilDataGrid();

            if (dataGridViewKonsumen.ColumnCount == 7)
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
                dataGridViewKonsumen.Columns.Add(bcol);


                DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                bcol2.HeaderText = "Aksi";
                bcol2.Text = "hapus";
                bcol2.Name = "btnHapusGrid";
                bcol2.UseColumnTextForButtonValue = true;
                dataGridViewKonsumen.Columns.Add(bcol2);
            }
        }

        private void textBoxAtribut_TextChanged(object sender, EventArgs e)
        {
            string namaAttribute = "";
            if(comboBoxCari.Text == "Nama")
            {
                namaAttribute = "nama";
            }
            else if (comboBoxCari.Text == "Email")
            {
                namaAttribute = "email";
            }
            else if (comboBoxCari.Text == "NoHandphone")
            {
                namaAttribute = "no_hp";
            }
            else if (comboBoxCari.Text == "Gender")
            {
                namaAttribute = "gender";
            }
            else if (comboBoxCari.Text == "Username")
            {
                namaAttribute = "username";
            }

            listKonsumen = Konsumen.BacaData(namaAttribute, textBoxAtribut.Text);

            TampilDataGrid();

        }
        private void TampilDataGrid()
        {
            dataGridViewKonsumen.Rows.Clear();

            if (listKonsumen.Count > 0)
            {
                foreach (Konsumen kon in listKonsumen)
                {
                    dataGridViewKonsumen.Rows.Add(kon.Id, kon.Nama, kon.Email, kon.NoHp, kon.Gender, kon.TglLahir, kon.Username);
                }
            }
            else
            {
                dataGridViewKonsumen.DataSource = null;
            }
        }
        private void FormatDataGrid()
        {
            dataGridViewKonsumen.Columns.Clear();

            dataGridViewKonsumen.Columns.Add("Id", "Id");
            dataGridViewKonsumen.Columns.Add("Nama", "Nama Konsumen");
            dataGridViewKonsumen.Columns.Add("Email", "Email");
            dataGridViewKonsumen.Columns.Add("No_HP", "No Handphone");
            dataGridViewKonsumen.Columns.Add("Gender", "Gender");
            dataGridViewKonsumen.Columns.Add("TglLahir", "Tgl Lahir");
            dataGridViewKonsumen.Columns.Add("Username", "Username");


            dataGridViewKonsumen.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["Nama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["Email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["No_HP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["Gender"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["TglLahir"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewKonsumen.Columns["Username"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewKonsumen.AllowUserToAddRows = false;
            dataGridViewKonsumen.ReadOnly = true;
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
      

        private void dataGridViewKonsumen_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Ubah
            if (e.ColumnIndex == dataGridViewKonsumen.Columns["btnUbahGrid"].Index && e.RowIndex >= 0)
            {
                string IdHapus = dataGridViewKonsumen.CurrentRow.Cells["Id"].Value.ToString();

                Konsumen kon = Konsumen.AmbilDataByKode(int.Parse(IdHapus));

                FormUbahKonsumen frmUbah = new FormUbahKonsumen();
                frmUbah.Owner = this;
                frmUbah.Show();

                frmUbah.textBoxID.Text = kon.Id.ToString();
                frmUbah.textBoxNama.Text = kon.Nama;
                frmUbah.textBoxEmail.Text = kon.Email;
                frmUbah.textBoxNoHp.Text = kon.NoHp;
                frmUbah.textBoxUsername.Text = kon.Username;
                frmUbah.dateTimePickerTglLahir.Value = kon.TglLahir;
                if (kon.Gender == "L")
                {
                    frmUbah.radioButtonLaki.Checked = true;
                }
                else
                {
                    frmUbah.radioButtonPerempuan.Checked = false;
                }
                
            }
            //Hapus
            if (e.ColumnIndex == dataGridViewKonsumen.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                string IdHapus = dataGridViewKonsumen.CurrentRow.Cells["Id"].Value.ToString();
                string namaHapus = dataGridViewKonsumen.CurrentRow.Cells["Nama"].Value.ToString();

                Konsumen kon = Konsumen.AmbilDataByKode(int.Parse(IdHapus));

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + namaHapus + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = Konsumen.HapusData(int.Parse(IdHapus));
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarKonsumen_Load(buttonKeluar, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahKonsumen frmKon = new FormTambahKonsumen();
            frmKon.Owner = this;
            frmKon.ShowDialog();
        }
    }
}
