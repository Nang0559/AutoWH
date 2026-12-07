using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports;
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

using DevExpress.XtraEditors.Controls;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Menu;
using System.Collections;
using System.Diagnostics;
using DevExpress.XtraEditors.Repository;
using System.Globalization;
using DevExpress.XtraLayout.Filtering.Templates;
//using static DevExpress.Data.Mask.Internal.MaskSettings<T>;

namespace AutoWH.View
{
    public partial class Frm_MH_INTEM : DevExpress.XtraEditors.XtraUserControl
    {
        private static string EncodeBarcodePart(object value)
        {
            string code = Convert.ToString(value).Trim().ToUpperInvariant();

            // Một số bảng ngày/tháng/năm/CAS đã lưu sẵn ký tự mã hóa (A-Z).
            // Giữ nguyên các ký tự này, không cố chuyển chúng thành số.
            if (code.Length == 1 && code[0] >= 'A' && code[0] <= 'Z')
                return code;

            int number;
            if (!Int32.TryParse(code, NumberStyles.Integer, CultureInfo.InvariantCulture, out number) ||
                number < 0 || number > 35)
                throw new InvalidOperationException("Mã quy đổi " + value + " nằm ngoài phạm vi một ký tự (0-35 hoặc A-Z).");

            return number <= 9
                ? number.ToString(CultureInfo.InvariantCulture)
                : ((char)('A' + number - 10)).ToString();
        }
        private CheckEdit chkManualLotNo;
        private TextEdit txtManualLotNo;

        private DateTime GetLotDate()
        {
            return chkManualLotNo != null && chkManualLotNo.Checked ? DateTime.Today : DtLotNo.DateTime.Date;
        }

        private string GetLotNoValue()
        {
            return chkManualLotNo != null && chkManualLotNo.Checked
                ? (txtManualLotNo.Text ?? string.Empty).Trim()
                : GetLotDate().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        private void InitializeLotNoInput()
        {
            chkManualLotNo = new CheckEdit();
            chkManualLotNo.Name = "chkManualLotNo";
            chkManualLotNo.Text = "Tự nhập Lot No";
            chkManualLotNo.Location = new Point(110, 174);
            chkManualLotNo.Size = new Size(150, 22);
            chkManualLotNo.CheckedChanged += (sender, args) =>
            {
                bool manual = chkManualLotNo.Checked;
                DtLotNo.Visible = !manual;
                txtManualLotNo.Visible = manual;
                if (manual) txtManualLotNo.Focus();
                else if (DtLotNo.EditValue == null) DtLotNo.EditValue = DateTime.Today;
                DtLotNo_EditValueChanged(DtLotNo, EventArgs.Empty);
                EventForm();
            };

            txtManualLotNo = new TextEdit();
            txtManualLotNo.Name = "txtManualLotNo";
            txtManualLotNo.Location = DtLotNo.Location;
            txtManualLotNo.Size = DtLotNo.Size;
            txtManualLotNo.Visible = false;
            txtManualLotNo.TextChanged += (sender, args) => EventForm();
            txtManualLotNo.Leave += (sender, args) =>
            {
                if (!string.IsNullOrWhiteSpace(txtManualLotNo.Text))
                    DtLotNo_EditValueChanged(DtLotNo, EventArgs.Empty);
            };

            sidePanel6.Controls.Add(chkManualLotNo);
            sidePanel6.Controls.Add(txtManualLotNo);
            chkManualLotNo.BringToFront();
            txtManualLotNo.BringToFront();
        }

        Sql.sqlserver provider = new Sql.sqlserver();
        public int Evnt;
        private GridEditorCollection gridEditors;
        public Frm_MH_INTEM()
        {
            InitializeComponent();
            InitializeLotNoInput();
            tx_CaseT_D.Tag = 1;
            tx_CaseN_Den.Tag = 2;
            tx_CaseT_D.Validating += new CancelEventHandler(lookUpEdit_Validating);
            tx_CaseN_Den.Validating += new CancelEventHandler(lookUpEdit_Validating);
            tx_CasT_Tu.Validating += new CancelEventHandler(txEdit_Validating);
            tx_CaseN_Tu.Validating += new CancelEventHandler(txEdit_Validating);
            lup_Model.TextChanged += new EventHandler(lup_Model_EditValueChanged);
            lup_MH.TextChanged += new EventHandler(lup_MH_Properties_EditValueChanged);
            DtLotNo.TextChanged += new EventHandler(DtLotNo_EditValueChanged);
            GV_DS_INCHUADAN.PopupMenuShowing += new PopupMenuShowingEventHandler(GV_DS_INCHUADAN_PopupMenuShowing);
            GV_DS_TEMDAIN.PopupMenuShowing += new PopupMenuShowingEventHandler(GV_DS_TEMDAIN_PopupMenuShowing);
            tx_CaseN_Den.TextChanged += new EventHandler(tx_CaseN_Den_EditValueChanged);
            simpleButton1.Click += new EventHandler(simpleButton1_Click);
            simpleButton2.Click += new EventHandler(simpleButton2_Click);
            simpleButton4.Click += new EventHandler(simpleButton4_Click);
            simpleButton5.Click += new EventHandler(simpleButton5_Click);
        }
       
        private static Frm_MH_INTEM _instance;
        
        List<int> Thang = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
        //Sql.sqlserver provider = new Sql.sqlserver("192.168.200.57", "sa", "fccbrv", "AUTOWH2");
        public static Frm_MH_INTEM intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new Frm_MH_INTEM();
                return _instance;
            }
        }
        private void LoadDL()
        {
            var tbl_INCHUADAN = provider.ExecuteQuery(provider.ConnectATWH,"select * from WH_HIS where PL_Status= 'IN CHUA DAN' order by ngay_nhap desc");
            GT_DS_INCHUADAN.DataSource = tbl_INCHUADAN;
            var tbl_model = provider.ExecuteQuery(provider.ConnectATWH,"select Model from MODEL");
            lup_Model.Properties.DataSource = tbl_model;
            lup_Model.Properties.DisplayMember = "Model";
            lup_Model.Properties.ValueMember = "Model";
            var tbl_MH = provider.ExecuteQuery(provider.ConnectATWH,"select Part_no from SP_4");
            lup_MH.Properties.DataSource = tbl_MH;
            lup_MH.Properties.DisplayMember = "Part_no";
            lup_MH.Properties.ValueMember = "Part_no";
            var tbl_TEM = provider.ExecuteQuery(provider.ConnectATWH, "select * from WH_HIS where PL_Status <> 'IN CHUA DAN' order by ngay_nhap desc ");
            GT_DS_TEMDAIN.DataSource = tbl_TEM;
            tx_CaseT_D.Properties.DataSource = null;
            tx_CaseN_Den.Properties.DataSource = null;
            txt_Thang.Properties.DataSource = Thang;
            EventForm();
        }
        private void LodData()
        {
            var tbl_INCHUADAN = provider.ExecuteQuery(provider.ConnectATWH,"select * from WH_HIS where PL_Status= 'IN CHUA DAN' order by ngay_nhap desc");
            GT_DS_INCHUADAN.DataSource = tbl_INCHUADAN;
            var tbl_model = provider.ExecuteQuery(provider.ConnectATWH,"select Ma_Hoa,Model from MODEL");
            lup_Model.Properties.DataSource = tbl_model;
            lup_Model.Properties.DisplayMember = "Model";
            lup_Model.Properties.ValueMember = "Ma_Hoa";
            var tbl_MH = provider.ExecuteQuery(provider.ConnectATWH,"select Ma_Hoa,Part_no from SP_4");
            lup_MH.Properties.DataSource = tbl_MH;
            lup_MH.Properties.DisplayMember = "Part_no";
            lup_MH.Properties.ValueMember = "Ma_Hoa";
            var tbl_TEM = provider.ExecuteQuery(provider.ConnectATWH, "select * from WH_HIS where PL_Status <> 'IN CHUA DAN' order by ngay_nhap desc ");
            GT_DS_TEMDAIN.DataSource = tbl_TEM;
           
                XtraUserControl found = null;

                foreach (var c in Controls)
                {
                    XtraUserControl currentControl = c as XtraUserControl;
                    if (currentControl != null )
                    {
                        found = currentControl;
                        currentControl.ResetText();
                    }
                }
            
        }
        private void Frm_MH_INTEM_Load(object sender, EventArgs e)
        {
            LoadDL();
            DateNX.Visible = false;
            CreateTable();
        }

        
        void lookUpEdit_Validating(object sender, CancelEventArgs e)
        {
            LookUpEdit lookUpEdit = sender as LookUpEdit;
            int val1 = Convert.ToInt32(tx_CaseT_D.EditValue);
            int val2 = Convert.ToInt32(tx_CaseN_Den.EditValue);

            if (tx_CaseN_Den.EditValue != null)
            {

                if (val1 > val2)
                {
                    e.Cancel = true;
                    lookUpEdit.ErrorText = "Giá trị không thỏa mãn !";
                }
            }
            EventForm();
        }
        void txEdit_Validating(object sender, CancelEventArgs e)
        {
            TextEdit txEdit = sender as TextEdit;
            int val1 = Convert.ToInt32(tx_CasT_Tu.EditValue);
            int val2 = Convert.ToInt32(tx_CaseN_Tu.EditValue);

            if (tx_CaseN_Tu.EditValue != null)
            {

                if (val1 > val2)
                {
                    e.Cancel = true;
                    txEdit.ErrorText = "Giá trị không thỏa mãn !";
                }
            }
            EventForm();
        }

