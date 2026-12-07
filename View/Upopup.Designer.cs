
namespace AutoWH.View
{
    partial class Upopup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.wHHISBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aUTOWH2DataSet = new AutoWH.AUTOWH2DataSet();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colModel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPart_no = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLot_no = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCase_Ngay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMa_Hoa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgay_NHap = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTG_Nhap = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPL_Status = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLocationo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCase_Thang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSL_Case = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgay_Xuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.wH_HISTableAdapter = new AutoWH.AUTOWH2DataSetTableAdapters.WH_HISTableAdapter();
            this.dateEdit1 = new DevExpress.XtraEditors.DateEdit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wHHISBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aUTOWH2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit1.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.wHHISBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(884, 626);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // wHHISBindingSource
            // 
            this.wHHISBindingSource.DataMember = "WH_HIS";
            this.wHHISBindingSource.DataSource = this.aUTOWH2DataSet;
            // 
            // aUTOWH2DataSet
            // 
            this.aUTOWH2DataSet.DataSetName = "AUTOWH2DataSet";
            this.aUTOWH2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colModel,
            this.colPart_no,
            this.colLot_no,
            this.colCase_Ngay,
            this.colMa_Hoa,
            this.colNgay_NHap,
            this.colTG_Nhap,
            this.colPL_Status,
            this.colLocationo,
            this.colCase_Thang,
            this.colSL_Case,
            this.colNgay_Xuat});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView1_PopupMenuShowing);
            // 
            // colModel
            // 
            this.colModel.FieldName = "Model";
            this.colModel.MinWidth = 25;
            this.colModel.Name = "colModel";
            this.colModel.Visible = true;
            this.colModel.VisibleIndex = 0;
            this.colModel.Width = 94;
            // 
            // colPart_no
            // 
            this.colPart_no.FieldName = "Part_no";
            this.colPart_no.MinWidth = 25;
            this.colPart_no.Name = "colPart_no";
            this.colPart_no.Visible = true;
            this.colPart_no.VisibleIndex = 1;
            this.colPart_no.Width = 94;
            // 
            // colLot_no
            // 
            this.colLot_no.FieldName = "Lot_no";
            this.colLot_no.MinWidth = 25;
            this.colLot_no.Name = "colLot_no";
            this.colLot_no.Visible = true;
            this.colLot_no.VisibleIndex = 2;
            this.colLot_no.Width = 94;
            // 
            // colCase_Ngay
            // 
            this.colCase_Ngay.FieldName = "Case_Ngay";
            this.colCase_Ngay.MinWidth = 25;
            this.colCase_Ngay.Name = "colCase_Ngay";
            this.colCase_Ngay.Visible = true;
            this.colCase_Ngay.VisibleIndex = 3;
            this.colCase_Ngay.Width = 94;
            // 
            // colMa_Hoa
            // 
            this.colMa_Hoa.FieldName = "Ma_Hoa";
            this.colMa_Hoa.MinWidth = 25;
            this.colMa_Hoa.Name = "colMa_Hoa";
            this.colMa_Hoa.Visible = true;
            this.colMa_Hoa.VisibleIndex = 4;
            this.colMa_Hoa.Width = 94;
            // 
            // colNgay_NHap
            // 
            this.colNgay_NHap.FieldName = "Ngay_NHap";
            this.colNgay_NHap.MinWidth = 25;
            this.colNgay_NHap.Name = "colNgay_NHap";
            this.colNgay_NHap.Visible = true;
            this.colNgay_NHap.VisibleIndex = 5;
            this.colNgay_NHap.Width = 94;
            // 
            // colTG_Nhap
            // 
            this.colTG_Nhap.FieldName = "TG_Nhap";
            this.colTG_Nhap.MinWidth = 25;
            this.colTG_Nhap.Name = "colTG_Nhap";
            this.colTG_Nhap.Visible = true;
            this.colTG_Nhap.VisibleIndex = 6;
            this.colTG_Nhap.Width = 94;
            // 
            // colPL_Status
            // 
            this.colPL_Status.FieldName = "PL_Status";
            this.colPL_Status.MinWidth = 25;
            this.colPL_Status.Name = "colPL_Status";
            this.colPL_Status.Visible = true;
            this.colPL_Status.VisibleIndex = 7;
            this.colPL_Status.Width = 94;
            // 
            // colLocationo
            // 
            this.colLocationo.FieldName = "Locationo";
            this.colLocationo.MinWidth = 25;
            this.colLocationo.Name = "colLocationo";
            this.colLocationo.Visible = true;
            this.colLocationo.VisibleIndex = 8;
            this.colLocationo.Width = 94;
            // 
            // colCase_Thang
            // 
            this.colCase_Thang.FieldName = "Case_Thang";
            this.colCase_Thang.MinWidth = 25;
            this.colCase_Thang.Name = "colCase_Thang";
            this.colCase_Thang.Visible = true;
            this.colCase_Thang.VisibleIndex = 9;
            this.colCase_Thang.Width = 94;
            // 
            // colSL_Case
            // 
            this.colSL_Case.FieldName = "SL_Case";
            this.colSL_Case.MinWidth = 25;
            this.colSL_Case.Name = "colSL_Case";
            this.colSL_Case.Visible = true;
            this.colSL_Case.VisibleIndex = 10;
            this.colSL_Case.Width = 94;
            // 
            // colNgay_Xuat
            // 
            this.colNgay_Xuat.FieldName = "Ngay_Xuat";
            this.colNgay_Xuat.MinWidth = 25;
            this.colNgay_Xuat.Name = "colNgay_Xuat";
            this.colNgay_Xuat.Visible = true;
            this.colNgay_Xuat.VisibleIndex = 11;
            this.colNgay_Xuat.Width = 94;
            // 
            // wH_HISTableAdapter
            // 
            this.wH_HISTableAdapter.ClearBeforeFill = true;
            // 
            // dateEdit1
            // 
            this.dateEdit1.EditValue = null;
            this.dateEdit1.Location = new System.Drawing.Point(436, 188);
            this.dateEdit1.Name = "dateEdit1";
            this.dateEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEdit1.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEdit1.Size = new System.Drawing.Size(174, 22);
            this.dateEdit1.TabIndex = 1;
            // 
            // Upopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 626);
            this.Controls.Add(this.dateEdit1);
            this.Controls.Add(this.gridControl1);
            this.Name = "Upopup";
            this.Text = "Upopup";
            this.Load += new System.EventHandler(this.Upopup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wHHISBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aUTOWH2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit1.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit1.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private AUTOWH2DataSet aUTOWH2DataSet;
        private System.Windows.Forms.BindingSource wHHISBindingSource;
        private AUTOWH2DataSetTableAdapters.WH_HISTableAdapter wH_HISTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colModel;
        private DevExpress.XtraGrid.Columns.GridColumn colPart_no;
        private DevExpress.XtraGrid.Columns.GridColumn colLot_no;
        private DevExpress.XtraGrid.Columns.GridColumn colCase_Ngay;
        private DevExpress.XtraGrid.Columns.GridColumn colMa_Hoa;
        private DevExpress.XtraGrid.Columns.GridColumn colNgay_NHap;
        private DevExpress.XtraGrid.Columns.GridColumn colTG_Nhap;
        private DevExpress.XtraGrid.Columns.GridColumn colPL_Status;
        private DevExpress.XtraGrid.Columns.GridColumn colLocationo;
        private DevExpress.XtraGrid.Columns.GridColumn colCase_Thang;
        private DevExpress.XtraGrid.Columns.GridColumn colSL_Case;
        private DevExpress.XtraGrid.Columns.GridColumn colNgay_Xuat;
        private DevExpress.XtraEditors.DateEdit dateEdit1;
    }
}