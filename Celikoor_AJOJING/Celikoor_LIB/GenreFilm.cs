using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class GenreFilm
    {
        #region Datamember
        private Film film;
        private Genre genre;
        #endregion

        #region Constructor
        public GenreFilm()
        {
            Film = film;
            Genre = genre;
        }
        #endregion

        #region Properties
        public Film Film { get => film; set => film = value; }
        public Genre Genre { get => genre; set => genre = value; }
        #endregion


        #region Method

        
        public static List<GenreFilm> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from genre_film";
            if (kriteria != "")
            {
                sql += " where " + kriteria + " like '%" + nilaiKriteria + "%'"; 
            }
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            List<GenreFilm> listGF = new List<GenreFilm>();
            while (hasil.Read() == true)
            {


                Film film = Film.BacaId("id", hasil.GetString(0));

                Genre genre = Genre.BacaID("id", hasil.GetString(1));

                GenreFilm gf = new GenreFilm();
                gf.Film = film;
                gf.Genre = genre;

                listGF.Add(gf);
            }
            return listGF;
        }

        public static List<Genre> BacaGenre(string id)
        {
            string sql = "select genres_id from genre_film where films_id = '" + id + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            List<Genre> listGenre = new List<Genre>();
            while (hasil.Read() == true)
            {

                Genre genre = Genre.BacaID("id", hasil.GetString(0));
                listGenre.Add(genre);
            }
            return listGenre;
        }
        

    
        public static Boolean TambahData(GenreFilm gf)
        {
            string sql = "insert into genre_film(films_id, genres_id) values ('" + gf.Film.Id + "','" + gf.Genre.Id + "')";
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
        public static Boolean HapusData(string id)
        {
            string sql = "delete from genre_film where " +
                "films_id='" + id + "'";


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
        public static Boolean UbahData(GenreFilm gf, string filmId, string genreId)
        {
            string sql = "update genre_film set films_id = '" + gf.Film.Id + "', genres_id = '" +
                gf.Genre.Id + "' where films_id = '" + filmId + "' && genres_id ='" + genreId + "'";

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

        public static List<GenreFilm> BacaDataGenre(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from genre_film";
            if (kriteria != "")
            {
                sql += " where " + kriteria + " ='" + nilaiKriteria + "'";
            }
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            List<GenreFilm> listGF = new List<GenreFilm>();
            while (hasil.Read() == true)
            {


                Film film = Film.BacaId("id", hasil.GetString(0));

                Genre genre = Genre.BacaID("id", hasil.GetString(1));

                GenreFilm gf = new GenreFilm();
                gf.Film = film;
                gf.Genre = genre;

                listGF.Add(gf);
            }
            return listGF;
        }
        #endregion
    }
}