        private void lup_Model_EditValueChanged(object sender, EventArgs e)
        {
            if (lup_Model.EditValue != null)
            {

                var tbl_MH = provider.ExecuteQuery(provider.ConnectATWH,"select Part_no,Ma_Hoa from SP_4 where Model = '" + lup_Model.Text.ToString().Trim() + "'");
                lup_MH.Properties.DataSource = tbl_MH;
                lup_MH.Properties.DisplayMember = "Part_no";
                lup_MH.Properties.ValueMember = "Ma_Hoa";
            }
            EventForm();
        }

        private void lup_MH_Properties_EditValueChanged(object sender, EventArgs e)
        {

            if (lup_MH.EditValue != null)
            {
                string sql = "select Model from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'";
                string MD = provider.ExecuteReader(provider.ConnectATWH, sql);
                var tbl_model = provider.ExecuteQuery(provider.ConnectATWH, "select Ma_Hoa,Model from MODEL where Model = '" + MD + "' ");
                lup_Model.Properties.DataSource = tbl_model;
                lup_Model.Properties.DisplayMember = "Model";
                lup_Model.Properties.ValueMember = "Ma_Hoa";
                ////lup_Model.Text = MD.ToString();

            }
            EventForm();
        }

        private void DtLotNo_EditValueChanged(object sender, EventArgs e)
        {
            if ((chkManualLotNo == null || !chkManualLotNo.Checked) && DtLotNo.EditValue == null) return;
            DateTime lotDate = GetLotDate();
            string dateSql = lotDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
            string lotNoSql = GetLotNoValue().Replace("'", "''");
            string sql;
            if (chkManualLotNo != null && chkManualLotNo.Checked)
            {
                // Lot No tự nhập có thể có định dạng bất kỳ, vì vậy đối chiếu chính xác
                // theo Lot No thay vì SUBSTRING/CONVERT như Lot No dạng ngày.
                sql = "SELECT max(case_ngay)+1 from WH_HIS where model = '" + lup_Model.Text.Trim() +
                    "' and part_no = '" + lup_MH.Text.Trim() + "' and Lot_no = '" + lotNoSql + "'";
            }
            else
            {
                sql = "SELECT max(case_ngay)+1 from WH_HIS where model = '" + lup_Model.Text.Trim() + "' and part_no = '" + lup_MH.Text.Trim() +
                    "' and convert(int,SUBSTRING(Lot_no,4,2)) = MONTH('" + dateSql +
                    "') and convert(int,SUBSTRING(Lot_no,7,4)) = year('" + dateSql +
                    "') and convert(int,SUBSTRING(Lot_no,1,2)) = day('" + dateSql + "')";
            }

           
            string CNT = provider.ExecuteReader(provider.ConnectATWH,sql);
            if (CNT == null || CNT == "")
            {
                tx_CaseT_D.Text = "";
                tx_CaseT_D.Text = "1";
                tx_CaseN_Tu.Text = "1";
                List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35 };
                tx_CaseN_Den.Properties.DataSource = numbers;
            }
            else
            {
                tx_CaseN_Tu.Text = CNT;
                List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35 };
                for (int i = 1; i < int.Parse(CNT); i++)
                {
                    numbers.Remove(i);
                }
                tx_CaseN_Den.Properties.DataSource = numbers;
            }
             if (chkManualLotNo != null && chkManualLotNo.Checked)
                sql = "SELECT max(convert(int,Ltrim(rtrim(substring(case_thang,1,CHARINDEX('-',case_thang,1)-1))))) + 1 from WH_HIS where model = '" +
                    lup_Model.Text.Trim() + "' and part_no = '" + lup_MH.Text.Trim() + "' and Lot_no = '" + lotNoSql + "'";
            else
                sql = "SELECT max(convert(int,Ltrim(rtrim(substring(case_thang,1,CHARINDEX('-',case_thang,1)-1))))) + 1 from WH_HIS where model= '"
                    + lup_Model.Text.Trim() + "' and part_no = '" + lup_MH.Text.Trim() + "' and convert(int,SUBSTRING(Lot_no,4,2)) = MONTH('" 
                    + dateSql + "') and convert(int,SUBSTRING(Lot_no,7,4)) = year('" + dateSql + "')";
            string CAT = provider.ExecuteReader(provider.ConnectATWH,sql);
            if (CAT == null || CAT == "")
                tx_CaseT_D.Text = "1";
            else
            tx_CasT_Tu.Text = CAT;

            txt_Thang.Text = GetLotDate().Month.ToString(CultureInfo.InvariantCulture);
            EventForm();
        }


        public DataTable dt = new DataTable();
        public void CreateTable()
        {
            // tạo bag và add colume
            dt.Columns.Add("Ma_Hoa", typeof(string));
            dt.Columns.Add("Model", typeof(string));
            dt.Columns.Add("Part_no", typeof(string));
            dt.Columns.Add("Lot_no", typeof(string));
            dt.Columns.Add("Case_Thang", typeof(string));
            dt.Columns.Add("Case_Ngay", typeof(int));
            dt.Columns.Add("KH", typeof(string));
            dt.Columns.Add("SL", typeof(int));

        }
        

        /// <summary>
        /// Kiem tra bt

        public static IEnumerable<T> OfType<T>(IEnumerable e) where T : class
        {
            foreach (object cur in e)
            {
                T val = cur as T;
                if (val != null)
                {
                    yield return val;
                }
            }
        }

        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void tx_CaseN_Den_EditValueChanged(object sender, EventArgs e)
        {
            EventForm();
        }
        /// <summary>
        /// //// in du lieu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        

        private void GV_DS_INCHUADAN_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.MenuType == DevExpress.XtraGrid.Views.Grid.GridMenuType.Row)
            {
                int rowHandle = e.HitInfo.RowHandle;
                // Delete existing menu items, if any.
                e.Menu.Items.Clear();
                // Add the Rows submenu with the 'Delete Row' command
                e.Menu.Items.Add(CreateSubMenuRows(view, rowHandle));
                // cập nhập trạng thái đã dán
                if (ChoseEveroimentcs.ChoseItem == 1)
                {
                    DXMenuItem item = CreateMenuItemUPdateStatus(view, rowHandle);
                    //item.BeginGroup = true;
                    e.Menu.Items.Add(item);
                }
                else
                {
                    DXMenuItem item = CreateMenuItemUPdateTEM(view, rowHandle);
                    //item.BeginGroup = true;
                    e.Menu.Items.Add(item);
                }
                // Add the 'Cell Merging' check menu item.
                DXMenuItem item1 = CreateMenuItemCellMerging(view, rowHandle);
                item1.BeginGroup = true;
                e.Menu.Items.Add(item1);
                DXMenuItem item3 = CreateMenuItemInLai(view, rowHandle);
                //item.BeginGroup = true;
                e.Menu.Items.Add(item3);
                Click = 1;
            }
        }
