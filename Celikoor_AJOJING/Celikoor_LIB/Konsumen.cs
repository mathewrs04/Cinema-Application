using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Konsumen
    {
        #region data members
        private int id;
        private string nama;
        private string email;
        private string noHp;
        private string gender;
        private DateTime tglLahir;
        private double saldo;
        private string username;
        private string password;
        #endregion

        #region constructor
        public Konsumen()
        {
            Id = id;
            Nama = nama;
            Email = email;
            NoHp = noHp;
            Gender = gender;
            TglLahir = tglLahir;
            Saldo = saldo;
            Username = username;
            Password = password;
        }
        #endregion

        #region properties
        public int Id { get => id; set => id = value; }
        public string Nama { get => nama; set => nama = value; }
        public string Email { get => email; set => email = value; }
        public string NoHp { get => noHp; set => noHp = value; }
        public string Gender { get => gender; set => gender = value; }
        public DateTime TglLahir { get => tglLahir; set => tglLahir = value; }
        public double Saldo { get => saldo; set => saldo = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        #endregion

        #region methods
        public static Boolean TambahData(Konsumen kon)
        {
            string sql = "insert into konsumens(nama, email, no_hp, gender, tgl_Lahir, saldo, username, password) " + "values ('"  + 
                kon.Nama.Replace("'", "\\") + "','" + kon.Email + "','"+ kon.NoHp + "','" + kon.Gender + "','" + kon.TglLahir.ToString("yyyy-MM-dd") + "','" +
                        kon.Saldo + "','" + kon.Username + "' ,SHA2 ('" + kon.Password + "' ,512)" + ")";
            int jumlahData = Koneksi.JalankanPerintahNonQuery(sql);
            if (jumlahData == 0)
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
            string sql = "delete from konsumens where id = '" + id + "'";
            int jumlahData = Koneksi.JalankanPerintahNonQuery(sql);
            if (jumlahData == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static Konsumen BacaDataPerorangan(string username)
        {
            string sql = "select * from konsumens where username = '" + username + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql)
;
            while (hasil.Read() == true)
            {
                Konsumen kon = new Konsumen();
                kon.id = int.Parse(hasil.GetValue(0).ToString());
                kon.Nama = hasil.GetValue(1).ToString();
                kon.Email = hasil.GetValue(2).ToString();
                kon.NoHp = hasil.GetValue(3).ToString();
                kon.Gender = hasil.GetValue(4).ToString();
                kon.TglLahir = DateTime.Parse(hasil.GetValue(5).ToString());
                kon.Saldo = int.Parse(hasil.GetValue(6).ToString());
                kon.Username = hasil.GetValue(7).ToString();
                kon.Password = hasil.GetValue(8).ToString();
                return kon;
            }
            return null;
        }

        public static List<Konsumen> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "";

            if (kriteria == "") //jika tidak ada kriteria yang diisikan
            {
                sql = "select * from konsumens";
            }
            else
            {
                sql = "select * from konsumens where " + kriteria + " like '%" + nilaiKriteria + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            //buat list utk tampung data
            List<Konsumen> listKonsumen = new List<Konsumen>();
            while (hasil.Read() == true) // selama masih ada data atau masih bisa membaca data 
            {
                Konsumen kon = new Konsumen();
                kon.id = int.Parse(hasil.GetValue(0).ToString());
                kon.Nama = hasil.GetValue(1).ToString();
                kon.Email = hasil.GetValue(2).ToString();
                kon.NoHp = hasil.GetValue(3).ToString();
                kon.Gender = hasil.GetValue(4).ToString();
                kon.TglLahir = DateTime.Parse(hasil.GetValue(5).ToString());
                kon.Saldo = int.Parse(hasil.GetValue(6).ToString());
                kon.Username = hasil.GetValue(7).ToString();
                kon.Password = hasil.GetValue(8).ToString();
                listKonsumen.Add(kon);      
            }
            return listKonsumen;
        }

        public static Boolean UbahPassword(Konsumen kon)
        {
            string sql = "update konsumens set password = sha2('" + kon.Password + "', 512)";
            int jumlahUbah = Koneksi.JalankanPerintahNonQuery(sql);
            Boolean status;
            if (jumlahUbah == 0)
            {
                status = false;
            }
            else
            {
                status = true;
            }
            return status;
        }


        public static Boolean UbahData(Konsumen kon)
        {
            string sql = "update konsumens set Nama='" + kon.Nama.Replace("'", "\\") + "',email='" + kon.Email + "',no_hp='" + kon.NoHp +
                "',gender='" + kon.Gender +  "',tgl_lahir='" + kon.TglLahir.ToString("yyyy-MM-dd") + "',saldo='" + kon.Saldo +
                "',username='" + kon.Username + "' where id='" + kon.Id + "'";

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

        public static int GenerateKode()
        {
            string sql = "select max(id) from konsumens";

            string hasilKode = "";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read() == true)
            {   
                int kodeTerbaru = int.Parse(hasil.GetValue(0).ToString()) + 1;

                hasilKode = kodeTerbaru.ToString().PadLeft(3,'0');

            }
            else
            {
                hasilKode = "001";
            }
            return int.Parse(hasilKode);
        }

        public static Konsumen AmbilDataByKode(int kode)
        {
            string sql = sql = "select id, nama, email,no_hp, gender, tgl_Lahir, saldo, username, password " +
                "from konsumens where id = '" + kode + "'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            if (hasil.Read() == true)
            {
                Konsumen kon = new Konsumen();
                kon.id = int.Parse(hasil.GetValue(0).ToString());
                kon.Nama = hasil.GetValue(1).ToString();
                kon.Email = hasil.GetValue(2).ToString();
                kon.NoHp = hasil.GetValue(3).ToString();
                kon.Gender = hasil.GetValue(4).ToString();
                kon.TglLahir = DateTime.Parse(hasil.GetValue(5).ToString());
                kon.Saldo = int.Parse(hasil.GetValue(6).ToString());
                kon.Username = hasil.GetValue(7).ToString();
                kon.Password = hasil.GetValue(8).ToString();

                return kon;
            }
            else
            {
                return null;
            }
        }
        public static bool CekUsername(string username)
        {
            string sql = "select * from konsumens where username = '" + username + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            if (hasil.Read() == true)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static Konsumen CekLogin(string username, string password)
        {
            string sql = "";

            sql = "select * from konsumens where Username='" + username + "' AND Password = SHA2('" + password + "', 512)";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            while (hasil.Read() == true) //selama ini masih ada data atau masih bisa membaca data
            {

                Konsumen kon = new Konsumen();
                kon.id = int.Parse(hasil.GetValue(0).ToString());
                kon.Nama = hasil.GetValue(1).ToString();
                kon.Email = hasil.GetValue(2).ToString();
                kon.NoHp = hasil.GetValue(3).ToString();
                kon.Gender = hasil.GetValue(4).ToString();
                kon.TglLahir = DateTime.Parse(hasil.GetValue(5).ToString());
                kon.Saldo = int.Parse(hasil.GetValue(6).ToString());
                kon.Username = hasil.GetValue(7).ToString();
                kon.Password = hasil.GetValue(8).ToString();
                return kon;
            }
            return null;
        }
        #endregion
    }
}
