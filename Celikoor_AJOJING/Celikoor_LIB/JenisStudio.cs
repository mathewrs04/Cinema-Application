using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class JenisStudio
    {
        private int id;
        private string nama;
        private string deskripsi;

        #region Construstor
        public JenisStudio()
        {
            this.Id = id;
            this.Nama = nama;
            this.Deskripsi = deskripsi;
        }
        #endregion

        #region Properties
        public int Id { get => id; set => id = value; }
        public string Nama { get => nama; set => nama = value; }
        public string Deskripsi { get => deskripsi; set => deskripsi = value; }
        #endregion

        #region Methods

        public override string ToString()
        {
            return Nama;
        }

        public static JenisStudio AmbilDataByKode(string id)
        {
            string sql = "select * from jenis_studios where id = '" + id + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            JenisStudio js = new JenisStudio();
            js.Id = int.Parse(hasil.GetValue(0).ToString());
            js.Nama = hasil.GetValue(1).ToString();
            js.Deskripsi = hasil.GetValue(2).ToString();
            return js;
        }

        public static List<JenisStudio> BacaData()
        {          
            string sql = "select * from jenis_studios";   

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<JenisStudio> listJenisStudio = new List<JenisStudio>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                JenisStudio js = new JenisStudio();
                js.Id = int.Parse(hasil.GetValue(0).ToString());
                js.Nama = hasil.GetValue(1).ToString();
                js.Deskripsi = hasil.GetValue(2).ToString();
                listJenisStudio.Add(js);
            }
            return listJenisStudio;
        }
        public static Boolean TambahData(JenisStudio js)
        {
            string sql = "insert into jenis_studios (nama,deskripsi) values('" + js.Nama + "','" + js.Deskripsi + "')";
            int jumlah = Koneksi.JalankanPerintahNonQuery(sql);

            if (jumlah == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static Boolean HapusData(int id)
        {
            string sql = "delete from jenis_studios where Id ='" + id + "'";

            int JumlahDitambahkan = Koneksi.JalankanPerintahNonQuery(sql);

            Boolean Status;
            if (JumlahDitambahkan == 0)
            {
                Status = false;
            }
            else
            {
                Status = true;
            }
            return Status;
        }
       

        #endregion
    }
}
