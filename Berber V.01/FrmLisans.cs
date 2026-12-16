using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Management;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Net.NetworkInformation;
using System.Data.SqlClient;
using Microsoft.Win32;

namespace Berber_V._01
{
    public partial class FrmLisans : DevExpress.XtraEditors.XtraForm
    {
        public MySqlConnection mysqlbaglan = new MySqlConnection("Server=SUNUCU_ADRESI;Database=VERITABANI;Uid=KULLANICI;Pwd=SIFRE;Encrypt=false;AllowUserVariables=True;UseCompression=True");
        private void Lisans_Bag()
        {
            MySqlConnection.ClearPool(mysqlbaglan);
            MySqlConnection.ClearAllPools();//bundan önceki bağlantıları temizledik
        }
        string lisans_mac = "";
        string lisans_hdd = "";
        string userkey = "";
        string lisanskey = "";
        private static string Getir(string TableName, string MethodName)
        {
            ManagementObjectSearcher MOS = new ManagementObjectSearcher("Select * from Win32_" + TableName);
            //ManagementObjectSearcher sınıfımız bize Win32 tablosundaki bilgileri bularak çekmemizi sağlıyor.
            foreach (ManagementObject MO in MOS.Get())
            //foreach döngüsü ile çekilen yönetim öğeleri arasından sadece istediklerimizi seçiyoruz.
            {
                try
                {
                    return MO[MethodName].ToString();
                    //Sadece istenen özellik bulunup geri döndürülüyor.
                }
                catch (Exception e)
                {
                    System.Windows.Forms.MessageBox.Show(e.Message);
                }
            }
            return "";
        }
        private void MACADRES()
        {
            try
            {
                String macadress = string.Empty;

                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    OperationalStatus ot = nic.OperationalStatus;
                    if (nic.OperationalStatus == OperationalStatus.Up)
                    {
                        macadress = nic.GetPhysicalAddress().ToString();
                        break;
                    }
                }
                for (int i = 0; i <= macadress.Length - 1; i++)
                {
                    lisans_mac = lisans_mac + ":" + macadress.Substring(i, 2);
                    i++;
                }
                lisans_mac = lisans_mac.Remove(0, 1);

            }
            catch
            {

            }
        }
        private void HDD()
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
            foreach (ManagementObject wmi_HD in searcher.Get())
            {
                lisans_hdd = wmi_HD.GetPropertyValue("SerialNumber").ToString();
                lisans_hdd = lisans_hdd.Trim();
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            label1.Text = Getir(comboBox1.Text, comboBox2.Text);
        }
        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            string cevap;
            if (checkEdit1.Checked == true)
            {
                groupControl1.Visible = true;
                pictureBox1.Visible = false;
            }
            else
            {
                groupControl1.Visible = false;
                pictureBox1.Visible = true;
            }
        }
        public FrmLisans()
        {
            InitializeComponent();

            string[] tablo = { "Processor", "BaseBoard", "DiskDrive", "VideoController", "PhysicalMedia", "BIOS", "OperatingSystem" };
            comboBox1.Items.AddRange(tablo);
            //Hangi donanım birimini seçeceğimizi belirlemek için combobox1 i dolduruyoruz.
            string[] ozellik = { "ProcessorId", "Product", "Manufacturer", "Signature", "Caption", "SerialNumber", "Version" };
            comboBox2.Items.AddRange(ozellik);
        }




        private void FrmLisans_Load(object sender, EventArgs e)
        {
            txt_tarih.Text = DateTime.Now.ToString();
            Lisans_Bag();
            MACADRES();
            HDD();
            Lisans_Kontrol_Login();
        }


        static string lisans_ID;
        static string LISANS_DURUM;


        private void Lisans_Add()
        {
            
                Lisans_Kayit_Kontrol();
                Lisans_Id_Al();

                String Ls_Firma, Ls_Adsoyad, Ls_telefon, Ls_Acklma, Ls_Tarih, Ls_Userkey, Ls_Lisanskey;
                Ls_Firma = textEdit1.Text;
                Ls_Adsoyad = textEdit2.Text;
                Ls_telefon = textEdit3.Text;
                Ls_Acklma = memoEdit1.Text;
                Ls_Tarih = txt_tarih.Text;
                userkey = lisans_mac + "_" + lisans_hdd;
                Ls_Userkey = userkey;
                Ls_Lisanskey = txt_lisans.Text;

                var temp = mysqlbaglan.State.ToString();
                if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
                else
                { mysqlbaglan.Open(); }


                if (LISANS_DURUM == "0")
                {
                    MySqlCommand ekle = new MySqlCommand("INSERT INTO `lisans_style`(`ID`, `FIRMA`, `ADSOYAD`, `TELEFON`, `ACIKLAMA`, `TARIH`, `USERKEY`, `LISANSKEY`) VALUES ('" + lisans_ID + "','" + Ls_Firma + "','" + Ls_Adsoyad + "','" + Ls_telefon + "','" + Ls_Acklma + "','" + Ls_Tarih + "','" + Ls_Userkey + "','LISANSYOK')", mysqlbaglan);
                    object sonuc = null;
                    sonuc = ekle.ExecuteNonQuery(); // sorgu çalıştı ve dönen değer objec türünden değişkene geçti eğer değişken boş değilse eklendi boşşsa eklenmedi.
                    if (sonuc != null)
                        MessageBox.Show("Lisans talebi başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Lisans kaydı eklenemedi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mysqlbaglan.Close();
                }

                else if (LISANS_DURUM == "1")
                {
                    MessageBox.Show("Lisansınız Mevcut.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (LISANS_DURUM == "2")
                {
                    if (txt_lisans.Text == "" || txt_lisans.Text == "LISANSYOK")
                    {
                        MessageBox.Show("Lütfen geçerli bir lisans anahtarı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        /////// GİRİLEN LİSANSI KONTROL ET............
                    }
                }

            
          
           



        }
        private void Lisans_Anahtar_OK()
        {

            Lisans_Kayit_Kontrol();

            if (LISANS_DURUM == "0")
            {
                MessageBox.Show("Lütfen lisans talebi oluşturunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            else if (LISANS_DURUM == "1")
            {
                MessageBox.Show("Lisansınız Mevcut.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Registry.LocalMachine.CreateSubKey(@"SOFTWARE\STYLEPLUS").SetValue("STYLEPLUSK", userkey);
                Application.Restart();
            }
            else if (LISANS_DURUM == "2")
            {
                if (txt_lisans.Text == "" || txt_lisans.Text == "LISANSYOK")
                {
                    MessageBox.Show("Lütfen geçerli bir lisans anahtarı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Lisans_Anahtar_OK_Check();
                }
            }




        }
        private void Lisans_Id_Al()
        {
            var temp = mysqlbaglan.State.ToString();
            if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
            else
            { mysqlbaglan.Open(); }

            MySqlCommand Id_al = new MySqlCommand("SELECT ID+1 AS ID FROM `lisans_style` ORDER BY ID DESC ", mysqlbaglan);
            Id_al.ExecuteNonQuery();
            MySqlDataReader dr = Id_al.ExecuteReader();
            if (dr.Read())
            {
                lisans_ID = dr["ID"].ToString();
            }
            mysqlbaglan.Close();

        }
        private void Lisans_Kayit_Kontrol()
        {
            lisans_ID = "";
            lisanskey = "";
            var temp = mysqlbaglan.State.ToString();
            if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
            else
            { mysqlbaglan.Open(); }
            userkey = lisans_mac.Trim() + "_" + lisans_hdd.Trim();
            if (Lisanskey_text == "") Lisanskey_text = "LISANSYOK";
            MySqlCommand Id_al = new MySqlCommand("SELECT ID,LISANSKEY FROM `lisans_style` WHERE USERKEY='" + userkey.ToString() + "' ", mysqlbaglan);
            Id_al.ExecuteNonQuery();
            MySqlDataReader dr = Id_al.ExecuteReader();
            if (dr.Read())
            {
                lisanskey = dr["LISANSKEY"].ToString();
                lisans_ID = dr["ID"].ToString();
            }

            //if (txt_lisans.Text != lisanskey || txt_lisans.Text =="" || txt_lisans.Text == "LISANSYOK")
            //{
            //    LISANS_DURUM = "2";
            //}
            //else
            //{
                if (lisans_ID != "" && lisanskey == "LISANSYOK")
                {
                    //SISTEME KAYITLI, SADECE LİSANS GİRİŞİ YAPILACAK
                    LISANS_DURUM = "2";
                }

                else if (lisans_ID != "" && lisanskey != "")
                {
                    //LISANSI VAR, KAYIT YAPILMAYACAK
                    LISANS_DURUM = "1";
                }
                else
                {
                    //KAYIT YAPILACAK
                    LISANS_DURUM = "0";
                }
            //}

            
            mysqlbaglan.Close();

        }
        private void Lisans_Anahtar_OK_Check()
        {
            lisans_ID = "";
            lisanskey = "";
            var temp = mysqlbaglan.State.ToString();
            if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
            else
            { mysqlbaglan.Open(); }
            userkey = lisans_mac.Trim() + "_" + lisans_hdd.Trim();
            MySqlCommand Id_al = new MySqlCommand("SELECT LISANSKEY FROM `lisans_style` WHERE USERKEY='" + userkey.ToString() + "' AND LISANSKEY='" + txt_lisans.Text  + "' ", mysqlbaglan);
            Id_al.ExecuteNonQuery();
            MySqlDataReader dr = Id_al.ExecuteReader();
            if (dr.Read())
            {
                lisanskey = dr["LISANSKEY"].ToString();
            }

            if (lisanskey == "")
            {
                MessageBox.Show("Girilen lisans anahtarı geçerli değildir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (lisanskey == "LISANSYOK")
            {
                MessageBox.Show("Girilen lisans anahtarı geçerli değildir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Lisans kaydı başarıyla gerçekleşmiştir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //REGEDİT KAYIT YAPILACAKTIR.......

            }

            mysqlbaglan.Close();

        }
        String Ls_Firmax, Ls_Adsoyadx, Ls_telefonx, Ls_Acklmax, Ls_Tarihx, Ls_Lisanskeyx;

        private void textEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F9))
            {
                groupControl2.Visible = true;
            }
            if ((e.KeyCode == Keys.F8))
            {
                groupControl2.Visible = false;
            }
        }
        private void FrmLisans_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F9))
            {
                groupControl2.Visible = true;
            }
            if ((e.KeyCode == Keys.F8))
            {
                groupControl2.Visible = false;
            }
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            Lisans_Anahtar_OK();
        }
        string Lisanskey_text;
        private void Lisans_Kontrol()
        {
            try
            {
                lisans_ID = "";
                lisanskey = "";
                var temp = mysqlbaglan.State.ToString();
                if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
                else
                {
                    mysqlbaglan.Open();
                }
                userkey = lisans_mac.Trim() + "_" + lisans_hdd.Trim();
                Lisanskey_text = txt_lisans.Text;
                if (Lisanskey_text == "") Lisanskey_text = "LISANSYOK";
                MySqlCommand Id_al = new MySqlCommand("SELECT ID,LISANSKEY,FIRMA, ADSOYAD, TELEFON, ACIKLAMA, TARIH, USERKEY FROM `lisans_style` WHERE USERKEY='" + userkey.ToString() + "' ", mysqlbaglan);
                Id_al.ExecuteNonQuery();
                MySqlDataReader dr = Id_al.ExecuteReader();
                if (dr.Read())
                {
                    lisans_ID = dr["ID"].ToString();
                    lisanskey = dr["LISANSKEY"].ToString();

                    Ls_Firmax = dr["FIRMA"].ToString();
                    Ls_Adsoyadx = dr["ADSOYAD"].ToString();
                    Ls_telefonx = dr["TELEFON"].ToString();
                    Ls_Acklmax = dr["ACIKLAMA"].ToString();
                    Ls_Tarihx = dr["TARIH"].ToString();
                }

                //if (txt_lisans.Text != lisanskey || txt_lisans.Text == "" || txt_lisans.Text == "LISANSYOK")
                //{
                //    LISANS_DURUM = "2";
                //    MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı değildir.");
                //    mysqlbaglan.Close();
                //}
                //else
                //{
                if (lisans_ID != "" && lisanskey == "LISANSYOK")
                {
                    MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı fakat lisansı mevcut değildir.");

                    textEdit1.Text = Ls_Firmax;
                    textEdit2.Text = Ls_Adsoyadx;
                    textEdit3.Text = Ls_telefonx;
                    memoEdit1.Text = Ls_Acklmax;
                    txt_tarih.Text = Ls_Tarihx;
                    //txt_lisans.Text = lisanskey;

                }

                else if (lisans_ID != "" && lisanskey != "")
                {
                    MessageBox.Show("Bu Bilgisayar Sisteme LİSANSLI olarak kayıtlıdır.");
                    textEdit1.Text = Ls_Firmax;
                    textEdit2.Text = Ls_Adsoyadx;
                    textEdit3.Text = Ls_telefonx;
                    memoEdit1.Text = Ls_Acklmax;
                    txt_tarih.Text = Ls_Tarihx;
                    txt_lisans.Text = lisanskey;
                }
                else
                {
                    MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı değildir.");
                }
                mysqlbaglan.Close();
                // }
            }
            catch (Exception)
            {
                MessageBox.Show("Parametrelerde veya internet bağlantınızda problem var. Lütfen kontrol ediniz.");
            }
            


           
        }
        string offline_kontrol="";
        private void Lisans_Kontrol_Login()
        {
            lisans_ID = "";
            lisanskey = "";
            var temp = mysqlbaglan.State.ToString();
            if (mysqlbaglan.State == ConnectionState.Open && temp == "Open") { }
            else
            {
                try
                {
                    mysqlbaglan.Open();
                }
                catch (Exception)
                {

                    goto OFFLINECHECK;
                }
                

            }
            userkey = lisans_mac.Trim() + "_" + lisans_hdd.Trim();
            Lisanskey_text = txt_lisans.Text;
            if (Lisanskey_text == "") Lisanskey_text = "LISANSYOK";
            MySqlCommand Id_al = new MySqlCommand("SELECT ID,LISANSKEY,FIRMA, ADSOYAD, TELEFON, ACIKLAMA, TARIH, USERKEY FROM `lisans_style` WHERE USERKEY='" + userkey.ToString() + "' ", mysqlbaglan);
            Id_al.ExecuteNonQuery();
            MySqlDataReader dr = Id_al.ExecuteReader();
            if (dr.Read())
            {
                lisans_ID = dr["ID"].ToString();
                lisanskey = dr["LISANSKEY"].ToString();
                Ls_Firmax = dr["FIRMA"].ToString();
                Ls_Adsoyadx = dr["ADSOYAD"].ToString();
                Ls_telefonx = dr["TELEFON"].ToString();
                Ls_Acklmax = dr["ACIKLAMA"].ToString();
                Ls_Tarihx = dr["TARIH"].ToString();
            }

            //if (txt_lisans.Text != lisanskey || txt_lisans.Text == "" || txt_lisans.Text == "LISANSYOK")
            //{
            //    LISANS_DURUM = "2";
            //    MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı değildir.");
            //    mysqlbaglan.Close();
            //}
            //else
            //{
            if (lisans_ID != "" && lisanskey == "LISANSYOK")
            {
                MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı fakat lisansı mevcut değildir.");

                textEdit1.Text = Ls_Firmax;
                textEdit2.Text = Ls_Adsoyadx;
                textEdit3.Text = Ls_telefonx;
                memoEdit1.Text = Ls_Acklmax;
                txt_tarih.Text = Ls_Tarihx;
                //txt_lisans.Text = lisanskey;
                try
                {
                    Registry.LocalMachine.CreateSubKey(@"SOFTWARE\STYLEPLUS").SetValue("STYLEPLUSK", "");
                }
                catch (Exception)
                { }
            }

            else if (lisans_ID != "" && lisanskey != "")
            {
                //MessageBox.Show("Bu Bilgisayar Sisteme LİSANSLI olarak kayıtlıdır.");
                textEdit1.Text = Ls_Firmax;
                textEdit2.Text = Ls_Adsoyadx;
                textEdit3.Text = Ls_telefonx;
                memoEdit1.Text = Ls_Acklmax;
                txt_tarih.Text = Ls_Tarihx;
                txt_lisans.Text = lisanskey;



                offline_kontrol = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\STYLEPLUS").GetValue("STYLEPLUSK").ToString();
                this.Hide();
                int num = (int)new FrmLogin().ShowDialog();
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı değildir.");
                try
                {
                    Registry.LocalMachine.CreateSubKey(@"SOFTWARE\STYLEPLUS").SetValue("STYLEPLUSK", "");
                }
                catch (Exception)
                { }
            }
            mysqlbaglan.Close();
            // }
            goto CIKIS;

            OFFLINECHECK:
            try
            {
                //Registry.LocalMachine.CreateSubKey(@"SOFTWARE\STYLEPLUS").SetValue("STYLEPLUSK", userkey);
                offline_kontrol = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\STYLEPLUS").GetValue("STYLEPLUSK").ToString();
            }
            catch (Exception) { }
            if (offline_kontrol !="")
            {
                this.Hide();
                int num = (int)new FrmLogin().ShowDialog();
                Application.Exit();

            }
            else
            {
                MessageBox.Show("Bu Bilgisayar Sisteme kayıtlı değildir. Lütfen internet bağlantısı ile lisans girişi yapınız..");
            }
        CIKIS:
            string son;

        }




        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try
            {
                Lisans_Add();
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.ToString());
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            Lisans_Kontrol();
        }
    }
}