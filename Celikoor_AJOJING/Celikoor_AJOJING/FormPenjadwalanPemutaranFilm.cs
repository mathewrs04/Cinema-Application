using Celikoor_LIB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Celikoor_AJOJING
{
    public partial class FormPenjadwalanPemutaranFilm : Form
    {
        Film selectedFilm = new Film();
        Studio selectedStudio = new Studio();
        List<string> listJamTayang = new List<string>();
        public FormPenjadwalanPemutaranFilm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size(1100, 810);
        }

        string imagePath = "D:\\Downloads\\";

        public SesiFilm sesis;
        public List<SesiFilm> listSesiFilms = new List<SesiFilm>();

        private void FormatDataGrid()
        {
            //kosongi semua kolom di datagridview
            dataGridViewJadwalFilm.Columns.Clear();

            //menambah kolom di datagridview
            dataGridViewJadwalFilm.Columns.Add("JudulFilm", "Judul Film");
            dataGridViewJadwalFilm.Columns.Add("Cinema", "Cinema");
            dataGridViewJadwalFilm.Columns.Add("Studio", "Studio");
            dataGridViewJadwalFilm.Columns.Add("Tanggal", "Tanggal");
            dataGridViewJadwalFilm.Columns.Add("Jam", "Jam");

            //agar lebar kolom dapat menyesuaikan panjang / isi data
            dataGridViewJadwalFilm.Columns["JudulFilm"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewJadwalFilm.Columns["Cinema"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewJadwalFilm.Columns["Studio"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewJadwalFilm.Columns["Tanggal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewJadwalFilm.Columns["Jam"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            
            //agar user tidak bisa menambah baris maupun mengetik langsung di datagridview
            dataGridViewJadwalFilm.AllowUserToAddRows = false;
            dataGridViewJadwalFilm.ReadOnly = true;
        }

        private void FormPenjadwalanPemutaranFilm_Load(object sender, EventArgs e)
        {
            List<Cinema> listCinema = Cinema.BacaData();
            comboBoxCinema.DataSource = listCinema;
            comboBoxCinema.DisplayMember = "NamaCinema";
            comboBoxCinema.DropDownStyle = ComboBoxStyle.DropDownList;

            List<Film> listFilm = Film.BacaData("", "");
            comboBoxFilm.DataSource = listFilm;
            comboBoxFilm.DisplayMember = "Judul";
            comboBoxFilm.DropDownStyle = ComboBoxStyle.DropDownList;

            FormatDataGrid();

            comboBoxStudio.SelectedItem = "";
        }

        private void comboBoxCinema_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cinema pilih = (Cinema)comboBoxCinema.SelectedItem;
            List<Studio> listStudio = Studio.BacaDataStudioFilm("cinemas_id", pilih.Id.ToString());
            comboBoxStudio.DataSource = listStudio;
            comboBoxStudio.DisplayMember = "Nama";
            comboBoxStudio.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void comboBoxJudul_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedFilm = (Film)comboBoxFilm.SelectedItem;
            pictureBoxCoverImage.ImageLocation = imagePath + selectedFilm.CoverImage;
            labelSinopsis.Text = selectedFilm.Sinopsis;
            labelDurasi.Text = selectedFilm.Durasi.ToString();
            labelKelompok.Text = selectedFilm.Kelompok.Nama;

            List<AktorFilm> listAktor = AktorFilm.BacaDataAktor("films_id", selectedFilm.Id.ToString());

            foreach (AktorFilm ak in listAktor)
            {
                labelAktor.Text = ak.Aktor.Nama;
            }

            List<GenreFilm> listGenre = GenreFilm.BacaDataGenre("films_id", selectedFilm.Id.ToString());

            foreach (GenreFilm gf in listGenre)
            {
                labelGenre.Text = gf.Genre.Nama;
            }

            labelKelompok.Text = selectedFilm.Kelompok.Nama;
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            listJamTayang.Clear();
            if (checkBox1.Checked)
            {
                listJamTayang.Add("I");
            }
            if (checkBox2.Checked)
            {
                listJamTayang.Add("II");
            }
            if (checkBox3.Checked)
            {
                listJamTayang.Add("III");
            }
            if (checkBox4.Checked)
            {
                listJamTayang.Add("IV");
            }
            foreach (string i in listJamTayang)
            {
                dataGridViewJadwalFilm.Rows.Add(comboBoxFilm.SelectedItem, comboBoxCinema.SelectedItem,
                    comboBoxStudio.SelectedItem, dateTimePicker1.Value.ToShortDateString(), i);
            }


            if (!dataGridViewJadwalFilm.Columns.Contains("btnHapus"))
            {
                DataGridViewButtonColumn colUpdate = new DataGridViewButtonColumn();
                colUpdate.HeaderText = "Aksi";
                colUpdate.Text = "Hapus";
                colUpdate.Name = "btnHapus";
                colUpdate.UseColumnTextForButtonValue = true;
                dataGridViewJadwalFilm.Columns.Add(colUpdate);
            }
        }

        private void dataGridViewJadwalFilm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewJadwalFilm.Columns["btnHapus"].Index && e.RowIndex >= 0)
            {
                DialogResult hasil = MessageBox.Show(this, "Anda yakin akan menghapus data?", "Konfirmasi hapus",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {
                    dataGridViewJadwalFilm.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridViewJadwalFilm.Rows.Count; i++)
                {
                    DataGridViewRow row = dataGridViewJadwalFilm.Rows[i];
                    string judul = row.Cells[0].Value.ToString();
                    string cinema = row.Cells[1].Value.ToString();
                    string studio = row.Cells[2].Value.ToString();
                    DateTime tanggal = DateTime.Parse(row.Cells[3].Value.ToString());
                    //int jam = int.Parse(row.Cells[4].Value.ToString());
                    string jam = row.Cells[4].Value.ToString();

                    JadwalFilm jf = new JadwalFilm();
                    jf.Tanggal = tanggal;
                    jf.JamPemutaran = jam;
                    JadwalFilm.TambahData(jf);

                    FilmStudio fs = new FilmStudio();
                    fs.Film = selectedFilm;
                    fs.Studio = selectedStudio;
                    FilmStudio.TambahData(fs.Studio, fs.Film);

                    JadwalFilm selectedJF = JadwalFilm.BacaDataId(tanggal.ToString("yyyy-MM-dd"), jam);



                    SesiFilm sf = new SesiFilm();
                    sf.JadwalFilm = selectedJF;
                    sf.FilmStudio = fs;

                    List<SesiFilm> listSf = SesiFilm.BacaData("", "");
                    foreach (SesiFilm sesiFilm in listSf)
                    {
                        if (jf.Id != sesiFilm.JadwalFilm.Id || fs.Film.Id != sesiFilm.FilmStudio.Film.Id || fs.Studio.Id != sesiFilm.FilmStudio.Studio.Id)
                        {
                            SesiFilm.TambahData(sf);
                        }
                        else
                        {
                            MessageBox.Show("Gagal menambah, Data sudah ada");
                        }
                    }

                    SesiFilm.TambahData(sf);
                }




                MessageBox.Show("Data jadwal film berhasil disimpan", "Informasi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data, terdapat kesalahan sebagai berikut " + ex.Message);
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxStudio_SelectedIndexChanged(object sender, EventArgs e)
        {
            Studio pilih = (Studio)comboBoxStudio.SelectedItem;
           
            labelStudio.Text = pilih.JenisStudio.Nama + "      " + pilih.Kapasitas + "\n" +
                               "Weekday :    " + pilih.HargaWeekday + "\n" +
                               "Weekend :    " + pilih.HargaWeekend;
        }
    }
}
