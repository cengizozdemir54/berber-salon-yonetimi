using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;

namespace Berber_V._01
{
    public partial class FrmFreeRecord : DevExpress.XtraEditors.XtraForm
    {
        public FrmFreeRecord()
        {
            InitializeComponent();
        }
        public static string Randevu_bas_saat;
        public static string Randevu_bit_saat;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private SqlDataAdapter adtr = new SqlDataAdapter();
        private DataSet dtst = new DataSet();

        private void Kontrol()
        {
            if (bag.State == ConnectionState.Closed)
            {
                bag.Open();
            }
            kmt.Connection = bag;
            string gun, ay, yil;
            ay = DateTime.Now.Month.ToString();
            gun = DateTime.Now.Day.ToString();
            yil = DateTime.Now.Year.ToString();
            if (ay.Length <2)   ay = "0" + ay.ToString();
            if (gun.Length < 2) gun = "0" + gun.ToString();
            //kmt.CommandText = "Select Saat from Randevu WHERE Durum =1 AND CONVERT(VARCHAR(10), Tarih, 103) ='" + gun +"/"+ay+"/"+yil+ "' GROUP BY Saat ";
            //kmt.ExecuteNonQuery();

          
            SqlDataAdapter adtr = new SqlDataAdapter("Select Saat from Randevu WHERE Durum =1 AND CONVERT(VARCHAR(10), Tarih, 103) ='" + gun + "/" + ay + "/" + yil + "' GROUP BY Saat ", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Randevu");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
            string randevusaati1, randevusaati2;
            int randevusaatint1, randevusaatint2;
            for (int i = 0; i < gridView1.RowCount ; i++)
            {
                randevusaati1 = gridView1.GetRowCellValue(i, gridColumn1).ToString();
                randevusaati1 = randevusaati1.Substring(0, 2);
                randevusaati2 = gridView1.GetRowCellValue(i, gridColumn1).ToString();
                randevusaati2 = randevusaati2.Substring(3, 2);

                randevusaatint1 = Convert.ToInt16(randevusaati1);
                randevusaatint2 = Convert.ToInt16(randevusaati2);
                if (randevusaatint1==7 && randevusaatint2<29) { b7.Appearance.BackColor = Color.Red; b7.Enabled = false; }
                if (randevusaatint1==7 && randevusaatint2 >29) { b730.Appearance.BackColor = Color.Red; b730.Enabled = false; }
                if (randevusaatint1 == 8 && randevusaatint2 <29) { b8.Appearance.BackColor = Color.Red; b8.Enabled = false; }
                if (randevusaatint1 == 8 && randevusaatint2 >29) { b830.Appearance.BackColor = Color.Red; b830.Enabled = false; }
                if (randevusaatint1 == 9 && randevusaatint2 <29) { b9.Appearance.BackColor = Color.Red; b9.Enabled = false; }
                if (randevusaatint1 == 9 && randevusaatint2 >29) { b930.Appearance.BackColor = Color.Red; b930.Enabled = false; }
                if (randevusaatint1 == 10 && randevusaatint2 <29) { b10.Appearance.BackColor = Color.Red; b10.Enabled = false; }
                if (randevusaatint1 == 10 && randevusaatint2 >29) { b1030.Appearance.BackColor = Color.Red; b1030.Enabled = false; }
                if (randevusaatint1 == 11 && randevusaatint2 <29) { b11.Appearance.BackColor = Color.Red; b11.Enabled = false; }
                if (randevusaatint1 == 11 && randevusaatint2 >29) { b1130.Appearance.BackColor = Color.Red; b1130.Enabled = false; }
                if (randevusaatint1 == 12 && randevusaatint2 <29) { b12.Appearance.BackColor = Color.Red; b12.Enabled = false; }
                if (randevusaatint1 == 12 && randevusaatint2 >29) { b1230.Appearance.BackColor = Color.Red; b1230.Enabled = false; }
                if (randevusaatint1 == 13 && randevusaatint2 <29) { b13.Appearance.BackColor = Color.Red; b13.Enabled = false; }
                if (randevusaatint1 == 13 && randevusaatint2 >29) { b1330.Appearance.BackColor = Color.Red; b1330.Enabled = false; }
                if (randevusaatint1 == 14 && randevusaatint2 <29) { b14.Appearance.BackColor = Color.Red; b14.Enabled = false; }
                if (randevusaatint1 == 14 && randevusaatint2 >29) { b1430.Appearance.BackColor = Color.Red; b1430.Enabled = false; }
                if (randevusaatint1 == 15 && randevusaatint2 <29) { b15.Appearance.BackColor = Color.Red; b15.Enabled = false; }
                if (randevusaatint1 == 15 && randevusaatint2 >29) { b1530.Appearance.BackColor = Color.Red; b1530.Enabled = false; }
                if (randevusaatint1 == 16 && randevusaatint2 <29) { b16.Appearance.BackColor = Color.Red; b16.Enabled = false; }
                if (randevusaatint1 == 16 && randevusaatint2 >29) { b1630.Appearance.BackColor = Color.Red; b1630.Enabled = false; }
                if (randevusaatint1 == 17 && randevusaatint2 <29) { b17.Appearance.BackColor = Color.Red; b17.Enabled = false; }
                if (randevusaatint1 == 17 && randevusaatint2 >29) { b1730.Appearance.BackColor = Color.Red; b1730.Enabled = false; }
                if (randevusaatint1 == 18 && randevusaatint2 <29) { b18.Appearance.BackColor = Color.Red; b18.Enabled = false; }
                if (randevusaatint1 == 18 && randevusaatint2 >29) { b1830.Appearance.BackColor = Color.Red; b1830.Enabled = false; }
                if (randevusaatint1 == 19 && randevusaatint2 <29) { b19.Appearance.BackColor = Color.Red; b19.Enabled = false; }
                if (randevusaatint1 == 19 && randevusaatint2 >29) { b1930.Appearance.BackColor = Color.Red; b1930.Enabled = false; }
                if (randevusaatint1 == 20 && randevusaatint2 <29) { b20.Appearance.BackColor = Color.Red; b20.Enabled = false; }
                if (randevusaatint1 == 20 && randevusaatint2 >29) { b2030.Appearance.BackColor = Color.Red; b2030.Enabled = false; }
                if (randevusaatint1 == 21 && randevusaatint2 <29) { b21.Appearance.BackColor = Color.Red; b21.Enabled = false; }
                if (randevusaatint1 == 21 && randevusaatint2 >29) { b2130.Appearance.BackColor = Color.Red; b2130.Enabled = false; }
                if (randevusaatint1 == 22 && randevusaatint2 <29) { b22.Appearance.BackColor = Color.Red; b22.Enabled = false; }
                if (randevusaatint1 == 22 && randevusaatint2 >29) { b2230.Appearance.BackColor = Color.Red; b2230.Enabled = false; }
                if (randevusaatint1 == 23 && randevusaatint2 <29) { b23.Appearance.BackColor = Color.Red; b23.Enabled = false; }
                if (randevusaatint1 == 23 && randevusaatint2 >29) { b2330.Appearance.BackColor = Color.Red; b2330.Enabled = false; }


                //if (gridView1.GetRowCellValue (i,gridColumn1 ).ToString () == "23:00") { b23.Appearance.BackColor = Color.Red; b23.Enabled = false; }
            }

            //SqlDataReader dr = kmt.ExecuteReader();
            //if (dr.Read())
            //{
            //    if (dr["Saat"].ToString() == "07:00") { b7.Appearance.BackColor = Color.Red; b7.Enabled = false; }
            //    if (dr["Saat"].ToString() == "07:30") { b730.Appearance.BackColor = Color.Red; b730.Enabled = false; }
            //    if (dr["Saat"].ToString() == "08:00") { b8.Appearance.BackColor = Color.Red; b8.Enabled = false; }
            //    if (dr["Saat"].ToString() == "08:30") { b830.Appearance.BackColor = Color.Red; b830.Enabled = false; }
            //    if (dr["Saat"].ToString() == "09:00") { b9.Appearance.BackColor  = Color.Red; b9.Enabled = false; }
            //    if (dr["Saat"].ToString() == "09:30") { b930.Appearance.BackColor  = Color.Red; b930.Enabled = false; }
            //    if (dr["Saat"].ToString() == "10:00") { b10.Appearance.BackColor  = Color.Red; b10.Enabled = false; }
            //    if (dr["Saat"].ToString() == "10:30") { b1030.Appearance.BackColor  = Color.Red; b1030.Enabled = false; }
            //    if (dr["Saat"].ToString() == "11:00") { b11.Appearance.BackColor  = Color.Red; b11.Enabled = false; }
            //    if (dr["Saat"].ToString() == "11:30") { b1130.Appearance.BackColor  = Color.Red; b1130.Enabled = false; }
            //    if (dr["Saat"].ToString() == "12:00") { b12.Appearance.BackColor  = Color.Red; b12.Enabled = false; }
            //    if (dr["Saat"].ToString() == "12:30") { b1230.Appearance.BackColor  = Color.Red; b1230.Enabled = false; }
            //    if (dr["Saat"].ToString() == "13:00") { b13.Appearance.BackColor  = Color.Red; b13.Enabled = false; }
            //    if (dr["Saat"].ToString() == "13:30") { b1330.Appearance.BackColor  = Color.Red; b1330.Enabled = false; }
            //    if (dr["Saat"].ToString() == "14:00") { b14.Appearance.BackColor  = Color.Red; b14.Enabled = false; }
            //    if (dr["Saat"].ToString() == "14:30") { b1430.Appearance.BackColor  = Color.Red; b1430.Enabled = false; }
            //    if (dr["Saat"].ToString() == "15:00") { b15.Appearance.BackColor  = Color.Red; b15.Enabled = false; }
            //    if (dr["Saat"].ToString() == "15:30") { b1530.Appearance.BackColor  = Color.Red; b1530.Enabled = false; }
            //    if (dr["Saat"].ToString() == "16:00") { b16.Appearance.BackColor  = Color.Red; b16.Enabled = false; }
            //    if (dr["Saat"].ToString() == "16:30") { b1630.Appearance.BackColor  = Color.Red; b1630.Enabled = false; }
            //    if (dr["Saat"].ToString() == "17:00") { b17.Appearance.BackColor  = Color.Red; b17.Enabled = false; }
            //    if (dr["Saat"].ToString() == "17:30") { b1730.Appearance.BackColor  = Color.Red; b1730.Enabled = false; }
            //    if (dr["Saat"].ToString() == "18:00") { b18.Appearance.BackColor  = Color.Red; b18.Enabled = false; }
            //    if (dr["Saat"].ToString() == "18:30") { b1830.Appearance.BackColor  = Color.Red; b1830.Enabled = false; }
            //    if (dr["Saat"].ToString() == "19:00") { b19.Appearance.BackColor  = Color.Red; b19.Enabled = false; }
            //    if (dr["Saat"].ToString() == "19:30") { b1930.Appearance.BackColor  = Color.Red; b1930.Enabled = false; }
            //    if (dr["Saat"].ToString() == "20:00") { b20.Appearance.BackColor  = Color.Red; b20.Enabled = false; }
            //    if (dr["Saat"].ToString() == "20:30") { b2030.Appearance.BackColor  = Color.Red; b2030.Enabled = false; }
            //    if (dr["Saat"].ToString() == "21:00") { b21.Appearance.BackColor  = Color.Red; b21.Enabled = false; }
            //    if (dr["Saat"].ToString() == "21:30") { b2130.Appearance.BackColor  = Color.Red; b2130.Enabled = false; }
            //    if (dr["Saat"].ToString() == "22:00") { b22.Appearance.BackColor  = Color.Red; b22.Enabled = false; }
            //    if (dr["Saat"].ToString() == "22:30") { b2230.Appearance.BackColor  = Color.Red; b2230.Enabled = false; }
            //    if (dr["Saat"].ToString() == "23:00") { b23.Appearance.BackColor  = Color.Red; b23.Enabled = false; }
            //    if (dr["Saat"].ToString() == "23:30") { b2330.Appearance.BackColor  = Color.Red; b2330.Enabled = false; }
            //}
            ////bag.Dispose();
            //bag.Close();
        } 
        private void FrmFreeRecord_Load(object sender, EventArgs e)
        {
            try
            {
                Kontrol();
                Randevu_bas_saat = DateTime.Now.ToShortTimeString();
                //string eklee;
                //eklee = DateTime.Now.AddMinutes(30).ToString ();
                //Randevu_bit_saat = eklee;
            }
            catch (Exception)
            {}
     
        }

        private void b7_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "07:00";
            Randevu_bit_saat = "07:30";
            this.Hide();
            int num = (int)new FrmAddRecord ().ShowDialog();
        }

