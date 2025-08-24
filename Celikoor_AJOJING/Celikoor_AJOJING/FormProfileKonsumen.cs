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
    public partial class FormProfileKonsumen : Form
    {
        int id;
        double saldo;

        public Konsumen kon = new Konsumen();

        public FormProfileKonsumen()
        {
            InitializeComponent();
        }

        #region kodingan lain
        private void pictureBoxCNama_Click(object sender, EventArgs e)
        {
            textBoxNama.Enabled = true;
            textBoxNama.Focus();
            buttonSave.Enabled = true;
        }

        private void pictureBoxCUser_Click(object sender, EventArgs e)
        {
            textBoxUsername.Enabled = true;
            textBoxUsername.Focus();
            buttonSave.Enabled = true;
        }

        private void pictureBoxCEmail_Click(object sender, EventArgs e)
        {
            textBoxEmail.Enabled = true;
            textBoxEmail.Focus();
            buttonSave.Enabled = true;
        }

        private void pictureBoxCNoHp_Click(object sender, EventArgs e)
        {
            textBoxNoHp.Enabled = true;
            textBoxNoHp.Focus();
            buttonSave.Enabled = true;
        }
        #endregion

        private void buttonExit_Click(object sender, EventArgs e)
        {
            if (buttonSave.Enabled == true)
            {
                DialogResult hasil = MessageBox.Show(this, "Apakah Anda Ingin Menyimpan?", "Simpan",  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hasil == DialogResult.Yes)
                {
                    UbahData();
                    buttonSave.Enabled = false;
                }
                else
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
        

        private void FormProfileKonsumen_Load(object sender, EventArgs e)
        {
            FormUtama frm = (FormUtama)this.Owner;

            id = int.Parse(frm.textBoxIdKonsumen.Text);

            kon = Konsumen.AmbilDataByKode(id);

            textBoxId.Text = kon.Id.ToString();
            textBoxNama.Text = kon.Nama;
            textBoxUsername.Text = kon.Username;
            textBoxEmail.Text = kon.Email;
            textBoxNoHp.Text = kon.NoHp;
            textBoxGender.Text = kon.Gender;
            textBoxTglLahir.Text = kon.TglLahir.ToString("yyyy-MM-dd");
            labelSaldo.Text = kon.Saldo.ToString();
            saldo = kon.Saldo;
        }

        private void UbahData()
        {
            try
            {

                kon.Id = int.Parse(textBoxId.Text);
                kon.Nama = textBoxNama.Text;
                kon.Email = textBoxEmail.Text;
                kon.NoHp = textBoxNoHp.Text;
                kon.Gender = textBoxGender.Text;
                kon.TglLahir = DateTime.Parse(textBoxTglLahir.Text);
                kon.Saldo = double.Parse(labelSaldo.Text);
                
               

                Konsumen.UbahData(kon);

                MessageBox.Show("Informasi Pribadi Telah Diubah.", "info");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Peubahan Informasi Gagal. Pesan Kesalahan : " + ex.Message, "Kesalahan");
            }
            
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            UbahData();
            buttonSave.Enabled = false;
        }

        private void labelChangePass_Click(object sender, EventArgs e)
        {
            FormGantiPassword frm = new FormGantiPassword();
            frm.Owner = this;
            frm.konsumen = kon;
            frm.ShowDialog();
        }
    }
}
