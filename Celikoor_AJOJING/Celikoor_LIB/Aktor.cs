using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Aktor
    {
        #region Data members
        private int id;
        private string nama;
        private DateTime tglLahir;
        private string gender; 
        private string negaraAsal;
        #endregion

        #region Constructors
        public Aktor()
        {
            Id = id;
            Nama = nama;
            TglLahir = tglLahir;
            Gender = gender;
            NegaraAsal = negaraAsal;
        }
        #endregion

        #region Properties
        public int Id { get => id; set => id = value; }
        public string Nama { get => nama; set => nama = value; }
        public DateTime TglLahir { get => tglLahir; set => tglLahir = value; }
        public string Gender { get => gender; set => gender = value; }
        public string NegaraAsal { get => negaraAsal; set => negaraAsal = value; }
        #endregion

        #region Methods

        public override string ToString()
        {
            return Nama;
        }
        public static Boolean TambahData(Aktor a)
        {
            string sql = "insert into aktors(nama, tgl_Lahir, gender, negara_asal) " + "values ('" +
                a.Nama.Replace("'", "\\") + "','" + a.TglLahir.ToString("yyyy-MM-dd") + "','" + a.Gender + "','" +
                        a.NegaraAsal + "')";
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

        public static Aktor BacaId(string id)
        {
            string sql = "select * from aktors where id = '" + id + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            Aktor a = new Aktor();
            a.Id = int.Parse(hasil.GetString(0));
            a.Nama = hasil.GetString(1);
            a.TglLahir = DateTime.Parse(hasil.GetString(2));
            a.Gender = hasil.GetString(3);
            a.NegaraAsal = hasil.GetString(4);
            return a;

        }
        public static Boolean UbahData(Aktor a)
        {
            string sql = "update aktors set Nama = '" + a.Nama.Replace("'", "\\") + "', Tgl_Lahir = '" +
                a.TglLahir.ToString("yyyy-MM-dd") + "', Gender = '" + a.Gender + "', Negara_Asal = '" + 
                a.NegaraAsal + "' where id = '" + a.Id + "'";

            int jumlahDiubah = Koneksi.JalankanPerintahNonQuery(sql);
            Boolean Status;
            if (jumlahDiubah == 0)
            {
                Status = false;
            }
            else
            {
                Status = true;
            }
            return Status;
        }

        public static Boolean HapusData(string id)
        {
            string sql = "delete from aktors where id='" + id + "'";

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

        public static string GenerateKode(Aktor a)
        {
            string sql = "select max(id) from aktors";

            string hasilKode = "";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {
                int kodeTerbaru = int.Parse(hasil.GetValue(0).ToString()) + 1;

                hasilKode = a.Id + kodeTerbaru.ToString().PadLeft(3, '0');

            }
            else
            {
                hasilKode = "001";
            }
            return hasilKode;
        }

        public static Aktor AmbilDataByKode(string kode)
        {
            string sql = "select * from aktors where id = '" + kode + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {
                Aktor a = new Aktor();
                a.Id = int.Parse(hasil.GetValue(0).ToString());
                a.Nama = hasil.GetValue(1).ToString();
                a.TglLahir = DateTime.Parse(hasil.GetValue(2).ToString());
                a.Gender = hasil.GetValue(3).ToString();
                a.NegaraAsal = hasil.GetValue(4).ToString();
                return a;
            }
            else
            {
                return null;
            }
        }

        public static List<Aktor> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "";
            if (kriteria == "")
            {
                sql = "select * from aktors";
            }
            else
            {
                sql = "select * from aktors where " + kriteria + " LIKE '%" + nilaiKriteria + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Aktor> listAktor = new List<Aktor>();
            while (hasil.Read() == true)
            {
                Aktor a = new Aktor();
                a.Id = int.Parse(hasil.GetString(0));
                a.Nama = hasil.GetString(1);
                a.TglLahir = DateTime.Parse(hasil.GetString(2));
                a.Gender = hasil.GetString(3);
                a.NegaraAsal = hasil.GetString(4);

                listAktor.Add(a);
            }
            return listAktor;
        }
       
        #endregion
    }
}