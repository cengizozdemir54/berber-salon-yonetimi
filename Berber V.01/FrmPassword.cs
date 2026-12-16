using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Berber_V._01
{
    public partial class FrmPassword : DevExpress.XtraEditors.XtraForm
    {
        public FrmPassword()
        {
            InitializeComponent();
        }

        private void FrmPassword_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            FrmMainMenu.Fr_Pass = "";
            this.Close();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            FrmMainMenu.Fr_Pass = textEdit1.Text;
            this.Close();
        }

        private void textEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter))
            {
                FrmMainMenu.Fr_Pass = textEdit1.Text;
                this.Close();
            }
        }
    }
}