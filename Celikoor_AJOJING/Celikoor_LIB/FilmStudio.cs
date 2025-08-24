using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class FilmStudio
    {
        private Studio studio;
        private Film film;

        public FilmStudio()
        {
            Studio = studio;
            Film = film;
        }

        public Studio Studio { get => studio; set => studio = value; }
        public Film Film { get => film; set => film = value; }

        public static Boolean TambahData(Studio studio, Film film)
        {
            string sql = "insert into film_studio (studios_id, films_id) values('" + studio.Id + "','" + film.Id + "')";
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
        public static List<FilmStudio> BacaData(string atribut, string inisialData)
        {
            //string sql = "select f.nama as nama_film, s.nama as nama_film from film_studio fs " +
            //    "inner join films f on f.id = fs.films_id" +
            //    "inner join studios s on s.id = fs.studios_id";

            string sql = "select * from film_studio";
            if (atribut != "")
            {
                sql += " where " + atribut  + " like '%" + inisialData + "%'";
            }
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<FilmStudio> listFilmStudio = new List<FilmStudio>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                //baca data MySqlReader dan simpan di objek
                //Film film = new Film();
                //film.Judul = hasil.GetValue(1).ToString();

                //Studio studio = new Studio();
                //studio.Nama = hasil.GetValue(0).ToString();


                //FilmStudio fs = new FilmStudio();
                //fs.film = film;
                //fs.studio = studio;
                Studio std = new Studio();
                std.Id = int.Parse(hasil.GetString(0));

                Film f = new Film();
                f.Id = int.Parse(hasil.GetString(1));

                FilmStudio fs = new FilmStudio();
                fs.Studio = std;
                fs.Film = f;

                listFilmStudio.Add(fs);
            }
            return listFilmStudio;
        }

        public static Boolean UbahData(FilmStudio fs, string idStudio, string idFilm)
        {
            string sql = "update film_studio set studios_id = '" + fs.Studio.Id + "', films_id = '" + fs.Film.Id + "' where " +
                "studios_id = '" + idStudio + "' && films_id = '" + idFilm + "'";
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

        public static Boolean HapusData(FilmStudio fs)
        {
            string sql = "delete from film_studio where studios_id = '" + fs.Studio.Id + "' && films_id = '" + fs.Film.Id + "'";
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
    }
}
