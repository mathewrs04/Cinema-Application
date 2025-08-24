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
    public partial class FormTambahKelompok : Form
    {
        public FormTambahKelompok()
        {
            InitializeComponent();
        }
        FormDaftarKelompok frmKel;

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                Kelompok kel = new Kelompok();
                kel.Nama = textBoxNama.Text;

                Boolean tambah = Kelompok.TambahData(kel);
                if (tambah == true)
                {
                    MessageBox.Show("Data Kelompok berhasil ditambahakan.", "Informasi");
                    frmKel = (FormDaftarKelompok)this.Owner;

                    frmKel.FormDaftarKelompok_Load(sender, e);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Kelompok gagal ditambahkan. Pesan kesalahan : " + ex.Message, "Kesalahan");
            }

        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNama.Clear();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormTambahKelompok_Load(object sender, EventArgs e)
        {

        }
    
    }
}