#region Cập Nhập Tem
        // Kho Thường
        DXMenuItem CreateMenuItemUPdateStatus(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Đã Dán Tem",
             view.OptionsView.AllowCellMerge, null, new EventHandler(OnDaDanClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[2];
            return checkItem;
        }
        public int ChonGid = 0;
        private void OnDaDanClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;
            ArrayList rows = new ArrayList();
            // Add the selected rows to the list.
            Int32[] selectedRowHandles = GV_DS_INCHUADAN.GetSelectedRows();
            if (selectedRowHandles.Length == 0)
            {
                if (XtraMessageBox.Show("Hãy chọn dòng !", "Thông Báo", MessageBoxButtons.YesNo) != DialogResult.No)
                    return;
                for (int i = 0; i < selectedRowHandles.Length; i++)
                {
                    
                    int selectedRowHandle = selectedRowHandles[i];
                    if (selectedRowHandle >= 0)
                        rows.Add(GV_DS_INCHUADAN.GetDataRow(selectedRowHandle));
                }
                try
                {
                    GV_DS_INCHUADAN.BeginUpdate();

                    for (int i = 0; i < rows.Count; i++)
                    {
                        DataRow row = rows[i] as DataRow;
                        // Change the field value.
                        //row["Discontinued"] = true;
                        var MH = row["Ma_Hoa"];

                        //ri.View.DeleteRow(ri.RowHandle);
                        provider.ExecuteNonQuery(provider.ConnectATWH, "update  WH_HIS set PL_Status= 'TRONG KHO' where Ma_hoa = '" + MH + "'");
                        LoadDL();
                    }
                }
                finally
                {
                    GV_DS_INCHUADAN.EndUpdate();
                }
            }
            else
            {
                
                
                    DateNX.ShowPopup();
                    ChonGid = 1;
                    BeginInvoke(new MethodInvoker(() => { DateNX.Focus(); }));
                    DateNX.Focus();
               
            }    

        }
       
        private DXMenuItem CreateMenuItemUPdateTEM(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Cập Nhập Trạng Thái Tem",
           view.OptionsView.AllowCellMerge, null, new EventHandler(UpdateTEMClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[5];
            return checkItem;
        }

        private void UpdateTEMClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;
            var focusedView = GT_DS_INCHUADAN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
            List<string> LotSelect = new List<string>();
            foreach (int i in focusedView.GetSelectedRows())
            {
                DataRow row = focusedView.GetDataRow(i);
                LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
            }
            string[] LisSelectA = LotSelect.ToArray();
            //string sql = "select * from DNSTOCK where LOT_NO in ({0})", string.Join(", ", LisSelectA));
            var sql = string.Format("SELECT * FROM DNSTOCK WHERE LOT_NO in ('{0}')", string.Join("', '", LisSelectA));
            string expression;
            string sortOrder;
                expression = "LOT_NO not like 'I%' and LOT_NO not like 'J%'";
            // Sort descending by column named CompanyName.
            sortOrder = "LOT_NO DESC";
            DataTable DtStock = new DataTable("DLKHO");
            DtStock = WMS.WMSExecuteQuery(sql);
            DataRow[] foundRows =
            DtStock.Select(null, sortOrder, DataViewRowState.Added);
            List <string> lotno = DtStock.AsEnumerable()
                        .Select(row => row["LOT_NO"].ToString())
                        .ToList();
            GV_DS_INCHUADAN.BeginUpdate();
            int kq = 0;
            foreach (DataRow row in DtStock.Rows)
            {
                string lot_no = (row["LOT_NO"].ToString());

                string ngay_nhap = row["STORAGE_DATE"].ToString();
                string Locat = row["LOCATION_NO"].ToString();
                //sql = "update wh_his set PL_Status = 'IN CHUA DAN' where ma_hoa in ('" + lotno + "')";
                //sql = "select * from wh_his  where ma_hoa in ('" + lotno + "')";
                sql = string.Format("update wh_his set PL_Status = 'TRONG KHO',TGDan = '" + Convert.ToDateTime(row["STORAGE_DATE"]).ToString("yyyy-MM-dd HH:mm:ss") + "',locationo = '" + Locat + "' WHERE  PL_Status = 'IN CHUA DAN' and ma_hoa = '"+ lot_no + "'");
                kq = kq + 1;
            }
            
            //}
            if (kq > 0)
            {
                string message = menuItem.Caption.Replace("&", "");
                XtraMessageBox.Show(message + " !", "Đã Cập Nhập : " + kq + "Của Kho !", MessageBoxButtons.OK);

            }
            GV_DS_INCHUADAN.EndUpdate();
        }
        
