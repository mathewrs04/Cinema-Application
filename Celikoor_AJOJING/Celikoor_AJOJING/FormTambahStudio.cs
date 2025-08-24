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
    public partial class FormTambahStudio : Form
    {
        public List<Studio> listStudio = new List<Studio>();
     
        FormJenisStudio frmJS;
        FormDaftarCInema frmCine;
        FormDaftarStudio frm;
        public FormTambahStudio()
        {
            InitializeComponent();
        }

        private void FormTambahStudio_Load(object sender, EventArgs e)
        {
            frmJS = new FormJenisStudio();
            frmJS.listJenisStud = JenisStudio.BacaData();
            
            frmCine = new FormDaftarCInema();
            frmCine.listCinema = Cinema.BacaData();

            comboBoxJenisStudio.DataSource = frmJS.listJenisStud;
            comboBoxJenisStudio.DisplayMember = "Nama";
            comboBoxJenisStudio.DropDownStyle = ComboBoxStyle.DropDownList;


            comboBoxCinemas.DataSource = frmCine.listCinema;
            comboBoxCinemas.DisplayMember = "Nama";
            comboBoxCinemas.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBoxJenisStudio.SelectedIndex = -1;
            comboBoxCinemas.SelectedIndex = -1;

        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                Studio s = new Studio();
                s.Nama = textBoxNamaStudio.Text;
                s.Kapasitas = int.Parse(textBoxKapasitas.Text);

       

                s.JenisStudio = (JenisStudio)comboBoxJenisStudio.SelectedItem;
                s.Cinema = (Cinema)comboBoxCinemas.SelectedItem;
                s.HargaWeekday = int.Parse(textBoxHargaWeekday.Text);
                s.HargaWeekend = int.Parse(textBoxHargaWeekend.Text);


                Boolean tambah = Studio.TambahData(s);
                if (tambah == true)
                {
                    MessageBox.Show("Data pegawai berhasil ditambahakan.", "Informasi");
                    frm = (FormDaftarStudio)this.Owner;

                    frm.FormDaftarStudio_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("gagal Menambah");
                }
            }
            catch (Exception x)
            {
                MessageBox.Show("gagal menambah" + x.Message);
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonKosongi_Click(object sender, EventArgs e)
        {
            
        }
    }
}
