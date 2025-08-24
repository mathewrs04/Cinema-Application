using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Celikoor_LIB
{
    public class Film
    {
        #region Datamember
        private int id;
        private string judul;
        private string sinopsis;
        private int tahun;
        private int durasi;
        private Kelompok kelompok;
        private string bahasa;
        private int isSubIndo;
        private string coverImage;
        private double diskonNominal;
        #endregion

        #region Constructor
        public Film()
        {
            Id = id;
            Judul = judul;
            Sinopsis = sinopsis;
            Tahun = tahun;
            Durasi = durasi;
            Kelompok = kelompok;
            Bahasa = bahasa;
            IsSubIndo = isSubIndo;
            CoverImage = coverImage;
            DiskonNominal = diskonNominal;
        }
        #endregion

        #region Properties
        public int Id { get => id; set => id = value; }
        public string Judul { get => judul; set => judul = value; }
        public string Sinopsis { get => sinopsis; set => sinopsis = value; }
        public int Tahun { get => tahun; set => tahun = value; }
        public int Durasi { get => durasi; set => durasi = value; }
        public Kelompok Kelompok { get => kelompok; set => kelompok = value; }
        public string Bahasa { get => bahasa; set => bahasa = value; }
        public int IsSubIndo { get => isSubIndo; set => isSubIndo = value; }
        public string CoverImage { get => coverImage; set => coverImage = value; }
        public double DiskonNominal { get => diskonNominal; set => diskonNominal = value; }
        #endregion

        #region Method
        public override string ToString()
        {
            return Judul;
        }


        public static Film AmbilDataByKode(string id)
        {
            string sql = "select F.id, F.judul, F.sinopsis, F.tahun, F.durasi, K.Nama as Nama_Kelompok, F.bahasa, F.is_sub_indo, F.cover_image, F.diskon_nominal" +
                " from films F inner join kelompoks K on K.id = F.kelompoks_id";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            Kelompok kel = new Kelompok();
            kel.Id = int.Parse(hasil.GetString(6));

            Film film = new Film();
            film.Id = int.Parse(hasil.GetString(0));
            film.Judul = hasil.GetString(1);
            film.Sinopsis = hasil.GetString(2);
            film.Tahun = int.Parse(hasil.GetString(3));
            film.Durasi = int.Parse(hasil.GetString(4));
            film.Kelompok = kel;
            film.Bahasa = hasil.GetString(6);
            film.IsSubIndo = int.Parse(hasil.GetString(7));
            film.CoverImage = hasil.GetString(8);
            film.DiskonNominal = double.Parse(hasil.GetString(9));
            return film;
        }

        public static Film BacaId(string namaAttribute, string initialData)
        {
            {
                string sql = "select * from films where " + namaAttribute + " Like '%" + initialData + "%'";
                MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
                if (hasil.Read() == true)
                {
                    Kelompok kel = Kelompok.BacaId("id", hasil.GetString(5));                   

                    Film film = new Film();
                    film.Id = int.Parse(hasil.GetString(0));
                    film.Judul = hasil.GetString(1);
                    film.Sinopsis = hasil.GetString(2);
                    film.Tahun = int.Parse(hasil.GetString(3));
                    film.Durasi = int.Parse(hasil.GetString(4));
                    film.Kelompok = kel;
                    film.Bahasa = hasil.GetString(6);
                    film.IsSubIndo = int.Parse(hasil.GetString(7));
                    film.CoverImage = hasil.GetString(8);
                    film.DiskonNominal = double.Parse(hasil.GetString(9));
                    return film;
                }
                else
                {
                    return null; ;
                }
            }
        }

        public static List<Film> BacaData(string namaAttribute, string initialData)
        {
            string sql = "select F.id, F.judul, F.sinopsis, F.tahun, F.durasi, K.Nama as Nama_Kelompok, F.bahasa, F.is_sub_indo, F.cover_image, F.diskon_nominal" +
                " from films F inner join kelompoks K on K.id = F.kelompoks_id";

            if(namaAttribute != "")
            {
                sql += " where " + namaAttribute + " LIKE '%" + initialData + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Film> listFilm = new List<Film>();
            while (hasil.Read() == true)  
            {
                Kelompok kel = Kelompok.BacaId("nama", hasil.GetString(5));
                

                Film film = new Film();
                film.Id = int.Parse(hasil.GetString(0));
                film.Judul = hasil.GetString(1);
                film.Sinopsis = hasil.GetString(2);
                film.Tahun = int.Parse(hasil.GetString(3));
                film.Durasi = int.Parse(hasil.GetString(4));
                film.Kelompok = kel;
                film.Bahasa = hasil.GetString(6);
                film.IsSubIndo = int.Parse(hasil.GetString(7));
                film.CoverImage = hasil.GetString(8);
                film.DiskonNominal = double.Parse(hasil.GetString(9));

                

                listFilm.Add(film);
            }
            return listFilm;
        }

        public static Boolean TambahData(Film flm)
        {
            string sql = "insert into films (judul, sinopsis, tahun, durasi, kelompoks_id, bahasa, is_sub_indo, cover_image, diskon_nominal) " +
                "values('" +flm.Judul + "','" + flm.Sinopsis + "','" + flm.Tahun + "','" + flm.Durasi + "','" + flm.Kelompok.Id + "','" + 
                flm.Bahasa + "','" + flm.IsSubIndo + "','" + flm.CoverImage + "','" + flm.DiskonNominal +  "')";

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
            string sql = "delete from films where id='" + id + "'";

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

        public static Boolean UbahData(Film flm)
        {
            string sql = "update films set judul = '" + flm.Judul + "', sinopsis = '" + flm.Sinopsis + "', tahun = '" + flm.Tahun + 
                "', durasi = '" + flm.Durasi + "', kelompoks_id = '" + flm.Kelompok.Id + "', bahasa = '" + flm.Bahasa + 
                "', is_sub_indo = '" + flm.IsSubIndo + "', cover_image = '" + flm.CoverImage + "', diskon_nominal = '" + flm.DiskonNominal
                + "' where id = '" + flm.Id + "'";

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
        #endregion
    }
}
