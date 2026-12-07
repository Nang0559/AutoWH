using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Text;

namespace AutoWH.LayoutPrint
{
    public partial class TKKHO : DevExpress.XtraReports.UI.XtraReport
    {
        public TKKHO()
        {
            InitializeComponent();
            this.DataSourceDemanded += TKKHO_DataSourceDemanded;
        }

       
private void TKKHO_DesignerLoaded(object sender, DevExpress.XtraReports.UserDesigner.DesignerLoadedEventArgs e)
        {
            
        }

        private void TKKHO_ParametersRequestSubmit(object sender, DevExpress.XtraReports.Parameters.ParametersRequestEventArgs e)
        {
            //if (String.Equals(e.ParametersInformation[0].Parameter.Value.ToString(), string.Empty))
            //{
              //  e.ParametersInformation[0].Parameter.Value = DBNull.Value;
            //}
        }

        private void TKKHO_DataSourceDemanded(object sender, EventArgs e)
        {
            //CustomSqlQuery query = this.sqlDataSource1.Queries["0"] as CustomSqlQuery;

            CustomSqlQuery query1= this.sqlDataSource1.Queries[0] as CustomSqlQuery;
            if (query1.Sql.Contains("where"))
                return;

            if (PN.Value == "ALL")
            {
                //"return;
                StringBuilder builder = new StringBuilder();
                //builder.Append('(');
                ////for (int i = 0; i < count; i++)
                ////{
                ////    //builder.Append('\''); // Uncomment this line when parsing a string parameter value.
                ////    builder.Append((this.PN.Value as IList)[i]);
                ////    //builder.Append('\''); // Uncomment this line when parsing a string parameter value.
                ////    if (i != count - 1)
                ////        builder.Append(',');
                ////}

                //builder.Append(')');
                query1.Sql += " where Part_no like '%%'";
                sqlDataSource1.RebuildResultSchema();
               
            }
        }
    }
}
