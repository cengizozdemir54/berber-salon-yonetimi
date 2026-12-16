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
    public partial class FrmAddRecord : DevExpress.XtraEditors.XtraForm
    {
        public FrmAddRecord()
        {
            InitializeComponent();
        }
        FrmUsers f_Users = null;
        FrmAddUsers f_addUsers = null;
        FrmFreeRecord f_Free = null;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private SqlDataAdapter adtr = new SqlDataAdapter();
        private DataSet dtst = new DataSet();
        private void FrmAddRecord_Load(object sender, EventArgs e)
        {
            dateEdit1.Text = DateTime.Today.ToShortDateString();
            textEdit1.Text = DateTime.Today.ToShortTimeString();
            textEdit2.Text = DateTime.Today.ToShortTimeString();
            comboBoxEdit1.SelectedIndex = 0;
            Fiyat_Listesi();
            Musteri_Listesi();
            Personel_Listesi();

            if (FrmFreeRecord.Randevu_bas_saat != null)
            {
                textEdit1.Text = FrmFreeRecord.Randevu_bas_saat.ToString();
            }
            else { textEdit1.Text = DateTime.Now.ToShortTimeString(); }


            DateTime tarihekle;
            tarihekle = Convert.ToDateTime(textEdit1.Text);
            textEdit2.EditValue = tarihekle.AddMinutes(30).ToShortTimeString();
        }

        private void buttonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
           
        }

        string Kayıt_Varsa_ekleme;
        string Islem;
        decimal Toplam_Fiyat;
        private void button1_Click(object sender, EventArgs e)
        {
            if (buttonEdit1.Text == "")
            {
                MessageBox.Show ("Lütfen müşteri seçimi yapınız..");
            }
            else
            {

            

            SqlCommand komut2 = new SqlCommand();


            for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
            {
                if (checkedListBoxControl1.GetItemChecked(i) == true)
                {
                    komut2.CommandText = "SELECT Fiyat FROM Fiyat_Listesi WHERE Islem='"+ checkedListBoxControl1.Items[i].ToString() + "'";
                    komut2.Connection = bag;
                    komut2.CommandType = CommandType.Text;
                    SqlDataReader dr;
                    bag.Open();
                    dr = komut2.ExecuteReader();
                    while (dr.Read())
                    {
                        Toplam_Fiyat +=Convert.ToDecimal (dr["Fiyat"].ToString ());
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
               
                if (Islem == null || Islem =="")
                {
                    MessageBox.Show("Lütfen işlem seçiniz");
                }else {

                    DateTime date1;
                    date1 = Convert.ToDateTime(dateEdit1.EditValue);
                    Kayıt_Varsa_ekleme = "000";
                    if (bag.State == ConnectionState.Closed) bag.Open();
                    kmt.Connection = bag;
                    kmt.CommandText = "SELECT ID  FROM Randevu Where Tarih='"+ date1.ToString("yyyy-MM-dd") + "' and Saat='" + textEdit1.Text + "' AND Personel='"+ comboBoxEdit1 .Text + "' ";
                    kmt.ExecuteNonQuery();
                    SqlDataReader dr = kmt.ExecuteReader();
                    if (dr.Read())
                    {
                        Kayıt_Varsa_ekleme = dr["ID"].ToString();
                    }
                    bag.Close();



                    if (Kayıt_Varsa_ekleme == "000")
                    {
                        Islem = Islem.Substring(0, Islem.Length - 2);
                        bag.Open();
                        string ekle = "insert into Randevu(Tarih,Saat,Saat2,Musteri,Islem,Personel,Ucret,Odendi,Durum,Kayit_Tarihi,Aciklama) values (@Tarih,@Saat,@Saat2,@Musteri,@Islem,@Personel,@Ucret,@Odendi,@Durum,@Kayit_Tarihi,@Aciklama)";
                        SqlCommand komut = new SqlCommand(ekle, bag);
                        komut.Parameters.AddWithValue("@Tarih", Convert.ToDateTime(dateEdit1.EditValue.ToString()));
                        komut.Parameters.AddWithValue("@Saat", textEdit1.Text);
                        komut.Parameters.AddWithValue("@Saat2", textEdit2.Text);
                        komut.Parameters.AddWithValue("@Musteri", Convert.ToInt16(labelControl1.Text));
                        komut.Parameters.AddWithValue("@Islem", Islem.ToString());
                        komut.Parameters.AddWithValue("@Personel", comboBoxEdit1.Text);
                        komut.Parameters.AddWithValue("@Ucret", Convert.ToDouble(Toplam_Fiyat));
                        komut.Parameters.AddWithValue("@Odendi", false);
                        komut.Parameters.AddWithValue("@Durum", "1");
                        komut.Parameters.AddWithValue("@Kayit_Tarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        komut.Parameters.AddWithValue("@Aciklama", memoEdit1.Text );
                        komut.ExecuteNonQuery();
                        MessageBox.Show("Randevu Başarıyla Eklendi.");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Bu tarih/saat için randevu oluşturulmuştur. Lütfen tarih/saati değiştirip tekrar deneyiniz.");
                    }
                  
                }
            
            }

        }

        private void Fiyat_Listesi() {        
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT Islem FROM Fiyat_Listesi";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                checkedListBoxControl1.Items.Add(dr["Islem"]);
            }
            bag.Close();
        }
        private void Musteri_Listesi()
        {
            //SqlCommand komut = new SqlCommand();
            //komut.CommandText = "Select AdSoyad From Musteri";
            //komut.Connection = bag;
            //komut.CommandType = CommandType.Text;

            //SqlDataReader dr;
            //bag.Open();
            //dr = komut.ExecuteReader();
            //while (dr.Read())
            //{
            //    //buttonEdit1.
            //    buttonEdit1.Properties.Items.Add(dr["AdSoyad"]);
            //}
            //bag.Close();
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,ID From Musteri WHERE Bakiye =0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            buttonEdit1.Properties.DataSource = dt.Tables[0];
            buttonEdit1.Properties.DisplayMember = "AdSoyad";
            buttonEdit1.Properties.ValueMember  = "ID";
            
            adtr.Dispose();
            bag.Close();

        }
        private void Personel_Listesi()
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
                comboBoxEdit1.Properties .Items.Add(dr["AdSoyad"]);
            }
            bag.Close();
            try
            {
                comboBoxEdit1.SelectedIndex = 0;
            }
            catch (Exception)
            {            }
            
        }
        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime tarihekle;
                tarihekle = Convert.ToDateTime(textEdit1.Text);
                textEdit2.EditValue = tarihekle.AddMinutes(30).ToShortTimeString();
            }
            catch (Exception)
            {
            }

        }

        private void btn_MusteriList_Click(object sender, EventArgs e)
        {
            f_Users = new FrmUsers();
            f_Users.ShowDialog();
            buttonEdit1.Text = FrmUsers.Musteri_AdSoyad;
            labelControl1.Text = FrmUsers.Musteri_Id;
        }

        private void buttonEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    SqlCommand komut = new SqlCommand();
            //    komut.CommandText = "Select ID From Musteri Where AdSoyad ='"+buttonEdit1.Text +"'";
            //    komut.Connection = bag;
            //    komut.CommandType = CommandType.Text;

            //    SqlDataReader dr;
            //    bag.Open();
            //    dr = komut.ExecuteReader();
            //    while (dr.Read())
            //    {
            //        labelControl1.Text = dr["ID"].ToString();
            //    }
            //    bag.Close();
            //}
            //catch (Exception)
            //{}
        }

        private void buttonEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                labelControl1.Text = buttonEdit1.EditValue.ToString();
            }
            catch (Exception)
            {}
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            f_addUsers = new FrmAddUsers();
            f_addUsers.ShowDialog();
            Musteri_Listesi();
        }

        private void checkedListBoxControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (buttonEdit1.Text == "")
                {
                    MessageBox.Show("Lütfen müşteri seçimi yapınız..");
                }
                else
                {



                    SqlCommand komut2 = new SqlCommand();


                    for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                    {
                        if (checkedListBoxControl1.GetItemChecked(i) == true)
                        {
                            komut2.CommandText = "SELECT Fiyat FROM Fiyat_Listesi WHERE Islem='" + checkedListBoxControl1.Items[i].ToString() + "'";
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

                    if (Islem == null || Islem == "")
                    {
                        MessageBox.Show("Lütfen işlem seçiniz");
                    }
                    else
                    {
                        Islem = Islem.Substring(0, Islem.Length - 2);


                        bag.Open();
                        string ekle = "insert into Randevu(Tarih,Saat,Saat2,Musteri,Islem,Personel,Ucret,Odendi,Durum,Kayit_Tarihi,Aciklama) values (@Tarih,@Saat,@Saat2,@Musteri,@Islem,@Personel,@Ucret,@Odendi,@Durum,@Kayit_Tarihi,@Aciklama)";
                        SqlCommand komut = new SqlCommand(ekle, bag);
                        komut.Parameters.AddWithValue("@Tarih", Convert.ToDateTime(dateEdit1.EditValue.ToString()));
                        komut.Parameters.AddWithValue("@Saat", textEdit1.Text);
                        komut.Parameters.AddWithValue("@Saat2", textEdit2.Text);
                        komut.Parameters.AddWithValue("@Musteri", Convert.ToInt16(labelControl1.Text));
                        komut.Parameters.AddWithValue("@Islem", Islem.ToString());
                        komut.Parameters.AddWithValue("@Personel", comboBoxEdit1.Text);
                        komut.Parameters.AddWithValue("@Ucret", Convert.ToDouble(Toplam_Fiyat));
                        komut.Parameters.AddWithValue("@Odendi", false);
                        komut.Parameters.AddWithValue("@Durum", "1");
                        komut.Parameters.AddWithValue("@Kayit_Tarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        komut.Parameters.AddWithValue("@Aciklama", memoEdit1.Text);
                        komut.ExecuteNonQuery();
                        MessageBox.Show("Randevu Başarıyla Eklendi.");
                        this.Close();
                    }

                }
            }
        }
    }
}