#endregion
        public int Click = 0;
        private void GV_DS_TEMDAIN_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.MenuType == DevExpress.XtraGrid.Views.Grid.GridMenuType.Row)
            {
                int rowHandle = e.HitInfo.RowHandle;
                // Delete existing menu items, if any.
                e.Menu.Items.Clear();
                // Add the Rows submenu with the 'Delete Row' command
                e.Menu.Items.Add(CreateSubMenuRows(view, rowHandle));
                // cập nhập trạng thái đã dán
                DXMenuItem item = CreateMenuItemInLai(view, rowHandle);
                //item.BeginGroup = true;
                e.Menu.Items.Add(item);
                // Add the 'Cell Merging' check menu item.
                DXMenuItem item1 = CreateMenuItemCellMerging(view, rowHandle);
                item.BeginGroup = true;
                e.Menu.Items.Add(item1);
                ////////////////
                DXMenuItem item2 = CreateMenuItemDeleteMu(view, rowHandle);
                //item.BeginGroup = true;
                e.Menu.Items.Add(item2);
                //
                if (ChoseEveroimentcs.ChoseItem == 1)
                {
                    DXMenuItem item3 = CreateMenuUpdateDaxuat(view, rowHandle);
                    //item.BeginGroup = true;
                    e.Menu.Items.Add(item3);
                }
                else
                {
                    DXMenuItem item3 = CreateMenuUpdateKho(view, rowHandle);
                    //item.BeginGroup = true;
                    e.Menu.Items.Add(item3);
                }

                Click = 2;
            }
        }

       
         
