using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Celikoor_LIB
{
    public class Cinema
    {
        #region Data Members
        private int id;
        private string namaCabang;
        private string alamat;
        private DateTime tgl;
        private string kota;
        #endregion

        #region Constructors
        public Cinema()
        {
            this.Id = id;
            this.NamaCabang = namaCabang;
            this.Alamat = alamat;
            this.Tgl = tgl;
            this.Kota = kota;
        }
        #endregion

        #region Properties
        public int Id { get => id; set => id = value; }
        public string NamaCabang { get => namaCabang; set => namaCabang = value; }
        public string Alamat { get => alamat; set => alamat = value; }
        public DateTime Tgl { get => tgl; set => tgl = value; }
        public string Kota { get => kota; set => kota = value; }
        #endregion

        #region Methods
        public override string ToString()
        {
            return NamaCabang;
        }
        public static Boolean TambahData(Cinema c)
        {
            string sql = "insert into cinemas(nama_cabang, alamat, tgl_dibuka, kota) values('" + c.NamaCabang + "','" +
                c.Alamat + "','" + c.Tgl.ToString("yyyy-MM-dd") + "','" + c.Kota + "')";
            int hasil = Koneksi.JalankanPerintahNonQuery(sql);
            if (hasil == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static Boolean HapusData(string id)
        {
            string sql = "delete from cinemas where id= '" + id + "'";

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
        public static List<Cinema> BacaData()
        {
            string sql = "select * from cinemas ";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Cinema> listCinema = new List<Cinema>();
            while (hasil.Read() == true)
            {
                Cinema a = new Cinema();
                a.Id = int.Parse(hasil.GetValue(0).ToString());
                a.NamaCabang = hasil.GetValue(1).ToString();
                a.Alamat = hasil.GetValue(2).ToString();
                a.Tgl = DateTime.Parse(hasil.GetValue(3).ToString());
                a.Kota = hasil.GetValue(4).ToString();

                listCinema.Add(a);
            }
            return listCinema;
        }
        #endregion
    }
}
