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
    public partial class FormUtama : Form
    {
        public Konsumen konsumen;
        public Pegawai pegawai;

        
        string imagePath = "D:\\Downloads\\";

        public FormUtama()
        {
            InitializeComponent();
        }

        public void FormUtama_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            labelLogout.Visible = false;

            List<Film> listFilm = Film.BacaData("", "");

            PictureBox pictureBox = new PictureBox();
            foreach (Film flm in listFilm)
            {
                
                pictureBox.Name = "pictureBoxImage" + flm.Id.ToString();
                pictureBox.Size = new System.Drawing.Size(100, 100); // Sesuaikan ukuran sesuai kebutuhan
                pictureBox.Location = new System.Drawing.Point(flm.Id * 120, 50); // Sesuaikan posisi sesuai kebutuhan
                pictureBox.ImageLocation = imagePath + flm.CoverImage;
                pictureBox.BorderStyle = BorderStyle.FixedSingle;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

                this.Controls.Add(pictureBox);

               
            }
        }

        private void labelLogin_Click(object sender, EventArgs e)
        {
            FormLogin form = new FormLogin();
            form.Owner = this;
            form.ShowDialog();
        }

        private void labelProfile_Click(object sender, EventArgs e)
        {
            Konsumen kon = Konsumen.AmbilDataByKode(int.Parse(textBoxIdKonsumen.Text));

            FormProfileKonsumen frmProfile = new FormProfileKonsumen();
            frmProfile.Owner = this;
            frmProfile.ShowDialog();

            frmProfile.textBoxId.Text = kon.Id.ToString();
            frmProfile.textBoxNama.Text = kon.Nama;
            frmProfile.textBoxUsername.Text = kon.Username;
            frmProfile.textBoxEmail.Text = kon.Email;
            frmProfile.textBoxNoHp.Text = kon.NoHp;
            frmProfile.textBoxGender.Text = kon.Gender;
            frmProfile.textBoxTglLahir.Text = kon.TglLahir.ToString("yy-MM-dddd");
        }

        private void aktorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarKonsumen"];
            if (form == null)
            {
                FormDaftarAktor frm = new FormDaftarAktor();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void keluarSistemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void konsumenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarKonsumen"];
            if (form == null)
            {
                FormDaftarKonsumen frmDaftarKonsumen = new FormDaftarKonsumen();
                frmDaftarKonsumen.MdiParent = this;
                frmDaftarKonsumen.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void cinemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarCinema"];
            if (form == null)
            {
                FormDaftarCInema frmDaftarCinema = new FormDaftarCInema();
                frmDaftarCinema.MdiParent = this;
                frmDaftarCinema.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void studioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarStudio"];
            if (form == null)
            {
                FormDaftarStudio frmDaftarStudio = new FormDaftarStudio();
                frmDaftarStudio.MdiParent = this;
                frmDaftarStudio.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void jenisStudioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormJenisStudio"];
            if (form == null)
            {
                FormJenisStudio frmJenisStudio = new FormJenisStudio();
                frmJenisStudio.MdiParent = this;
                frmJenisStudio.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void genreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarGenre"];
            if (form == null)
            {
                FormDaftarGenre frmDaftarGenre = new FormDaftarGenre();
                frmDaftarGenre.MdiParent = this;
                frmDaftarGenre.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void kelompokToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarKelompok"];
            if (form == null)
            {
                FormDaftarKelompok formDaftarKelompok = new FormDaftarKelompok();
                formDaftarKelompok.MdiParent = this;
                formDaftarKelompok.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void pegawaiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarPegawai"];
            if (form == null)
            {
                FormDaftarPegawai formDaftarPegawai = new FormDaftarPegawai();
                formDaftarPegawai.MdiParent = this;
                formDaftarPegawai.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void labelLogout_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(this, "Apakah Anda Ingin Logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hasil == DialogResult.Yes)
            {
                pegawai = null;
                konsumen = null;
                SetHakAkses();
                labelLogin.Visible = true;
                labelLogout.Visible = false;
                labelProfile.Visible = false;
                MessageBox.Show("Logout Berhasil!");
            }
        }

        #region Method

        public void SetHakAkses()
        {
            if (konsumen != null)
            {
                transaksiToolStripMenuItem.Visible = true;

                labelProfile.Visible = true;
            }
            else if (pegawai != null)
            {
                if(pegawai.Roles == "ADMIN")
                {
                    masterToolStripMenuItem.Visible = true;
                    filmToolStripMenuItem.Visible = true; 
                    jadwalFilmToolStripMenuItem.Visible = true;
                    transaksiToolStripMenuItem.Visible = true;
                    pembelianTiketToolStripMenuItem.Visible = true;
                    pencatatanKedatanganToolStripMenuItem.Visible = true;
                    laporanToolStripMenuItem.Visible = true;
                    labelProfile.Visible = false;

                }
                else if (pegawai.Roles == "KASIR")
                {
                    transaksiToolStripMenuItem.Visible = true;
                    jadwalFilmToolStripMenuItem.Visible = true;
                    labelProfile.Visible = false;

                }
                else if (pegawai.Roles == "OPERATOR")
                {
                    transaksiToolStripMenuItem.Visible = true;
                    cekKehadiranToolStripMenuItem.Visible = true;
                    labelProfile.Visible = false;

                }

            }
        }
        private void GeneratePictureBoxes()
        {

            //// Create a new PictureBox
            //PictureBox pictureBox = new PictureBox();

            //// Set PictureBox properties
            //pictureBox.Name = "pictureBox" + i.ToString();
            //pictureBox.Size = new System.Drawing.Size(100, 100);
            //pictureBox.Location = new System.Drawing.Point(20 + i * 120, 20);
            //pictureBox.BorderStyle = BorderStyle.FixedSingle;
            //pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            //// Set an image (you can load an image dynamically here)
            //pictureBox.Image = Properties.Resources.default_image;

            //// Attach an event handler if needed
            //pictureBox.Click += PictureBox_Click;

            //// Add PictureBox to the form's Controls collection
            //this.Controls.Add(pictureBox);
        }

        #endregion

        private void filmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormDaftarFilm"];
            if (form == null)
            {
                FormDaftarFilm formDaftarFilm = new FormDaftarFilm();
                formDaftarFilm.MdiParent = this;
                formDaftarFilm.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void pembelianTiketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormPemesananTiket"];
            if (form == null)
            {
                FormPemesananTiket formPemesananTiket = new FormPemesananTiket();
                formPemesananTiket.MdiParent = this;
                formPemesananTiket.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void jadwalFilmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormPenjadwalanPemutaranFilmr"];
            if (form == null)
            {
                FormPenjadwalanPemutaranFilm formPenjadwalan = new FormPenjadwalanPemutaranFilm();
                formPenjadwalan.MdiParent = this;
                formPenjadwalan.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }
    }
}