#region Cập Nhập đã xuất
        // Kho thường :
        private DXMenuItem CreateMenuUpdateDaxuat(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Cập Nhập Đã Xuất",
            view.OptionsView.AllowCellMerge, null, new EventHandler(UpdateDXClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[5];
            return checkItem;
        }

        private void UpdateDXClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;

            if (ri != null)
            {
                
                if (Click == 1)
                {
                    var focusedView = GT_DS_INCHUADAN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                    foreach (int i in focusedView.GetSelectedRows())
                    {
                        DataRow row = focusedView.GetDataRow(i);
                        provider.ExecuteNonQuery(provider.ConnectATWH, "delete from WH_HIS where Ma_hoa = '" + row["Ma_Hoa"].ToString() + "'");
                        ri.View.DeleteRow(ri.RowHandle);

                        //MessageBox.Show(row["Ma_Hoa"].ToString());
                    }
                }
                else
                {
                    var focusedView = GT_DS_TEMDAIN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                    if (focusedView.SelectedRowsCount == 0)
                    {
                        if (XtraMessageBox.Show("Hãy chọn dòng !","Thông Báo" ,MessageBoxButtons.YesNo) != DialogResult.No)
                            return;
                    }
                    else
                    {
                        DateNX.ShowPopup();
                        ChonGid = 2;
                        BeginInvoke(new MethodInvoker(() => { DateNX.Focus(); }));

                        DateNX.Focus();
                        if (DateNX.IsPopupOpen == false)
                        {
                            foreach (int i in focusedView.GetSelectedRows())
                            {
                                DataRow row = focusedView.GetDataRow(i);
                                //dateEdit1.Dock = DockStyle.Fill;
                                string message = menuItem.Caption.Replace("&", "");
                                if (XtraMessageBox.Show(message + row["Ma_Hoa"].ToString() + " ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                                    return;
                                row["NgayXuat"] = DateNX.DateTime.ToString();
                                
                                provider.ExecuteNonQuery(provider.ConnectATWH, "update  WH_HIS set PL_Status = 'TRONG KHO',Ngay_Xuat = '" + Convert.ToDateTime(row["NgayXuat"]).ToString("yyyy-MM-dd HH:mm:ss") + "' where Ma_hoa = '" + row["Ma_Hoa"].ToString() + "'");
                                ri.View.DeleteRow(ri.RowHandle);

                               
                            }

                        }
                    }
                }
               
            }
            }

        private void DateNX_EditValueChanged(object sender, EventArgs e)
        {
            if (ChonGid == 2)
            {
                var focusedView = GT_DS_TEMDAIN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                GV_DS_TEMDAIN.BeginUpdate();
                int kq = 0;
                foreach (int i in focusedView.GetSelectedRows())
                {
                    DataRow row = focusedView.GetDataRow(i);
                    row["Ngay_Xuat"] = DateNX.EditValue.ToString();
                    string sql = "update  WH_HIS set PL_Status = 'DA XUAT',Ngay_XUAT = '" + Convert.ToDateTime(row["Ngay_Xuat"]).ToString("yyyy-MM-dd HH:mm:ss") + "' where Ma_hoa = '" + row["Ma_Hoa"].ToString().Trim() + "'";
                   
                    provider.ExecuteNonQuery(provider.ConnectATWH,sql );
                    kq = kq + 1;
                }
                XtraMessageBox.Show("Đã cập nhập Xuất Hàng cho : " + kq + " Case");
                GV_DS_TEMDAIN.EndUpdate();
                LoadDL();
            }
            else if(ChonGid ==1)
            {
                var focusedView = GT_DS_INCHUADAN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                GV_DS_INCHUADAN.BeginUpdate();
                int kq = 0;
                foreach (int i in focusedView.GetSelectedRows())
                {
                    
                    DataRow row = focusedView.GetDataRow(i);
                    row["TGDan"] = DateNX.EditValue.ToString();
                    string sql = "update  WH_HIS set PL_Status = 'TRONG KHO',TGDan = '" + Convert.ToDateTime(row["TGDan"]).ToString("yyyy-MM-dd HH:mm:ss") + "' where Ma_hoa = '" + row["Ma_Hoa"].ToString() + "'";
                    
                    provider.ExecuteNonQuery(provider.ConnectATWH, sql);
                    kq = kq + 1;
                }
                XtraMessageBox.Show("Đã cập nhập Dán Tem cho : " + kq + " Case");
                GV_DS_INCHUADAN.EndUpdate();
                LoadDL();
            }
        }
        private void POPUPCHOSEDX_EditValueChanged(object sender, EventArgs e)
        {
            
        }

       public string[] DS_LOT(DevExpress.XtraGrid.GridControl GT)
        {
            var focusedView = GT.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
            List<string> LotSelect = new List<string>();
            foreach (int i in focusedView.GetSelectedRows())
            {
                DataRow row = focusedView.GetDataRow(i);
                LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
            }
            return  LotSelect.ToArray();
        }
        /// <summary>
        /// / Kho tu dong
        private DXMenuItem CreateMenuUpdateKho(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Cập Nhập Trạng Thái",
            view.OptionsView.AllowCellMerge, null, new EventHandler(UpdateKhoClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[5];
            return checkItem;
        }
        Sql.WMSPROVIDER WMS = new Sql.WMSPROVIDER();
        private void UpdateKhoClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;

            string expression;
            string sortOrder;
            string[] DSChon = DS_LOT(GT_DS_TEMDAIN);
            string sql = string.Format("select D.* from DNSTOCKHISTORY D , " +
                           " (select A.LOT_NO,VAO,RA from " +
                           " (select count(*) as RA,LOT_NO from DNSTOCKHISTORY where  INC_DEC_TYPE = 2 and USER_NAME<> 'system'  group by LOT_NO   ) A " +
                           " inner join " +
                           " (select count(*) as VAO, LOT_NO from DNSTOCKHISTORY where INC_DEC_TYPE = 1 and USER_NAME <> 'system'  group by LOT_NO) B " +
                           " on A.LOT_NO = B.LOT_NO) C " +
                           " where D.LOT_NO = C.LOT_NO and C.VAO <= C.RA  and RETRIEVAL_DAY = (select max(RETRIEVAL_DAY) from DNSTOCKHISTORY where D.LOT_NO in ('{0}'))", string.Join("','", DSChon));
            expression = "LOT_NO not like 'I%' and LOT_NO not like 'J%'";
            // Sort descending by column named CompanyName.
            sortOrder = "LOT_NO DESC";
            DataTable DtStock = new DataTable("DLKHO");
            try
            { 
            DtStock = WMS.WMSExecuteQuery(sql);
            DataRow[] foundRows =
            DtStock.Select(null, sortOrder, DataViewRowState.Added);
            string[] lotno = DtStock.AsEnumerable()
                        .Select(row => row["LOT_NO"].ToString())
                        .ToArray();
            int kq = 0;
            GV_DS_TEMDAIN.BeginUpdate();
            foreach (DataRow row in DtStock.Rows)
            {
                string lot_no = (row["LOT_NO"].ToString());
                string ngay_Xuat = row["RETRIEVAL_DAY"].ToString();
                string result = DateTime.ParseExact(ngay_Xuat, "yyyyMMdd", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");

                string Locat = row["LOCATION_NO"].ToString();
                sql = "update wh_his set PL_Status = 'DA XUAT',NGAY_XUAT = '" + result + "' where ma_hoa = ('" + lot_no + "')";
                //sql = "select * from wh_his  where ma_hoa in ('" + lotno + "')";
                provider.ExecuteNonQuery(provider.ConnectATWH, sql);
                kq = kq + 1;
            }
            //int kq = provider.ExecuteNonQuery(provider.ConnectATWH, sql);
            //}
            if (kq > 0)
            {
                string message = menuItem.Caption.Replace("&", "");
                XtraMessageBox.Show(message + " !", "Đã Cập Nhập : " + kq + "Của Kho !", MessageBoxButtons.OK);

            }
            GV_DS_TEMDAIN.EndUpdate();
            LoadDL();
             }
            catch(Exception ex)
            {
                XtraMessageBox.Show("Lỗi : " + ex);
            }
        }
#endregion
#region Menu delete rows
        DXMenuItem CreateMenuItemDeleteMu(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Xóa Dòng Chọn",
            view.OptionsView.AllowCellMerge, null, new EventHandler(OnDeleMuClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[4];
            return checkItem;
        }
        
        // Menu Delete
        private void OnDeleMuClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;

            if (ri != null)
            {
                string message = menuItem.Caption.Replace("&", "");
                if (XtraMessageBox.Show(message + " ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                if (Click == 1)
                {
                    var focusedView = GT_DS_INCHUADAN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                    
                    List<string> LotSelect = new List<string>();
                    foreach (int i in focusedView.GetSelectedRows())
                    {
                        DataRow row = focusedView.GetDataRow(i);
                        LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
                    }
                    string[] LisSelectA = LotSelect.ToArray();
                    //string sql = "select * from DNSTOCK where LOT_NO in ({0})", string.Join(", ", LisSelectA));
                    var sql = string.Format("delete from WH_HIS where Ma_hoa  in ('{0}')", string.Join("', '", LisSelectA));
                    provider.ExecuteNonQuery(provider.ConnectATWH, sql);
                    //foreach (int i in focusedView.GetSelectedRows())
                    //{
                    //    DataRow row = focusedView.GetDataRow(i);
                    //    provider.ExecuteNonQuery(provider.ConnectATWH,"delete from WH_HIS where Ma_hoa = '" + row["Ma_Hoa"].ToString() + "'");
                    //    ri.View.DeleteRow(ri.RowHandle);

                    //    //MessageBox.Show(row["Ma_Hoa"].ToString());
                    //}
                }
                else
                {
                    var focusedView = GT_DS_TEMDAIN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                    List<string> LotSelect = new List<string>();
                    foreach (int i in focusedView.GetSelectedRows())
                    {
                        DataRow row = focusedView.GetDataRow(i);
                        LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
                    }
                    string[] LisSelectA = LotSelect.ToArray();
                    //string sql = "select * from DNSTOCK where LOT_NO in ({0})", string.Join(", ", LisSelectA));
                    var sql = string.Format("delete from WH_HIS where Ma_hoa  in ('{0}')", string.Join("', '", LisSelectA));
                    provider.ExecuteNonQuery(provider.ConnectATWH, sql);
                    //foreach (int i in focusedView.GetSelectedRows())
                    //{
                    //    DataRow row = focusedView.GetDataRow(i);
                    //    provider.ExecuteNonQuery(provider.ConnectATWH,"delete from WH_HIS where Ma_hoa = '" + row["Ma_Hoa"].ToString() + "'");
                    //    ri.View.DeleteRow(ri.RowHandle);

                    //    //MessageBox.Show(row["Ma_Hoa"].ToString());
                    //}


                }
            }
        }
#endregion
#region Menu In Lai Tem
        DXMenuItem CreateMenuItemInLai(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("In Lai",
             view.OptionsView.AllowCellMerge, null, new EventHandler(OnInLaiTEMClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[3];
            return checkItem;
        }

        private void OnInLaiTEMClick(object sender, EventArgs e)
        {
          
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;
            DataTable tbinlai = new DataTable();
            if (Click == 1)
            {
               var MaHoa = GV_DS_INCHUADAN.GetRowCellValue(ri.RowHandle, "Ma_Hoa");
                tbinlai = provider.ExecuteQuery(provider.ConnectATWH,"select A.Ma_Hoa,A.Model,A.Part_no,A.Lot_no,A.Case_Thang,A.Case_Ngay,B.SL, case when A.Model like'10R80%' or A.Model like '10R100%' then 'TO FCC (ADAMS). LLC' " +
                    "when A.Model  like '10R60%' then 'TO FCC (INDIANA).LCC'" +
                                             " else 'TO DAIHATSU.LCC' end as KH " +
                                              " from WH_HIS A " +
                                               "inner join SP_4 B " +
                                                 "on A.Part_no = B.Part_no " +

                                                 " where A.Ma_Hoa =  '" + MaHoa + "'");
            }
            else
            {
                var MaHoa = GV_DS_TEMDAIN.GetRowCellValue(ri.RowHandle, "Ma_Hoa");
                tbinlai = provider.ExecuteQuery(provider.ConnectATWH,"select A.Ma_Hoa,A.Model,A.Part_no,A.Lot_no,A.Case_Thang,A.Case_Ngay,B.SL, case when A.Model ='10R80' or A.Model like '10R80%' then 'TO FCC (ADAMS). LLC' " +
                                             "when A.Model like '10R60%' then 'TO FCC (INDIANA).LCC'" +
                                             " else 'TO DAIHATSU.LCC' end as KH " +
                                              " from WH_HIS A " +
                                               "inner join SP_4 B " +
                                                 "on A.Part_no = B.Part_no " +

                                                 " where A.Ma_Hoa =  '" + MaHoa + "'");
            }


           
            LayoutPrint.RP_IN_BarCode frmIn = new LayoutPrint.RP_IN_BarCode();
            frmIn.DataSource = tbinlai;
            ReportPrintTool printTool = new ReportPrintTool(frmIn);
            printTool.ShowRibbonPreview();
        }
#endregion
        // Creates a menu item.
        DXMenuItem CreateSubMenuRows(GridView view, int rowHandle)
        {
            DXSubMenuItem subMenu = new DXSubMenuItem("Rows");
            DXSubMenuItem subMenu1 = new DXSubMenuItem("Refresh");
           
            //gridView1.RefreshData();
            string deleteRowsCommandCaption;
            if (view.IsGroupRow(rowHandle))
                deleteRowsCommandCaption = "&Delete rows in this group";
            else
                deleteRowsCommandCaption = "&Delete this row";
            if (Click == 1)
            {
                var lotno = GV_DS_INCHUADAN.GetRowCellValue(rowHandle, "Ma_Hoa");
            }
            else

            {
                var lotno = GV_DS_TEMDAIN.GetRowCellValue(rowHandle, "Ma_Hoa");
            }
            DXMenuItem menuItemDeleteRow = new DXMenuItem(deleteRowsCommandCaption, new EventHandler(OnDeleteRowClick), imageCollection1.Images[0]);
            menuItemDeleteRow.Tag = new RowInfo(view, rowHandle);
            menuItemDeleteRow.Enabled = view.IsDataRow(rowHandle) || view.IsGroupRow(rowHandle);
            subMenu.Items.Add(menuItemDeleteRow);
            return subMenu;
        }

       
        DXMenuCheckItem CreateMenuItemCellMerging(GridView view, int rowHandle)
        {
            DXMenuCheckItem checkItem = new DXMenuCheckItem("Refresh",
              view.OptionsView.AllowCellMerge, null, new EventHandler(OnRefreshClick));
            checkItem.Tag = new RowInfo(view, rowHandle);
            checkItem.ImageOptions.Image = imageCollection1.Images[1];
            return checkItem;
        }

        private void OnRefreshClick(object sender, EventArgs e)
        {
            var tbl_INCHUADAN = provider.ExecuteQuery(provider.ConnectATWH,"select * from WH_HIS where PL_Status= 'IN CHUA DAN'");
            GT_DS_INCHUADAN.DataSource = tbl_INCHUADAN;
        }

        //GridViewMenu menu;
        // Menu item click handler.
        void OnDeleteRowClick(object sender, EventArgs e)
        {
            DXMenuItem menuItem = sender as DXMenuItem;
            RowInfo ri = menuItem.Tag as RowInfo;
            if (Click == 1)
            {
                var focusedView = GT_DS_INCHUADAN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                List<string> LotSelect = new List<string>();
                foreach (int i in focusedView.GetSelectedRows())
                {
                    DataRow row = focusedView.GetDataRow(i);
                    LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
                }
                string[] LisSelectA = LotSelect.ToArray();
                string message = menuItem.Caption.Replace("&", "");
                if (XtraMessageBox.Show(message + " : " + string.Format("('{0}')", string.Join("', '", LisSelectA)) + " ? ", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                // var sql = string.Format("delete from WH_HIS where Ma_hoa  in ('{0}')", string.Join("', '", LisSelectA));
                var sql = string.Format("update WH_HIS set PL_Status = 'DA XUAT' where Ma_hoa  in ('{0}')", string.Join("', '", LisSelectA));
                provider.ExecuteNonQuery(provider.ConnectATWH, sql);
            }
            if (Click == 2)
            {
                var focusedView = GT_DS_TEMDAIN.FocusedView as DevExpress.XtraGrid.Views.Grid.GridView;
                List<string> LotSelect = new List<string>();
                foreach (int i in focusedView.GetSelectedRows())
                {
                    DataRow row = focusedView.GetDataRow(i);
                    LotSelect.Add(row["Ma_Hoa"].ToString().Trim());
                }
                string[] LisSelectA = LotSelect.ToArray();
                string message = menuItem.Caption.Replace("&", "");
                if (XtraMessageBox.Show(message + " : " + string.Format("('{0}')", string.Join("', '", LisSelectA)) + "  ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                var sql = string.Format("delete from WH_HIS where Ma_hoa  in ('{0}')", string.Join("', '", LisSelectA));
                provider.ExecuteNonQuery(provider.ConnectATWH, sql);
            }
            #region Bo

            //string MH;
            //Int32[] selectedRowHandles;
            //ArrayList rows = new ArrayList();
            //// Add the selected rows to the list.
            //if (Click == 1)
            //{
            //    selectedRowHandles = GV_DS_INCHUADAN.GetSelectedRows();
            //}
            //else
            //    selectedRowHandles = GV_DS_TEMDAIN.GetSelectedRows();
            //for (int i = 0; i < selectedRowHandles.Length; i++)
            //{
            //    int selectedRowHandle = selectedRowHandles[i];
            //    if (selectedRowHandle >= 0)
            //    {
            //        if (Click == 1)
            //        {
            //            rows.Add(GV_DS_INCHUADAN.GetDataRow(selectedRowHandle));
            //        }
            //        else
            //            rows.Add(GV_DS_TEMDAIN.GetDataRow(selectedRowHandle));
            //    }
            //}
            //try
            //{
            //    if (Click == 1)
            //    {
            //        GV_DS_INCHUADAN.BeginUpdate();
            //    }
            //    else
            //        GV_DS_TEMDAIN.BeginUpdate();
            //        for (int i = 0; i < rows.Count; i++)
            //        {
            //            DataRow row = rows[i] as DataRow;
            //        // Change the field value.
            //        //row["Discontinued"] = true;
            //        MH = row["Ma_Hoa"].ToString();

            //        string message = menuItem.Caption.Replace("&", "");
            //            if (XtraMessageBox.Show(message + " : " + MH + "  ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
            //                return;
            //            if (Click == 1)
            //            {


            //                provider.ExecuteNonQuery(provider.ConnectATWH, "delete from WH_HIS where PL_Status= 'IN CHUA DAN' and Ma_hoa = '" + MH + "'");
            //            }
            //            else
            //            {
            //                provider.ExecuteNonQuery(provider.ConnectATWH, "delete from WH_HIS where Ma_hoa = '" + MH + "'");
            //            }
            //        provider.ExecuteNonQuery(provider.ConnectATWH, "update  WH_HIS set PL_Status= 'TRONG KHO' where Ma_hoa = '" + MH + "'");
            //        LoadDL();
            //    }
            //        //ri.View.DeleteRow(ri.RowHandle);


            //}

            //finally
            //{
            //    if (Click == 1)
            //        GV_DS_INCHUADAN.EndUpdate();
            //    else

            //        GV_DS_TEMDAIN.EndUpdate();
            //}
            #endregion
        }
        class RowInfo
        {
            public RowInfo(GridView view, int rowHandle)
            {
                this.RowHandle = rowHandle;
                this.View = view;
            }
            public GridView View;
            public int RowHandle;
        }

        private void GT_DS_TEMDAIN_Load(object sender, EventArgs e)
        {
            GV_DS_TEMDAIN.PopupMenuShowing += GV_DS_TEMDAIN_PopupMenuShowing;
        }
        /// <summary>
        private void xuatxcel()
        {
            string part =
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) +
                @"\Downloads\";
            var active_forms_ = Application.OpenForms;
            int n = active_forms_.Count;
            for (int i = 0; i < n; i++)
            {
                Form f = active_forms_[i];
                int n2 = 0;
                ForAllControls(f, new Action<Control>((c) =>
                {
                    if (c.GetType() == typeof(DevExpress.XtraGrid.GridControl))
                    {
                        n2++;
                        DevExpress.XtraGrid.GridControl g = (DevExpress.XtraGrid.GridControl)c;
                        g.ExportToXlsx(part + f.Name + n2 + ".xlsx");
                    }
                }));
            }
            Process.Start(part);
        }
        ////
        private void diensocase()
        {
            var active_forms_ = Application.OpenForms;
            int n = active_forms_.Count;
            for (int i = 0; i < n; i++)
            {
                Form f = active_forms_[i];
                int n2 = 0;
                ForAllControls(f, new Action<Control>((c) =>
                {
                    if (c.GetType() == typeof(DevExpress.XtraEditors.LookUpEdit))
                    {
                        n2++;
                        DevExpress.XtraEditors.LookUpEdit g = (DevExpress.XtraEditors.LookUpEdit)c;
                        if (g.Name == "lup_Model" || g.Name == "lup_MH")
                        { 
                           
                        }
                        else
                        {
                            simpleButton1.Enabled = true;

                        }
                    }
                    if (c.GetType() == typeof(DevExpress.XtraEditors.DateEdit))
                    {
                        n2++;
                        DevExpress.XtraEditors.DateEdit g = (DevExpress.XtraEditors.DateEdit)c;
                        if (g.EditValue == null)
                            return;
                    }
                }));
            }
        }
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Finform(XtraUserControl user_control)
        {
            XtraUserControl found = null;
        
            foreach (var c in Controls)
            {
                XtraUserControl currentControl = c as XtraUserControl;
                if (currentControl != null && currentControl == user_control)
                {
                    found = currentControl;
                    string na = currentControl.Name;
                    break;
                }
            }
        }
        private void EventForm()
        {
            var active_forms_ = Application.OpenForms;

            int n = active_forms_.Count;

            for (int i = 0; i < n; i++)
            {
                Form f = active_forms_[i];
                int n2 = 0;
                ForAllControls(f, new Action<Control>((c) =>
                {
                    if (c.GetType() == typeof(DevExpress.XtraEditors.LookUpEdit))
                    {
                        n2++;
                        
                        DevExpress.XtraEditors.LookUpEdit g = (DevExpress.XtraEditors.LookUpEdit)c;
                        if (g.Name == "lup_Model" || g.Name == "lup_MH" || g.Name == "tx_CaseN_Den" )
                        {
                            if (g.EditValue == null)
                                simpleButton1.Enabled = false;
                            else
                            {
                                simpleButton1.Enabled = true;

                            }
                        }
                    }
                    else if(c.GetType() == typeof(DevExpress.XtraEditors.DateEdit))
                    {
                        DevExpress.XtraEditors.DateEdit dg = (DevExpress.XtraEditors.DateEdit)c;
                        if (dg.Name == "DtLotNo")
                        {
                            bool lotReady = chkManualLotNo != null && chkManualLotNo.Checked
                                ? !string.IsNullOrWhiteSpace(txtManualLotNo.Text)
                                : dg.EditValue != null;
                            if (!lotReady) simpleButton1.Enabled = false;
                        }
                        else if (dg.EditValue == null) simpleButton1.Enabled = false;
                        else simpleButton1.Enabled = true;
                    }    
                }));
                
            }
        }
        
        public void ForAllControls(Control parent, Action<Control> action)
        {
            foreach (Control c in parent.Controls)
            {
                action(c);
                ForAllControls(c, action);
            }
        }

        private void tx_CaseN_Tu_EditValueChanged(object sender, EventArgs e)
        {
            EventForm();
        }



        #region Click Function
        private void cmd_Ma_Hoa_Click(object sender, EventArgs e)
        {
            string M_H, Mdel, PN, LOt, CaseT, KH;

            string SL = provider.ExecuteReader(provider.ConnectATWH, "select SL from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");
            if (lup_Model.Text.ToString().Trim() == "10R80" || lup_Model.Text.ToString().Trim() == "10R100")
            {
                KH = "TO FCC (ADAMS). LLC";
            }

            else
            {
                if (lup_Model.Text.ToString().Trim() == "D05K")
                    KH = "TO DAIHATSU.LLC";
                else
                    KH = "TO FCC (INDIANA).LLC";
            }


            if (chkManualLotNo.Checked && string.IsNullOrWhiteSpace(txtManualLotNo.Text))
            {
                MessageBox.Show("Vui lòng nhập Lot No.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManualLotNo.Focus();
                return;
            }

            string N = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from NGAY where NGAY = " + GetLotDate().Day + "");
            string T = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from THANG where THANG = " + GetLotDate().Month + "");
            String Nam = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from NAM where NAM = " + GetLotDate().Year + "");
            if (tx_CaseT_D.Text == null || tx_CaseT_D.Text == "")
            {
                MessageBox.Show("Chưa đủ điều kiện ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                for (int i = int.Parse(tx_CasT_Tu.Text.ToString()); i <= int.Parse(tx_CaseN_Den.Text.ToString()); i++)
                {

                    CaseT = provider.ExecuteReader(provider.ConnectATWH, "slect MA_HOA from CAS where C_Ngay = " + i + "");

                    M_H = EncodeBarcodePart(lup_Model.EditValue) + EncodeBarcodePart(lup_MH.EditValue) + EncodeBarcodePart(Nam) + EncodeBarcodePart(T) + EncodeBarcodePart(N) + EncodeBarcodePart(CaseT);
                    DataRow dr = dt.NewRow();

                    dr["Ma_Hoa"] = M_H; // or dr[0]="Mohammad";
                    dr["Model"] = lup_Model.Text.ToString();
                    dr["Part_no"] = lup_MH.Text.ToString();
                    dr["Lot_no"] = GetLotNoValue();

                    dr["Case_Thang"] = tx_CasT_Tu.Text + "-" + GetLotDate().Month.ToString();
                    dr["Case_Ngay"] = i; // or dr[1]=24;
                    dr["SL"] = int.Parse(SL); // or dr[1]=24;
                    dr["KH"] = KH; // or dr[1]=24;
                    dt.Rows.Add(dr);
                }
            }
            GT_Ma_Hoa.DataSource = dt;
            ktcontrols();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
           
            
        }


        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show("Bạn có muốn hủy bỏ dữ liệu đã chọn ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            
            ktcontrols();
            
        }
        public void ktcontrols()
        {
            var lokkedits = this.Controls.OfType<Control>()
             .SelectMany(x => x.Controls.OfType<DevExpress.XtraEditors.LookUpEdit>());
            foreach (LookUpEdit edits in lokkedits)
            {
                edits.Text = string.Empty;
                edits.EditValue = null;
            }
            var dae = this.Controls.OfType<Control>()
             .SelectMany(x => x.Controls.OfType<DevExpress.XtraEditors.DateEdit>());
            foreach (DateEdit item in this.Controls.OfType<DateEdit>())
            {
                if (item.Name == "DtLotNo")
                {
                    item.Text = string.Empty;
                    item.EditValue = null;
                }
            }
            if (txtManualLotNo != null) txtManualLotNo.Text = string.Empty;
            var tex = this.Controls.OfType<Control>()
              .SelectMany(x => x.Controls.OfType<DevExpress.XtraEditors.TextEdit>());
            foreach (TextEdit item in tex)
            {
                if (item.Name != "txtManualLotNo")
                {
                    item.Text = string.Empty;
                    item.EditValue = null;
                }
            }
        }
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            if (ChoseEveroimentcs.ChoseItem == 1)
            {
                LayoutPrint.RP_IN frmIn = new LayoutPrint.RP_IN();
                frmIn.DataSource = dt;
                ReportPrintTool printTool = new ReportPrintTool(frmIn);
                printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);
                printTool.ShowPreview();
            }
            else
            {
                LayoutPrint.RP_IN_BarCode frmIn = new LayoutPrint.RP_IN_BarCode();
                frmIn.DataSource = dt;
                ReportPrintTool printTool = new ReportPrintTool(frmIn);
                printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);
                printTool.ShowPreview();
            }


        }

        private void PreviewForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (XtraMessageBox.Show("Bạn đã in thành công ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            else
            {
                dt.Rows.Clear();
                GT_Ma_Hoa.DataSource = null;
            }    
                
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show("Bạn có muốn xóa dữ liệu đã mã hóa ?", "Confirm operation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            foreach (DataRow row in dt.Rows)
            {
                provider.ExecuteNonQuery(provider.ConnectATWH, "delete  WH_HIS where Ma_hoa = '" + row["MA_Hoa"] + "'");
            }
            GT_Ma_Hoa.DataSource = null;
            dt.Rows.Clear();
        }
        private void simpleButton5_Click(object sender, EventArgs e)
        {
            xuatxcel();
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
            this.Dispose();
        }


        #endregion

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            string M_H, Mdel, PN, LOt, CaseT, KH, SL,SL1;
            DateTime NAP;
            //CultureInfo culture = CultureInfo.CurrentCulture;
            //DateTimeFormatInfo format = culture.DateTimeFormat;
            string format = "dd/MM/yyyy HH:mm:ss tt";
            if (lup_Model.Text.ToString().Trim() == "10R80" || lup_Model.Text.ToString().Trim() == "10R100")
            {
                KH = "TO FCC (ADAMS). LLC";
            }

            else
                if (lup_Model.Text.ToString().Trim() == "D05K")
                KH = "TO DAIHATSU.LLC";
            else
                KH = "TO FCC (INDIANA).LLC";
            var DayAD = provider.ExecuteReader(provider.ConnectATWH, "select NHL from SP_4  where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");

            if (string.IsNullOrEmpty(DayAD.ToString()))
            {
                SL1 = provider.ExecuteReader(provider.ConnectATWH, "select SL1 from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");
                SL = provider.ExecuteReader(provider.ConnectATWH, "select SL from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");
            }
            else
            {
                NAP = DateTime.Parse(DayAD.ToString());
               // bool d= DateTime.TryParseExact(DayAD.ToString(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out NAP);
                if ( NAP < DateTime.Now)
                    SL = provider.ExecuteReader(provider.ConnectATWH, "select SL1 from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");
                else
                    SL = provider.ExecuteReader(provider.ConnectATWH, "select SL from SP_4 where Part_no = '" + lup_MH.Text.ToString().Trim() + "'");
            }
                
               
            if (chkManualLotNo.Checked && string.IsNullOrWhiteSpace(txtManualLotNo.Text))
            {
                MessageBox.Show("Vui lòng nhập Lot No.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManualLotNo.Focus();
                return;
            }

            if (chkManualLotNo.Checked && string.IsNullOrWhiteSpace(txtManualLotNo.Text))
            {
                MessageBox.Show("Vui lòng nhập Lot No.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManualLotNo.Focus();
                return;
            }

            string N = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from NGAY where NGAY = " + GetLotDate().Day + "");
            string T = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from THANG where THANG = " + GetLotDate().Month + "");
            String Nam = provider.ExecuteReader(provider.ConnectATWH, "select Ma_Hoa from NAM where NAM = " + GetLotDate().Year + "");

            if (tx_CasT_Tu.Text == null || tx_CasT_Tu.Text == "")
            {
                MessageBox.Show("Chưa đủ điều kiện ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                int stt_ct = 0;
                for (int i = int.Parse(tx_CaseN_Tu.Text.ToString()); i <= int.Parse(tx_CaseN_Den.Text.ToString()); i++)
                {
                    CaseT = provider.ExecuteReader(provider.ConnectATWH, "select MA_HOA from CAS where C_Ngay = " + i + "");
                    M_H = EncodeBarcodePart(lup_Model.EditValue) + EncodeBarcodePart(lup_MH.EditValue) + EncodeBarcodePart(Nam) + EncodeBarcodePart(T) + EncodeBarcodePart(N) + EncodeBarcodePart(CaseT);
                    DataRow dr = dt.NewRow();

                    dr["Ma_Hoa"] = M_H; // or dr[0]="Mohammad";
                    dr["Model"] = lup_Model.Text.ToString();
                    dr["Part_no"] = lup_MH.Text.ToString();
                    dr["Lot_no"] = GetLotNoValue();

                    dr["Case_Thang"] = (int.Parse(tx_CasT_Tu.Text) + stt_ct).ToString() + "-" + GetLotDate().Month.ToString();
                    dr["Case_Ngay"] = i; // or dr[1]=24;

                    dr["SL"] = int.Parse(SL); // or dr[1]=24;
                    dr["KH"] = KH; // or dr[1]=24;
                    dt.Rows.Add(dr);
                    provider.ExecuteNonQuery(provider.ConnectATWH, "insert into WH_HIS ([Model],[Part_no],[Lot_no],[Case_Ngay],[Ma_Hoa] ,[Ngay_NHap],[PL_Status] ,[Case_Thang],[SL_Case]) values " +
                                                                " ('" + lup_Model.Text.ToString().Trim() + "','" + lup_MH.Text.ToString().Trim() + "','" + GetLotNoValue().Replace("'", "''") + "'," +
                                                                "'" + i + "','" + M_H + "','" + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt") + "','" + "IN CHUA DAN" + "'," +
                                                                "'" + (int.Parse(tx_CasT_Tu.Text) + stt_ct).ToString().Trim() + "-" + GetLotDate().Month.ToString() + "'," + int.Parse(SL) + ")");
                    stt_ct = stt_ct + 1;
                }
            }
            GT_Ma_Hoa.DataSource = dt;
            LoadDL();
            ktcontrols();
        }
    }
    class GridEditorCollection : ArrayList
    {
        public GridEditorCollection()
        {
        }
        public new GridEditorItem this[int index] { get { return base[index] as GridEditorItem; } }
        public void Add(RepositoryItem fRepositoryItem, string fName, object fValue)
        {
            base.Add(new GridEditorItem(fRepositoryItem, fName, fValue));
        }

        internal void Add(PopupContainerControl popupContainerControl1, object popupContainer, int v)
        {
            throw new NotImplementedException();
        }
    }
    //<gridControl1>
    public class GridEditorItem
    {
        string fName;
        object fValue;
        RepositoryItem fRepositoryItem;

        public GridEditorItem(RepositoryItem fRepositoryItem, string fName, object fValue)
        {
            this.fRepositoryItem = fRepositoryItem;
            this.fName = fName;
            this.fValue = fValue;
        }
        public string Name { get { return this.fName; } }
        public object Value { get { return this.fValue; } set { this.fValue = value; } }
        public RepositoryItem RepositoryItem { get { return this.fRepositoryItem; } }
    }

   
    
    //</gridControl1>
}
