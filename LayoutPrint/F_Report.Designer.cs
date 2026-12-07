
namespace AutoWH.LayoutPrint
{
    partial class F_Report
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_Report));
            AutoWH.LayoutPrint.PeriodsSet periodsSet1 = new AutoWH.LayoutPrint.PeriodsSet();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.sidePanel1 = new DevExpress.XtraEditors.SidePanel();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.ded_nsx = new AutoWH.LayoutPrint.DatePeriodEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.led_partno = new DevExpress.XtraEditors.LookUpEdit();
            this.led_models = new DevExpress.XtraEditors.LookUpEdit();
            this.led_tt = new DevExpress.XtraEditors.LookUpEdit();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdViewPrint = new DevExpress.XtraEditors.SimpleButton();
            this.gct_Kho = new DevExpress.XtraGrid.GridControl();
            this.gv_kho = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.bandedGridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bandedGridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.sidePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ded_nsx.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ded_nsx.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_partno.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_models.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_tt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gct_Kho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_kho)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.sidePanel1);
            this.panelControl1.Controls.Add(this.cmdViewPrint);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1253, 144);
            this.panelControl1.TabIndex = 0;
            // 
            // sidePanel1
            // 
            this.sidePanel1.Controls.Add(this.simpleButton2);
            this.sidePanel1.Controls.Add(this.ded_nsx);
            this.sidePanel1.Controls.Add(this.simpleButton1);
            this.sidePanel1.Controls.Add(this.led_partno);
            this.sidePanel1.Controls.Add(this.led_models);
            this.sidePanel1.Controls.Add(this.led_tt);
            this.sidePanel1.Controls.Add(this.label5);
            this.sidePanel1.Controls.Add(this.label4);
            this.sidePanel1.Controls.Add(this.label3);
            this.sidePanel1.Controls.Add(this.label2);
            this.sidePanel1.Controls.Add(this.label6);
            this.sidePanel1.Controls.Add(this.label1);
            this.sidePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sidePanel1.Location = new System.Drawing.Point(2, 2);
            this.sidePanel1.Name = "sidePanel1";
            this.sidePanel1.Size = new System.Drawing.Size(1055, 140);
            this.sidePanel1.TabIndex = 1;
            this.sidePanel1.Text = "sidePanel1";
            // 
            // simpleButton2
            // 
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(1, 1);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(23, 22);
            this.simpleButton2.TabIndex = 5;
            this.simpleButton2.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // ded_nsx
            // 
            this.ded_nsx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ded_nsx.EditValue = periodsSet1;
            this.ded_nsx.Location = new System.Drawing.Point(546, 29);
            this.ded_nsx.Name = "ded_nsx";
            this.ded_nsx.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ded_nsx.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ded_nsx.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";
            this.ded_nsx.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.ded_nsx.Properties.ShowOk = DevExpress.Utils.DefaultBoolean.True;
            this.ded_nsx.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.ded_nsx.Size = new System.Drawing.Size(285, 22);
            this.ded_nsx.TabIndex = 4;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseBackColor = true;
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Dock = System.Windows.Forms.DockStyle.Right;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(861, 0);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(194, 140);
            this.simpleButton1.TabIndex = 0;
            this.simpleButton1.Text = "Lọc";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // led_partno
            // 
            this.led_partno.Location = new System.Drawing.Point(97, 74);
            this.led_partno.Name = "led_partno";
            this.led_partno.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.led_partno.Size = new System.Drawing.Size(220, 22);
            this.led_partno.TabIndex = 2;
            this.led_partno.EditValueChanged += new System.EventHandler(this.led_partno_EditValueChanged);
            // 
            // led_models
            // 
            this.led_models.Location = new System.Drawing.Point(97, 35);
            this.led_models.Name = "led_models";
            this.led_models.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.led_models.Size = new System.Drawing.Size(220, 22);
            this.led_models.TabIndex = 2;
            this.led_models.EditValueChanged += new System.EventHandler(this.led_models_EditValueChanged);
            // 
            // led_tt
            // 
            this.led_tt.Location = new System.Drawing.Point(546, 74);
            this.led_tt.Name = "led_tt";
            this.led_tt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.led_tt.Size = new System.Drawing.Size(220, 22);
            this.led_tt.TabIndex = 2;
            this.led_tt.EditValueChanged += new System.EventHandler(this.led_tt_EditValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(438, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Ngày Sản Xuất :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(438, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Trạng Thái :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(26, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Part No :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Models:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(277, 116);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(257, 19);
            this.label6.TabIndex = 0;
            this.label6.Text = "(không chọn sẽ lấy toàn bộ dữ liệu)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(347, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Điều Kiện Lọc";
            // 
            // cmdViewPrint
            // 
            this.cmdViewPrint.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmdViewPrint.Location = new System.Drawing.Point(1057, 2);
            this.cmdViewPrint.Name = "cmdViewPrint";
            this.cmdViewPrint.Size = new System.Drawing.Size(194, 140);
            this.cmdViewPrint.TabIndex = 0;
            this.cmdViewPrint.Text = "View&Print";
            this.cmdViewPrint.Click += new System.EventHandler(this.cmdViewPrint_Click);
            // 
            // gct_Kho
            // 
            this.gct_Kho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gct_Kho.Location = new System.Drawing.Point(0, 144);
            this.gct_Kho.MainView = this.gv_kho;
            this.gct_Kho.Name = "gct_Kho";
            this.gct_Kho.Size = new System.Drawing.Size(1253, 435);
            this.gct_Kho.TabIndex = 1;
            this.gct_Kho.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv_kho});
            // 
            // gv_kho
            // 
            this.gv_kho.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.bandedGridColumn1,
            this.bandedGridColumn2,
            this.bandedGridColumn3,
            this.bandedGridColumn4,
            this.bandedGridColumn5,
            this.bandedGridColumn6,
            this.bandedGridColumn7,
            this.bandedGridColumn8});
            this.gv_kho.GridControl = this.gct_Kho;
            this.gv_kho.GroupCount = 4;
            this.gv_kho.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SL_Case", null, "")});
            this.gv_kho.Name = "gv_kho";
            this.gv_kho.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.bandedGridColumn1, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.bandedGridColumn2, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.bandedGridColumn4, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.bandedGridColumn8, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // bandedGridColumn1
            // 
            this.bandedGridColumn1.AppearanceHeader.BorderColor = System.Drawing.Color.Red;
            this.bandedGridColumn1.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bandedGridColumn1.AppearanceHeader.Options.UseBorderColor = true;
            this.bandedGridColumn1.AppearanceHeader.Options.UseFont = true;
            this.bandedGridColumn1.Caption = "Model";
            this.bandedGridColumn1.FieldName = "Model";
            this.bandedGridColumn1.MinWidth = 25;
            this.bandedGridColumn1.Name = "bandedGridColumn1";
            this.bandedGridColumn1.Visible = true;
            this.bandedGridColumn1.VisibleIndex = 0;
            this.bandedGridColumn1.Width = 94;
            // 
            // bandedGridColumn2
            // 
            this.bandedGridColumn2.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.bandedGridColumn2.AppearanceCell.Options.UseBackColor = true;
            this.bandedGridColumn2.AppearanceHeader.BorderColor = System.Drawing.Color.Yellow;
            this.bandedGridColumn2.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bandedGridColumn2.AppearanceHeader.Options.UseBorderColor = true;
            this.bandedGridColumn2.AppearanceHeader.Options.UseFont = true;
            this.bandedGridColumn2.Caption = "Part No";
            this.bandedGridColumn2.FieldName = "Part_no";
            this.bandedGridColumn2.MinWidth = 25;
            this.bandedGridColumn2.Name = "bandedGridColumn2";
            this.bandedGridColumn2.Visible = true;
            this.bandedGridColumn2.VisibleIndex = 0;
            this.bandedGridColumn2.Width = 94;
            // 
            // bandedGridColumn3
            // 
            this.bandedGridColumn3.Caption = "LotNo";
            this.bandedGridColumn3.FieldName = "Lot_no";
            this.bandedGridColumn3.MinWidth = 25;
            this.bandedGridColumn3.Name = "bandedGridColumn3";
            this.bandedGridColumn3.Visible = true;
            this.bandedGridColumn3.VisibleIndex = 0;
            this.bandedGridColumn3.Width = 100;
            // 
            // bandedGridColumn4
            // 
            this.bandedGridColumn4.Caption = "Ngày Nhập";
            this.bandedGridColumn4.FieldName = "Ngay_NHap";
            this.bandedGridColumn4.MinWidth = 25;
            this.bandedGridColumn4.Name = "bandedGridColumn4";
            this.bandedGridColumn4.Visible = true;
            this.bandedGridColumn4.VisibleIndex = 1;
            this.bandedGridColumn4.Width = 94;
            // 
            // bandedGridColumn5
            // 
            this.bandedGridColumn5.Caption = "Case Ngày";
            this.bandedGridColumn5.FieldName = "Case_Ngay";
            this.bandedGridColumn5.MinWidth = 25;
            this.bandedGridColumn5.Name = "bandedGridColumn5";
            this.bandedGridColumn5.Visible = true;
            this.bandedGridColumn5.VisibleIndex = 1;
            this.bandedGridColumn5.Width = 94;
            // 
            // bandedGridColumn6
            // 
            this.bandedGridColumn6.Caption = "Case Tháng";
            this.bandedGridColumn6.FieldName = "Case_Thang";
            this.bandedGridColumn6.MinWidth = 25;
            this.bandedGridColumn6.Name = "bandedGridColumn6";
            this.bandedGridColumn6.Visible = true;
            this.bandedGridColumn6.VisibleIndex = 2;
            this.bandedGridColumn6.Width = 94;
            // 
            // bandedGridColumn7
            // 
            this.bandedGridColumn7.Caption = "Số Lượng Case";
            this.bandedGridColumn7.FieldName = "SL_Case";
            this.bandedGridColumn7.MinWidth = 25;
            this.bandedGridColumn7.Name = "bandedGridColumn7";
            this.bandedGridColumn7.Visible = true;
            this.bandedGridColumn7.VisibleIndex = 3;
            this.bandedGridColumn7.Width = 94;
            // 
            // bandedGridColumn8
            // 
            this.bandedGridColumn8.Caption = "Trạng Thái";
            this.bandedGridColumn8.FieldName = "PL_Status";
            this.bandedGridColumn8.MinWidth = 25;
            this.bandedGridColumn8.Name = "bandedGridColumn8";
            this.bandedGridColumn8.Visible = true;
            this.bandedGridColumn8.VisibleIndex = 4;
            this.bandedGridColumn8.Width = 94;
            // 
            // F_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gct_Kho);
            this.Controls.Add(this.panelControl1);
            this.Name = "F_Report";
            this.Size = new System.Drawing.Size(1253, 579);
            this.Load += new System.EventHandler(this.Report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.sidePanel1.ResumeLayout(false);
            this.sidePanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ded_nsx.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ded_nsx.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_partno.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_models.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.led_tt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gct_Kho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_kho)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gct_Kho;
        private DevExpress.XtraGrid.Views.Grid.GridView gv_kho;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn bandedGridColumn8;
        private DevExpress.XtraEditors.SimpleButton cmdViewPrint;
        private DevExpress.XtraEditors.SidePanel sidePanel1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.LookUpEdit led_partno;
        private DevExpress.XtraEditors.LookUpEdit led_models;
        private DevExpress.XtraEditors.LookUpEdit led_tt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private DatePeriodEdit ded_nsx;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
    }
}
