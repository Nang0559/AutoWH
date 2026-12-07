using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoWH.LayoutPrint
{
    public partial class F_Report : DevExpress.XtraEditors.XtraUserControl
    {
        public F_Report()
        {
            InitializeComponent();
            //ded_nsx.SelectedRanges.Add(new DevExpress.XtraEditors.Controls.DateRange(ded_nsx.SelectedRanges.IsDateSelected, DateTime.Now.AddDays(5)));
        }
        Sql.sqlserver provider = new Sql.sqlserver();
        private static F_Report _instance;
        public static F_Report intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new F_Report();
                return _instance;
            }
        }
        private void Report_Load(object sender, EventArgs e)
        {
            var Tbl_MD = provider.ExecuteQuery(provider.ConnectATWH,"select Rtrim(Ltrim(MODEL))as MODEL,Ma_hoa from Model");
            led_models.Properties.DataSource = Tbl_MD;
            led_models.Properties.ValueMember = "MODEL";
            led_models.Properties.DisplayMember = "MODEL";
            var Tbl_PN = provider.ExecuteQuery(provider.ConnectATWH,"select Model,Rtrim(Ltrim(Part_no)) as Part_no,Ma_hoa from SP_4");
            led_partno.Properties.DataSource = Tbl_PN;
            led_partno.Properties.ValueMember = "Part_no";
            led_partno.Properties.DisplayMember = "Part_no";
            var Tbl_TT = provider.ExecuteQuery(provider.ConnectATWH,"select Rtrim(Ltrim(PL_Status)) as PL_Status from WH_HIS");
            led_tt.Properties.DataSource = Tbl_TT;
            led_tt.Properties.ValueMember = "PL_Status";
            led_tt.Properties.DisplayMember = "PL_Status";
            var Tbl_Data = provider.ExecuteQuery(provider.ConnectATWH,"select * from vWH_HIS");
            gct_Kho.DataSource = Tbl_Data;
            LoadSTT();
        }

        private void cmdViewPrint_Click(object sender, EventArgs e)
        {
            TKKHO_Grid report = new TKKHO_Grid();
            report.GridControl = gct_Kho;

            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
        }

        private void ded_nsx_CustomDisplayText(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            var ranges = ded_nsx.SelectedRanges;
            //ranges == null || ranges.Count == 0;
            //    ? "No dates selected"
            //    : $"{ranges.Min(r => r.StartDate).ToShortDateString()} - {ranges.Max(r => r.EndDate).ToShortDateString()}";
            if (ranges != null && ranges.Count != 0)
                {
                    e.DisplayText = String.Format("{0} - {1}", ranges[0].StartDate, ranges[0].EndDate);
                }
            
        }

        private void ded_nsx_SelectionChanged(object sender, EventArgs e)
        {
            //var ranges = null;
            //if (ded_nsx.SelectedRanges.Count > 0 && ded_nsx.SelectedRanges[0].StartDate != DateTime.MinValue)
            //    range = ded_nsx.SelectedRanges;
            //else
            //    range = null;
        }
        private void LoadSTT()
        {
            foreach (Control c in sidePanel1.Controls)
            {
                if (c.GetType() == typeof(DevExpress.XtraEditors.LookUpEdit))
                {

                    DevExpress.XtraEditors.LookUpEdit g = (DevExpress.XtraEditors.LookUpEdit)c;
                    if (g.EditValue == null)
                    {
                        simpleButton1.Enabled = false;
                    }
                    else
                    {
                        simpleButton1.Enabled = true;
                        break;

                    }
                }
            }
        }
        public string sqlloc = "select * from vWH_HIS";
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string sqlloc1 = sqlloc;
            string dlnt = ded_nsx.EditValue.ToString();
            
            sqlloc1 += " where MODEL like '%"+ led_models.EditValue + "%' and Part_no like '%" + led_partno.EditValue + "%' and PL_Status like '%" + led_tt.EditValue + "%'";
            if(ded_nsx.Text != "")
            {
                if (dlnt.Contains(">"))
                {
                    string[] DT =  dlnt.Split('>');
                    sqlloc1 += " and CONVERT(datetime,LOT_NO,120) >= '" + DT[0] + "' and CONVERT(datetime,LOT_NO,120) <= '" + DT[1] + "'";
                }
                else
                {
                    string[] DT = dlnt.Split(',');
                    for(int i = 0; i<=DT.Length;i++)
                    {
                        if (i == 0)
                            sqlloc1 += " and (CONVERT(datetime,LOT_NO,120) = '" + DT[0] + "'";
                        else
                            if(i< DT.Length)
                            sqlloc1 += " or CONVERT(datetime, LOT_NO, 120) = '" + DT[0] + "'";
                            else
                            sqlloc1 += " or CONVERT(datetime, LOT_NO, 120) = '" + DT[0] + "')";

                    }
                }
            }
            gct_Kho.DataSource = provider.ExecuteQuery(provider.ConnectATWH,sqlloc1);
        }

        private void led_models_EditValueChanged(object sender, EventArgs e)
        {
            if (led_models.EditValue != null)
            {

                var tbl_MH = provider.ExecuteQuery(provider.ConnectATWH, "select Ma_Hoa,Part_no from SP_4 where Model = '" + led_models.Text.ToString().Trim() + "'");
                led_partno.Properties.DataSource = tbl_MH;
                led_partno.Properties.DisplayMember = "Part_no";
                led_partno.Properties.ValueMember = "Ma_Hoa";
            }
           
            LoadSTT();
        }

        private void led_partno_EditValueChanged(object sender, EventArgs e)
        {
            LoadSTT();
        }

        private void led_tt_EditValueChanged(object sender, EventArgs e)
        {
            LoadSTT();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
            this.Dispose();
        }
    }
}
