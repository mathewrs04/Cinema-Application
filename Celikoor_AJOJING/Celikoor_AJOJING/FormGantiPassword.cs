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
    public partial class FormGantiPassword : Form
    {
        public Konsumen konsumen;
        string passLama;
        string ketInvalid = "";
        bool valid;
        public FormGantiPassword()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormGantiPassword_Load(object sender, EventArgs e)
        {
            FormUtama frm = (FormUtama)this.MdiParent;
            
            passLama = konsumen.Password;
        }



        private void textBoxPassLama_TextChanged(object sender, EventArgs e)
        {
            Konsumen konCek = Konsumen.CekLogin(konsumen.Username, textBoxPassLama.Text);
            if (konCek != null)
            {
                labelPassCek.Visible = false;
                valid = true;
            }
            else
            {
                labelPassCek.Visible = true;
                valid = false;
                ketInvalid = "Password Lama Tidak Sesuai";
            }
        }

        private void textBoxUlangiPass_TextChanged(object sender, EventArgs e)
        {
            if (textBoxPassBaru.Text == textBoxUlangiPass.Text)
            {
                valid = true;
                labelUlangPass.Visible = false;
            }
            else
            {
                valid = false;
                labelUlangPass.Visible = true;
                ketInvalid = "Pengulangan Password Tidak Sesuai";
            }
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (valid == true)
                {
                    konsumen.Password = textBoxUlangiPass.Text;
                    Konsumen.UbahPassword(konsumen);
                    MessageBox.Show("Password Berhasil Diubah", "Informasi");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Password Tidak Bisa Diubah " + ketInvalid);
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }
    }
}
