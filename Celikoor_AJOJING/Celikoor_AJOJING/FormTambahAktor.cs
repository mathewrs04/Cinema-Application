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
    public partial class FormTambahAktor : Form
    {
        public List<Aktor> listAktor = new List<Aktor>();
        string selectedGender;
        FormDaftarAktor frm;
        public FormTambahAktor()
        {
            InitializeComponent();
        }

        private void FormTambahAKtor_Load(object sender, EventArgs e)
        {

        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            
            try
            {
                if(radioButtonLaki.Checked == true)
                {
                    selectedGender = "L";
                }
                else if(radioButtonPerempuan.Checked == true)
                {
                    selectedGender = "P";
                }

                Aktor a = new Aktor();
                a.Nama = textBoxNama.Text;
                a.TglLahir = dateTimePickerTglLahir.Value;
                a.Gender = selectedGender;
                a.NegaraAsal = textBoxNegaraAsal.Text;
                
                Boolean tambah = Aktor.TambahData(a);
                if (tambah == true)
                {
                    MessageBox.Show("Data Aktor berhasil ditambahakan.", "Informasi");
                    frm = (FormDaftarAktor)this.Owner;

                    frm.FormDaftarAktor_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }
            }
            catch(Exception x)
            {
                MessageBox.Show("gagal menambah" + x.Message);
            }


        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNama.Clear();
            textBoxNegaraAsal.Clear();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
