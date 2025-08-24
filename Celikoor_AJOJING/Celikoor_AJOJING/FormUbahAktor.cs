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
    public partial class FormUbahAktor : Form
    {
        FormDaftarAktor frm;
        Aktor aktor;
        public string id;
        public FormUbahAktor()
        {
            InitializeComponent();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNegaraAsal.Clear();
            textBoxNama.Clear();
            
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                aktor = Aktor.AmbilDataByKode(id);
                aktor.Nama = textBoxNama.Text;
                aktor.TglLahir = dateTimePickerTglLahir.Value;
                aktor.NegaraAsal = textBoxNegaraAsal.Text;
                Boolean ubah = Aktor.UbahData(aktor);
                if (ubah == true)
                {
                    MessageBox.Show("Data berhasil diubah", "Informasi");
                    frm = (FormDaftarAktor)this.Owner;

                    frm.FormDaftarAktor_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal mengubah");
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
            
            
        }
    }
}
