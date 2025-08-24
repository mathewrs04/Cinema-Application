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
    public partial class FormDaftarFilm : Form
    {
        List<GenreFilm> listGenreFilm = new List<GenreFilm>();
        List<Genre> listGenre = new List<Genre>();
        List<Film> listFilm = new List<Film>();
        string imagePath = "D:\\Downloads\\";
        public FormDaftarFilm()
        {
            InitializeComponent();
        }

        public void FormDaftarFilm_Load(object sender, EventArgs e)
        {
            listFilm = Film.BacaData("", "");

            FormatDataGrid();

            TampilDataGrid();

            if (dataGridViewFilm.ColumnCount == 5)
            {
                
                DataGridViewButtonColumn bcol = new DataGridViewButtonColumn();
                bcol.HeaderText = "Aksi";
                bcol.Text = "ubah";
                bcol.Name = "btnUbahGrid";
                bcol.UseColumnTextForButtonValue = true;
                dataGridViewFilm.Columns.Add(bcol);


                DataGridViewButtonColumn bcol2 = new DataGridViewButtonColumn();
                bcol2.HeaderText = "Aksi";
                bcol2.Text = "hapus";
                bcol2.Name = "btnHapusGrid";
                bcol2.UseColumnTextForButtonValue = true;
                dataGridViewFilm.Columns.Add(bcol2);
            }
        }

        private void TampilDataGrid()
        {
            dataGridViewFilm.Rows.Clear();

            if (listFilm.Count > 0)
            {
                foreach (Film film in listFilm)
                {
                    dataGridViewFilm.Rows.Add(film.Id, film.Judul, film.Kelompok.Nama, film.Bahasa, film.DiskonNominal);
                }
            }
            else
            {
                dataGridViewFilm.DataSource = null;
            }
        }

        private void FormatDataGrid()
        {
            dataGridViewFilm.Columns.Clear();

            dataGridViewFilm.Columns.Add("Id", "Id");
            dataGridViewFilm.Columns.Add("Judul", "Judul");
            dataGridViewFilm.Columns.Add("Kelompok", "Kelompok");
            dataGridViewFilm.Columns.Add("Bahasa", "Bahasa");
            dataGridViewFilm.Columns.Add("Diskon", "Diskon");

            dataGridViewFilm.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewFilm.Columns["Judul"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewFilm.Columns["Kelompok"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewFilm.Columns["Bahasa"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewFilm.Columns["Diskon"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dataGridViewFilm.AllowUserToAddRows = false;
            dataGridViewFilm.ReadOnly = true;
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            FormTambahFilm frm = new FormTambahFilm();
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void dataGridViewFilm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewFilm.Columns["btnUbahGrid"].Index && e.RowIndex >= 0)
            {
                string Id = dataGridViewFilm.CurrentRow.Cells["Id"].Value.ToString();
                string id = "id";

                Film film = Film.BacaId(id,Id);
                
                List<Genre> listGen = Genre.BacaData("", "");
                FormUbahFilm frmFilm = new FormUbahFilm();
                //listFilm = Film.BacaData("", "");
                frmFilm.Owner = this;
                frmFilm.film = Film.BacaId(id, Id);

                List<Kelompok> listKel = Kelompok.BacaData();
                foreach (Kelompok kel in listKel)
                {
                    frmFilm.comboBoxKelompok.Items.Add(kel);
                }

                List<Genre> listGenre = Genre.BacaData("", "");
                foreach (Genre gen in listGen)
                {
                    frmFilm.comboBoxGenre.Items.Add(gen);
                }
                frmFilm.textBoxJudul.Text = film.Judul;
                frmFilm.textBoxTahun.Text = film.Tahun.ToString();
                frmFilm.textBoxDurasi.Text = film.Durasi.ToString();
                
                frmFilm.pictureBoxCoverImage.ImageLocation = imagePath + film.CoverImage;
                frmFilm.pictureBoxCoverImage.SizeMode = PictureBoxSizeMode.StretchImage;
                frmFilm.textBoxGambar.Text = imagePath + film.CoverImage;



                if (film.IsSubIndo == 1)
                {
                    frmFilm.checkBoxIsSub.Checked = true;
                }
                else
                {
                    frmFilm.checkBoxIsSub.Checked = false;
                }
                

                frmFilm.textBoxSinopsis.Text = film.Sinopsis;
                frmFilm.textBoxDiskon.Text = film.DiskonNominal.ToString();
                frmFilm.ShowDialog();

                


            }
            if (e.ColumnIndex == dataGridViewFilm.Columns["btnHapusGrid"].Index && e.RowIndex >= 0)
            {
                string kodeHapus = dataGridViewFilm.CurrentRow.Cells["Id"].Value.ToString();
                string judulHapus = dataGridViewFilm.CurrentRow.Cells["Judul"].Value.ToString();

                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus " + kodeHapus + " - " + judulHapus + "?"
                    , "HAPUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


                if (hasil == DialogResult.Yes)
                {
                    Boolean hapus = GenreFilm.HapusData(kodeHapus);
                    if (hapus == true)
                    {
                        Boolean hps = Film.HapusData(int.Parse(kodeHapus));
                        if (hps == true)
                        {
                            MessageBox.Show("Penghapusan Data Berhasil");
                            FormDaftarFilm_Load(sender, e);
                        }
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
