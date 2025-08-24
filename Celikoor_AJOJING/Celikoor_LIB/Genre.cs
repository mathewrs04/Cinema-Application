using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Genre
    {
        #region Data members
        private int id;
        private string nama;
        private string deskripsi;
        #endregion

        #region Constructors
        public Genre()
        {
            Id = id;
            Nama = nama;
            Deskripsi = deskripsi;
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

        public static Boolean TambahData(Genre g)
        {
            string sql = "insert into genres (nama,deskripsi) values('" + g.Nama + "','" + g.Deskripsi + "')";
            int jumlah = Koneksi.JalankanPerintahNonQuery(sql);

            if( jumlah == 0)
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
            string sql = "delete from genres where Id ='" + id + "'";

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

        public static Genre BacaID(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from genres where " + kriteria + " Like '%" + nilaiKriteria + "%'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            if (hasil.Read() == true)
            {
                Genre genre = new Genre();
                genre.Id = int.Parse(hasil.GetString(0));
                genre.Nama = hasil.GetString(1);
                genre.Deskripsi = hasil.GetString(2);
                return genre;
            }
            else
            {
                return null;
            }
        }
        public static List<Genre> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "";
            if (nilaiKriteria == "") //jika tidak ada kriteria yang diisikan
            {
                sql = "select * from genres";
            }
            else
            {
                sql = "select * from genres where " + kriteria + " like '%" + nilaiKriteria + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<Genre> listGenre = new List<Genre>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                //baca data MySqlReader dan simpan di objek
                Genre genre = new Genre();
                genre.Id =int.Parse(hasil.GetString(0));
                genre.Nama = hasil.GetString(1);
                genre.Deskripsi = hasil.GetString(2);

                listGenre.Add(genre);
            }
            return listGenre;
        }
        public static Genre AmbilDataByKode(int kode)
        {
            string sql = sql = "select * from genres where id = '" + kode + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {
                Genre gen = new Genre();
                gen.id = int.Parse(hasil.GetValue(0).ToString());
                gen.Nama = hasil.GetValue(1).ToString();
                gen.Deskripsi = hasil.GetString(2);
                

                return gen;
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}
