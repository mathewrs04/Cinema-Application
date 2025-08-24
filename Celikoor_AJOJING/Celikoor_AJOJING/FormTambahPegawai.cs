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
    public partial class FormTambahPegawai : Form
    {
        string selectedRoles;
        public List<Pegawai> listPegawai = new List<Pegawai>();
        FormDaftarPegawai frmPeg;
        public FormTambahPegawai()
        {
            InitializeComponent();
        }

        private void buttonSimpan_Click_1(object sender, EventArgs e)
        {
            try
            {
                selectedRoles = comboBoxRoles.SelectedItem.ToString();
                if(textBoxPassword.Text == textBoxUlangPass.Text)
                {
                    Pegawai p = new Pegawai();
                    p.Nama = textBoxNamaPegawai.Text;
                    p.Email = textBoxEmail.Text;
                    p.Username = textBoxUsername.Text;
                    p.Password = textBoxUlangPass.Text;
                    p.Roles = selectedRoles;
                    Boolean tambah = Pegawai.TambahData(p);
                    if(tambah == true)
                    {
                        MessageBox.Show("Data pegawai berhasil ditambahakan.", "Informasi");
                        frmPeg = (FormDaftarPegawai)this.Owner;

                        frmPeg.FormDaftarPegawai_Load(sender, e);
                    }
                    else 
                    {
                        MessageBox.Show("gagal Menambah");
                    }

                   
                }
                else
                {
                    MessageBox.Show("Password Yang Anda Masukan Tidak Sesa=uai");
                }
               
             
            }
            catch(Exception x)
            {
                MessageBox.Show("Data pegawai gagal ditambahkan. Pesan kesalahan : " + x.Message, "Kesalahan");
            }
        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            textBoxNamaPegawai.Text = "";
            textBoxEmail.Text = "";
            textBoxUsername.Text = "";
            textBoxPassword.Text = "";
            textBoxUlangPass.Text = "";
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
