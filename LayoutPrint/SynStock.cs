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
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;
using pls = AutoWH.DataStatus.PLStatus;

namespace AutoWH.LayoutPrint
{
    public partial class SynStock : DevExpress.XtraEditors.XtraUserControl
    {
        public SynStock()
        {
            InitializeComponent();
        }
        private static SynStock _instance;
        public static SynStock intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new SynStock();
                return _instance;
            }
        }
        Sql.WMSPROVIDER WMS = new Sql.WMSPROVIDER();
        Sql.sqlserver SQLAutoPrint = new Sql.sqlserver();
        private object dtResult;
        public DataTable loadWMS()
        {
            DataTable wh_hs = new DataTable();
            DataTable InoutStock = new DataTable();
            string sql = "";
            sql = "select * from WH_HIS order by Ngay_NHap desc";
            wh_hs = SQLAutoPrint.ExecuteQuery(SQLAutoPrint.ConnectATWH, sql);
            //sql = "select A.Lot_No,A.inout_change,B.LOCATION_NO,B.NEWEST_STORAGE_DATE from (" +
            //        "select * from (WITH inoutstock AS ( " +
            //        " SELECT " +
            //        "Lot_no, " +
            //        "vr, " +
            //        "ROW_NUMBER() OVER (PARTITION BY Lot_no ORDER BY  Lot_no) AS row_number " +
            //        "FROM " +
            //        "(select Lot_no,count(Lot_no) as VR from DNSTOCKHISTORY  group by Lot_no,inc_dec_type order by Lot_no,inc_dec_type)) " +
            //        "SELECT " +
            //        "op1.lot_no, " +
            //        "op1.vr, " +
            //        "op2.vr AS previous_vr, " +
            //        "case when (op1.vr - op2.vr) <0 then 'Trong' else 'Ngoai' end AS inout_change " +
            //         " FROM " +
            //        " inoutstock op1 " +
            //        "JOIN " +
            //        "inoutstock op2 " +
            //        "ON " +
            //        "op1.lot_no = op2.lot_no " +
            //        "AND op1.row_number = op2.row_number + 1) where inout_change ='Trong' ) A" +

            //       " left outer join " +

            //        "(WITH RankedRecords AS ( " +
            //            "SELECT LOT_NO, LOCATION_NO, NEWEST_STORAGE_DATE, " +
            //                  " ROW_NUMBER() OVER (PARTITION BY Lot_No ORDER BY dnstockhistory.regist_date DESC) AS rn " +
            //           " FROM dnstockhistory) " +
            //        "SELECT * " +
            //        " FROM RankedRecords " +
            //        "WHERE rn = 1)B " +
            //        " on A.Lot_No = B.Lot_No";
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

            //InoutStock = WMS.WMSExecuteQuery(sql);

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
                                      // H = p.Field<string>("inout_change"),
                                       I = m == null ? -1 : m.Field<Int16>("SL_Case"),
                                       J = p.Field<DateTime>("regist_date").ToString("dd/MM/yyyy")
                                   }).ToList();
            
            InoutStock = WMS.WMSExecuteQuery(sql);
            gctWMS.DataSource = InoutStock;
            return InoutStock;

        }
        public DataTable LoadAutoWH()
        {
            DataTable Loat = new DataTable();
            string sql =
            "select Model, Part_no, Lot_no, Case_Ngay, Ma_Hoa, Ngay_NHap, TG_Nhap, PL_Status, Locationo, Case_Thang, SL_Case, Ngay_Xuat from wh_his WHERE  PL_STATUS = 'TRONG KHO' OR PL_STATUS = 'IN CHUA DAN'";
            Loat = SQLAutoPrint.ExecuteQuery(SQLAutoPrint.ConnectATWH,sql);
            gctAutoWH.DataSource = Loat;
            return Loat;
        }

        private void SynStock_Load(object sender, EventArgs e)
        {
            
            DataTable wms= new DataTable();
            DataTable autoWH = new DataTable();
            splashScreenManager1.ShowWaitForm();
            wms = loadWMS();
            autoWH = LoadAutoWH();
            splashScreenManager1.CloseWaitForm();
        }
        public void UpdateStock()
        {
            splashScreenManager1.ShowWaitForm();
            List<string> LotNo = new List<string>();
            var _lotno = (from a in loadWMS().AsEnumerable()
                         select new
                         {
                           A=  a.Field<string>("Lot_No"),
                             B = a.Field<string>("Location_no")
                         }).ToList();
            LotNo= _lotno.Select(t=>t.A).ToList();
            string excludeListString = string.Join("','", LotNo);
            string sql = $"Update WH_HIS set PL_STATUS = 'DA XUAT' where  PL_STATUS != 'DA XUAT' and Rtrim(Ma_Hoa) not in ('{excludeListString}' )";
             int kq = SQLAutoPrint.ExecuteNonQuery(SQLAutoPrint.ConnectATWH, sql);
            //XtraMessageBox.Show($"Updated recods is : {kq}", "Information");
            foreach(var it in _lotno)
            {
                sql = $"Update WH_HIS set PL_STATUS = 'TRONG KHO' , Locationo = '{it.B.Substring(0, 2) + "-" + it.B.Substring(2, 3) + "-" + it.B.Substring(5, 3)}'  where  Rtrim(Ma_Hoa)  = '{it.A}'";
                kq = kq+ SQLAutoPrint.ExecuteNonQuery(SQLAutoPrint.ConnectATWH, sql);
            }    
             //sql = $"Update WH_HIS set PL_STATUS = 'TRONG KHO' and Locationo =  where  Rtrim(Ma_Hoa)  in ('{excludeListString}')";
             //kq = SQLAutoPrint.ExecuteNonQuery(SQLAutoPrint.ConnectATWH, sql);
            
            DataTable td =  LoadAutoWH();
            gctAutoWH.Refresh();
            splashScreenManager1.CloseWaitForm();
            XtraMessageBox.Show($"Updated recods is : {kq}", "Information");
          
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            UpdateStock();
        }
    }
}
