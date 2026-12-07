using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoWH.View
{
    public partial class PASSCODE : DevExpress.XtraEditors.XtraForm
    {
        public PASSCODE()
        {
          
            InitializeComponent();
        }

        public Boolean _checkpass;
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (textEdit1.Text == "951753")
            {
                _checkpass = true;
                this.Close();
            }
            else
            {
                XtraMessageBox.Show("Sai PassCode");
                _checkpass = false;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}