using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Pegawai
    {

        #region Data Members
        private int id;
        private string nama;
        private string email;
        private string username;
        private string password;
        private string roles;


        #endregion

        #region Constructors
        public Pegawai()
        {
            Id = id;
            Nama = nama;
            Email = email;
            Username = username;
            Password = password;
            Roles = roles;
        }


        #endregion

        #region Properties

        public int Id { get => id; set => id = value; }
        public string Nama { get => nama; set => nama = value; }
        public string Email { get => email; set => email = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public string Roles { get => roles; set => roles = value; }

        #endregion

        #region Methods
        public static Boolean TambahData(Pegawai p)
        {
            string sql = "insert into pegawais(nama,email,username,password,roles) values('" +
                 p.Nama.Replace("'", "\\") + "','" + p.Email + "','" + p.Username + "', sha2('" + p.Password + "', 512),'" +
                p.Roles + "')";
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
            string sql = "delete from pegawais where id='" + id + "'";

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

        public static List<Pegawai> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "";
            if (kriteria == "") //jika tidak ada kriteria yang diisikan
            {
                sql = "select * from pegawais";
            }
            else
            {
                sql = "select * from pegawais where" + kriteria + " like %" + nilaiKriteria + "%";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<Pegawai> listPegawai = new List<Pegawai>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                //baca data MySqlReader dan simpan di objek
                Pegawai p = new Pegawai();
                p.Id = int.Parse(hasil.GetValue(0).ToString());
                p.Nama = hasil.GetValue(1).ToString();
                p.Email = hasil.GetValue(2).ToString();
                p.Username = hasil.GetValue(3).ToString();
                p.Password = hasil.GetValue(4).ToString();
                p.Roles = hasil.GetValue(5).ToString();
                listPegawai.Add(p);
            }
            return listPegawai;
        }      

        public static Pegawai AmbilDataByKode(int id)
        {
            string sql = "select * from pegawais where id = '" + id + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            hasil.Read();

            if (hasil.Read() == true)
            {
                Pegawai p = new Pegawai();
                p.Id = int.Parse(hasil.GetValue(0).ToString());
                p.Nama = hasil.GetValue(1).ToString();
                p.Email = hasil.GetValue(2).ToString();
                p.Username = hasil.GetValue(3).ToString();
                p.Password = hasil.GetValue(4).ToString();
                p.Roles = hasil.GetValue(5).ToString();

                return p;
            }
            else
            {
                return null;
            }
        }

        public static Pegawai CekLogin(string username, string password)
        {
            string sql = "";

            sql = "select * from pegawais where Username='" + username + "' AND Password = SHA2('" + password + "', 512)";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            while (hasil.Read() == true) //selama ini masih ada data atau masih bisa membaca data
            {

                Pegawai p = new Pegawai();
                p.Id = int.Parse(hasil.GetValue(0).ToString());
                p.Nama = hasil.GetValue(1).ToString();
                p.Email = hasil.GetValue(2).ToString();
                p.Username = hasil.GetValue(3).ToString();
                p.Password = hasil.GetValue(4).ToString();
                p.Roles = hasil.GetValue(5).ToString();
                return p;
            }
            return null;
        }
        #endregion
    }
}
