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
            this.flowLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.grpImageBasic = new System.Windows.Forms.GroupBox();
            this.btnGrab = new System.Windows.Forms.Button();
            this.btnBinarize = new System.Windows.Forms.Button();
            this.btnGray = new System.Windows.Forms.Button();
            this.btnConn = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnMorph = new System.Windows.Forms.Button();
            this.btnAlign = new System.Windows.Forms.Button();
            this.btnCrop = new System.Windows.Forms.Button();
            this.grpBlob = new System.Windows.Forms.GroupBox();
            this.btnBlobParam = new System.Windows.Forms.Button();
            this.btnBlobRun = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnLoadModel = new System.Windows.Forms.Button();
            this.btnMatch = new System.Windows.Forms.Button();
            this.btnDrawCaliper = new System.Windows.Forms.Button();
            this.btnMeasure = new System.Windows.Forms.Button();
            this.grpAux = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnWriteRecipe = new System.Windows.Forms.Button();
            this.panelChain = new System.Windows.Forms.TableLayoutPanel();
            this.lblChainTitle = new System.Windows.Forms.Label();
            this.lstChain = new System.Windows.Forms.ListBox();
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
            this.flowLeft.SuspendLayout();
            this.grpImageBasic.SuspendLayout();
            this.grpBlob.SuspendLayout();
            this.grpAux.SuspendLayout();
            this.panelChain.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkExposure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkGain)).BeginInit();
            this.flowStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutDebug（左工具箱 / 中配方链路 / 右参数）
            //
            this.layoutDebug.ColumnCount = 3;
            this.layoutDebug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.layoutDebug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.layoutDebug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.layoutDebug.Controls.Add(this.flowLeft, 0, 0);
            this.layoutDebug.Controls.Add(this.panelChain, 1, 0);
            this.layoutDebug.Controls.Add(this.panelRight, 2, 0);
            this.layoutDebug.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutDebug.Name = "layoutDebug";
            this.layoutDebug.RowCount = 1;
            this.layoutDebug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // flowLeft
            //
            this.flowLeft.AutoScroll = true;
            this.flowLeft.Controls.Add(this.grpImageBasic);
            this.flowLeft.Controls.Add(this.grpBlob);
            this.flowLeft.Controls.Add(this.grpAux);
            this.flowLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLeft.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLeft.Name = "flowLeft";
            this.flowLeft.WrapContents = false;
            //
            // grpImageBasic
            //
            this.grpImageBasic.Controls.Add(this.btnGrab);
            this.grpImageBasic.Controls.Add(this.btnBinarize);
            this.grpImageBasic.Controls.Add(this.btnGray);
            this.grpImageBasic.Controls.Add(this.btnConn);
            this.grpImageBasic.Controls.Add(this.btnSelect);
            this.grpImageBasic.Controls.Add(this.btnMorph);
            this.grpImageBasic.Controls.Add(this.btnAlign);
            this.grpImageBasic.Controls.Add(this.btnCrop);
            this.grpImageBasic.Name = "grpImageBasic";
            this.grpImageBasic.Size = new System.Drawing.Size(340, 136);
            this.grpImageBasic.Text = "图像基础";
            this.btnGrab.Location = new System.Drawing.Point(12, 26); this.btnGrab.Size = new System.Drawing.Size(150, 30); this.btnGrab.Name = "btnGrab"; this.btnGrab.Text = "采集图像";
            this.btnBinarize.Location = new System.Drawing.Point(172, 26); this.btnBinarize.Size = new System.Drawing.Size(150, 30); this.btnBinarize.Name = "btnBinarize"; this.btnBinarize.Text = "二值化";
            this.btnGray.Location = new System.Drawing.Point(12, 60); this.btnGray.Size = new System.Drawing.Size(150, 30); this.btnGray.Name = "btnGray"; this.btnGray.Text = "灰度化";
            this.btnConn.Location = new System.Drawing.Point(172, 60); this.btnConn.Size = new System.Drawing.Size(150, 30); this.btnConn.Name = "btnConn"; this.btnConn.Text = "区域分割";
            this.btnSelect.Location = new System.Drawing.Point(12, 94); this.btnSelect.Size = new System.Drawing.Size(150, 30); this.btnSelect.Name = "btnSelect"; this.btnSelect.Text = "特征筛选";
            this.btnMorph.Location = new System.Drawing.Point(172, 94); this.btnMorph.Size = new System.Drawing.Size(150, 30); this.btnMorph.Name = "btnMorph"; this.btnMorph.Text = "形态学处理";
            this.btnAlign.Location = new System.Drawing.Point(12, 128); this.btnAlign.Size = new System.Drawing.Size(150, 30); this.btnAlign.Name = "btnAlign"; this.btnAlign.Text = "反射变换";
            this.btnCrop.Location = new System.Drawing.Point(172, 128); this.btnCrop.Size = new System.Drawing.Size(150, 30); this.btnCrop.Name = "btnCrop"; this.btnCrop.Text = "提取目标区域";
            //
            // grpBlob
            //
            this.grpBlob.Controls.Add(this.btnBlobParam);
            this.grpBlob.Controls.Add(this.btnBlobRun);
            this.grpBlob.Controls.Add(this.btnTrain);
            this.grpBlob.Controls.Add(this.btnLoadModel);
            this.grpBlob.Controls.Add(this.btnMatch);
            this.grpBlob.Controls.Add(this.btnDrawCaliper);
            this.grpBlob.Controls.Add(this.btnMeasure);
            this.grpBlob.Name = "grpBlob";
            this.grpBlob.Size = new System.Drawing.Size(340, 172);
            this.grpBlob.Text = "Blob / 模板 / 测量";
            this.btnBlobParam.Location = new System.Drawing.Point(12, 26); this.btnBlobParam.Size = new System.Drawing.Size(150, 30); this.btnBlobParam.Name = "btnBlobParam"; this.btnBlobParam.Text = "Blob 参数";
            this.btnBlobRun.Location = new System.Drawing.Point(172, 26); this.btnBlobRun.Size = new System.Drawing.Size(150, 30); this.btnBlobRun.Name = "btnBlobRun"; this.btnBlobRun.Text = "执行 Blob 检测";
            this.btnTrain.Location = new System.Drawing.Point(12, 60); this.btnTrain.Size = new System.Drawing.Size(150, 30); this.btnTrain.Name = "btnTrain"; this.btnTrain.Text = "训练模板";
            this.btnLoadModel.Location = new System.Drawing.Point(172, 60); this.btnLoadModel.Size = new System.Drawing.Size(150, 30); this.btnLoadModel.Name = "btnLoadModel"; this.btnLoadModel.Text = "加载模板";
            this.btnMatch.Location = new System.Drawing.Point(12, 94); this.btnMatch.Size = new System.Drawing.Size(150, 30); this.btnMatch.Name = "btnMatch"; this.btnMatch.Text = "执行匹配";
            this.btnDrawCaliper.Location = new System.Drawing.Point(172, 94); this.btnDrawCaliper.Size = new System.Drawing.Size(150, 30); this.btnDrawCaliper.Name = "btnDrawCaliper"; this.btnDrawCaliper.Text = "绘制卡尺 ROI";
            this.btnMeasure.Location = new System.Drawing.Point(12, 128); this.btnMeasure.Size = new System.Drawing.Size(150, 30); this.btnMeasure.Name = "btnMeasure"; this.btnMeasure.Text = "执行测量";
            //
            // grpAux
            //
            this.grpAux.Controls.Add(this.btnClear);
            this.grpAux.Controls.Add(this.btnWriteRecipe);
            this.grpAux.Name = "grpAux";
            this.grpAux.Size = new System.Drawing.Size(340, 76);
            this.grpAux.Text = "辅助工具";
            this.btnClear.Location = new System.Drawing.Point(12, 26); this.btnClear.Size = new System.Drawing.Size(150, 30); this.btnClear.Name = "btnClear"; this.btnClear.Text = "清空绘制";
            this.btnWriteRecipe.Location = new System.Drawing.Point(172, 26); this.btnWriteRecipe.Size = new System.Drawing.Size(150, 30); this.btnWriteRecipe.Name = "btnWriteRecipe"; this.btnWriteRecipe.Text = "写入当前配方";
            //
            // panelChain（当前配方链路）
            //
            this.panelChain.ColumnCount = 1;
            this.panelChain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelChain.Controls.Add(this.lblChainTitle, 0, 0);
            this.panelChain.Controls.Add(this.lstChain, 0, 1);
            this.panelChain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChain.Name = "panelChain";
            this.panelChain.RowCount = 2;
            this.panelChain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelChain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lblChainTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChainTitle.Name = "lblChainTitle";
            this.lblChainTitle.Text = "当前配方链路（选中节点调试）";
            this.lblChainTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lstChain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstChain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstChain.IntegralHeight = false;
            this.lstChain.ItemHeight = 26;
            this.lstChain.Name = "lstChain";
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
            this.lblParamHeader.Text = "当前节点参数（随左侧算子切换）";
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
            this.flowLeft.ResumeLayout(false);
            this.grpImageBasic.ResumeLayout(false);
            this.grpBlob.ResumeLayout(false);
            this.grpAux.ResumeLayout(false);
            this.panelChain.ResumeLayout(false);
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
        private System.Windows.Forms.FlowLayoutPanel flowLeft;
        private System.Windows.Forms.GroupBox grpImageBasic;
        private System.Windows.Forms.Button btnGrab;
        private System.Windows.Forms.Button btnBinarize;
        private System.Windows.Forms.Button btnGray;
        private System.Windows.Forms.Button btnConn;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnMorph;
        private System.Windows.Forms.Button btnAlign;
        private System.Windows.Forms.Button btnCrop;
        private System.Windows.Forms.GroupBox grpBlob;
        private System.Windows.Forms.Button btnBlobParam;
        private System.Windows.Forms.Button btnBlobRun;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnLoadModel;
        private System.Windows.Forms.Button btnMatch;
        private System.Windows.Forms.Button btnDrawCaliper;
        private System.Windows.Forms.Button btnMeasure;
        private System.Windows.Forms.GroupBox grpAux;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnWriteRecipe;
        private System.Windows.Forms.TableLayoutPanel panelChain;
        private System.Windows.Forms.Label lblChainTitle;
        private System.Windows.Forms.ListBox lstChain;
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
