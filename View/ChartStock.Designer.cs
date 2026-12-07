namespace AutoWH.View
{
    partial class ChartStock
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
            this.components = new System.ComponentModel.Container();
            this.chartControl1 = new DevExpress.XtraCharts.ChartControl();
            this.Timer_Tick = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.SLUse = new System.Windows.Forms.Label();
            this.SLStack = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // chartControl1
            // 
            this.chartControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartControl1.Location = new System.Drawing.Point(0, 0);
            this.chartControl1.Name = "chartControl1";
            this.chartControl1.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartControl1.Size = new System.Drawing.Size(1109, 565);
            this.chartControl1.TabIndex = 0;
            // 
            // Timer_Tick
            // 
            this.Timer_Tick.Tick += new System.EventHandler(this.Timer_Tick_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // SLUse
            // 
            this.SLUse.AutoSize = true;
            this.SLUse.Location = new System.Drawing.Point(8, 34);
            this.SLUse.Name = "SLUse";
            this.SLUse.Size = new System.Drawing.Size(41, 16);
            this.SLUse.TabIndex = 1;
            this.SLUse.Text = "label1";
            // 
            // SLStack
            // 
            this.SLStack.AutoSize = true;
            this.SLStack.Location = new System.Drawing.Point(201, 34);
            this.SLStack.Name = "SLStack";
            this.SLStack.Size = new System.Drawing.Size(41, 16);
            this.SLStack.TabIndex = 1;
            this.SLStack.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(722, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(387, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "TỔNG VỊ TRÍ KHO : 454";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // ChartStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SLStack);
            this.Controls.Add(this.SLUse);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chartControl1);
            this.Name = "ChartStock";
            this.Size = new System.Drawing.Size(1109, 565);
            this.Load += new System.EventHandler(this.ChartStock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraCharts.ChartControl chartControl1;
        private System.Windows.Forms.Timer Timer_Tick;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label SLUse;
        private System.Windows.Forms.Label SLStack;
        private System.Windows.Forms.Label label2;
    }
}
