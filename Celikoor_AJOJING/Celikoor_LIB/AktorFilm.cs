using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Celikoor_LIB
{
    public class AktorFilm
    {
        #region Datamember

        private Aktor aktor;
        private Film film;
        private string peran;
        #endregion

        #region Constructor
        public AktorFilm()
        {
            Aktor = aktor;
            Film = film;
            Peran = peran;
        }
        #endregion

        #region Properties

        public Aktor Aktor { get => aktor; set => aktor = value; }
        public Film Film { get => film; set => film = value; }
        public string Peran { get => peran; set => peran = value; }
        #endregion

        #region Method
        public override string ToString()
        {
            return base.ToString();
        }

        public static Boolean TambahData(AktorFilm af)
        {
            string sql = "insert into aktor_film (aktors_id, films_id, peran) " +
                "values ('" + af.Aktor.Id + "','" + af.Film.Id + "','" + af.Peran + "')";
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

        //public static List<Aktor> BacaAktor(string idFilm)
        //{
        //    string sql = "select a.nama from aktor_film af " +
        //        "inner join aktor a on af.aktors_id = a.id where films_id = '" + idFilm + "'";
        //    MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
        //    List<Aktor> listAktor = new List<Aktor>();

        //    while (hasil.Read() == true)
        //    {
        //        Aktor ak = new Aktor();

        //        ak.Nama = hasil.GetString(0);

        //        listAktor.Add(ak);
        //    }
        //    return listAktor;
        //}

        public static List<AktorFilm> BacaData(string namaAttribute, string initialData)
        {
            //string sql = "select A.nama, F.judul, AF.peran from aktor_film AF" +
            //             " inner join aktors A on A.id = AF.aktors_id" +
            //             " inner join films F on F.id = AF.films_id";

            string sql = "select * from aktor_film";

            if (namaAttribute != "")
            {
                sql += " where " + namaAttribute + " LIKE '%" + initialData + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<AktorFilm> listAktorFilm = new List<AktorFilm>();
            while (hasil.Read() == true)
            {
                //Aktor a = new Aktor();
                //a.Nama = hasil.GetString(0);

                //Film f = new Film();
                //f.Judul = hasil.GetString(1);

                //AktorFilm af = new AktorFilm();
                //af.Aktor = a;
                //af.Film = f;
                //af.Peran = hasil.GetString(2);

                Aktor a = new Aktor();
                a.Id = int.Parse(hasil.GetString(0));

                Film f = new Film();
                f.Id= int.Parse(hasil.GetString(1));

                AktorFilm af = new AktorFilm();
                af.Aktor = a;
                af.Film = f;
                af.Peran = hasil.GetString(2);

                listAktorFilm.Add(af);
            }
            return listAktorFilm;
        }

        public static Boolean HapusData(AktorFilm af)
        {
            string sql = "delete from aktor_film where " +
                "aktors_Id='" + af.Aktor.Id +
                "' && studios_id='" + af.Film.Id + "'";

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

        public static Boolean UbahData(AktorFilm af1, AktorFilm af2)
        {
            string sql = "update  set aktors_id= '" + af2.Aktor.Id + "', films_Id= '" + af2.Film.Id + "', peran= '" + af2.Peran +
                "' where aktors_id='" + af1.Aktor.Id + "' && films_id ='" + af1.Film.Id + "' && peran = '" + af1.Peran + "'";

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

        public static List<AktorFilm> BacaDataAktor(string namaAttribute, string initialData)
        {
            string sql = "select A.nama, F.judul, AF.peran from aktor_film AF" +
                         " inner join aktors A on A.id = AF.aktors_id" +
                         " inner join films F on F.id = AF.films_id";


            if (namaAttribute != "")
            {
                sql += " where " + namaAttribute + "='" + initialData + "'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<AktorFilm> listAktorFilm = new List<AktorFilm>();
            while (hasil.Read() == true)
            {

                Aktor a = new Aktor();
                a.Nama = hasil.GetString(0);

                Film f = new Film();
                f.Judul = hasil.GetString(1);

                AktorFilm af = new AktorFilm();
                af.Aktor = a;
                af.Film = f;
                af.Peran = hasil.GetString(2);

                listAktorFilm.Add(af);
            }
            return listAktorFilm;
        }
        #endregion

    }
}
