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
    public partial class FrmReport : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        public FrmReport()
        {
            InitializeComponent();
        }
        private void Randevu_Listesi()
        {
            panelControl1.Visible = true ;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select Tarih,Saat,Saat2,Musteri.AdSoyad as Musteri,MR.Resim as Resim,Islem,Personel,KH.Tutar ,KH.Odenecek_Tutar,Randevu.Aciklama  FROM Randevu  LEFT OUTER JOIN Musteri ON Musteri.ID = Randevu.Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID and MR.Varsay=1 LEFT OUTER JOIN Kasa_Hareketleri KH ON KH.Randevu_Id = Randevu.ID where Randevu.Durum = '0' and Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' ORDER BY Randevu.Tarih, Randevu.Saat2  ", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Randevu");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Iptal_Randevu_Listesi()
        {
            panelControl1.Visible = true ;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select Tarih,Saat,Saat2,Musteri.AdSoyad as Musteri,MR.Resim as Resim,Islem,Personel,KH.Tutar ,KH.Odenecek_Tutar,Randevu.Aciklama   FROM Randevu  LEFT OUTER JOIN Musteri ON Musteri.ID = Randevu.Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID and MR.Varsay=1 LEFT OUTER JOIN Kasa_Hareketleri KH ON KH.Randevu_Id = Randevu.ID where Randevu.Durum = '2' and Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' ORDER BY Randevu.Tarih, Randevu.Saat2", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Randevu");
            gridControl2.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Personel_Islem_Listesi()
        {
                        
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select Tarih,Saat,Saat2,Musteri.AdSoyad as Musteri,MR.Resim as Resim,Islem,PR.AdSoyad as Personel,KH.Tutar ,KH.Odenecek_Tutar,Randevu.Aciklama   FROM Randevu  LEFT OUTER JOIN Musteri ON Musteri.ID = Randevu.Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID and MR.Varsay=1 LEFT OUTER JOIN Kasa_Hareketleri KH ON KH.Randevu_Id = Randevu.ID LEFT OUTER JOIN Personel PR ON PR.AdSoyad = Randevu.Personel where Randevu.Durum = '0' and Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' and pr.AdSoyad ='"+ comboBoxEdit1.Text  + "' ORDER BY Randevu.Tarih, Randevu.Saat2", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Randevu");
            gridControl3.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Ziyaret_Etmeyen_Musteri_Listesi()
        {
            panelControl1.Visible = false;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,MR.Resim,(SELECT MAX(Tarih ) FROM Randevu where RANDEVU.Musteri = Musteri.ID) SonZiyaret FROM Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID WHERE (SELECT MAX(Tarih ) FROM Randevu  where RANDEVU.Musteri = Musteri.ID)<=DATEADD(DAY,-30,GETDATE()) OR (SELECT MAX(Tarih ) FROM Randevu where RANDEVU.Musteri = Musteri.ID) IS NULL", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl4.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void En_Cok_Ziyaret_Eden_Musteri_Listesi()
        {
            panelControl1.Visible = false;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,MR.Resim,(SELECT Count(Tarih) FROM Randevu where RANDEVU.Musteri = Musteri.ID) RandevuSayisi,(SELECT Sum(Tutar) FROM Kasa_Hareketleri  where Kasa_Hareketleri.Musteri_Id = Musteri.ID) KasaToplam FROM Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID ORDER BY RandevuSayisi DESC", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl5.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Dogum_Gunu_Musteri_Listesi()
        {
            panelControl1.Visible = false;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,MR.Resim,Email,DogumTarihi FROM Musteri LEFT OUTER JOIN Musteri_Resimleri MR ON MR.Musteri_ID =Musteri.ID AND MR.Varsay =1 WHERE DATEPART( Week, DATEADD( Year, DATEPART( Year, GETDATE()) - DATEPART( Year, DogumTarihi), DogumTarihi))= DATEPART( Week, GETDATE());", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl6.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void EnCokSatilanUrun()
        {
            panelControl1.Visible = false;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT UR.Urun ,Count(URUN_ID) AS MIKTAR,SUM(TOPLAM_TUTAR )AS TUTAR FROM [db_berber].[dbo].[Satis] LEFT OUTER JOIN Urunler UR ON UR.ID = Satis.URUN_ID GROUP BY URUN_ID ,UR.Urun ORDER BY  Count(URUN_ID) DESC", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Satis");
            gridControl7.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void EnAzSatilanUrun()
        {
            panelControl1.Visible = false;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT Urun ,Fiyat From Urunler where ID NOT IN (SELECT DISTINCT URUN_ID FROM Satis ) and Urun <> 'Müşteri' ORDER BY Urun", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl8.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void FrmReport_Load(object sender, EventArgs e)
        {
            dateEdit1.Text = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.Text = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            if (FrmMainMenu.Rapor_Liste_Number == "0")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 0;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "1")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 1;
                xtraTabPage1.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "2")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 2;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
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
                { comboBoxEdit1.SelectedIndex = 0; }
                catch (Exception)
                { }
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "3")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 3;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "4")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 4;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = true;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "5")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 5;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = true;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = false;
            }

            else if (FrmMainMenu.Rapor_Liste_Number == "6")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 6;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = true;
                xtraTabPage8.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "7")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 7;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
                xtraTabPage6.PageVisible = false;
                xtraTabPage7.PageVisible = false;
                xtraTabPage8.PageVisible = true;
            }
        }

        private void btnexcel_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Report (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.xls)|*.xls";
            saveFileDialog1.InitialDirectory = "c:";


            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();

                _Options.SheetName = "Kasa Hareketleri (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ").xls";

                if (xtraTabControl1.SelectedTabPageIndex == 0) gridView1.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 1) gridView2.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 2) gridView3.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 3) gridView4.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 4) gridView5.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 5) gridView6.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 6) gridView7.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 7) gridView8.ExportToXls(saveFileDialog1.FileName, _Options);

                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    //Kaydedilen Excel Dosyasını açar.

                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }
        private void btnpdf_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Report (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.pdf)|*.pdf";
            saveFileDialog1.InitialDirectory = "c:";


            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();

                if (xtraTabControl1.SelectedTabPageIndex == 0) gridView1.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 1) gridView2.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 2) gridView3.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 3) gridView4.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 4) gridView5.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 5) gridView6.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 6) gridView7.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 7) gridView8.ExportToPdf(saveFileDialog1.FileName);

                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            splashScreenManager1.ShowWaitForm();
            if (xtraTabControl1.SelectedTabPageIndex == 0) Randevu_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 1) Iptal_Randevu_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 2) Personel_Islem_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 3) Ziyaret_Etmeyen_Musteri_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 4) En_Cok_Ziyaret_Eden_Musteri_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 5) Dogum_Gunu_Musteri_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 6) EnCokSatilanUrun();
            else if (xtraTabControl1.SelectedTabPageIndex == 7) EnAzSatilanUrun();
            splashScreenManager1.CloseWaitForm();
        }

      
    }
}