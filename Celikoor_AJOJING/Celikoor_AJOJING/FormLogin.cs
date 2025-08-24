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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void labelRegistrasi_Click(object sender, EventArgs e)
        {
            FormRegistrasi frm = new FormRegistrasi();
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi koneksi = new Koneksi();

                Konsumen kon = Konsumen.CekLogin(textBoxUsername.Text, textBoxPassword.Text);

                if (kon != null)
                {
                    FormUtama frm = (FormUtama)this.Owner;
                    frm.konsumen = kon;

                    MessageBox.Show("Selamat Datang di Celikoor21Cinema.", "Login Berhasil");
                    frm.labelLogin.Visible = false;
                    frm.labelLogout.Visible = true;

                    Konsumen konsumen = Konsumen.BacaDataPerorangan(textBoxUsername.Text);
                    frm.textBoxIdKonsumen.Text = (konsumen.Id).ToString();
                    frm.SetHakAkses();
                    frm.labelProfile.Text = kon.Nama;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else if (kon == null)
                {
                    Pegawai peg = Pegawai.CekLogin(textBoxUsername.Text, textBoxPassword.Text);
                    if (peg != null)
                    {
                        FormUtama frm = (FormUtama)this.Owner;
                        frm.pegawai = peg;
                        MessageBox.Show("Selamat Datang di Celikoor21Cinema.", "Login Berhasil");
                        frm.labelLogin.Visible = false;
                        frm.labelLogout.Visible = true;
                        frm.SetHakAkses();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Username tidak ditemukan atau password salah");
                    }
                }
                else
                {
                    MessageBox.Show("Username tidak ditemukan atau password salah");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal. Pesan Kesalahan : " + ex.Message, "Kesalahan");
            }
        }

        private void labelBacklogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
