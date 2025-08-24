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
    public partial class FormDaftarStudio : Form
    {
        public List<Studio> listStudio = new List<Studio>();
        public List<JenisStudio> ListJenStud = new List<JenisStudio>();

        public FormDaftarStudio()
        {
            InitializeComponent();
        }

        public void FormDaftarStudio_Load(object sender, EventArgs e)
        {
            listStudio = Studio.BacaData("", "");

            FormatDataGrid();
            if (dataGridViewStudio.ColumnCount == 7)
            {
                DataGridViewButtonColumn bcol = new DataGridViewButtonColumn();
                bcol.HeaderText = "Aksi";
                bcol.Text = "ubah";
                bcol.Name = "btnUbahGrid";
                bcol.UseColumnTextForButtonValue = true;
                dataGridViewStudio.Columns.Add(bcol);

                DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                bcol2.HeaderText = "Aksi";
                bcol2.Text = "hapus";
                bcol2.Name = "btnHapusGrid";
                bcol2.UseColumnTextForButtonValue = true;
                dataGridViewStudio.Columns.Add(bcol2);
            }
            TampilDataGrid();

        }

        private void TampilDataGrid()
        {
            dataGridViewStudio.Rows.Clear();

            if (listStudio.Count > 0)
            {
                foreach (Studio s in listStudio)
                {
                    dataGridViewStudio.Rows.Add(s.Id, s.Nama, s.Kapasitas, s.JenisStudio, s.Cinema, s.HargaWeekday, s.HargaWeekend);
                }
            }
            else
            {
                dataGridViewStudio.DataSource = null;
            }
        }
        private void FormatDataGrid()
        {
            dataGridViewStudio.Columns.Clear();

            dataGridViewStudio.Columns.Add("Id", "Id");
            dataGridViewStudio.Columns.Add("Nama", "Nama");
            dataGridViewStudio.Columns.Add("Kapasitas", "Kapasitas");
            dataGridViewStudio.Columns.Add("jenis_studio_id", "Jenis Studio");
            dataGridViewStudio.Columns.Add("cinema_id", "Cinema");
            dataGridViewStudio.Columns.Add("harga_weekday", "Harga Weekday");
            dataGridViewStudio.Columns.Add("harga_weekend", "Harga Weekend");

            dataGridViewStudio.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["Nama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["Kapasitas"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["jenis_studio_id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["cinema_id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["harga_weekday"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewStudio.Columns["harga_weekend"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewStudio.AllowUserToAddRows = false;
            dataGridViewStudio.ReadOnly = true;
        }

        private void textBoxAtribut_TextChanged(object sender, EventArgs e)
        {
            string namaAttribute = "";
            if (comboBoxCari.Text == "Id")
            {
                namaAttribute = "id";
            }
            else if (comboBoxCari.Text == "Nama")
            {
                namaAttribute = "nama";
            }
            else if (comboBoxCari.Text == "Kapasitas")
            {
                namaAttribute = "kapasitas";
            }
            else if (comboBoxCari.Text == "Jenis Studio")
            {
                namaAttribute = "jenis_Studio_id";
            }
            else if (comboBoxCari.Text == "Cinema")
            {
                namaAttribute = "cinema_id";
            }
            else if (comboBoxCari.Text == "Harga Weekday")
            {
                namaAttribute = "harga_weekday";
            }
            else if (comboBoxCari.Text == "Harga Weekend")
            {
                namaAttribute = "harga_weekend";
            }


            listStudio = Studio.BacaData(namaAttribute, textBoxAtribut.Text);

            TampilDataGrid();

        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahStudio frm = new FormTambahStudio();
            frm.Owner = this;
            frm.ShowDialog();          
            
        }

        private void dataGridViewStudio_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewStudio.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                int IdHapus = int.Parse(dataGridViewStudio.CurrentRow.Cells["Id"].Value.ToString());
                string nama = dataGridViewStudio.CurrentRow.Cells["Nama"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + IdHapus + " - " + nama + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {

                    Boolean hapus = Studio.HapusData(IdHapus.ToString()); ;
                    if (hapus == true)
                    {
                        MessageBox.Show("Penghapusan Data Berhasil");

                        FormDaftarStudio_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Penghapusan Data Gagal");
                    }
                }
            }
            if (e.ColumnIndex == dataGridViewStudio.Columns["btnUbahGrid"].Index && e.RowIndex >= 0)
            {
                string id = dataGridViewStudio.CurrentRow.Cells["Id"].Value.ToString();


                Studio studio = Studio.AmbilDataByKode(id);

                FormUbahStudio frmStudio = new FormUbahStudio();
                listStudio = Studio.BacaData("","");
                ListJenStud = JenisStudio.BacaData();
                frmStudio.Owner = this;
                

                FormDaftarCInema frmCine = new FormDaftarCInema();
                frmCine.listCinema = Cinema.BacaData();

                frmStudio.id = (studio.Id).ToString();
                frmStudio.textBoxNamaStudio.Text = studio.Nama;
                frmStudio.textBoxKapasitas.Text = studio.Kapasitas.ToString();
                frmStudio.comboBoxJenisStudio.DataSource = ListJenStud;
                frmStudio.comboBoxJenisStudio.DisplayMember = "Nama";
                frmStudio.comboBoxJenisStudio.DropDownStyle = ComboBoxStyle.DropDownList;


                frmStudio.comboBoxCinemas.DataSource = frmCine.listCinema;
                frmStudio.comboBoxCinemas.DisplayMember = "Nama";
                frmStudio.comboBoxCinemas.DropDownStyle = ComboBoxStyle.DropDownList;
                frmStudio.textBoxHargaWeekday.Text = studio.HargaWeekday.ToString();
                frmStudio.textBoxHargaWeekend.Text = studio.HargaWeekend.ToString();


                frmStudio.ShowDialog();
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxCari_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
