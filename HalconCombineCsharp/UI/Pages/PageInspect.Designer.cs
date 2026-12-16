namespace HalconCombineCsharp.UI.Pages
{
    partial class PageInspect
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutInspect = new System.Windows.Forms.TableLayoutPanel();
            // 左：运行控制 + 状态指示
            this.panelCtrl = new System.Windows.Forms.TableLayoutPanel();
            this.hdrRun = new System.Windows.Forms.Label();
            this.flowRun = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCon = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnTrig = new System.Windows.Forms.Button();
            this.hdrState = new System.Windows.Forms.Label();
            this.flowState = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStateCam = new System.Windows.Forms.Label();
            this.lblStatePlc = new System.Windows.Forms.Label();
            this.lblStateRobot = new System.Windows.Forms.Label();
            this.lblStateTrig = new System.Windows.Forms.Label();
            // 中：统计卡片
            this.panelStats = new System.Windows.Forms.TableLayoutPanel();
            this.hdrStats = new System.Windows.Forms.Label();
            this.statGrid = new System.Windows.Forms.TableLayoutPanel();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblCardTotalCap = new System.Windows.Forms.Label();
            this.lblCardTotalVal = new System.Windows.Forms.Label();
            this.cardOk = new System.Windows.Forms.Panel();
            this.lblCardOkCap = new System.Windows.Forms.Label();
            this.lblCardOkVal = new System.Windows.Forms.Label();
            this.cardNg = new System.Windows.Forms.Panel();
            this.lblCardNgCap = new System.Windows.Forms.Label();
            this.lblCardNgVal = new System.Windows.Forms.Label();
            this.cardYield = new System.Windows.Forms.Panel();
            this.lblCardYieldCap = new System.Windows.Forms.Label();
            this.lblCardYieldVal = new System.Windows.Forms.Label();
            // 右：当前结果详情
            this.panelDetail = new System.Windows.Forms.TableLayoutPanel();
            this.hdrDetail = new System.Windows.Forms.Label();
            this.flowDetail = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDX = new System.Windows.Forms.Label();
            this.lblDY = new System.Windows.Forms.Label();
            this.lblDAngle = new System.Windows.Forms.Label();
            this.lblDMeasure = new System.Windows.Forms.Label();
            this.lblDJudge = new System.Windows.Forms.Label();
            this.lblFailStep = new System.Windows.Forms.Label();
            this.lblDCost = new System.Windows.Forms.Label();

            this.layoutInspect.SuspendLayout();
            this.panelCtrl.SuspendLayout();
            this.flowRun.SuspendLayout();
            this.flowState.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.statGrid.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.cardOk.SuspendLayout();
            this.cardNg.SuspendLayout();
            this.cardYield.SuspendLayout();
            this.panelDetail.SuspendLayout();
            this.flowDetail.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutInspect（左26 / 中40 / 右34）
            //
            this.layoutInspect.ColumnCount = 3;
            this.layoutInspect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.layoutInspect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.layoutInspect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.layoutInspect.Controls.Add(this.panelCtrl, 0, 0);
            this.layoutInspect.Controls.Add(this.panelStats, 1, 0);
            this.layoutInspect.Controls.Add(this.panelDetail, 2, 0);
            this.layoutInspect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutInspect.Name = "layoutInspect";
            this.layoutInspect.RowCount = 1;
            this.layoutInspect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // panelCtrl
            //
            this.panelCtrl.ColumnCount = 1;
            this.panelCtrl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelCtrl.Controls.Add(this.hdrRun, 0, 0);
            this.panelCtrl.Controls.Add(this.flowRun, 0, 1);
            this.panelCtrl.Controls.Add(this.hdrState, 0, 2);
            this.panelCtrl.Controls.Add(this.flowState, 0, 3);
            this.panelCtrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCtrl.Name = "panelCtrl";
            this.panelCtrl.RowCount = 4;
            this.panelCtrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelCtrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.panelCtrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelCtrl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hdrRun.Dock = System.Windows.Forms.DockStyle.Fill; this.hdrRun.Name = "hdrRun"; this.hdrRun.Text = "运行控制"; this.hdrRun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.flowRun.Dock = System.Windows.Forms.DockStyle.Fill; this.flowRun.FlowDirection = System.Windows.Forms.FlowDirection.TopDown; this.flowRun.WrapContents = false; this.flowRun.Name = "flowRun";
            this.btnCon.Name = "btnCon"; this.btnCon.Size = new System.Drawing.Size(150, 38); this.btnCon.Text = "连续检测";
            this.btnStop.Name = "btnStop"; this.btnStop.Size = new System.Drawing.Size(150, 38); this.btnStop.Text = "停止检测";
            this.btnTrig.Name = "btnTrig"; this.btnTrig.Size = new System.Drawing.Size(150, 38); this.btnTrig.Text = "单次触发";
            this.flowRun.Controls.Add(this.btnCon); this.flowRun.Controls.Add(this.btnStop); this.flowRun.Controls.Add(this.btnTrig);
            this.hdrState.Dock = System.Windows.Forms.DockStyle.Fill; this.hdrState.Name = "hdrState"; this.hdrState.Text = "状态指示"; this.hdrState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.flowState.Dock = System.Windows.Forms.DockStyle.Fill; this.flowState.FlowDirection = System.Windows.Forms.FlowDirection.TopDown; this.flowState.WrapContents = false; this.flowState.Name = "flowState";
            this.lblStateCam.AutoSize = true; this.lblStateCam.Name = "lblStateCam"; this.lblStateCam.Text = "● 相机连接"; this.lblStateCam.Margin = new System.Windows.Forms.Padding(2, 4, 0, 0);
            this.lblStatePlc.AutoSize = true; this.lblStatePlc.Name = "lblStatePlc"; this.lblStatePlc.Text = "● PLC 通讯"; this.lblStatePlc.Margin = new System.Windows.Forms.Padding(2, 10, 0, 0);
            this.lblStateRobot.AutoSize = true; this.lblStateRobot.Name = "lblStateRobot"; this.lblStateRobot.Text = "● 机器人连接"; this.lblStateRobot.Margin = new System.Windows.Forms.Padding(2, 10, 0, 0);
            this.lblStateTrig.AutoSize = true; this.lblStateTrig.Name = "lblStateTrig"; this.lblStateTrig.Text = "● 触发信号"; this.lblStateTrig.Margin = new System.Windows.Forms.Padding(2, 10, 0, 0);
            this.flowState.Controls.Add(this.lblStateCam); this.flowState.Controls.Add(this.lblStatePlc); this.flowState.Controls.Add(this.lblStateRobot); this.flowState.Controls.Add(this.lblStateTrig);
            //
            // panelStats
            //
            this.panelStats.ColumnCount = 1;
            this.panelStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelStats.Controls.Add(this.hdrStats, 0, 0);
            this.panelStats.Controls.Add(this.statGrid, 0, 1);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStats.Name = "panelStats";
            this.panelStats.RowCount = 2;
            this.panelStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hdrStats.Dock = System.Windows.Forms.DockStyle.Fill; this.hdrStats.Name = "hdrStats"; this.hdrStats.Text = "检测统计"; this.hdrStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statGrid.ColumnCount = 2; this.statGrid.RowCount = 2; this.statGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.statGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.statGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.statGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.statGrid.Name = "statGrid";
            // cardTotal
            this.cardTotal.Controls.Add(this.lblCardTotalCap); this.cardTotal.Controls.Add(this.lblCardTotalVal);
            this.cardTotal.Dock = System.Windows.Forms.DockStyle.Fill; this.cardTotal.Margin = new System.Windows.Forms.Padding(6); this.cardTotal.Name = "cardTotal";
            this.lblCardTotalCap.AutoSize = true; this.lblCardTotalCap.Location = new System.Drawing.Point(10, 8); this.lblCardTotalCap.Name = "lblCardTotalCap"; this.lblCardTotalCap.Text = "总检测数";
            this.lblCardTotalVal.AutoSize = true; this.lblCardTotalVal.Location = new System.Drawing.Point(8, 30); this.lblCardTotalVal.Name = "lblCardTotalVal"; this.lblCardTotalVal.Text = "0"; this.lblCardTotalVal.Font = new System.Drawing.Font("Microsoft YaHei UI", 22F, System.Drawing.FontStyle.Bold);
            // cardOk
            this.cardOk.Controls.Add(this.lblCardOkCap); this.cardOk.Controls.Add(this.lblCardOkVal);
            this.cardOk.Dock = System.Windows.Forms.DockStyle.Fill; this.cardOk.Margin = new System.Windows.Forms.Padding(6); this.cardOk.Name = "cardOk";
            this.lblCardOkCap.AutoSize = true; this.lblCardOkCap.Location = new System.Drawing.Point(10, 8); this.lblCardOkCap.Name = "lblCardOkCap"; this.lblCardOkCap.Text = "OK 数量";
            this.lblCardOkVal.AutoSize = true; this.lblCardOkVal.Location = new System.Drawing.Point(8, 30); this.lblCardOkVal.Name = "lblCardOkVal"; this.lblCardOkVal.Text = "0"; this.lblCardOkVal.Font = new System.Drawing.Font("Microsoft YaHei UI", 22F, System.Drawing.FontStyle.Bold);
            // cardNg
            this.cardNg.Controls.Add(this.lblCardNgCap); this.cardNg.Controls.Add(this.lblCardNgVal);
            this.cardNg.Dock = System.Windows.Forms.DockStyle.Fill; this.cardNg.Margin = new System.Windows.Forms.Padding(6); this.cardNg.Name = "cardNg";
            this.lblCardNgCap.AutoSize = true; this.lblCardNgCap.Location = new System.Drawing.Point(10, 8); this.lblCardNgCap.Name = "lblCardNgCap"; this.lblCardNgCap.Text = "NG 数量";
            this.lblCardNgVal.AutoSize = true; this.lblCardNgVal.Location = new System.Drawing.Point(8, 30); this.lblCardNgVal.Name = "lblCardNgVal"; this.lblCardNgVal.Text = "0"; this.lblCardNgVal.Font = new System.Drawing.Font("Microsoft YaHei UI", 22F, System.Drawing.FontStyle.Bold);
            // cardYield
            this.cardYield.Controls.Add(this.lblCardYieldCap); this.cardYield.Controls.Add(this.lblCardYieldVal);
            this.cardYield.Dock = System.Windows.Forms.DockStyle.Fill; this.cardYield.Margin = new System.Windows.Forms.Padding(6); this.cardYield.Name = "cardYield";
            this.lblCardYieldCap.AutoSize = true; this.lblCardYieldCap.Location = new System.Drawing.Point(10, 8); this.lblCardYieldCap.Name = "lblCardYieldCap"; this.lblCardYieldCap.Text = "良率";
            this.lblCardYieldVal.AutoSize = true; this.lblCardYieldVal.Location = new System.Drawing.Point(8, 30); this.lblCardYieldVal.Name = "lblCardYieldVal"; this.lblCardYieldVal.Text = "0%"; this.lblCardYieldVal.Font = new System.Drawing.Font("Microsoft YaHei UI", 22F, System.Drawing.FontStyle.Bold);
            this.statGrid.Controls.Add(this.cardTotal, 0, 0);
            this.statGrid.Controls.Add(this.cardOk, 1, 0);
            this.statGrid.Controls.Add(this.cardNg, 0, 1);
            this.statGrid.Controls.Add(this.cardYield, 1, 1);
            //
            // panelDetail
            //
            this.panelDetail.ColumnCount = 1;
            this.panelDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelDetail.Controls.Add(this.hdrDetail, 0, 0);
            this.panelDetail.Controls.Add(this.flowDetail, 0, 1);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.RowCount = 2;
            this.panelDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hdrDetail.Dock = System.Windows.Forms.DockStyle.Fill; this.hdrDetail.Name = "hdrDetail"; this.hdrDetail.Text = "当前检测结果"; this.hdrDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.flowDetail.Dock = System.Windows.Forms.DockStyle.Fill; this.flowDetail.FlowDirection = System.Windows.Forms.FlowDirection.TopDown; this.flowDetail.WrapContents = false; this.flowDetail.Name = "flowDetail"; this.flowDetail.Padding = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblDX.AutoSize = true; this.lblDX.Name = "lblDX"; this.lblDX.Text = "坐标 X：-"; this.lblDX.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0); this.lblDX.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F);
            this.lblDY.AutoSize = true; this.lblDY.Name = "lblDY"; this.lblDY.Text = "坐标 Y：-"; this.lblDY.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0); this.lblDY.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F);
            this.lblDAngle.AutoSize = true; this.lblDAngle.Name = "lblDAngle"; this.lblDAngle.Text = "角度：-"; this.lblDAngle.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0); this.lblDAngle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F);
            this.lblDMeasure.AutoSize = true; this.lblDMeasure.Name = "lblDMeasure"; this.lblDMeasure.Text = "测量值：-"; this.lblDMeasure.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0); this.lblDMeasure.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F);
            this.lblDJudge.AutoSize = true; this.lblDJudge.Name = "lblDJudge"; this.lblDJudge.Text = "判定：-"; this.lblDJudge.Margin = new System.Windows.Forms.Padding(2, 10, 0, 0); this.lblDJudge.Font = new System.Drawing.Font("Microsoft YaHei UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblFailStep.AutoSize = true; this.lblFailStep.Name = "lblFailStep"; this.lblFailStep.Text = ""; this.lblFailStep.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0); this.lblFailStep.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.lblDCost.AutoSize = true; this.lblDCost.Name = "lblDCost"; this.lblDCost.Text = "耗时：-"; this.lblDCost.Margin = new System.Windows.Forms.Padding(2, 8, 0, 0); this.lblDCost.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F);
            this.flowDetail.Controls.Add(this.lblDX); this.flowDetail.Controls.Add(this.lblDY); this.flowDetail.Controls.Add(this.lblDAngle);
            this.flowDetail.Controls.Add(this.lblDMeasure); this.flowDetail.Controls.Add(this.lblDJudge); this.flowDetail.Controls.Add(this.lblFailStep); this.flowDetail.Controls.Add(this.lblDCost);
            //
            // PageInspect
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutInspect);
            this.Name = "PageInspect";
            this.Size = new System.Drawing.Size(1080, 400);
            this.layoutInspect.ResumeLayout(false);
            this.panelCtrl.ResumeLayout(false);
            this.flowRun.ResumeLayout(false);
            this.flowState.ResumeLayout(false);
            this.flowState.PerformLayout();
            this.panelStats.ResumeLayout(false);
            this.statGrid.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false); this.cardTotal.PerformLayout();
            this.cardOk.ResumeLayout(false); this.cardOk.PerformLayout();
            this.cardNg.ResumeLayout(false); this.cardNg.PerformLayout();
            this.cardYield.ResumeLayout(false); this.cardYield.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            this.flowDetail.ResumeLayout(false);
            this.flowDetail.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutInspect;
        private System.Windows.Forms.TableLayoutPanel panelCtrl;
        private System.Windows.Forms.Label hdrRun;
        private System.Windows.Forms.FlowLayoutPanel flowRun;
        private System.Windows.Forms.Button btnCon;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnTrig;
        private System.Windows.Forms.Label hdrState;
        private System.Windows.Forms.FlowLayoutPanel flowState;
        private System.Windows.Forms.Label lblStateCam;
        private System.Windows.Forms.Label lblStatePlc;
        private System.Windows.Forms.Label lblStateRobot;
        private System.Windows.Forms.Label lblStateTrig;
        private System.Windows.Forms.TableLayoutPanel panelStats;
        private System.Windows.Forms.Label hdrStats;
        private System.Windows.Forms.TableLayoutPanel statGrid;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblCardTotalCap;
        private System.Windows.Forms.Label lblCardTotalVal;
        private System.Windows.Forms.Panel cardOk;
        private System.Windows.Forms.Label lblCardOkCap;
        private System.Windows.Forms.Label lblCardOkVal;
        private System.Windows.Forms.Panel cardNg;
        private System.Windows.Forms.Label lblCardNgCap;
        private System.Windows.Forms.Label lblCardNgVal;
        private System.Windows.Forms.Panel cardYield;
        private System.Windows.Forms.Label lblCardYieldCap;
        private System.Windows.Forms.Label lblCardYieldVal;
        private System.Windows.Forms.TableLayoutPanel panelDetail;
        private System.Windows.Forms.Label hdrDetail;
        private System.Windows.Forms.FlowLayoutPanel flowDetail;
        private System.Windows.Forms.Label lblDX;
        private System.Windows.Forms.Label lblDY;
        private System.Windows.Forms.Label lblDAngle;
        private System.Windows.Forms.Label lblDMeasure;
        private System.Windows.Forms.Label lblDJudge;
        private System.Windows.Forms.Label lblFailStep;
        private System.Windows.Forms.Label lblDCost;
    }
}
