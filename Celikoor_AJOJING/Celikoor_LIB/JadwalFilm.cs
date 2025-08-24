using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class JadwalFilm
    {
        #region Data Members
        private int id;
        private DateTime tanggal;
        private string jamPemutaran;
        #endregion

        #region Constructors
        public int Id { get => id; set => id = value; }
        public DateTime Tanggal { get => tanggal; set => tanggal = value; }
        public string JamPemutaran { get => jamPemutaran; set => jamPemutaran = value; }
        #endregion

        #region Properties
        public JadwalFilm()
        {
            Id = id;
            Tanggal = tanggal;
            JamPemutaran = jamPemutaran;
        }
        #endregion

        #region Methods
        public static JadwalFilm AmbilDataByKode(string id)
        {
            string sql = "select * from jadwal_films where id = '" + id + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            JadwalFilm jf = new JadwalFilm();
            jf.Id = int.Parse(hasil.GetString(0));
            jf.Tanggal = DateTime.Parse(hasil.GetString(1));
            jf.JamPemutaran = hasil.GetString(2);
            return jf;
        }

        public static List<JadwalFilm> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "";
            if (kriteria == "") //jika tidak ada kriteria yang diisikan
            {
                sql = "select * from jadwal_films";
            }
            else
            {
                sql = "select * from jadwal_films where" + kriteria + " like %" + nilaiKriteria + "%";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<JadwalFilm> listJadwalFilm = new List<JadwalFilm>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                JadwalFilm jf = new JadwalFilm();
                jf.Id = int.Parse(hasil.GetString(0));
                jf.Tanggal = DateTime.Parse(hasil.GetString(1));
                jf.JamPemutaran = hasil.GetString(2);
                listJadwalFilm.Add(jf);
            }
            return listJadwalFilm;
        }

        public static void TambahData(JadwalFilm jf)
        {
            string sql = "insert into jadwal_films(tanggal, jamPemutaran) values('" + jf.Tanggal + "'" + jf.JamPemutaran + "'";
            Koneksi.JalankanPerintahQuery(sql);
        }

        public static Boolean HapusData(JadwalFilm jf)
        {
            string sql = "delete from jadwalfilms where jf.Id='" + "'";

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

        public static JadwalFilm BacaDataId(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from jadwal_films where " + kriteria + " Like '%" + nilaiKriteria + "%'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);


            if (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                JadwalFilm jf = new JadwalFilm();
                jf.Id = int.Parse(hasil.GetString(0));
                jf.Tanggal = DateTime.Parse(hasil.GetString(1));
                jf.JamPemutaran = hasil.GetString(2);
                return jf;
            }
            else
            {
                return null; ;
            }
        }
        #endregion

    }
}

