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
using System.IO;

namespace Celikoor_AJOJING
{
    
    public partial class FormUbahFilm : Form
    {
        string imagePath = "D:\\Downloads\\";

        public Film film;
        public List<Genre> listGenre = new List<Genre>();
        public string id;
        string imageName;
        
        public FormUbahFilm()
        {
            InitializeComponent();
        }

        private void FormUbahFilm_Load(object sender, EventArgs e)
        {
            labelG1.Text = "";
            labelG2.Text = "";
            labelG3.Text = "";
            labelG4.Text = "";

            comboBoxKelompok.SelectedText = film.Kelompok.ToString();

            listGenre = GenreFilm.BacaGenre(film.Id.ToString());
            foreach (Genre gen in listGenre)
            {
                if (labelG1.Text == "")
                {
                    labelG1.Text = gen.ToString();
                }
                else if (labelG2.Text == "")
                {
                    labelG2.Text = gen.ToString();
                }
                else if (labelG3.Text == "")
                {
                    labelG3.Text = gen.ToString();
                }
                else if (labelG4.Text == "")
                {
                    labelG4.Text = gen.ToString();
                }
            }


        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                string bahasa;
                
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
                Boolean ubah = Film.UbahData(film);
                if (ubah == true)
                {
                    GenreFilm.HapusData(film.Id.ToString());

                    foreach (Genre g in listGenre)
                    {
                        GenreFilm gf1 = new GenreFilm();
                        gf1.Film = Film.BacaId("judul", textBoxJudul.Text);
                        gf1.Genre = g;
                        Boolean tambahGF = GenreFilm.TambahData(gf1);
                    }
                    MessageBox.Show("Film berhasil ditambahakan.", "Informasi");
                }
                else
                {
                    MessageBox.Show("Gagal Menyimpan");
                }



            }
            catch (Exception x)
            {
                MessageBox.Show("Gagal Menambah Film : " + x.Message);
            }

        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxKelompok_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            listGenre.Clear();
            labelG1.Text = "";
            labelG2.Text = "";
            labelG3.Text = "";
            labelG4.Text = "";
        }

        private void comboBoxGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxGenre.Enabled = false;
            if (labelG1.Text == "")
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
                    textBoxGambar.Text = imagePath + imageName;

                }
            }
        }
    }
}
