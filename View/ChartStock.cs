using DevExpress.CodeParser;
using DevExpress.DataAccess.DataFederation;
using DevExpress.Utils.Filtering;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;

namespace AutoWH.View
{
    public partial class ChartStock : DevExpress.XtraEditors.XtraUserControl
    {
        public ChartStock()
        {
            InitializeComponent();
            InitializeTimer();
        }
        private static ChartStock _instance;
        Sql.WMSPROVIDER WMS = new Sql.WMSPROVIDER();
        Sql.sqlserver SQLAutoPrint = new Sql.sqlserver();
        public static ChartStock intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new ChartStock();
                return _instance;
            }
          
    }
       
        public void loadCharStock()
        {
            chartControl1.DataSource = null;
            chartControl1.Series.Clear();
            chartControl1.Titles.Clear();
            DataTable wh_hs = new DataTable();
            string sql = "";
            sql = "select * from WH_HIS order by Ngay_NHap desc";
            wh_hs = SQLAutoPrint.ExecuteQuery(SQLAutoPrint.ConnectATWH, sql);
            sql = "select Lot_No,count(Lot_No) as SL form DNSTOCKHISTORY where user_id != 'system' and indec_type = 1";
            //sql = "select A.Lot_No,A.inout_change,B.LOCATION_NO,B.NEWEST_STORAGE_DATE from (" +
            //    "select * from (WITH inoutstock AS ( " +
            //    " SELECT " +
            //    "Lot_no, " +
            //    "vr, " +
            //    "ROW_NUMBER() OVER (PARTITION BY Lot_no ORDER BY  Lot_no) AS row_number " +
            //    "FROM " +
            //    "(select Lot_no,count(Lot_no) as VR from DNSTOCKHISTORY where user_id != 'system' group by Lot_no,inc_dec_type order by Lot_no,inc_dec_type)) " +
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
            //    + "FROM (select Lot_no,count(Lot_no) as vr from DNSTOCKHISTORY where user_id != 'system' "
            //    + "group by Lot_no,inc_dec_type order by Lot_no,inc_dec_type))A   group by Lot_No) where SL = 1)";
            //DataTable InoutStockAdd = new DataTable();
            //InoutStockAdd = WMS.WMSExecuteQuery(sql);
            //var kqjoin2 = (from p in InoutStockAdd.AsEnumerable()
            //               join m in wh_hs.AsEnumerable() on p.Field<string>("Lot_no").Trim() equals m.Field<string>("Ma_Hoa").Trim() into t1
            //               from m in t1.DefaultIfEmpty()
            //               select new KQ
            //               {
            //                   A = p.Field<string>("Lot_no"),
            //                   B = m == null ? "2W" : m.Field<string>("Model"),
            //                   C = m == null ? "2W" : m.Field<string>("Part_no"),
            //                   //D= m.Field<string>("Part_no"),
            //                   E = m == null ? 0 : m.Field<Int16>("Case_Ngay"),
            //                   F = m == null ? "2W" : m.Field<string>("Case_Thang"),
            //                   G = p.Field<string>("LOCATION_NO").Substring(0, 2) + "-" + p.Field<string>("LOCATION_NO").Substring(2, 3) + "-" + p.Field<string>("LOCATION_NO").Substring(5, 3),
            //                   H = p.Field<string>("inc_dec_type") == null ? "Trong" : "Trong",
            //                   I = m == null ? -1 : m.Field<Int16>("SL_Case"),
            //                   J = p.Field<DateTime>("NEWEST_STORAGE_DATE").ToString("dd/MM/yyyy")
            //               }).ToList<KQ>();
            var JoinResultinout = (from p in InoutStock.AsEnumerable()
                                   join m in wh_hs.AsEnumerable() on p.Field<string>("Lot_no").Trim() equals m.Field<string>("Ma_Hoa").Trim() into t1
                                   from m in t1.DefaultIfEmpty()
                                   select new KQ
                                   {
                                       A = p.Field<string>("Lot_no"),
                                       B = m == null ? "2W" : m.Field<string>("Model"),
                                       C = m == null ? "2W" : m.Field<string>("Part_no"),
                                       //D= m.Field<string>("Part_no"),
                                       E = m == null ? 0 : m.Field<Int16>("Case_Ngay"),
                                       F = m == null ? "2W" : m.Field<string>("Case_Thang"),
                                       G = p.Field<string>("LOCATION_NO").Substring(0, 2) + "-" + p.Field<string>("LOCATION_NO").Substring(2, 3) + "-" + p.Field<string>("LOCATION_NO").Substring(5, 3),
                                      // H = p.Field<string>("inout_change"),
                                       I = m == null ? -1 : m.Field<Int16>("SL_Case"),
                                       J = p.Field<DateTime>("regist_date").ToString("dd/MM/yyyy")
                                   }).ToList<KQ>();
            List<KQ> totaljoin = JoinResultinout.ToList<KQ>();
                
                                   var kq = totaljoin.GroupBy(x=>x.C )
                                   .Select( g=> new
                                   {

                                       PartName = g.Key,
                                       PLCount = g.Count()

                                   }).ToList();
            int totalPLCount = kq.Sum(g => g.PLCount);
            Series series = new Series("MÃ TRONG KHO", ViewType.Bar);
            //JoinResultinout.ToList().Add(new  {"Empty",145});
            series.DataSource = kq.ToList();
            series.ArgumentDataMember = "PartName";
            series.ValueDataMembers.AddRange(new string[] { "PLCount" });
            // Customize the series labels to show the PLc
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            BarSeriesLabel label = series.Label as BarSeriesLabel;
            if (label != null)
            {
                label.TextPattern = "{V}"; // Display the value PL
            }
            // Add the series to the chart
            chartControl1.Series.Add(series);
            // Add a title to the chart
            ChartTitle chartTitle = new ChartTitle();
            chartTitle.Text = "TRẠNG THÁI LƯU TRỮ KHO TỰ ĐỘNG";
            chartControl1.Titles.Add(chartTitle);
            label1.Text = $"DỮ LIỆU ĐỒNG BỘ LÚC : {DateTime.Now:HH:mm:ss.fff}" ;
            SLUse.Text= $"SỐ VỊ TRÍ SỬ DỤNG : {totalPLCount.ToString()}";
            SLStack.Text = $"SỐ VỊ TRÍ TRỐNG : {(454-totalPLCount).ToString()}";
            chartControl1.RefreshData();
        }
        private static Timer timer;
        private void InitializeTimer()
        {
            timer = new Timer();
            timer.Interval = 10000; // 10 seconds
            timer.Tick += Timer_Tick_Tick;
            timer.Start();
        }
        private void ChartStock_Load(object sender, EventArgs e)
        {
            loadCharStock();
        }

        private void Timer_Tick_Tick(object sender, EventArgs e)
        {
            //if(this.ActiveControl )
            //loadCharStock();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
    public class KQ
    {
        public string A { get; set; }
        public string B { get; set; }
        public string C { get; set; }
        public string D { get; set; }

        public int E { get; set; }
        public string F { get; set; }
        public string G { get; set; }
        public string H { get; set; }
        public int I { get; set; }
        public string J { get; set; }
    }
}
