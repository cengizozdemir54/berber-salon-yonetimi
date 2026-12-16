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
using System.Net.Mail;
using System.Net;

namespace Berber_V._01
{
    public partial class FrmCampaign : DevExpress.XtraEditors.XtraForm
    {
        public FrmCampaign()
        {
            InitializeComponent();
        }

        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private SqlDataAdapter adtr = new SqlDataAdapter();
        private DataSet dtst = new DataSet();
        private Boolean durum = false;


        private void listele()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT CONVERT(BIT,'0')AS SEC,Email  FROM [db_berber].[dbo].[Musteri] where Email <>'' and (Email LIKE '%hotmail%' or Email LIKE '%gmail%'  or Email LIKE '%outlook%' or Email LIKE '%yandex%')", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void FrmCampaign_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void btnYardimMailGonder_Click(object sender, EventArgs e)
        {
            if (txtYardimKonu.Text != ""  && txtYardimMesaj.Text != "")
            {
                MailMessage mail = new MailMessage();
                mail.To.Add("alici@example.com");
                //mail.To.Add("Another Email ID where you wanna send same email");
                mail.From = new MailAddress("SMTP_KULLANICI@example.com");
                mail.Subject = "Inquiry";


                mail.Body = "test";

                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com"; //Or Your SMTP Server Address
                smtp.Credentials = new System.Net.NetworkCredential("SMTP_KULLANICI@example.com", "SMTP_SIFRE");
                //Or your Smtp Email ID and Password
                smtp.EnableSsl = true;
             


                // SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                // SmtpServer.EnableSsl = true;
                // var mail = new MailMessage();
                // mail.From = new MailAddress("SMTP_KULLANICI@example.com");
                // mail.To.Add("cengizozdemir@outlook.com");
                // mail.Subject = txtYardimKonu.Text;
                // mail.IsBodyHtml = true;
                // string htmlBody;
                // htmlBody = txtYardimMesaj.Text;
                // mail.Body = htmlBody;
                // SmtpServer.Port = 587;
                // SmtpServer.UseDefaultCredentials = false;
                //// mail.Attachments.Add(new Attachment(@"C:\Rapor.xlsx"));
                // SmtpServer.Credentials = new System.Net.NetworkCredential("SMTP_KULLANICI@example.com", "SMTP_SIFRE");

                try
                {
                    //SmtpServer.Send(mail);


                    //smtp.Send(mail);
                    MessageBox.Show("Mail Gönderildi..");
                }
                catch (Exception maildurumu) { MessageBox.Show(maildurumu.ToString() + " Mail Gönderilemedi.."); }
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz..");
            }
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkEdit1.Checked ==true)
            {
                for (int i = 0; i < gridView1.RowCount ; i++)
                {
                    gridView1.SetRowCellValue(i, "SEC",1);
                }
            }
            else
            {
                for (int i = 0; i < gridView1.RowCount; i++)
                {
                    gridView1.SetRowCellValue(i, "SEC", 0);
                }
            }
        }
    }
}