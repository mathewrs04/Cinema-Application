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
    public partial class FormPemesananTiket : Form
    {
        public Invoices invoice;
        List<Ticket> listTicket = new List<Ticket>();
        public Film film;

        public string daftarAktor;

        
        List<Studio> listStudio = new List<Studio>();
        public Cinema cinema;
        public Studio studio;

        string imagePath = "D:\\Downloads\\";

        public FormPemesananTiket()
        {
            InitializeComponent();
            

            this.Size = new System.Drawing.Size(1210, 605);
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxJudul_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelKelompok.Text = "";
            labelSinopsis.Text = "";
            labelDurasi.Text = "";
            labelGenre.Text = "";
            labelAktor.Text = "";
            film = (Film)comboBoxJudul.SelectedItem;
            labelSinopsis.Text = film.Sinopsis;
            labelDurasi.Text = film.Durasi.ToString();
            labelDurasi.Text = film.DiskonNominal.ToString();
            labelKelompok.Text = film.Kelompok.Nama;
            pictureBoxCoverImage.ImageLocation = imagePath + film.CoverImage;

            List<String> listTampilAktor = new List<string>();
            List<AktorFilm> listAktor = AktorFilm.BacaDataAktor("films_id", film.Id.ToString());
            foreach (AktorFilm a in listAktor)
            {
                listTampilAktor.Add(a.Aktor.Nama);
            }
            labelAktor.Text = FormatListAktor(listTampilAktor, 2);


            List<Genre> listGenre = GenreFilm.BacaGenre(film.Id.ToString());
            List<String> listTampilGenre = new List<string>();
            foreach (Genre g in listGenre)
            {
                listTampilGenre.Add(g.Nama);
            }
            labelGenre.Text = FormatListGenre(listTampilGenre, 2);


        }

        #region FormatTampilin
        private string FormatListGenre(List<string> listTampilGenre, int maxItems)
        {
            List<string> itemDitampilkan = listTampilGenre.Take(maxItems).ToList();

            string textDitampilkan = string.Join(",", itemDitampilkan);

            if(listTampilGenre.Count > maxItems)
            {
                textDitampilkan += " ...";
            }

            return textDitampilkan;
        }

        private string FormatListAktor(List<string> listTampilAktor, int maxItems)
        {
            List<string> itemDitampilkan = listTampilAktor.Take(maxItems).ToList();

            string textDitampilkan = string.Join(",", itemDitampilkan);

            if (listTampilAktor.Count > maxItems)
            {
                textDitampilkan += " ...";
            }

            return textDitampilkan;
        }
        #endregion

        private void FormPemesananTiketKasir_Load(object sender, EventArgs e)
        {
            labelHarga.Text = "";
            labelSinopsis.Text = "";
            labelDurasi.Text = "";
            labelAktor.Text = "";
            labelGenre.Text = "";
            labelKelompok.Text = "";
            List<Film> listFilm = Film.BacaData("","");
            foreach (Film f in listFilm)
            {
                comboBoxJudul.Items.Add(f);
            }

            Film judulDipilih = (Film)comboBoxJudul.SelectedItem;

            List<Cinema> listCinema = Cinema.BacaData();
            foreach (Cinema c in listCinema)
            {
                comboBoxCinema.Items.Add(c);
            }
        }

        private void pictureBoxCoverImage_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxCinema_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxStudio.Items.Clear();
            comboBoxStudio.Enabled = true;
            cinema = (Cinema)comboBoxCinema.SelectedItem;
            List<Studio> listStudio = Studio.BacaData("cinemas_id", cinema.Id.ToString());
            foreach(Studio s in listStudio)
            {
                comboBoxStudio.Items.Add(s);
            }
        }

        private void comboBoxStudio_SelectedIndexChanged(object sender, EventArgs e)
        {
            studio = (Studio)comboBoxStudio.SelectedItem;
            labelJenisStudio.Text = studio.JenisStudio.Nama;
            DateTime date = DateTime.Now;

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                labelHarga.Text = studio.HargaWeekend.ToString();
            }
            else
            {
                labelHarga.Text = studio.HargaWeekday.ToString();

            }
        }

        private void buttonKonfirmasi_Click(object sender, EventArgs e)
        {

        }
    }
}
