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
    public partial class ChoseDate : System.Windows.Forms.UserControl
    {
        public ChoseDate()
        {
            InitializeComponent();
            
        }
        public string ngaydan;

        private void ChoseDate_Load(object sender, EventArgs e)
        {
            dateEdit1.Show();
        }
    }
}