        private void b730_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "07:30";
            Randevu_bit_saat = "08:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b8_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "08:00";
            Randevu_bit_saat = "08:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b830_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "08:30";
            Randevu_bit_saat = "09:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b9_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "09:00";
            Randevu_bit_saat = "09:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b930_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "09:30";
            Randevu_bit_saat = "10:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b10_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "10:00";
            Randevu_bit_saat = "10:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1030_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "10:30";
            Randevu_bit_saat = "11:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b11_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "11:00";
            Randevu_bit_saat = "11:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1130_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "11:30";
            Randevu_bit_saat = "12:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b12_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "12:00";
            Randevu_bit_saat = "12:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1230_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "12:30";
            Randevu_bit_saat = "13:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b13_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "13:00";
            Randevu_bit_saat = "13:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1330_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "13:30";
            Randevu_bit_saat = "14:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b14_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "14:00";
            Randevu_bit_saat = "14:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1430_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "14:30";
            Randevu_bit_saat = "15:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b15_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "15:00";
            Randevu_bit_saat = "15:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1530_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "15:30";
            Randevu_bit_saat = "16:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b16_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "16:00";
            Randevu_bit_saat = "16:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1630_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "16:30";
            Randevu_bit_saat = "17:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b17_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "17:00";
            Randevu_bit_saat = "17:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1730_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "17:30";
            Randevu_bit_saat = "18:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b18_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "18:00";
            Randevu_bit_saat = "18:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1830_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "18:30";
            Randevu_bit_saat = "19:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b19_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "19:00";
            Randevu_bit_saat = "19:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b1930_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "19:30";
            Randevu_bit_saat = "20:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b20_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "20:00";
            Randevu_bit_saat = "20:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b2030_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "20:30";
            Randevu_bit_saat = "21:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b21_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "21:00";
            Randevu_bit_saat = "21:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b2130_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "21:30";
            Randevu_bit_saat = "22:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b22_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "22:00";
            Randevu_bit_saat = "22:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b2230_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "22:30";
            Randevu_bit_saat = "23:00";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b23_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "23:00";
            Randevu_bit_saat = "23:30";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }

        private void b2330_Click(object sender, EventArgs e)
        {
            Randevu_bas_saat = "23:30";
            Randevu_bit_saat = "23:59";
            this.Hide();
            int num = (int)new FrmAddRecord().ShowDialog();
        }
    }
}