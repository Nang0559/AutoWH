using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoWH
{
    public partial class ChoseEveroimentcs : DevExpress.XtraEditors.XtraForm
    {
        public static string ConnectSql = string.Empty;
        public static int ChoseItem;
        Sql.sqlserver provinder = new Sql.sqlserver();
        public MainApp mainForm { get; set; }

       
        public ChoseEveroimentcs()
        {
            InitializeComponent();
           // this.mainForm = mainForm;
            radioGroup1.EditValueChanged += radioGroup1_EditValueChanged;
        }
        bool updateValues = false;
        private void radioGroup1_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void radioGroup1_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            
        }

        private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            int ChoseIndex = radioGroup1.SelectedIndex;
            if (ChoseIndex == 0)
            {
                ChoseItem = 0;
               // MainApp mainApp = new MainApp(0);
                //Hide();
                ConnectSql = @"Data Source=192.168.200.57;Initial Catalog=AUTOWH;User ID=sa;Password=fccbrv";
                //  mainApp.Show();
                this.Close();
                
            }
            else
            {
                ChoseItem = 1;
                ConnectSql = @"Data Source=192.168.200.57;Initial Catalog=AUTOWH2;User ID=sa;Password=fccbrv";
               // MainApp mainApp = new MainApp(1);
                this.Close();
               // mainApp.Show();
                
            }
            

        }

        private void ChoseEveroimentcs_Load(object sender, EventArgs e)
        {
            string[] strings = new string[] {
                "Kho Tự Động", "Kho Thường" };
            string[] values = new string[] {
                "ktd", "kt" };
            radioGroup1.Properties.Items.Clear();
            for (int i = 0; i < strings.Length; i++)
               
                radioGroup1.Properties.Items.Add(new RadioGroupItem(values[i], strings[i]));

            //radioGroup1.SelectedIndex = 2;
          
        }

        private void ChoseEveroimentcs_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(string.IsNullOrEmpty(ConnectSql))
                return;
        }
    }
}