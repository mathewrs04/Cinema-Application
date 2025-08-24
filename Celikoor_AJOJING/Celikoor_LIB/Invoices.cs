using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Celikoor_LIB
{
    public class Invoices
    {
        #region Data Members
        private int id;
        private DateTime tanggal;
        private double grandTotal;
        private double diskonNominal;
        private Konsumen konsumen;
        private Pegawai kasir;
        private string status;
        #endregion

        #region Constructors
        public Invoices()
        {
            this.Id = id;
            Tanggal = tanggal;
            GrandTotal = grandTotal;
            DiskonNominal = diskonNominal;
            Konsumen = konsumen;
            Kasir = kasir;
            Status = status;
        }
        #endregion

        #region Properties
        public int Id { get => id; set => id = value; }
        public DateTime Tanggal { get => tanggal; set => tanggal = value; }
        public double GrandTotal { get => grandTotal; set => grandTotal = value; }
        public double DiskonNominal { get => diskonNominal; set => diskonNominal = value; }
        public Konsumen Konsumen { get => konsumen; set => konsumen = value; }
        public Pegawai Kasir { get => kasir; set => kasir = value; }
        public string Status { get => status; set => status = value; }
        #endregion

        #region Methods
        public static List<Invoices> BacaData(string kriteria, string nilaiKriteria)
        {
            string sql = "select I.id, I.tanggal, I.grand_total, I.diskon_nominal, K.Nama as Nama_Kelompok, P.Nama as Nama_Pegawai, I.status" +
                " from invoices I inner join kelompoks K on K.id = I.kelompoks_id " +
                "Inner join pegawais P on P.Id = I.kasir_id"; ;
            if (kriteria != "")
            {
                sql += " where " + kriteria + " LIKE '%" + nilaiKriteria + "%'";
            }

                MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            List<Invoices> listInvoices = new List<Invoices>();
            while (hasil.Read() == true) 
            {
                Konsumen k = new Konsumen();
                k.Id = int.Parse(hasil.GetValue(4).ToString());


                Pegawai p = new Pegawai();
                p.Id = int.Parse(hasil.GetValue(5).ToString());

                Invoices i = new Invoices();

                i.Id = int.Parse(hasil.GetString(0));
                i.Tanggal = DateTime.Parse(hasil.GetString(1));
                i.GrandTotal = double.Parse(hasil.GetString(2));
                i.DiskonNominal = double.Parse(hasil.GetString(3));
                i.Konsumen = k;
                i.Kasir = p;
                i.Status = hasil.GetString(6);

                listInvoices.Add(i);
            }
            return listInvoices;
        }
        public static Boolean TambahData(Invoices invoice)
        {
            string sql = "insert into invoices (tanggal, grand_total, diskon_nominal, konsumens_id, kasir_id, status) " +
                "values('" + invoice.Tanggal.ToString("yyyy-MM-dd") + "','" + invoice.GrandTotal + "','" + invoice.DiskonNominal + "','" +
                invoice.Konsumen.Id + "','" + invoice.Kasir.Id + "','" + invoice.Status + "')";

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

        public static Boolean UbahData(Invoices invoice)
        {
            string sql = "update invoices set tanggal = '" + invoice.Tanggal.ToString("yyyy-MM-dd") + ", grand_total = '" + 
                invoice.GrandTotal + "', diskon_nominal = '" + invoice.DiskonNominal + "', konsumens_id = '" +
                invoice.Konsumen.Id + "', kasir_id = '" + invoice.Kasir.Id + "', status = '" + invoice.Status + "'";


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

        public static Boolean HapusData(string idHapus)
        {
            string sql = "delete from invoices where id = '" + idHapus + "'";
            int jumlahData = Koneksi.JalankanPerintahNonQuery(sql);
            if (jumlahData != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        #endregion
    }
}
