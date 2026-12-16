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
    public partial class FrmAddExpense : DevExpress.XtraEditors.XtraForm
    {
        public FrmAddExpense()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        SqlCommand komut;
        private void Fiyat_Listesi()
        {
            checkedListBoxControl1.Items.Clear();
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT Gider,Fiyat  FROM [db_berber].[dbo].[Giderler] ";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                checkedListBoxControl1.Items.Add(dr["Gider"].ToString() + " | " + Convert.ToDouble(dr["Fiyat"].ToString()) + " TL");
            }
            bag.Close();

        }
        decimal Toplam_Fiyat;
        string Islem;
        private void FrmAddExpense_Load(object sender, EventArgs e)
        {
            Fiyat_Listesi();
            checkedListBoxControl1.Enabled = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
             Toplam_Fiyat = 0;
            try
            {
                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        SqlCommand komut2 = new SqlCommand();
                        string yeni,eski,hangi;
                        eski = checkedListBoxControl1.Items[i].ToString();
                        hangi = eski.IndexOf("|").ToString();
                        yeni = eski.Substring(0,Convert.ToInt16 (hangi)-1);
                        komut2.CommandText = "SELECT Fiyat FROM Giderler WHERE Gider='" + yeni.ToString () + "'";
                        komut2.Connection = bag;
                        komut2.CommandType = CommandType.Text;
                        SqlDataReader dr;
                        bag.Open();
                        dr = komut2.ExecuteReader();
                        while (dr.Read())
                        {
                            Toplam_Fiyat += Convert.ToDecimal(dr["Fiyat"].ToString());
                        }
                        bag.Close();
                    }

                }
                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        Islem = Islem + checkedListBoxControl1.Items[i].ToString() + " + ";
                    }

                }

                Islem = Islem.Substring(0, Islem.Length - 2);
                //txtGider.Text = Islem.ToString();
                //txtTutarEx.Text = Toplam_Fiyat.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }



            bag.Open();
            string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            komut = new SqlCommand(ekle5, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            komut.Parameters.AddWithValue("@Urun_Id", 3);
            komut.Parameters.AddWithValue("@Aciklama", txtGider.Text + " - " + txtGiderAciklama.Text );
            //eksik_odeme = -1 *  Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
            decimal borc_tutar;
            borc_tutar = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            komut.Parameters.AddWithValue("@Tutar", borc_tutar);
            komut.Parameters.AddWithValue("@Durum", 3);
            komut.Parameters.AddWithValue("@Odenecek_Tutar", 0);
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();


            MessageBox.Show("Gider Başarıyla Eklendi.");
            this.Close();
        }

        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string yenix, eskix, hangix;

        private void checkedListBoxControl1_ItemCheck(object sender, DevExpress.XtraEditors.Controls.ItemCheckEventArgs e)
        {
            yenix = "";
            eskix = ""; 
            hangix = "";
            Toplam_Fiyat = 0;
            try
            {
                checkedListBoxControl1.Enabled = false;


                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        SqlCommand komut2 = new SqlCommand();

                        eskix = checkedListBoxControl1.Items[i].ToString();
                        hangix = eskix.IndexOf("|").ToString();
                        yenix = eskix.Substring(0, Convert.ToInt16(hangix) - 1);
                        komut2.CommandText = "SELECT Fiyat FROM Giderler WHERE Gider='" + yenix.ToString() + "'";
                        komut2.Connection = bag;
                        komut2.CommandType = CommandType.Text;
                        SqlDataReader dr;
                        bag.Open();
                        dr = komut2.ExecuteReader();
                        while (dr.Read())
                        {
                            Toplam_Fiyat += Convert.ToDecimal(dr["Fiyat"].ToString());
                        }
                        bag.Close();
                    }

                }


                txtGider.Text = yenix.ToString();
                txtTutarEx.Text = Toplam_Fiyat.ToString();
                txtGiderAciklama.Text = "";
            }
            catch (Exception)
            {
            }
        }

        private void checkedListBoxControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    checkedListBoxControl1.Enabled = false;


            //    for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
            //    {
            //        if (checkedListBoxControl1.GetItemChecked(i) == true)
            //        {
            //            SqlCommand komut2 = new SqlCommand();

            //            eskix = checkedListBoxControl1.Items[i].ToString();
            //            hangix = eskix.IndexOf("|").ToString();
            //            yenix = eskix.Substring(0, Convert.ToInt16(hangix) - 1);
            //            komut2.CommandText = "SELECT Fiyat FROM Giderler WHERE Gider='" + yenix.ToString() + "'";
            //            komut2.Connection = bag;
            //            komut2.CommandType = CommandType.Text;
            //            SqlDataReader dr;
            //            bag.Open();
            //            dr = komut2.ExecuteReader();
            //            while (dr.Read())
            //            {
            //                Toplam_Fiyat += Convert.ToDecimal(dr["Fiyat"].ToString());
            //            }
            //            bag.Close();
            //        }

            //    }


            //    txtGider.Text = yenix.ToString();
            //    txtTutarEx.Text = Toplam_Fiyat.ToString();
            //    txtGiderAciklama.Text = "";
            //}
            //catch (Exception)
            //{
            //}
            
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            checkedListBoxControl1.Enabled = true;
            Fiyat_Listesi();
            txtGider.Text = "";
            txtTutarEx.Text = "";
            txtGiderAciklama.Text = "";
        }
    }
}