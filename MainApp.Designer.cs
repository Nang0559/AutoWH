
namespace AutoWH
{
    partial class MainApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainApp));
            this.div_container = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.accordionControl1 = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.accordionControlElement1 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdtkkhoandhis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdTemStatus = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.accordionControlSeparator2 = new DevExpress.XtraBars.Navigation.AccordionControlSeparator();
            this.accordionControlSeparator1 = new DevExpress.XtraBars.Navigation.AccordionControlSeparator();
            this.accordionControlElement4 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdPrintMaker = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdPrintHis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.accordionControlElement7 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdStockChange = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdChangeQtySetting = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdSynPrit_WMS = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdRegisterMaterial = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.cmdRegisterMaster = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::AutoWH.View.WaitForm1), true, true);
            this.toastNotificationsManager1 = new DevExpress.XtraBars.ToastNotifications.ToastNotificationsManager(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.alertControl1 = new DevExpress.XtraBars.Alerter.AlertControl(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toastNotificationsManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // div_container
            // 
            this.div_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.div_container.Location = new System.Drawing.Point(635, 39);
            this.div_container.Margin = new System.Windows.Forms.Padding(5);
            this.div_container.Name = "div_container";
            this.div_container.Size = new System.Drawing.Size(648, 743);
            this.div_container.TabIndex = 0;
            // 
            // accordionControl1
            // 
            this.accordionControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.accordionControl1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.accordionControlElement1,
            this.accordionControlElement4,
            this.accordionControlElement7});
            this.accordionControl1.Location = new System.Drawing.Point(0, 39);
            this.accordionControl1.Margin = new System.Windows.Forms.Padding(5);
            this.accordionControl1.Name = "accordionControl1";
            this.accordionControl1.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.accordionControl1.Size = new System.Drawing.Size(635, 743);
            this.accordionControl1.TabIndex = 1;
            this.accordionControl1.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            // 
            // accordionControlElement1
            // 
            this.accordionControlElement1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.cmdtkkhoandhis,
            this.cmdTemStatus,
            this.accordionControlSeparator2,
            this.accordionControlSeparator1});
            this.accordionControlElement1.Expanded = true;
            this.accordionControlElement1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("accordionControlElement1.ImageOptions.Image")));
            this.accordionControlElement1.Name = "accordionControlElement1";
            this.accordionControlElement1.Text = "Dữ Liệu Kho";
            this.accordionControlElement1.Click += new System.EventHandler(this.accordionControlElement1_Click);
            // 
            // cmdtkkhoandhis
            // 
            this.cmdtkkhoandhis.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("cmdtkkhoandhis.ImageOptions.Image")));
            this.cmdtkkhoandhis.Name = "cmdtkkhoandhis";
            this.cmdtkkhoandhis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdtkkhoandhis.Text = "Thống Kê Kho";
            this.cmdtkkhoandhis.Click += new System.EventHandler(this.cmdtkkhoandhis_Click);
            // 
            // cmdTemStatus
            // 
            this.cmdTemStatus.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("cmdTemStatus.ImageOptions.Image")));
            this.cmdTemStatus.Name = "cmdTemStatus";
            this.cmdTemStatus.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdTemStatus.Text = "Trạng Thái Tem Đã In";
            // 
            // accordionControlSeparator2
            // 
            this.accordionControlSeparator2.Name = "accordionControlSeparator2";
            // 
            // accordionControlSeparator1
            // 
            this.accordionControlSeparator1.Name = "accordionControlSeparator1";
            // 
            // accordionControlElement4
            // 
            this.accordionControlElement4.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.cmdPrintMaker,
            this.cmdRegisterMaster,
            this.cmdRegisterMaterial,
            this.cmdPrintHis});
            this.accordionControlElement4.Expanded = true;
            this.accordionControlElement4.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("accordionControlElement4.ImageOptions.Image")));
            this.accordionControlElement4.Name = "accordionControlElement4";
            this.accordionControlElement4.Text = "Mã Hóa";
            // 
            // cmdPrintMaker
            // 
            this.cmdPrintMaker.Name = "cmdPrintMaker";
            this.cmdPrintMaker.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdPrintMaker.Text = "Mã Hóa Và In Tem";
            this.cmdPrintMaker.Click += new System.EventHandler(this.cmdPrintMaker_Click);
            // 
            // cmdRegisterMaster
            // 
            this.cmdRegisterMaster.Name = "cmdRegisterMaster";
            this.cmdRegisterMaster.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdRegisterMaster.Text = "Đăng ký Model / Sản phẩm";
            this.cmdRegisterMaster.Click += new System.EventHandler(this.cmdRegisterMaster_Click);
            // 
            // cmdRegisterMaterial
            // 
            this.cmdRegisterMaterial.Name = "cmdRegisterMaterial";
            this.cmdRegisterMaterial.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdRegisterMaterial.Text = "Đăng ký vật tư";
            this.cmdRegisterMaterial.Click += new System.EventHandler(this.cmdRegisterMaterial_Click);
            // 
            // cmdPrintHis
            // 
            this.cmdPrintHis.Name = "cmdPrintHis";
            this.cmdPrintHis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdPrintHis.Text = "Lich sử InTem";
            this.cmdPrintHis.Click += new System.EventHandler(this.cmdPrintHis_Click);
            // 
            // accordionControlElement7
            // 
            this.accordionControlElement7.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.cmdStockChange,
            this.cmdChangeQtySetting,
            this.cmdSynPrit_WMS});
            this.accordionControlElement7.Expanded = true;
            this.accordionControlElement7.HeaderTemplate.AddRange(new DevExpress.XtraBars.Navigation.HeaderElementInfo[] {
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Image),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.HeaderControl),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.ContextButtons),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Text, DevExpress.XtraBars.Navigation.HeaderElementAlignment.Right)});
            this.accordionControlElement7.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("accordionControlElement7.ImageOptions.Image")));
            this.accordionControlElement7.Name = "accordionControlElement7";
            this.accordionControlElement7.Text = "Hệ Thống";
            // 
            // cmdStockChange
            // 
            this.cmdStockChange.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("cmdStockChange.ImageOptions.Image")));
            this.cmdStockChange.Name = "cmdStockChange";
            this.cmdStockChange.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdStockChange.Text = "Chuyển Kho";
            this.cmdStockChange.Click += new System.EventHandler(this.accordionControlElement9_Click);
            // 
            // cmdChangeQtySetting
            // 
            this.cmdChangeQtySetting.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("cmdChangeQtySetting.ImageOptions.Image")));
            this.cmdChangeQtySetting.Name = "cmdChangeQtySetting";
            this.cmdChangeQtySetting.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdChangeQtySetting.Text = "Thay Đổi Quy Cách Đóng Gói";
            this.cmdChangeQtySetting.Click += new System.EventHandler(this.cmdChangeQtySetting_Click);
            // 
            // cmdSynPrit_WMS
            // 
            this.cmdSynPrit_WMS.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("cmdSynPrit_WMS.ImageOptions.Image")));
            this.cmdSynPrit_WMS.Name = "cmdSynPrit_WMS";
            this.cmdSynPrit_WMS.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.cmdSynPrit_WMS.Text = "Đồng bộ trạng thái kho";
            this.cmdSynPrit_WMS.Click += new System.EventHandler(this.AcSyncStock_Click);
            // 
            // fluentDesignFormControl1
            // 
            this.fluentDesignFormControl1.FluentDesignForm = this;
            this.fluentDesignFormControl1.Location = new System.Drawing.Point(0, 0);
            this.fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            this.fluentDesignFormControl1.Size = new System.Drawing.Size(1283, 39);
            this.fluentDesignFormControl1.TabIndex = 2;
            this.fluentDesignFormControl1.TabStop = false;
            // 
            // splashScreenManager1
            // 
            this.splashScreenManager1.ClosingDelay = 500;
            // 
            // toastNotificationsManager1
            // 
            this.toastNotificationsManager1.ApplicationId = "b672dab0-a1f3-4871-bea7-1851afe8980e";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // MainApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 782);
            this.ControlContainer = this.div_container;
            this.Controls.Add(this.div_container);
            this.Controls.Add(this.accordionControl1);
            this.Controls.Add(this.fluentDesignFormControl1);
            this.FluentDesignFormControl = this.fluentDesignFormControl1;
            this.Name = "MainApp";
            this.NavigationControl = this.accordionControl1;
            this.Text = "PHẦN MỀM HỖ TRỢ KHO TỰ ĐỘNG";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainApp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toastNotificationsManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer div_container;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionControl1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdtkkhoandhis;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdTemStatus;
        private DevExpress.XtraBars.Navigation.AccordionControlSeparator accordionControlSeparator2;
        private DevExpress.XtraBars.Navigation.AccordionControlSeparator accordionControlSeparator1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement4;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdPrintMaker;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdPrintHis;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement7;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdStockChange;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdChangeQtySetting;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdSynPrit_WMS;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdRegisterMaterial;
        private DevExpress.XtraBars.Navigation.AccordionControlElement cmdRegisterMaster;
        private DevExpress.XtraSplashScreen.SplashScreenManager splashScreenManager1;
        private DevExpress.XtraBars.ToastNotifications.ToastNotificationsManager toastNotificationsManager1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private DevExpress.XtraBars.Alerter.AlertControl alertControl1;
    }
}