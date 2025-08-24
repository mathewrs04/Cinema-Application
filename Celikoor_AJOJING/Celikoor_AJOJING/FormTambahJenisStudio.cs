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
    public partial class FormTambahJenisStudio : Form
    {
        public List<JenisStudio> listJenisStudio = new List<JenisStudio>();
        FormJenisStudio frm;
        public FormTambahJenisStudio()
        {
            InitializeComponent();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                JenisStudio js = new JenisStudio();
                js.Nama = textBoxNama.Text;
                js.Deskripsi = textBoxDeskripsi.Text;

                Boolean tambah = JenisStudio.TambahData(js);
                if (tambah == true)
                {
                    MessageBox.Show("Data jenis studio berhasil ditambahakan.", "Informasi");
                    frm = (FormJenisStudio)this.Owner;
                    frm.FormJenisStudio_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }
            }
            catch(Exception x)
            {
                MessageBox.Show("Gagal menambah" + x.Message);
            }
        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNama.Clear();
            textBoxDeskripsi.Clear();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
