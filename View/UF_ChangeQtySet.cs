using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class UF_ChangeQtySet : UserControl
    {
        public UF_ChangeQtySet()
        {
            InitializeComponent();
         
        }
        public static Boolean UF_Status = false;
  
     
        private static UF_ChangeQtySet _instance;
        public static UF_ChangeQtySet intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new UF_ChangeQtySet();
                return _instance;
            }
        }
        Sql.sqlserver provider = new Sql.sqlserver();
        private void LoadDL ()
        {
            var tbl_QCDG = provider.ExecuteQuery(provider.ConnectATWH, "select * from SP_4");
            gt_ListPart.DataSource = tbl_QCDG;
        }

        private void UF_ChangeQtySet_Load(object sender, EventArgs e)
        {
            LoadDL();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            var Part_no = gridView1.GetRowCellValue(e.RowHandle, "Part_no");
            var QtyNew = gridView1.GetRowCellValue(e.RowHandle, "SL1");
            var QtyOld = gridView1.GetRowCellValue(e.RowHandle, "SL");
            var Date_Update = gridView1.GetRowCellValue(e.RowHandle, "NHL");
            if (e.RowHandle == GridControl.NewItemRowHandle)
            {
                // Create a new record.
            }
            else
            {
                provider.ExecuteNonQuery(provider.ConnectATWH, "update SP_4 set SL1= "+QtyNew+ ",NHL = '" + DateTime.Parse(Date_Update.ToString()).ToString("yyyy-MM-dd")+ "' where part_no='"+Part_no+"'");
                UF_Status = true;
                Form tmp = this.FindForm();
               
                ((Form)this.TopLevelControl).Close();
            }
        }

        private void gridView1_EditFormPrepared(object sender, DevExpress.XtraGrid.Views.Grid.EditFormPreparedEventArgs e)
        {
            (e.BindableControls["Part_no"] as TextEdit).ReadOnly = !(sender as GridView).IsNewItemRow(e.RowHandle);
            (e.BindableControls["SL"] as TextEdit).ReadOnly = !(sender as GridView).IsNewItemRow(e.RowHandle);
        }
    }
}
