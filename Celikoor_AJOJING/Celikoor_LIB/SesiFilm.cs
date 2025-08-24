using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Celikoor_LIB
{
    public class SesiFilm
    {
        #region Datamember
        private JadwalFilm jadwalFilm;
        private FilmStudio filmStudio;



        public JadwalFilm JadwalFilm { get => jadwalFilm; set => jadwalFilm = value; }
        public FilmStudio FilmStudio { get => filmStudio; set => filmStudio = value; }

        #endregion

        #region Constructor
        public SesiFilm()
        {
            JadwalFilm = jadwalFilm;
            FilmStudio = filmStudio;
        }
        #endregion

        #region Method
        public override string ToString()
        {
            return base.ToString();
        }

        public static Boolean TambahData(SesiFilm sf)
        {
            string sql = "insert into sesi_films (jadwal_film_id, studios_id, films_id) " +
                "values ('" + sf.JadwalFilm.Id + "','" + sf.FilmStudio.Studio.Id + "','" + sf.FilmStudio.Film.Id + "')";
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


        public static List<SesiFilm> BacaData(string namaAttribute, string initialData)
        {
            string sql = "select F.judul, S.Nama, JF.jam_pemutaran from sesi_films SF" +
                         " inner join films F on F.id = SF.films_id" +
                         " inner join studios S on S.id = SF.studios_id" +
                         " inner join jadwal_films JF on JF.id = jadwal_film_id ";

            //string sql = "select * from sesi_films";
            if (namaAttribute != "")
            {
                sql += " where " + namaAttribute + " LIKE '%" + initialData + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<SesiFilm> listSesiFilm = new List<SesiFilm>();
            while (hasil.Read() == true)
            {


                FilmStudio fs = new FilmStudio();
                fs.Studio.Id = int.Parse(hasil.GetString(2));
                fs.Film.Id = int.Parse(hasil.GetString(3));

                JadwalFilm jf = new JadwalFilm();
                jf.JamPemutaran = hasil.GetString(2);

                SesiFilm sesiFilm = new SesiFilm();
                sesiFilm.FilmStudio = fs;
                sesiFilm.JadwalFilm = jf;

                //Film f = new Film();
                //f.Id = int.Parse(hasil.GetString(0));

                //Studio s = new Studio();
                //s.Id = int.Parse(hasil.GetString(1));

                //JadwalFilm jf = new JadwalFilm();
                //jf.Id = int.Parse(hasil.GetString(2));

                //SesiFilm sesiFilm = new SesiFilm();
                //sesiFilm.Film = f;
                //sesiFilm.Studio = s;
                //sesiFilm.JadwalFilm = jf;

                listSesiFilm.Add(sesiFilm);
            }
            return listSesiFilm;
        }

        public static List<SesiFilm> BacaDataSesiFilm(string namaAttribute, string initialData)
        {
            string sql = "select F.judul, S.Nama, JF.jam_pemutaran from sesi_films SF" +
                         " inner join films F on F.id = SF.films_id" +
                         " inner join studios S on S.id = SF.studios_id" +
                         "inner join jadwal_films JF on JF.id = jadwal_film_id ";


            if (namaAttribute != "")
            {
                sql += " where " + namaAttribute + "='" + initialData + "='";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<SesiFilm> listSesiFilm = new List<SesiFilm>();
            while (hasil.Read() == true)
            {
                FilmStudio fs = new FilmStudio();
                fs.Studio.Id = int.Parse(hasil.GetString(2));
                fs.Film.Id = int.Parse(hasil.GetString(3));

                JadwalFilm jf = new JadwalFilm();
                jf.JamPemutaran = hasil.GetString(2);

                SesiFilm sesiFilm = new SesiFilm();
                sesiFilm.FilmStudio = fs;
                sesiFilm.JadwalFilm = jf;


                listSesiFilm.Add(sesiFilm);
            }
            return listSesiFilm;
        }

        public static Boolean HapusData(SesiFilm sf)
        {
            string sql = "delete from studios where " +
                "jadwal_film_Id='" + sf.JadwalFilm.Id +
                "' && studios_id='" + sf.FilmStudio.Studio.Id +
                "' && films_id='" + sf.FilmStudio.Film.Id + "'";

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

        public static Boolean UbahData(SesiFilm sf, string jdwlFlm, string stud, string filmmm)
        {
            string sql = "update sesi_films set jadwal_film_id = '" + sf.JadwalFilm.Id + "', studios_id = '" +
                sf.FilmStudio.Studio.Id + "', films_Id = '" + sf.FilmStudio.Film.Id + "' " +
                "where jadwal_film_id = '" + jdwlFlm + "' && studios_id ='" + stud + "' && films_id ='" + filmmm + "'";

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
