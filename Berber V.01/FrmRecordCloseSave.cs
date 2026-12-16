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
    public partial class FrmRecordCloseSave : DevExpress.XtraEditors.XtraForm
    {
        public FrmRecordCloseSave()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        SqlCommand komut;
        private void FrmRecordCloseSave_Load(object sender, EventArgs e)
        {
            txtAdSoyad.Text = FrmMainMenu.AdSoyad;
            txtIslem.Text = FrmMainMenu.Islem;
            txtTutarEx.Text = Convert.ToDecimal ( FrmMainMenu.Tutar).ToString ("c2");
            label5.Text = FrmMainMenu.MusteriId;
            label6.Text = FrmMainMenu.RecordId;
            txtAciklama.Text = FrmMainMenu.R_Aciklama;
        }

        private void txtTutar_EditValueChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (Convert.ToDecimal ( txtTutar.Text ) > Convert.ToDecimal ( txtTutarEx.Text)  )
            //    {
            //        MessageBox.Show("Girdiğiniz tutar işlem tutarından büyüktür, lütfen eşit veya daha küçük bir tutar giriniz");
            //        txtTutar.Text = txtTutarEx.Text;
            //    }
            //}
            //catch (Exception)
            //{ }
        }


        private void musteri_borc() {
            bag.Open();
            string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle2, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            decimal borc_bakiye;
            borc_bakiye = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
            komut.Parameters.AddWithValue("@Tutar", borc_bakiye);
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
            komut.Parameters.AddWithValue("@BakiyeDurumu", "0");
            komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            bag.Close();
        }
        private void musteri_borcunu_tam_odedi()
        {
            bag.Open();
            string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            komut = new SqlCommand(ekle2, bag);
            komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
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
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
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
            komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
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
            if (txtTutar.Text =="" || txtTutar.Text ==" ")
            {
                txtTutar.Text = "0";
            }
            if ( Convert.ToDecimal(txtTutar.Text.Replace ("₺", "").Replace ("TL","")) == Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) )
            {
                musteri_borc();
                musteri_borcunu_tam_odedi();
                kasa_tam_odeme();
            }

            else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) <= Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) && (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""))>0))
            {

                DialogResult cikis = new DialogResult();
                cikis = MessageBox.Show("Alınan TUTAR :"+ txtTutar.Text + ", işlem yapılan tutardan : "+txtTutarEx.Text+" düşüktür. Müşteriye, kalan tutar :"+ (Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) - Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""))).ToString ()+ " TL için BORÇ YAPILSIN MI ???", "Uyarı", MessageBoxButtons.YesNo);
                if (cikis == DialogResult.Yes)
                {

                    musteri_borcunu_eksik_odedi();

                    //bag.Open();
                    //string ekle6 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                    //komut = new SqlCommand(ekle6, bag);
                    //komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                    //komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                    //komut.Parameters.AddWithValue("@Urun_Id", 2);
                    //komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
                    //decimal eksik_odeme;
                    //eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
                    //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                    //komut.Parameters.AddWithValue("@Durum", 1);
                    //komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
                    //komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    //komut.ExecuteNonQuery();
                    //bag.Close();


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
                    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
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
                    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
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
            else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""))==0 || (txtTutar.Text.Replace("₺", "").Replace("TL", "") == ""))
            {
                bag.Open();
                string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                komut = new SqlCommand(ekle4, bag);
                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                decimal eksik_odeme;
                eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
                komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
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
                string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                komut = new SqlCommand(ekle2, bag);
                komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
                komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                decimal borc_tutar;
                borc_tutar = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
                komut.Parameters.AddWithValue("@Tutar", borc_tutar);
                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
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
                komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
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




            bag.Open();
            string kayit = "update Randevu set Durum=0,Aciklama=@Aciklama where ID=@ID";
            komut = new SqlCommand(kayit, bag);
            komut.Parameters.AddWithValue("@ID", label6.Text );
            komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
            komut.ExecuteNonQuery();
            bag.Close();


            MessageBox.Show("Randevu Başarıyla Güncellendi.");
            this.Close();

        }

        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Randevuyu İPTAL Etmek istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                bag.Open();
                string kayit = "update Randevu set Durum=2 where ID=@ID";
                komut = new SqlCommand(kayit, bag);
                komut.Parameters.AddWithValue("@ID", label6.Text);
                komut.ExecuteNonQuery();
                bag.Close();
                MessageBox.Show("Müşteri Bilgileri Güncellendi.");
            }
            this.Close();
        }
    }
}