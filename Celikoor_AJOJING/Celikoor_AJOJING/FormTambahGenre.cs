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
    public partial class FormTambahGenre : Form
    {
        FormDaftarGenre frmGen;
        public FormTambahGenre()
        {
            InitializeComponent();
        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNama.Clear();
            textBoxDeskripsi.Clear();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                Genre gen = new Genre();
                gen.Nama = textBoxNama.Text;
                gen.Deskripsi = textBoxDeskripsi.Text;
                Boolean tambah = Genre.TambahData(gen);
                if(tambah == true)
                {
                    MessageBox.Show("Data Genre berhasil ditambahakan.", "Informasi");
                    frmGen = (FormDaftarGenre)this.Owner;

                    frmGen.FormDaftarGenre_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Data genre gagal ditambahkan. Pesan kesalahan : " + ex.Message, "Kesalahan");
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
