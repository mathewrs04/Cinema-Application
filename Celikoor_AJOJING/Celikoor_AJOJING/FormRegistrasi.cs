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
    public partial class FormRegistrasi : Form
    {
        string ketInvalid = "";
        bool valid;
        public FormRegistrasi()
        {
            InitializeComponent();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (valid == true)
                {
                    string gender;
                    if(radioButtonLaki.Checked)
                    {
                        gender = "L";
                    }
                    else
                    {
                        gender = "P";
                    }
                    Konsumen k = new Konsumen();
                    k.Nama = textBoxNama.Text;
                    k.Email = textBoxEmail.Text;
                    k.NoHp = textBoxNoHp.Text;
                    k.Gender = gender;
                    k.TglLahir = dateTimePickerTglLahir.Value;
                    k.Saldo = 0;
                    k.Username = textBoxUsername.Text;
                    k.Password = textBoxPassword.Text;

                    Konsumen.TambahData(k);
                    MessageBox.Show("Data Telah Tersimpan.", "Informasi");
                    this.Close();

                }
                else
                {
                    MessageBox.Show(ketInvalid);
                }
            }
            catch (Exception x)
            {
                MessageBox.Show("Gagal Register : " + x.Message);
            }
        }

        private void textBoxUlangPass_TextChanged(object sender, EventArgs e)
        {
            if (textBoxPassword.Text == textBoxUlangPass.Text)
            {
                valid = true;
                labelPassCek.Visible = false;
            }
            else
            {
                labelPassCek.Visible = true;
                valid = false;
                ketInvalid = "Password Tidak Sesuai";
            }
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            bool cekUsername = Konsumen.CekUsername(textBoxUsername.Text);
            if (cekUsername == true)
            {
                valid = true;
                labelUsernameCek.Visible = false;
            }
            else
            {
                labelUsernameCek.Visible = true;
                valid = false;
                ketInvalid = "Username telah digunakan";
            }
        }
    }
}
