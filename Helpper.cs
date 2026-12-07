using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace AutoWH
{
    public  class AutoWHHelpper
    {
        #region Excell
        public static string exportSuccessText = "Export data successfully";
        public static string openFileText = "Do you want open the file?";
        public static string filePathText = "File path";
        public static string exportDataText = "Export Data";
        private static string privateKeyz = "";
        public DataTable readFileExcell(string filePath, string sheetName)
        {
            DataTable tblData = new DataTable();
            try
            {
                OleDbConnection oledbConn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + ";Extended Properties=Excel 12.0");
                oledbConn.Open();
                OleDbCommand olecmd = new OleDbCommand("select * from [" + sheetName + "$]", oledbConn);
                OleDbDataAdapter oleda = new OleDbDataAdapter(olecmd);
                DataSet dsUpload = new DataSet();
                oleda.Fill(dsUpload);
                tblData = dsUpload.Tables[0];

                dsUpload.Dispose();
                oleda.Dispose();
                olecmd.Dispose();
                oledbConn.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Read File Excell Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return tblData;
        }
        public void ExportData(GridControl gridctrl, string fileNames)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx";
                // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;
                    gridctrl.ExportToXlsx(filePath);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ExportKeepFormat(GridControl gridctrl, string fileNames)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx";
                // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;

                    PrintingSystemBase printingSystem = new PrintingSystemBase();
                    CompositeLinkBase compositeLink = new CompositeLinkBase();
                    compositeLink.PrintingSystemBase = printingSystem;
                    PrintableComponentLinkBase link1 = new PrintableComponentLinkBase();
                    link1.Component = gridctrl;
                    link1.PaperName = "ABC";
                    compositeLink.Links.Add(link1);
                    XlsxExportOptions options = new XlsxExportOptions();
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage;
                    compositeLink.CreatePageForEachLink();
                    compositeLink.ExportToXlsx(filePath, options);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void multiExport(string fileNames, GridControl gridctrl1, GridControl gridctrl2, GridControl gridctrl3 = null, GridControl gridctrl4 = null, GridControl gridctrl5 = null)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx"; // +DateTime.Now.ToString("yyyyMMddHHmmsss")
                                                       // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;
                    PrintingSystemBase printingSystem = new PrintingSystemBase();
                    CompositeLinkBase compositeLink = new CompositeLinkBase();
                    compositeLink.PrintingSystemBase = printingSystem;
                    PrintableComponentLinkBase link1 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link2 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link3 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link4 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link5 = new PrintableComponentLinkBase();


                    link1.Component = gridctrl1;
                    compositeLink.Links.Add(link1);

                    link2.Component = gridctrl2;
                    compositeLink.Links.Add(link2);

                    if (gridctrl3 != null)
                    {
                        link3.Component = gridctrl3;
                        compositeLink.Links.Add(link3);
                    }
                    if (gridctrl4 != null)
                    {
                        link4.Component = gridctrl4;
                        compositeLink.Links.Add(link4);
                    }
                    if (gridctrl5 != null)
                    {
                        link5.Component = gridctrl5;
                        compositeLink.Links.Add(link5);
                    }


                    XlsxExportOptions options = new XlsxExportOptions();
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage;
                    compositeLink.CreatePageForEachLink();
                    compositeLink.ExportToXlsx(filePath, options);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void multiExport10(string fileNames, GridControl gridctrl1, GridControl gridctrl2, GridControl gridctrl3 = null, GridControl gridctrl4 = null, GridControl gridctrl5 = null,
            GridControl gridctrl6 = null, GridControl gridctrl7 = null, GridControl gridctrl8 = null, GridControl gridctrl9 = null, GridControl gridctrl10 = null)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx"; // +DateTime.Now.ToString("yyyyMMddHHmmsss")
                                                       // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;
                    PrintingSystemBase printingSystem = new PrintingSystemBase();
                    CompositeLinkBase compositeLink = new CompositeLinkBase();
                    compositeLink.PrintingSystemBase = printingSystem;
                    PrintableComponentLinkBase link1 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link2 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link3 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link4 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link5 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link6 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link7 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link8 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link9 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link10 = new PrintableComponentLinkBase();

                    link1.Component = gridctrl1;
                    compositeLink.Links.Add(link1);

                    link2.Component = gridctrl2;
                    compositeLink.Links.Add(link2);

                    if (gridctrl3 != null)
                    {
                        link3.Component = gridctrl3;
                        compositeLink.Links.Add(link3);
                    }
                    if (gridctrl4 != null)
                    {
                        link4.Component = gridctrl4;
                        compositeLink.Links.Add(link4);
                    }
                    if (gridctrl5 != null)
                    {
                        link5.Component = gridctrl5;
                        compositeLink.Links.Add(link5);
                    }
                    if (gridctrl6 != null)
                    {
                        link6.Component = gridctrl6;
                        compositeLink.Links.Add(link6);
                    }
                    if (gridctrl7 != null)
                    {
                        link7.Component = gridctrl7;
                        compositeLink.Links.Add(link7);
                    }
                    if (gridctrl8 != null)
                    {
                        link8.Component = gridctrl8;
                        compositeLink.Links.Add(link8);
                    }
                    if (gridctrl9 != null)
                    {
                        link9.Component = gridctrl9;
                        compositeLink.Links.Add(link9);
                    }
                    if (gridctrl10 != null)
                    {
                        link10.Component = gridctrl10;
                        compositeLink.Links.Add(link10);
                    }


                    XlsxExportOptions options = new XlsxExportOptions();
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage;

                    compositeLink.CreatePageForEachLink();
                    compositeLink.ExportToXlsx(filePath, options);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void multiChartExport(string fileNames, ChartControl chartCtrl1, GridControl gridCtrl1)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx"; // +DateTime.Now.ToString("yyyyMMddHHmmsss")
                                                       // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;
                    PrintingSystemBase printingSystem = new PrintingSystemBase();
                    CompositeLinkBase compositeLink = new CompositeLinkBase();
                    compositeLink.PrintingSystemBase = printingSystem;
                    PrintableComponentLinkBase link1 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link2 = new PrintableComponentLinkBase();
                    link1.Component = chartCtrl1;
                    compositeLink.Links.Add(link1);
                    link2.Component = gridCtrl1;
                    compositeLink.Links.Add(link2);
                    XlsxExportOptions options = new XlsxExportOptions();
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage;
                    compositeLink.CreatePageForEachLink();
                    compositeLink.ExportToXlsx(filePath, options);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void multiChartExport2(string fileNames, ChartControl chartCtrl1, GridControl gridCtrl1, GridControl gridCtrl2, GridControl gridCtrl3)
        {
            try
            {
                string filePath = "";
                // tạo SaveFileDialog để lưu file excel
                SaveFileDialog dialog = new SaveFileDialog();
                // chỉ lọc ra các file có định dạng Excel
                dialog.Filter = "Excel | *.xlsx | Excel 2003 | *.xls";
                dialog.Title = exportDataText;
                dialog.FileName = fileNames + ".xlsx"; // +DateTime.Now.ToString("yyyyMMddHHmmsss")
                                                       // Nếu mở file và chọn nơi lưu file thành công sẽ lưu đường dẫn lại dùng
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = dialog.FileName;
                    PrintingSystemBase printingSystem = new PrintingSystemBase();
                    CompositeLinkBase compositeLink = new CompositeLinkBase();
                    compositeLink.PrintingSystemBase = printingSystem;
                    PrintableComponentLinkBase link1 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link2 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link3 = new PrintableComponentLinkBase();
                    PrintableComponentLinkBase link4 = new PrintableComponentLinkBase();

                    link1.Component = chartCtrl1;
                    compositeLink.Links.Add(link1);
                    link2.Component = gridCtrl1;
                    compositeLink.Links.Add(link2);
                    link3.Component = gridCtrl2;
                    compositeLink.Links.Add(link3);
                    link4.Component = gridCtrl3;
                    compositeLink.Links.Add(link4);

                    XlsxExportOptions options = new XlsxExportOptions();
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage;
                    compositeLink.CreatePageForEachLink();
                    compositeLink.ExportToXlsx(filePath, options);
                    setApplicationAlert("Export", exportSuccessText, filePathText + ": " + filePath);
                    DialogResult dlr = XtraMessageBox.Show(openFileText, exportSuccessText + "!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlr == DialogResult.Yes)
                    {
                        Process.Start(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
        #region Function system 
        public void setApplicationAlert(string strMode, string strCaption, string strText)
        {
            try
            {
                MainApp.strNotifyMode = strMode;
                MainApp.strNotifyCaption = strCaption;
                MainApp.strNotifyText = strText;
                runMethodFromOpenForm("showAppAlert", "frmMainMenu");
            }
            catch { }
        }
        public void runMethodFromOpenForm(string methodName, string formName = null)
        {
            try
            {
                if (formName == null)
                {
                    foreach (Form frm in Application.OpenForms)
                    {
                        MethodInfo method = frm.GetType().GetMethod(methodName);
                        if (method != null)
                            method.Invoke(frm, null);
                    }
                }
                else
                {
                    foreach (Form frm in Application.OpenForms)
                    {
                        if (frm.Name == formName)
                        {
                            MethodInfo method = frm.GetType().GetMethod(methodName);
                            if (method != null)
                                method.Invoke(frm, null);
                            frm.BringToFront();
                            frm.Activate();
                        }
                    }

                }
            }
            catch { }
        }
        #endregion
    }
}
