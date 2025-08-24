using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Celikoor_LIB;

namespace Celikoor_AJOJING
{
    public partial class FormTambahFilm : Form
    {
        List<Genre> listGenre = new List<Genre>();
        string imageName;
        string imagePath = "D:\\Downloads\\";
        List<Aktor> listAktor = new List<Aktor>();
        FormDaftarFilm frm;

        public FormTambahFilm()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
           try
            {
                string bahasa;
                Film film = new Film();
                film.Judul = textBoxJudul.Text;
                film.Sinopsis = textBoxSinopsis.Text;
                film.Tahun = int.Parse(textBoxTahun.Text);
                film.Durasi = int.Parse(textBoxDurasi.Text);
                film.Kelompok = (Kelompok)comboBoxKelompok.SelectedItem;
                if (comboBoxBahasa.SelectedItem.ToString() == "English")
                {
                    bahasa = "EN";
                }
                else if (comboBoxBahasa.SelectedItem.ToString() == "Indonesia")
                {
                    bahasa = "IN";
                }
                else if (comboBoxBahasa.SelectedItem.ToString() == "Chinese")
                {
                    bahasa = "CHN";
                }
                else if (comboBoxBahasa.SelectedItem.ToString() == "Korea")
                {
                    bahasa = "KOR";
                }
                else if (comboBoxBahasa.SelectedItem.ToString() == "Japan")
                {
                    bahasa = "JPN";
                }
                else
                {
                    bahasa = "OTH";
                }
                film.Bahasa = bahasa;
                if (checkBoxIsSub.Checked == true)
                {
                    film.IsSubIndo = 1;
                }
                else
                {
                    film.IsSubIndo = 0;
                }
                film.CoverImage = imageName;
                film.DiskonNominal = int.Parse(textBoxDiskon.Text);
                Boolean tambah = Film.TambahData(film);
                if (tambah == true)
                {   
                    foreach (Genre g in listGenre)
                    {
                        GenreFilm gf1 = new GenreFilm();
                        gf1.Film = Film.BacaId("judul", textBoxJudul.Text);
                        gf1.Genre = g;
                        Boolean tambahGF = GenreFilm.TambahData(gf1);
                    }
                    foreach (Aktor af in listAktor)
                    {
                        AktorFilm af1 = new AktorFilm();
                        af1.Film = Film.BacaId("judul", textBoxJudul.Text);
                        af1.Aktor = af;
                        Boolean tambahAF = AktorFilm.TambahData(af1);   
                    }
                    MessageBox.Show("Film berhasil ditambahakan.", "Informasi");
                    frm = (FormDaftarFilm)this.Owner;
                    this.Close();
                    frm.FormDaftarFilm_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }



            }
            catch (Exception x)
            {
                MessageBox.Show("Gagal Menambah Film : " + x.Message);
            }
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All files (*.*)|*.*";
                open.FilterIndex = 1;
                open.RestoreDirectory = true;

                if (open.ShowDialog() == DialogResult.OK)
                {
                    imageName = Path.GetFileName(open.FileName);
                    pictureBoxCoverImage.ImageLocation = imagePath + imageName;
                    pictureBoxCoverImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    

                }
            }
        }

        private void FormTambahFilm_Load(object sender, EventArgs e)
        {
            List<Kelompok> listKel = Kelompok.BacaData();
            foreach (Kelompok kel in listKel)
            {
                comboBoxKelompok.Items.Add(kel);
            }

            List<Genre> listGen = Genre.BacaData("", "");
            foreach (Genre gen in listGen)
            {
                comboBoxGenre.Items.Add(gen);
            }
            labelG1.Text = "";
            labelG2.Text = "";
            labelG3.Text = "";
            labelG4.Text = "";

            List<Aktor> listAkt = Aktor.BacaData("", "");
            foreach (Aktor akt in listAkt)
            {
                comboBoxAktor.Items.Add(akt);
            }
            labelA1.Text = "";
            labelA2.Text = "";
            labelA3.Text = "";
            labelA4.Text = "";

        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxGenre1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxGenre.Enabled = false;
            if(labelG1.Text =="")
            {
                labelG1.Text = comboBoxGenre.SelectedItem.ToString();
                listGenre.Add((Genre)comboBoxGenre.SelectedItem);
                comboBoxGenre.Items.RemoveAt(comboBoxGenre.SelectedIndex);
                
            }
            else if (labelG2.Text == "")
            {
                labelG2.Text = comboBoxGenre.SelectedItem.ToString();
                listGenre.Add((Genre)comboBoxGenre.SelectedItem);
                comboBoxGenre.Items.RemoveAt(comboBoxGenre.SelectedIndex);
            }
            else if (labelG3.Text == "")
            {
                labelG3.Text = comboBoxGenre.SelectedItem.ToString();
                listGenre.Add((Genre)comboBoxGenre.SelectedItem);
                comboBoxGenre.Items.RemoveAt(comboBoxGenre.SelectedIndex);
            }
            else if (labelG4.Text == "")
            {
                labelG4.Text = comboBoxGenre.SelectedItem.ToString();
                listGenre.Add((Genre)comboBoxGenre.SelectedItem);
                comboBoxGenre.Items.RemoveAt(comboBoxGenre.SelectedIndex);
            }
        }

        private void buttonTambahGenre_Click(object sender, EventArgs e)
        {
            comboBoxGenre.Enabled = true;
            comboBoxGenre.DroppedDown = true;
        }

        private void comboBoxAktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxAktor.Enabled = false;
            if (labelA1.Text == "")
            {
                labelA1.Text = comboBoxAktor.SelectedItem.ToString();
                listAktor.Add((Aktor)comboBoxAktor.SelectedItem);
                comboBoxAktor.Items.RemoveAt(comboBoxAktor.SelectedIndex);

            }
            else if (labelA2.Text == "")
            {
                labelA2.Text = comboBoxAktor.SelectedItem.ToString();
                listAktor.Add((Aktor)comboBoxAktor.SelectedItem);
                comboBoxAktor.Items.RemoveAt(comboBoxAktor.SelectedIndex);
            }
            else if (labelA3.Text == "")
            {
                labelA2.Text = comboBoxAktor.SelectedItem.ToString();
                listAktor.Add((Aktor)comboBoxAktor.SelectedItem);
                comboBoxAktor.Items.RemoveAt(comboBoxAktor.SelectedIndex);
            }
            else if (labelA4.Text == "")
            {
                labelA4.Text = comboBoxAktor.SelectedItem.ToString();
                listAktor.Add((Aktor)comboBoxAktor.SelectedItem);
                comboBoxAktor.Items.RemoveAt(comboBoxAktor.SelectedIndex);
            }
        }

        private void buttonTambahAktor_Click(object sender, EventArgs e)
        {
            comboBoxAktor.Enabled = true;
            comboBoxAktor.DroppedDown = true;
        }
    }
}
