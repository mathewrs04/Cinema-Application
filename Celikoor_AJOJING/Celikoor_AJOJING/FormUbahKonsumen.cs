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
    public partial class FormUbahKonsumen : Form
    {
        public Konsumen kon = new Konsumen();
        public FormUbahKonsumen()
        {
            InitializeComponent();
        }

        private void FormUbahKonsumen_Load(object sender, EventArgs e)
        {

        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            UbahData();
            buttonSave.Enabled = false;
        }

        private void UbahData()
        {
            try
            {

                kon.Id = int.Parse(textBoxID.Text);
                kon.Nama = textBoxNama.Text;
                kon.Email = textBoxEmail.Text;
                kon.NoHp = textBoxNoHp.Text;
                string gen;
                if (radioButtonLaki.Checked == true)
                {
                    gen = "L";
                }
                else
                {
                    gen = "P";
                }
                kon.Gender = gen;
                kon.TglLahir = dateTimePickerTglLahir.Value;




                Konsumen.UbahData(kon);

                MessageBox.Show("Informasi Pribadi Telah Diubah.", "info");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Peubahan Informasi Gagal. Pesan Kesalahan : " + ex.Message, "Kesalahan");
            }

        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            if (buttonSave.Enabled == true)
            {
                DialogResult hasil = MessageBox.Show(this, "Apakah Anda Ingin Menyimpan?", "Simpan", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

        #region tambahan
        private void textBoxID_TextChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            textBoxID.Focus();
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            textBoxUsername.Focus();
        }

        private void textBoxNama_TextChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            textBoxNama.Focus();
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            textBoxEmail.Focus();
        }

        private void textBoxNoHp_TextChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            textBoxNoHp.Focus();
        }

        private void dateTimePickerTglLahir_ValueChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            dateTimePickerTglLahir.Focus();
        }

        private void radioButtonLaki_CheckedChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            radioButtonLaki.Focus();
        }

        private void radioButtonPerempuan_CheckedChanged(object sender, EventArgs e)
        {
            buttonSave.Enabled = true;
            radioButtonPerempuan.Focus();
        }
        #endregion
    }
}
