using AutoWH.Sql;
using System;
using System.Collections.Generic;
using System.Data;

using System.Linq;



namespace AutoWH.View
{
    public partial class frm_DLKho : DevExpress.XtraEditors.XtraUserControl
    {
        public frm_DLKho()
        {
            InitializeComponent();
        }
        private static frm_DLKho _instance;
        Sql.sqlserver provider = new Sql.sqlserver();
        WMSPROVIDER wms =  new WMSPROVIDER();
        public static frm_DLKho intansce
        {
            get
            {
                if (_instance == null)
                    _instance = new frm_DLKho();
                return _instance;
            }
        }

        private void frm_DLKho_Load(object sender, EventArgs e)
        {
          

            DataTable dt = new DataTable();
            dt = wms.WMSExecuteQuery("select * from DNSTOCK");
            DataTable au = new DataTable();
            au = provider.ExecuteQuery(provider.ConnectATWH,"select * from WH_HIS");
            var result = from t1 in dt.AsEnumerable()
                         join t2 in au.AsEnumerable()
                         on t1.Field<string>("Lot_no").Trim() equals t2.Field<string>("Ma_Hoa").Trim()
            select new TTStock
            {
                LotNo = t1.Field<string>("Lot_no"),
                PartNo = t2.Field<string>("Part_no"),
                Status = t1.Field<string>("STORAGE_TYPE") == "1"? "Vao" : "Ra"
            };
            gridControl1.DataSource = result;
        }
    }
    class TTStock
    {
        public string LotNo { get; set; }
        public string PartNo { get; set; }
        public string Status { get; set; }
    }
}
