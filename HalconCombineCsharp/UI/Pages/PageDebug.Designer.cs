namespace HalconCombineCsharp.UI.Pages
{
    partial class PageDebug
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutDebug = new System.Windows.Forms.TableLayoutPanel();
            this.panelLeft = new System.Windows.Forms.TableLayoutPanel();
            this.lblChainTitle = new System.Windows.Forms.Label();
            this.lstChain = new System.Windows.Forms.ListView();
            this.grpTools = new System.Windows.Forms.GroupBox();
            this.btnGrab = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnLoadModel = new System.Windows.Forms.Button();
            this.btnDrawCaliper = new System.Windows.Forms.Button();
            this.btnWriteRecipe = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.TableLayoutPanel();
            this.grpCamera = new System.Windows.Forms.GroupBox();
            this.lblExposure = new System.Windows.Forms.Label();
            this.trkExposure = new System.Windows.Forms.TrackBar();
            this.lblExposureVal = new System.Windows.Forms.Label();
            this.lblGain = new System.Windows.Forms.Label();
            this.trkGain = new System.Windows.Forms.TrackBar();
            this.lblGainVal = new System.Windows.Forms.Label();
            this.lblTrigger = new System.Windows.Forms.Label();
            this.cboTrigger = new System.Windows.Forms.ComboBox();
            this.lblParamHeader = new System.Windows.Forms.Label();
            this.paramHost = new System.Windows.Forms.Panel();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblCoord = new System.Windows.Forms.Label();
            this.lblModelStatus = new System.Windows.Forms.Label();
            this.btnDebugRun = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.layoutDebug.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.grpTools.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkExposure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkGain)).BeginInit();
            this.flowStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutDebug（左：当前配方链路 + 工具 / 右：节点参数与运行）
            //
            this.layoutDebug.ColumnCount = 2;
            this.layoutDebug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.layoutDebug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.layoutDebug.Controls.Add(this.panelLeft, 0, 0);
            this.layoutDebug.Controls.Add(this.panelRight, 1, 0);
            this.layoutDebug.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutDebug.Name = "layoutDebug";
            this.layoutDebug.RowCount = 1;
            this.layoutDebug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // panelLeft
            //
            this.panelLeft.ColumnCount = 1;
            this.panelLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelLeft.Controls.Add(this.lblChainTitle, 0, 0);
            this.panelLeft.Controls.Add(this.lstChain, 0, 1);
            this.panelLeft.Controls.Add(this.grpTools, 0, 2);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.RowCount = 3;
            this.panelLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.lblChainTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChainTitle.Name = "lblChainTitle";
            this.lblChainTitle.Text = "当前配方链路（选中节点调试）";
            this.lblChainTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lstChain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstChain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstChain.Name = "lstChain";
            this.lstChain.View = System.Windows.Forms.View.Details;
            this.lstChain.FullRowSelect = true;
            this.lstChain.GridLines = false;
            this.lstChain.HideSelection = false;
            this.lstChain.MultiSelect = false;
            //
            // grpTools（准备工具）
            //
            this.grpTools.Controls.Add(this.btnGrab);
            this.grpTools.Controls.Add(this.btnTrain);
            this.grpTools.Controls.Add(this.btnLoadModel);
            this.grpTools.Controls.Add(this.btnDrawCaliper);
            this.grpTools.Controls.Add(this.btnWriteRecipe);
            this.grpTools.Controls.Add(this.btnClear);
            this.grpTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTools.Name = "grpTools";
            this.grpTools.Text = "工具 / 准备";
            this.btnGrab.Location = new System.Drawing.Point(12, 26); this.btnGrab.Size = new System.Drawing.Size(150, 30); this.btnGrab.Name = "btnGrab"; this.btnGrab.Text = "采集图像";
            this.btnTrain.Location = new System.Drawing.Point(172, 26); this.btnTrain.Size = new System.Drawing.Size(150, 30); this.btnTrain.Name = "btnTrain"; this.btnTrain.Text = "训练模板";
            this.btnLoadModel.Location = new System.Drawing.Point(12, 64); this.btnLoadModel.Size = new System.Drawing.Size(150, 30); this.btnLoadModel.Name = "btnLoadModel"; this.btnLoadModel.Text = "加载模板";
            this.btnDrawCaliper.Location = new System.Drawing.Point(172, 64); this.btnDrawCaliper.Size = new System.Drawing.Size(150, 30); this.btnDrawCaliper.Name = "btnDrawCaliper"; this.btnDrawCaliper.Text = "绘制卡尺 ROI";
            this.btnWriteRecipe.Location = new System.Drawing.Point(12, 102); this.btnWriteRecipe.Size = new System.Drawing.Size(150, 30); this.btnWriteRecipe.Name = "btnWriteRecipe"; this.btnWriteRecipe.Text = "写入当前配方";
            this.btnClear.Location = new System.Drawing.Point(172, 102); this.btnClear.Size = new System.Drawing.Size(150, 30); this.btnClear.Name = "btnClear"; this.btnClear.Text = "清空绘制";
            //
            // panelRight
            //
            this.panelRight.ColumnCount = 1;
            this.panelRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelRight.Controls.Add(this.grpCamera, 0, 0);
            this.panelRight.Controls.Add(this.lblParamHeader, 0, 1);
            this.panelRight.Controls.Add(this.paramHost, 0, 2);
            this.panelRight.Controls.Add(this.flowStatus, 0, 3);
            this.panelRight.Controls.Add(this.txtLog, 0, 4);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Name = "panelRight";
            this.panelRight.RowCount = 5;
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            //
            // grpCamera
            //
            this.grpCamera.Controls.Add(this.lblExposure);
            this.grpCamera.Controls.Add(this.trkExposure);
            this.grpCamera.Controls.Add(this.lblExposureVal);
            this.grpCamera.Controls.Add(this.lblGain);
            this.grpCamera.Controls.Add(this.trkGain);
            this.grpCamera.Controls.Add(this.lblGainVal);
            this.grpCamera.Controls.Add(this.lblTrigger);
            this.grpCamera.Controls.Add(this.cboTrigger);
            this.grpCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCamera.Name = "grpCamera";
            this.grpCamera.Text = "相机参数";
            this.lblExposure.AutoSize = true; this.lblExposure.Location = new System.Drawing.Point(12, 26); this.lblExposure.Name = "lblExposure"; this.lblExposure.Text = "曝光(us)";
            this.trkExposure.Location = new System.Drawing.Point(90, 20); this.trkExposure.Maximum = 10000; this.trkExposure.Name = "trkExposure"; this.trkExposure.Size = new System.Drawing.Size(280, 45); this.trkExposure.TickStyle = System.Windows.Forms.TickStyle.None; this.trkExposure.Value = 5000;
            this.lblExposureVal.AutoSize = true; this.lblExposureVal.Location = new System.Drawing.Point(378, 26); this.lblExposureVal.Name = "lblExposureVal"; this.lblExposureVal.Text = "5000";
            this.lblGain.AutoSize = true; this.lblGain.Location = new System.Drawing.Point(12, 66); this.lblGain.Name = "lblGain"; this.lblGain.Text = "增益(dB)";
            this.trkGain.Location = new System.Drawing.Point(90, 60); this.trkGain.Maximum = 48; this.trkGain.Name = "trkGain"; this.trkGain.Size = new System.Drawing.Size(280, 45); this.trkGain.TickStyle = System.Windows.Forms.TickStyle.None; this.trkGain.Value = 12;
            this.lblGainVal.AutoSize = true; this.lblGainVal.Location = new System.Drawing.Point(378, 66); this.lblGainVal.Name = "lblGainVal"; this.lblGainVal.Text = "12";
            this.lblTrigger.AutoSize = true; this.lblTrigger.Location = new System.Drawing.Point(12, 108); this.lblTrigger.Name = "lblTrigger"; this.lblTrigger.Text = "触发模式";
            this.cboTrigger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboTrigger.Location = new System.Drawing.Point(90, 104); this.cboTrigger.Name = "cboTrigger"; this.cboTrigger.Size = new System.Drawing.Size(120, 25);
            //
            // lblParamHeader
            //
            this.lblParamHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblParamHeader.Name = "lblParamHeader";
            this.lblParamHeader.Text = "节点参数";
            this.lblParamHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // paramHost
            //
            this.paramHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paramHost.Name = "paramHost";
            //
            // flowStatus
            //
            this.flowStatus.Controls.Add(this.lblCost);
            this.flowStatus.Controls.Add(this.lblCoord);
            this.flowStatus.Controls.Add(this.lblModelStatus);
            this.flowStatus.Controls.Add(this.btnDebugRun);
            this.flowStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowStatus.Name = "flowStatus";
            this.lblCost.AutoSize = true; this.lblCost.Margin = new System.Windows.Forms.Padding(0, 6, 24, 0); this.lblCost.Name = "lblCost"; this.lblCost.Text = "耗时 - ms";
            this.lblCoord.AutoSize = true; this.lblCoord.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0); this.lblCoord.Name = "lblCoord"; this.lblCoord.Text = "坐标 -";
            this.lblModelStatus.AutoSize = true; this.lblModelStatus.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0); this.lblModelStatus.Name = "lblModelStatus"; this.lblModelStatus.Text = "模板: -";
            this.btnDebugRun.Name = "btnDebugRun"; this.btnDebugRun.Size = new System.Drawing.Size(120, 26); this.btnDebugRun.Text = "调试运行到此处"; this.btnDebugRun.Margin = new System.Windows.Forms.Padding(12, 2, 0, 0);
            //
            // txtLog
            //
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // PageDebug
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutDebug);
            this.Name = "PageDebug";
            this.Size = new System.Drawing.Size(1080, 400);
            this.layoutDebug.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.grpTools.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.grpCamera.ResumeLayout(false);
            this.grpCamera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkExposure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkGain)).EndInit();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutDebug;
        private System.Windows.Forms.TableLayoutPanel panelLeft;
        private System.Windows.Forms.Label lblChainTitle;
        private System.Windows.Forms.ListView lstChain;
        private System.Windows.Forms.GroupBox grpTools;
        private System.Windows.Forms.Button btnGrab;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnLoadModel;
        private System.Windows.Forms.Button btnDrawCaliper;
        private System.Windows.Forms.Button btnWriteRecipe;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TableLayoutPanel panelRight;
        private System.Windows.Forms.GroupBox grpCamera;
        private System.Windows.Forms.Label lblExposure;
        private System.Windows.Forms.TrackBar trkExposure;
        private System.Windows.Forms.Label lblExposureVal;
        private System.Windows.Forms.Label lblGain;
        private System.Windows.Forms.TrackBar trkGain;
        private System.Windows.Forms.Label lblGainVal;
        private System.Windows.Forms.Label lblTrigger;
        private System.Windows.Forms.ComboBox cboTrigger;
        private System.Windows.Forms.Label lblParamHeader;
        private System.Windows.Forms.Panel paramHost;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblCoord;
        private System.Windows.Forms.Label lblModelStatus;
        private System.Windows.Forms.Button btnDebugRun;
        private System.Windows.Forms.TextBox txtLog;
    }
}
