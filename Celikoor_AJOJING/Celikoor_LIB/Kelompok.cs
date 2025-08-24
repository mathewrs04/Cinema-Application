using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Kelompok
    {
        private int id;
        private string nama;

        public Kelompok()
        {
            Id = id;
            Nama = nama;
        }

        public Kelompok(int id, string nama)
        {
            Id = id;
            Nama = nama;
        }

        public int Id { get => id; set => id = value; }
        public string Nama { get => nama; set => nama = value; }

        #region method

        //CRD

        public override string ToString()
        {
            return Nama;
        }
        public static Boolean TambahData(Kelompok kel)
        {
            string sql = "insert into kelompoks(nama) values('" + kel.Nama + "')";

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

        public static Boolean HapusData(Kelompok kel)
        {
            string sql = "delete from kelompoks where Id='" + kel.Id + "'";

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

        public static Kelompok BacaId(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from kelompoks where " + kriteria + " like '%" + nilaiKriteria + "%'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            if (hasil.Read() == true)
            {
                Kelompok kel = new Kelompok(int.Parse(hasil.GetValue(0).ToString()), hasil.GetValue(1).ToString());
                return kel;
            }
            else
            {
                return null;
            }
        }

        public static List<Kelompok> BacaData()
        {

            string sql = "select * from kelompoks";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<Kelompok> listKelompok = new List<Kelompok>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                //baca data MySqlReader dan simpan di objek
                Kelompok kel = new Kelompok(int.Parse(hasil.GetValue(0).ToString()), hasil.GetValue(1).ToString());
                listKelompok.Add(kel);
            }
            return listKelompok;
        }

        public static Kelompok AmbilDataByKode(int kode)
        {
            string sql = sql = "select * from kelompoks where id = '" + kode + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {
                Kelompok kel = new Kelompok(int.Parse(hasil.GetValue(0).ToString()), hasil.GetValue(1).ToString());


                return kel;
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}
