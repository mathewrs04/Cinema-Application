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
    public partial class FormTambahCinema : Form
    {
        FormDaftarCInema frm;
        
        public FormTambahCinema()
        {
            InitializeComponent();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                Cinema cinema = new Cinema();
                cinema.NamaCabang = textBoxNamaCabang.Text;
                cinema.Alamat = textBoxAlamat.Text;
                cinema.Tgl = dateTimePickerTgl.Value;
                cinema.Kota = textBoxKota.Text;
                Boolean tambah = Cinema.TambahData(cinema);
                if (tambah == true)
                {
                    MessageBox.Show("Cinema Berhasil Ditambah");
                    frm = (FormDaftarCInema)this.Owner;
                    frm.FormDaftarCInema_Load(sender, e);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Gagal Menambah");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormTambahCinema_Load(object sender, EventArgs e)
        {

        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
