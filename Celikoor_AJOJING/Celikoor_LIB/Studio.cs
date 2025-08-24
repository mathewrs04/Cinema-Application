using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Studio
    {
        #region Data Members
        private int id;
        private string nama;
        private int kapasitas;
        private JenisStudio jenisStudio;
        private Cinema cinema;
        private int hargaWeekday;
        private int hargaWeekend;
        #endregion

        #region Construtors
        public Studio()
        {
            this.Id = id;
            this.Nama = nama;
            this.Kapasitas = kapasitas;
            this.JenisStudio = jenisStudio;
            this.Cinema = cinema;
            this.HargaWeekday = hargaWeekday;
            this.HargaWeekend = hargaWeekend;
        }
        #endregion

        #region Properties
        public int Id { get => id; set=> id = value; }
        public string Nama { get => nama; set => nama = value; }
        public int Kapasitas { get => kapasitas; set => kapasitas = value; }
        public JenisStudio JenisStudio { get => jenisStudio; set => jenisStudio = value; }
        public Cinema Cinema { get => cinema; set => cinema = value; }
        public int HargaWeekday { get => hargaWeekday; set => hargaWeekday = value; }
        public int HargaWeekend { get => hargaWeekend; set => hargaWeekend = value; }
        #endregion

        #region Methods
        
        public override string ToString()
        {
            return Nama;
        }
        public static Boolean TambahData(Studio std)
        {
            string sql = "insert into studios (nama, kapasitas, jenis_Studios_id, cinemas_id, harga_Weekday, harga_Weekend) values('" 
                + std.Nama + "','" + std.Kapasitas + "','" + std.JenisStudio.Id + "','" + std.Cinema.Id + "','" 
                + std.HargaWeekday + "','" + std.hargaWeekend + "')";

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

        public static Boolean UbahData(Studio std)
        {
            string sql = "update studios set Nama = '" + std.Nama.Replace("'", "\\") + "', Kapasitas = '" +
                std.Kapasitas + "', Jenis_Studios_Id = '" + std.JenisStudio.Id + "', Cinemas_Id = '" +
                std.Cinema.Id + "', Harga_Weekday = '" + std.hargaWeekday + "', Harga_Weekend = '" + std.hargaWeekend
                + "' where id = '" + std.Id + "'";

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

        public static Boolean HapusData(string std)
        {
            string sql = "delete from studios where id='" + std+ "'";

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

        public static List<Studio> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "select S.id, S.nama, S.kapasitas, JS.nama, C.nama_cabang, S.harga_weekday, S.harga_weekend from studios s " +
                    "inner join jenis_studios JS on JS.id = S.jenis_studios_id " +
                    "inner join cinemas C on C.id = S.cinemas_id";

            if (kriteria != "")
            {
                sql += " where " + kriteria + " LIKE '%" + nilaiKriteria + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Studio> listStudio = new List<Studio>();
            while (hasil.Read() == true)
            {
                JenisStudio js = new JenisStudio();
                js.Nama = hasil.GetValue(3).ToString();

                Cinema c = new Cinema();
                c.NamaCabang = hasil.GetValue(4).ToString();

                Studio s = new Studio();
                s.Id = int.Parse(hasil.GetString(0));
                s.Nama = hasil.GetString(1);
                s.Kapasitas = int.Parse(hasil.GetString(2));
                s.JenisStudio = js;
                s.Cinema = c;
                s.HargaWeekday = int.Parse(hasil.GetString(5));
                s.HargaWeekend = int.Parse(hasil.GetString(6));

                listStudio.Add(s);
            }
            return listStudio;
        }

      

        public static Studio AmbilDataByKode(string kode)
        {
            string sql = "select * from studios where id = '" + kode + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {
                JenisStudio js = new JenisStudio();
                js.Id = int.Parse(hasil.GetValue(3).ToString());

                Cinema c = new Cinema();
                c.Id = int.Parse(hasil.GetValue(4).ToString());

                Studio s = new Studio();
                s.Id = int.Parse(hasil.GetString(0));
                s.Nama = hasil.GetString(1);
                s.Kapasitas = int.Parse(hasil.GetString(2));
                s.JenisStudio = js;
                s.Cinema = c;
                s.HargaWeekday = int.Parse(hasil.GetString(5));
                s.HargaWeekend = int.Parse(hasil.GetString(6));
                return s;
            }
            else
            {
                return null;
            }
        }

        public static List<Studio> BacaDataStudioFilm(string kriteria, string nilaiKriteria)
        {
            string sql = "select S.id, S.nama, S.kapasitas, JS.nama, C.nama_cabang, S.harga_weekday, S.harga_weekend from studios s " +
                    "inner join jenis_studios JS on JS.id = S.jenis_studios_id " +
                    "inner join cinemas C on C.id = S.cinemas_id";

            if (kriteria != "")
            {
                sql += " where " + kriteria + "='" + nilaiKriteria + "'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Studio> listStudio = new List<Studio>();
            while (hasil.Read() == true)
            {
                JenisStudio js = new JenisStudio();
                js.Nama = hasil.GetValue(3).ToString();

                Cinema c = new Cinema();
                c.NamaCabang = hasil.GetValue(4).ToString();

                Studio s = new Studio();
                s.Id = int.Parse(hasil.GetString(0));
                s.Nama = hasil.GetString(1);
                s.Kapasitas = int.Parse(hasil.GetString(2));
                s.JenisStudio = js;
                s.Cinema = c;
                s.HargaWeekday = int.Parse(hasil.GetString(5));
                s.HargaWeekend = int.Parse(hasil.GetString(6));

                listStudio.Add(s);
            }
            return listStudio;
        }

        public static Studio BacaDataStudioCinema(string cinema, string studio)
        {
            string sql = "select S.id, S.nama, S.kapasitas, JS.nama, C.nama_cabang, S.harga_weekday, S.harga_weekend from studios s " +
                    "inner join jenis_studios JS on JS.id = S.jenis_studios_id " +
                    "inner join cinemas C on C.id = S.cinemas_id where C.nama_cabang = '" + cinema + "' and S.nama = '" + studio + "'";




            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);


            if (hasil.Read() == true)
            {
                JenisStudio js = new JenisStudio();
                js.Nama = hasil.GetValue(3).ToString();

                Cinema c = new Cinema();
                c.NamaCabang = hasil.GetValue(4).ToString();

                Studio s = new Studio();
                s.Id = int.Parse(hasil.GetString(0));
                s.Nama = hasil.GetString(1);
                s.Kapasitas = int.Parse(hasil.GetString(2));
                s.JenisStudio = js;
                s.Cinema = c;
                s.HargaWeekday = int.Parse(hasil.GetString(5));
                s.HargaWeekend = int.Parse(hasil.GetString(6));
                return s;

            }
            else { return null; }


        }
        #endregion
    }
}
