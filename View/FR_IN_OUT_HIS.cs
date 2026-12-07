using DevExpress.CodeParser;
using DevExpress.DataProcessing.InMemoryDataProcessor;
using DevExpress.Xpo.Helpers;
using DevExpress.XtraBars.ViewInfo;
using DevExpress.XtraEditors;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoWH.View
{
    public partial class FR_IN_OUT_HIS : DevExpress.XtraEditors.XtraUserControl
    {
        public FR_IN_OUT_HIS()
        {
            InitializeComponent();
            //cbYear.EditValue = "Yr";
        }
        private static FR_IN_OUT_HIS _instance;
        Sql.WMSPROVIDER WMS = new Sql.WMSPROVIDER();
        Sql.sqlserver SQLAutoPrint = new Sql.sqlserver();
        private object dtResult;
        AutoWHHelpper Helpper = new AutoWHHelpper();
        public static FR_IN_OUT_HIS intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new FR_IN_OUT_HIS();
                return _instance;
            }
        }



        private void FR_IN_OUT_HIS_Load(object sender, EventArgs e)
        {
            splashScreenManager1.ShowWaitForm();
            lodaYr();
            lodadlvr("2024");
            lodainstock();
            splashScreenManager1.CloseWaitForm();
        }
        public void lodainstock()
        {
            DataTable wh_hs = new DataTable();
            string sql = "";
            sql = "select * from WH_HIS order by Ngay_NHap desc";
            wh_hs = SQLAutoPrint.ExecuteQuery(SQLAutoPrint.ConnectATWH, sql);
            //sql = "select A.Lot_No,A.inout_change,B.LOCATION_NO,B.NEWEST_STORAGE_DATE from (" +
            //    "select * from (WITH inoutstock AS ( " +
            //    " SELECT " +
            //    "Lot_no, " +
            //    "vr, " +
            //    "ROW_NUMBER() OVER (PARTITION BY Lot_no ORDER BY  Lot_no) AS row_number " +
            //    "FROM " +
            //    "(select Lot_no,count(Lot_no) as VR from DNSTOCKHISTORY  where user_id != 'system'  group by Lot_no,inc_dec_type order by Lot_no,inc_dec_type)) " +
            //    "SELECT " +
            //    "op1.lot_no, " +
            //    "op1.vr, " +
            //    "op2.vr AS previous_vr, " +
            //    "case when (op1.vr - op2.vr) <0 then 'Trong' else 'Ngoai' end AS inout_change " +
            //     " FROM " +
            //    " inoutstock op1 " +
            //    "JOIN " +
            //    "inoutstock op2 " +
            //    "ON " +
            //    "op1.lot_no = op2.lot_no " +
            //    "AND op1.row_number = op2.row_number + 1) where inout_change ='Trong' ) A" +

            //   " left outer join " +

            //    "(WITH RankedRecords AS ( " +
            //        "SELECT LOT_NO, LOCATION_NO, NEWEST_STORAGE_DATE, " +
            //              " ROW_NUMBER() OVER (PARTITION BY Lot_No ORDER BY dnstockhistory.regist_date DESC) AS rn " +
            //       " FROM dnstockhistory where user_id != 'system') " +
            //    "SELECT * " +
            //    " FROM RankedRecords " +
            //    "WHERE rn = 1)B " +
            //    " on A.Lot_No = B.Lot_No";
            sql = "with tb1 as (" +
          "select ROW_NUMBER() OVER(PARTITION BY lot_no ORDER BY dnstockhistory.regist_date desc) AS row_num, lot_no, location_no, regist_date FROM dnstockhistory " +
          "where dnstockhistory.inc_dec_type = 1  and lot_no in(" +
          "select tb1.lot_no from" +
          "(select lot_no, count(lot_no) as slvao from dnstockhistory where inc_dec_type = 1 and user_id<>'system' group by lot_no) tb1 " +
          "inner join" +
          "(select lot_no, count(lot_no) as slvao from dnstockhistory where inc_dec_type = 2 and user_id<>'system' group by lot_no) tb2 " +
          "on tb1.lot_no = tb2.lot_no " +
          "where tb1.slvao > tb2.slvao " +
          "union " +
          "select tb1.lot_no from " +
          "(select lot_no, count(lot_no) as slvao from dnstockhistory where inc_dec_type = 1 and user_id<>'system' group by lot_no) tb1 " +
          "left join " +
          "(select lot_no, count(lot_no) as slvao from dnstockhistory where inc_dec_type = 2 and user_id<>'system' group by lot_no) tb2 " +
          "on tb1.lot_no = tb2.lot_no " +
          "where tb2.lot_no is null and tb1.lot_no is not null)) " +
          "select* from(" +
          "select ROW_NUMBER() OVER (PARTITION BY location_no ORDER BY regist_date desc) AS row_num, location_no, lot_no,regist_date from tb1 where row_num = 1 )" +
          "where row_num = 1";
            DataTable InoutStock = new DataTable();
            InoutStock = WMS.WMSExecuteQuery(sql);
            //sql = 
            //    "select * from DNSTOCKHISTORY where Lot_No in " +
            //    "( select Lot_No from " +
            //    "(select Lot_no,count(Lot_No) as SL from " +
            //    "(SELECT Lot_no, vr, ROW_NUMBER() OVER (PARTITION BY Lot_no ORDER BY  Lot_no) AS row_number "
            //    + "FROM (select Lot_no,count(Lot_no) as vr from DNSTOCKHISTORY  "
            //    + "group by Lot_no,inc_dec_type order by Lot_no,inc_dec_type))A   group by Lot_No) where SL = 1)";
            //DataTable InoutStockAdd = new DataTable();
            //InoutStockAdd = WMS.WMSExecuteQuery(sql);
            //var kqjoin2= (from p in InoutStockAdd.AsEnumerable()
            //              join m in wh_hs.AsEnumerable() on p.Field<string>("Lot_no").Trim() equals m.Field<string>("Ma_Hoa").Trim() into t1
            //              from m in t1.DefaultIfEmpty()
            //              select new 
            //              {
            //                  A = p.Field<string>("Lot_no"),
            //                  B = m == null ? "2W" : m.Field<string>("Model"),
            //                  C = m == null ? "2W" : m.Field<string>("Part_no"),
            //                  //D= m.Field<string>("Part_no"),
            //                  E = m == null ? 0 : m.Field<Int16>("Case_Ngay"),
            //                  F = m == null ? "2W" : m.Field<string>("Case_Thang"),
            //                  G = p.Field<string>("LOCATION_NO").Substring(0, 2) + "-" + p.Field<string>("LOCATION_NO").Substring(2, 3) + "-" + p.Field<string>("LOCATION_NO").Substring(5, 3),
            //                  H = p.Field<string>("inc_dec_type") ==null ? "Trong":"Trong",
            //                  I = m == null ? -1 : m.Field<Int16>("SL_Case"),
            //                  J = p.Field<DateTime>("NEWEST_STORAGE_DATE").ToString("dd/MM/yyyy")
            //              }).ToList();
            var JoinResultinout = (from p in InoutStock.AsEnumerable()
                                   join m in wh_hs.AsEnumerable() on p.Field<string>("Lot_no").Trim() equals m.Field<string>("Ma_Hoa").Trim() into t1
                                   from m in t1.DefaultIfEmpty()
                                   select new
                                   {
                                       A = p.Field<string>("Lot_no"),
                                       B = m == null ? "2W" : m.Field<string>("Model"),
                                       C = m == null ? "2W" : m.Field<string>("Part_no"),
                                       //D= m.Field<string>("Part_no"),
                                       E = m == null ? 0 : m.Field<Int16>("Case_Ngay"),
                                       F = m == null ? "2W" : m.Field<string>("Case_Thang"),
                                       G = p.Field<string>("LOCATION_NO").Substring(0, 2) + "-" + p.Field<string>("LOCATION_NO").Substring(2, 3) + "-" + p.Field<string>("LOCATION_NO").Substring(5, 3),
                                       //H = p.Field<string>("inout_change"),
                                       I = m == null ? -1 : m.Field<Int16>("SL_Case"),
                                       J = p.Field<DateTime>("regist_date").ToString("dd/MM/yyyy")
                                   }).ToList();

            var totaljoin = JoinResultinout.ToList();
            gridControl1.DataSource = null;
            gridControl1.DataSource = totaljoin;
           // gridControl2.DataSource = InoutStock;
           gridControl1.Refresh();
        }
        public void lodadlvr(string yr)
        {
            DataTable ListInOut = new DataTable();
            DataTable AutoPrint = new DataTable();
         
            string sql = "select REGIST_DATE,WORK_DAY,INC_DEC_TYPE,STOCK_ID,LOCATION_NO,LOT_NO," +
               "case when (STORAGE_DAY is null) then '00010101' else STORAGE_DAY end as STORAGE_DAY ,TO_CHAR(regist_date,'yyyy') as Yr," +
               "STORAGE_DATE,NEWEST_STORAGE_DATE,case when RETRIEVAL_DAY is null then '00010101' else RETRIEVAL_DAY end RETRIEVAL_DAY," +
               "USER_ID,USER_NAME from DNSTOCKHISTORY " +
               "where USER_ID <> 'system' and LOT_NO is not null and TO_CHAR(regist_date,'yyyy') = '" + yr + "' ";
               ListInOut = WMS.WMSExecuteQuery(sql);
            sql = "select CONCAT(B.Ma_Hoa,A.Ma_Hoa) as Ma_Hoa,A.Part_no,case when SL1>0 then SL1 else SL end  as SL from [SP_4]  A " +
                    " left join model B " +
                    " on A.Model = B.MODEL ";
            AutoPrint = SQLAutoPrint.ExecuteQuery(SQLAutoPrint.ConnectATWH, sql);

            var JoinResult = (from p in ListInOut.AsEnumerable()
                              join t in AutoPrint.AsEnumerable()
                              on p.Field<string>("LOT_NO").Trim().Substring(1, 2) equals t.Field<string>("Ma_Hoa").Trim() into tempJoin
                              from leftJoin in tempJoin.DefaultIfEmpty()
                              select new
                              {
                                  b = p.Field<string>("LOT_NO"),
                                  d = int.Parse(p.Field<string>("INC_DEC_TYPE")) == 1 ? "Vao" : "Ra",
                                  a = leftJoin == null ? string.Empty : leftJoin.Field<string>("Part_no"),
                                  e = DateTime.ParseExact(int.Parse(p.Field<string>("INC_DEC_TYPE")) == 1 ? p.Field<string>("STORAGE_DAY") : p.Field<string>("RETRIEVAL_DAY"), "yyyyMMdd", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"),
                                  c = p.Field<string>("LOCATION_NO").Substring(0, 2) + "-" + p.Field<string>("LOCATION_NO").Substring(2, 3) + "-" + p.Field<string>("LOCATION_NO").Substring(5, 3)
                              }).ToList();
            GCT_INOUT.DataSource = null;
            GCT_INOUT.DataSource = JoinResult;
            GCT_INOUT.Refresh();

        }
        public void lodaYr()
        {
            DataTable Yr = new DataTable();
            string sql = "";
            sql = "select DISTINCT TO_CHAR(regist_date,'yyyy') as Yr from DNSTOCKHISTORY";
            Yr = WMS.WMSExecuteQuery(sql);
            foreach (DataRow r in Yr.Rows)
            {
                cbYear.Properties.Items.Add  (r["Yr"]);
            }
        }

        private void cbYear_EditValueChanged(object sender, EventArgs e)
        {
            lodadlvr(cbYear.Text.ToString());
            cbYear.Refresh();
        }

        private void cbYear_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            lodadlvr(cbYear.Text.ToString());
            cbYear.Refresh();
        }

        private void cbYear_SelectedValueChanged(object sender, EventArgs e)
        {
            lodadlvr(cbYear.Text.ToString());
            cbYear.Refresh();
        }

        private void cbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            lodadlvr(cbYear.Text.ToString());
            cbYear.Refresh();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Helpper.ExportData(gridControl1, gridControl1.Text.Replace(":", ""));
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            splashScreenManager1.ShowWaitForm();
            lodaYr();
            lodadlvr("2024");
            lodainstock();
            splashScreenManager1.CloseWaitForm();
        }
    }
    }
