using Celikoor_LIB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Celikoor_AJOJING
{
    public partial class FormUbahStudio : Form
    {
        FormDaftarStudio frm;
        public string id;
        public List<JenisStudio> listJenisStudio = new List<JenisStudio>();
        public FormUbahStudio()
        {
            InitializeComponent();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            Studio studio = Studio.AmbilDataByKode(id);

            studio.Nama = textBoxNamaStudio.Text;
            studio.Kapasitas = int.Parse(textBoxKapasitas.Text);
            studio.Cinema = (Cinema)comboBoxCinemas.SelectedItem;
            studio.JenisStudio = (JenisStudio)comboBoxJenisStudio.SelectedItem;
            
            studio.HargaWeekday = int.Parse(textBoxHargaWeekday.Text);
            studio.HargaWeekend = int.Parse(textBoxHargaWeekend.Text);

            Boolean ubah = Studio.UbahData(studio);
            if (ubah == true)
            {
                MessageBox.Show("Data berhasil diubah", "Informasi");
                frm = (FormDaftarStudio)this.Owner;

                frm.FormDaftarStudio_Load(sender, e);
            }
            else
            {
                MessageBox.Show("gagal mengubah");
            }
            //try
            //{

            //}
            //catch (Exception x)
            //{
            //    MessageBox.Show(x.Message);
            //}
        }

        private void FormUbahStudio_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
