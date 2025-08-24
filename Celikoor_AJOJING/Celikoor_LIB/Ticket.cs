using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celikoor_LIB
{
    public class Ticket
    {
        private Invoices invoices;
        private string nomorKursi;
        private int statusHadir;
        private Pegawai operator_Pegawai;
        private double harga;
        private JadwalFilm jadwalFilm;
        private Studio studio;
        private Film film;

        public Ticket()
        {
            Invoices = invoices;
            NomorKursi = nomorKursi;
            StatusHadir = statusHadir;
            Operator_Pegawai = operator_Pegawai;
            Harga = harga;
            JadwalFilm = jadwalFilm;
            Studio = studio;
            Film = film;
        }

        #region properties
        public Invoices Invoices { get => invoices; set => invoices = value; }
        public string NomorKursi { get => nomorKursi; set => nomorKursi = value; }
        public int StatusHadir { get => statusHadir; set => statusHadir = value; }
        public Pegawai Operator_Pegawai { get => operator_Pegawai; set => operator_Pegawai = value; }
        public double Harga { get => harga; set => harga = value; }
        public JadwalFilm JadwalFilm { get => jadwalFilm; set => jadwalFilm = value; }
        public Studio Studio { get => studio; set => studio = value; }
        public Film Film { get => film; set => film = value; }
        #endregion

        public static List<Ticket> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "select * from ticket";

            if (kriteria != "")
            {
                sql += " where " + kriteria + " LIKE '%" + nilaiKriteria + "%'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Ticket> listTicket = new List<Ticket>();
            while (hasil.Read() == true)
            {
                Invoices invcs = new Invoices();
                invcs.Id = int.Parse(hasil.GetString(0));

                Pegawai peg = new Pegawai();
                peg.Id = int.Parse(hasil.GetString(3));

                JadwalFilm jf = new JadwalFilm();
                jf.Id = int.Parse(hasil.GetString(5));

                Studio s = new Studio();
                s.Id = int.Parse(hasil.GetString(6));

                Film f = new Film();
                f.Id = int.Parse(hasil.GetString(7));

                Ticket t = new Ticket();
                t.Invoices = invcs;
                t.NomorKursi = hasil.GetString(1);
                t.StatusHadir = int.Parse(hasil.GetString(2));
                t.Operator_Pegawai = peg;
                t.Harga = int.Parse(hasil.GetString(4));
                t.JadwalFilm = jf;
                t.Studio = s;
                t.Film = f;

                listTicket.Add(t);
            }
            return listTicket;
        }

        public static Boolean HapusData(Ticket ti)
        {
            string sql = "delete from ticket where nomor_kursi='" + ti.NomorKursi +"'";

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

        public static Boolean UbahData(Ticket t1, Ticket t2)
        {
            string sql = "update tikets set invoices_id= '" + t2.Invoices.Id + "', nomor_kursi= '" + t2.NomorKursi + 
                "', status_hadir = '" + t2.StatusHadir + "', operator_id = '" + t2.Operator_Pegawai.Id + "', harga ='" +
                t2.Harga + "', jadwal_film_id = '" + t2.JadwalFilm.Id + "', studios_id = '" + t2.Studio.Id + "', films_id = '" +
                t2.Film.Id + 
                "' where invoices_id ='" + t1.Invoices.Id + "' && nomor_kursi = '" + t1.NomorKursi + "' && operator_id = '"+
                t1.Operator_Pegawai.Id + "' && jadwal_film_id = '" + t1.JadwalFilm.Id + "' && studios_id = '" + t1.Studio.Id +
                "' && films_id = '" + t1.Film.Id + "'";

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

        public static Boolean TambahData(Ticket t)
        {
            string sql = "insert into tikets (invoices_id, nomor_kursi, status_hadir, operator_id, harga, jadwal_film_id, studios_id, films_id) " +
                "values ('" + t.Invoices.Id + "','" + t.NomorKursi + "','" + t.StatusHadir + "','" + t.Operator_Pegawai.Id + "','" + t.Harga + "','" + 
                t.JadwalFilm.Id + "','" + t.Studio.Id + "','" + t.Film.Id + "')";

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
    }
}
