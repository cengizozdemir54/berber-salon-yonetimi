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
    public partial class FrmFastSale : DevExpress.XtraEditors.XtraForm
    {
        public FrmFastSale()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        SqlCommand komut;
        private void Musteri_Listesi()
        {
           
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,ID From Musteri WHERE Bakiye =0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            buttonEdit1.Properties.DataSource = dt.Tables[0];
            buttonEdit1.Properties.DisplayMember = "AdSoyad";
            buttonEdit1.Properties.ValueMember = "ID";

            adtr.Dispose();
            bag.Close();

        }
        private void Fiyat_Listesi()
        {
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT Urun,Fiyat  FROM [db_berber].[dbo].[Urunler] where Urun<>'Müşteri'";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                checkedListBoxControl1.Items.Add(dr["Urun"].ToString () +" | " + Convert.ToDouble ( dr["Fiyat"].ToString())+ " TL");
            }
            bag.Close();
        }

        private void SeciliUrun_Listele()
        {

            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT Urun,CONVERT (INT,'1') AS Adet  ,Fiyat,ID FROM Urunler WHERE ID IN ("+Urun_ID .ToString ()+")", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Urunler");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();

        }
        private void FrmFastSale_Load(object sender, EventArgs e)
        {
            Musteri_Listesi();
            Fiyat_Listesi();
            PersoenelListesi();

        }
        decimal Toplam_Fiyat;
        decimal Birim_adet,Birim_fiyat,Fis_Satir;

        string Islem, Birim_ID;
        string Urun_ID;
        private void checkedListBoxControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void Satis_Kayit()
        {
            try
            {
                for (int i = 0; i < gridView1.RowCount; i++)
                {
                    Birim_adet = Convert.ToDecimal(gridView1.GetRowCellValue(i, "Adet"));
                    Birim_fiyat = Convert.ToDecimal(gridView1.GetRowCellValue(i, "Fiyat"));
                    Birim_ID = gridView1.GetRowCellValue(i, "ID").ToString ();

                    for (int J = 0; J < Birim_adet; J++)
                    {
                        bag.Open();
                        string eklesatis = "insert into Satis(MUSTERI_ID,URUN_ID,PERSONEL_TNM,TOPLAM_TUTAR,Tarih_Saat) values (@MUSTERI_ID,@URUN_ID,@PERSONEL_TNM,@TOPLAM_TUTAR,@Tarih_Saat)";
                        komut = new SqlCommand(eklesatis, bag);
                        komut.Parameters.AddWithValue("@MUSTERI_ID", Convert.ToInt16(label5.Text));
                        komut.Parameters.AddWithValue("@URUN_ID", Birim_ID);
                        komut.Parameters.AddWithValue("@PERSONEL_TNM", comboBoxEdit1.Text );
                        komut.Parameters.AddWithValue("@TOPLAM_TUTAR", Birim_fiyat);
                        komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        komut.ExecuteNonQuery();
                        bag.Close();
                    }
  
                    
                }
                
            }
            catch (Exception)
            {
            }
          
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Toplam_Fiyat = 0;
            Islem = "";
            txtIslem.Text = "";
            txtTutarEx.Text = "";
            try
            {
                for (int i = 0; i < gridView1.RowCount; i++)
                {
                    Birim_adet = Convert.ToDecimal (gridView1.GetRowCellValue(i, "Adet"));
                    Birim_fiyat = Convert.ToDecimal(gridView1.GetRowCellValue(i, "Fiyat"));
                    Fis_Satir = Birim_adet * Birim_fiyat;
                    Islem = Islem + gridView1.GetRowCellValue(i, "Urun").ToString() +" x " + Birim_adet.ToString () +" adet + ";
                    Toplam_Fiyat += Fis_Satir;
                }
                Islem = Islem.Substring(0, Islem.Length - 2);
                txtIslem.Text = Islem.ToString();
                txtTutarEx.Text = Toplam_Fiyat.ToString();
            }
            catch (Exception)
            {
            }



            //Toplam_Fiyat = 0;
            //try
            //{
            //    for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
            //    {
            //        if (checkedListBoxControl1.GetItemChecked(i) == true)
            //        {
            //            SqlCommand komut2 = new SqlCommand();
            //            string yeni,eski,hangi;
            //            eski = checkedListBoxControl1.Items[i].ToString();
            //            hangi = eski.IndexOf("|").ToString();
            //            yeni = eski.Substring(0,Convert.ToInt16 (hangi)-1);
            //            komut2.CommandText = "SELECT Fiyat,ID FROM Urunler WHERE Urun='" + yeni.ToString () + "'";
            //            komut2.Connection = bag;
            //            komut2.CommandType = CommandType.Text;
            //            SqlDataReader dr;
            //            if (bag.State == ConnectionState.Closed)
            //            {
            //                bag.Open();
            //            }
            //            dr = komut2.ExecuteReader();
            //            while (dr.Read())
            //            {
            //                Toplam_Fiyat += Convert.ToDecimal(dr["Fiyat"].ToString());
            //                Urun_ID += dr["ID"].ToString() + ",";
            //            }
            //            bag.Close();
            //        }

            //    }
            //    for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
            //    {
            //        if (checkedListBoxControl1.GetItemChecked(i) == true)
            //        {
            //            Islem = Islem + checkedListBoxControl1.Items[i].ToString() + " + ";
            //        }

            //    }

            //    Islem = Islem.Substring(0, Islem.Length - 2);
            //    txtIslem.Text = Islem.ToString();
            //    txtTutarEx.Text = Toplam_Fiyat.ToString();
        //}
        //    catch (Exception ex)
        //    {

        //        MessageBox.Show(ex.ToString());
        //    }
        }

        private void musteri_borc()
        {
            bag.Open();
            string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle2, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            decimal borc_bakiye;
            borc_bakiye = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
            komut.Parameters.AddWithValue("@Tutar", borc_bakiye);
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan borç");
            komut.Parameters.AddWithValue("@BakiyeDurumu", "0");
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();
        }
        private void PersoenelListesi()
        {
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT AdSoyad FROM Personel";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBoxEdit1.Properties.Items.Add(dr["AdSoyad"]);
            }
            bag.Close();
            try
            { }
            catch (Exception)
            { }
        }
       
        private void musteri_borcunu_tam_odedi()
        {
            bag.Open();
            string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle2, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan ödeme");
            komut.Parameters.AddWithValue("@BakiyeDurumu", "0");
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();
        }
        private void musteri_borcunu_eksik_odedi()
        {
            bag.Open();
            string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle4, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));

            decimal eksik_odeme;
            eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan borç");
            komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();

            bag.Open();
            string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle3, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan ödeme");
            komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();
        }
        private void kasa_tam_odeme()
        {
            bag.Open();
            string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            komut = new SqlCommand(ekle5, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            komut.Parameters.AddWithValue("@Urun_Id", 2);
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            komut.Parameters.AddWithValue("@Durum", 1);
            komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtTutarEx.Text == "" || txtTutarEx.Text == "0" || txtTutarEx .Text == "0 ₺" || buttonEdit1.Text =="")
            {MessageBox.Show("Lütfen ürün seçiniz veya seçilmiş ürünlerin fiyatını görmek için 'Hesapla' butonuna tıklayınız..");}
            else
            {

                        if (txtTutar.Text == "" || txtTutar.Text == " ")
                        {
                            txtTutar.Text = "0";
                        }
                        if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) == Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")))
                        {
                            musteri_borc();
                            musteri_borcunu_tam_odedi();
                            kasa_tam_odeme();
                        }

                        else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) <= Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) && (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) > 0))
                        {

                            DialogResult cikis = new DialogResult();
                            cikis = MessageBox.Show("Alınan TUTAR :" + txtTutar.Text + ", işlem yapılan tutardan : " + txtTutarEx.Text + " düşüktür. Müşteriye, kalan tutar :" + (Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) - Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""))).ToString() + " TL için BORÇ YAPILSIN MI ???", "Uyarı", MessageBoxButtons.YesNo);
                            if (cikis == DialogResult.Yes)
                            {

                                musteri_borcunu_eksik_odedi();
                                bag.Open();
                                string ekle = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                                komut = new SqlCommand(ekle, bag);
                                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                                komut.Parameters.AddWithValue("@Urun_Id", 2);
                                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
                                komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                                komut.Parameters.AddWithValue("@Durum", 2);
                                komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
                                komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                komut.ExecuteNonQuery();
                                bag.Close();


                            }
                            if (cikis == DialogResult.No)
                            {
                                bag.Open();
                                string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                                komut = new SqlCommand(ekle2, bag);
                                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                                decimal borc_tutar;
                                borc_tutar = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
                                komut.Parameters.AddWithValue("@Tutar", borc_tutar);
                                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan borç");
                                komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
                                komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                komut.ExecuteNonQuery();
                                bag.Close();

                                bag.Open();
                                string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                                komut = new SqlCommand(ekle3, bag);
                                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                                komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan ödeme");
                                komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
                                komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                komut.ExecuteNonQuery();
                                bag.Close();


                                bag.Open();
                                string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                                komut = new SqlCommand(ekle5, bag);
                                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                                komut.Parameters.AddWithValue("@Urun_Id", 2);
                                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
                                komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                                komut.Parameters.AddWithValue("@Durum", 1);
                                komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                                komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                komut.ExecuteNonQuery();
                                bag.Close();
                            }


                        }
                        else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) == 0 || (txtTutar.Text.Replace("₺", "").Replace("TL", "") == ""))
                        {
                            bag.Open();
                            string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                            komut = new SqlCommand(ekle4, bag);
                            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                            decimal eksik_odeme;
                            eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
                            komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan borç");
                            komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
                            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            komut.ExecuteNonQuery();
                            bag.Close();

                            bag.Open();
                            string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                            komut = new SqlCommand(ekle5, bag);
                            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                            komut.Parameters.AddWithValue("@Urun_Id", 2);
                            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
                            //eksik_odeme = -1 *  Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
                            //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                            komut.Parameters.AddWithValue("@Tutar", 0);
                            komut.Parameters.AddWithValue("@Durum", 1);
                            komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
                            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            komut.ExecuteNonQuery();
                            bag.Close();
                        }
                        else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) > Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) && (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) > 0))
                        {
                            bag.Open();
                            string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                            komut = new SqlCommand(ekle4, bag);
                            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                            decimal eksik_odeme;
                            eksik_odeme = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
                            komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan borç");
                            komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
                            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            komut.ExecuteNonQuery();
                            bag.Close();

                            bag.Open();
                            string ekle6 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                            komut = new SqlCommand(ekle4, bag);
                            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " satışı için yapılan ödeme");
                            komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
                            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            komut.ExecuteNonQuery();
                            bag.Close();

                            bag.Open();
                            string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                            komut = new SqlCommand(ekle5, bag);
                            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                            komut.Parameters.AddWithValue("@Urun_Id", 2);
                            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
                            //eksik_odeme = -1 *  Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
                            //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                            komut.Parameters.AddWithValue("@Tutar", 0);
                            komut.Parameters.AddWithValue("@Durum", 1);
                            komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            komut.ExecuteNonQuery();
                            bag.Close();
                        }


                //---

                Satis_Kayit();


                MessageBox.Show("Satış Başarıyla Eklendi.");
                        this.Close();
            }
        }

        private void buttonEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                label5.Text = buttonEdit1.EditValue.ToString();

            }
            catch (Exception)
            {

            }
        }

        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Urun_ID = "";
            try
            {
                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        SqlCommand komut2 = new SqlCommand();
                        string yeni, eski, hangi;
                        eski = checkedListBoxControl1.Items[i].ToString();
                        hangi = eski.IndexOf("|").ToString();
                        yeni = eski.Substring(0, Convert.ToInt16(hangi) - 1);
                        komut2.CommandText = "SELECT ID FROM Urunler WHERE Urun='" + yeni.ToString() + "'";
                        komut2.Connection = bag;
                        komut2.CommandType = CommandType.Text;
                        SqlDataReader dr;
                        if (bag.State == ConnectionState.Closed)
                        {
                            bag.Open();
                        }
                        dr = komut2.ExecuteReader();
                        while (dr.Read())
                        {
                            if (Urun_ID=="")
                            {
                                Urun_ID += dr["ID"].ToString();
                            }else
                            { Urun_ID += "," + dr["ID"].ToString(); }
                            
                        }
                        bag.Close();
                    }

                }
                SeciliUrun_Listele();
            }
            catch
            { }
        }
    }
}