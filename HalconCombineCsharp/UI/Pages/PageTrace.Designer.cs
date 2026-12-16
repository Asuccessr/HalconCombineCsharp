namespace HalconCombineCsharp.UI.Pages
{
    partial class PageTrace
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutTrace = new System.Windows.Forms.TableLayoutPanel();
            this.panelTL = new System.Windows.Forms.TableLayoutPanel();
            this.lblResultsHeader = new System.Windows.Forms.Label();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.flowTraceBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnExportLog = new System.Windows.Forms.Button();
            this.btnClearRec = new System.Windows.Forms.Button();
            this.btnStepTrace = new System.Windows.Forms.Button();
            this.panelTR = new System.Windows.Forms.TableLayoutPanel();
            this.lblMapHeader = new System.Windows.Forms.Label();
            this.panelMap = new System.Windows.Forms.Panel();
            this.lblMapTrigger = new System.Windows.Forms.Label();
            this.lblMapDone = new System.Windows.Forms.Label();
            this.lblMapOk = new System.Windows.Forms.Label();
            this.lblMapNg = new System.Windows.Forms.Label();
            this.lblMapRx = new System.Windows.Forms.Label();
            this.lblMapRy = new System.Windows.Forms.Label();
            this.lblMapRa = new System.Windows.Forms.Label();
            this.lblCommState = new System.Windows.Forms.Label();
            this.lblLogHeader = new System.Windows.Forms.Label();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.connFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConnPlc = new System.Windows.Forms.Button();
            this.btnConnRobot = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.layoutTrace.SuspendLayout();
            this.panelTL.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.flowTraceBtns.SuspendLayout();
            this.panelTR.SuspendLayout();
            this.panelMap.SuspendLayout();
            this.connFlow.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutTrace（左60 / 右40）
            //
            this.layoutTrace.ColumnCount = 2;
            this.layoutTrace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.layoutTrace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.layoutTrace.Controls.Add(this.panelTL, 0, 0);
            this.layoutTrace.Controls.Add(this.panelTR, 1, 0);
            this.layoutTrace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTrace.Name = "layoutTrace";
            this.layoutTrace.RowCount = 1;
            this.layoutTrace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // panelTL
            //
            this.panelTL.ColumnCount = 1;
            this.panelTL.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTL.Controls.Add(this.lblResultsHeader, 0, 0);
            this.panelTL.Controls.Add(this.dgvResults, 0, 1);
            this.panelTL.Controls.Add(this.flowTraceBtns, 0, 2);
            this.panelTL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTL.Name = "panelTL";
            this.panelTL.RowCount = 3;
            this.panelTL.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelTL.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTL.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.lblResultsHeader.Dock = System.Windows.Forms.DockStyle.Fill; this.lblResultsHeader.Name = "lblResultsHeader"; this.lblResultsHeader.Text = "检测结果列表"; this.lblResultsHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dgvResults.AllowUserToAddRows = false; this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvResults.Name = "dgvResults"; this.dgvResults.ReadOnly = true; this.dgvResults.RowHeadersVisible = false;
            this.flowTraceBtns.Controls.Add(this.btnExport);
            this.flowTraceBtns.Controls.Add(this.btnExportLog);
            this.flowTraceBtns.Controls.Add(this.btnClearRec);
            this.flowTraceBtns.Controls.Add(this.btnStepTrace);
            this.flowTraceBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowTraceBtns.Name = "flowTraceBtns";
            this.btnExport.Name = "btnExport"; this.btnExport.Size = new System.Drawing.Size(100, 36); this.btnExport.Text = "导出结果";
            this.btnExportLog.Name = "btnExportLog"; this.btnExportLog.Size = new System.Drawing.Size(100, 36); this.btnExportLog.Text = "导出日志";
            this.btnClearRec.Name = "btnClearRec"; this.btnClearRec.Size = new System.Drawing.Size(100, 36); this.btnClearRec.Text = "清空记录";
            this.btnStepTrace.Name = "btnStepTrace"; this.btnStepTrace.Size = new System.Drawing.Size(100, 36); this.btnStepTrace.Text = "流程诊断";
            //
            // panelTR
            //
            this.panelTR.ColumnCount = 1;
            this.panelTR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTR.Controls.Add(this.lblMapHeader, 0, 0);
            this.panelTR.Controls.Add(this.panelMap, 0, 1);
            this.panelTR.Controls.Add(this.lblLogHeader, 0, 2);
            this.panelTR.Controls.Add(this.rtbLog, 0, 3);
            this.panelTR.Controls.Add(this.connFlow, 0, 4);
            this.panelTR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTR.Name = "panelTR";
            this.panelTR.RowCount = 5;
            this.panelTR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelTR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.panelTR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelTR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.lblMapHeader.Dock = System.Windows.Forms.DockStyle.Fill; this.lblMapHeader.Name = "lblMapHeader"; this.lblMapHeader.Text = "通讯映射"; this.lblMapHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.panelMap.Controls.Add(this.lblMapTrigger);
            this.panelMap.Controls.Add(this.lblMapDone);
            this.panelMap.Controls.Add(this.lblMapOk);
            this.panelMap.Controls.Add(this.lblMapNg);
            this.panelMap.Controls.Add(this.lblMapRx);
            this.panelMap.Controls.Add(this.lblMapRy);
            this.panelMap.Controls.Add(this.lblMapRa);
            this.panelMap.Controls.Add(this.lblCommState);
            this.panelMap.Dock = System.Windows.Forms.DockStyle.Fill; this.panelMap.Name = "panelMap";
            this.lblMapTrigger.AutoSize = true; this.lblMapTrigger.Location = new System.Drawing.Point(12, 10); this.lblMapTrigger.Name = "lblMapTrigger"; this.lblMapTrigger.Text = "● 触发信号：DI1";
            this.lblMapDone.AutoSize = true; this.lblMapDone.Location = new System.Drawing.Point(12, 36); this.lblMapDone.Name = "lblMapDone"; this.lblMapDone.Text = "● 完成信号：DO1";
            this.lblMapOk.AutoSize = true; this.lblMapOk.Location = new System.Drawing.Point(12, 62); this.lblMapOk.Name = "lblMapOk"; this.lblMapOk.Text = "● OK 信号：DO2";
            this.lblMapNg.AutoSize = true; this.lblMapNg.Location = new System.Drawing.Point(12, 88); this.lblMapNg.Name = "lblMapNg"; this.lblMapNg.Text = "● NG 信号：DO3";
            this.lblMapRx.AutoSize = true; this.lblMapRx.Location = new System.Drawing.Point(12, 114); this.lblMapRx.Name = "lblMapRx"; this.lblMapRx.Text = "● 机器人 X：R1";
            this.lblMapRy.AutoSize = true; this.lblMapRy.Location = new System.Drawing.Point(12, 140); this.lblMapRy.Name = "lblMapRy"; this.lblMapRy.Text = "● 机器人 Y：R2";
            this.lblMapRa.AutoSize = true; this.lblMapRa.Location = new System.Drawing.Point(12, 166); this.lblMapRa.Name = "lblMapRa"; this.lblMapRa.Text = "● 机器人 A：R3";
            this.lblCommState.AutoSize = true; this.lblCommState.Location = new System.Drawing.Point(230, 10); this.lblCommState.Name = "lblCommState"; this.lblCommState.Text = "未连接";
            this.lblLogHeader.Dock = System.Windows.Forms.DockStyle.Fill; this.lblLogHeader.Name = "lblLogHeader"; this.lblLogHeader.Text = "日志窗口"; this.lblLogHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None; this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill; this.rtbLog.Name = "rtbLog"; this.rtbLog.ReadOnly = true; this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.connFlow.Controls.Add(this.btnConnPlc);
            this.connFlow.Controls.Add(this.btnConnRobot);
            this.connFlow.Controls.Add(this.btnRefresh);
            this.connFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connFlow.Name = "connFlow";
            this.btnConnPlc.Name = "btnConnPlc"; this.btnConnPlc.Size = new System.Drawing.Size(100, 36); this.btnConnPlc.Text = "连接PLC";
            this.btnConnRobot.Name = "btnConnRobot"; this.btnConnRobot.Size = new System.Drawing.Size(104, 36); this.btnConnRobot.Text = "连接机器人";
            this.btnRefresh.Name = "btnRefresh"; this.btnRefresh.Size = new System.Drawing.Size(100, 36); this.btnRefresh.Text = "刷新状态";
            //
            // PageTrace
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutTrace);
            this.Name = "PageTrace";
            this.Size = new System.Drawing.Size(1080, 400);
            this.layoutTrace.ResumeLayout(false);
            this.panelTL.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.flowTraceBtns.ResumeLayout(false);
            this.panelTR.ResumeLayout(false);
            this.panelMap.ResumeLayout(false);
            this.panelMap.PerformLayout();
            this.connFlow.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutTrace;
        private System.Windows.Forms.TableLayoutPanel panelTL;
        private System.Windows.Forms.Label lblResultsHeader;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.FlowLayoutPanel flowTraceBtns;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnExportLog;
        private System.Windows.Forms.Button btnClearRec;
        private System.Windows.Forms.Button btnStepTrace;
        private System.Windows.Forms.TableLayoutPanel panelTR;
        private System.Windows.Forms.Label lblMapHeader;
        private System.Windows.Forms.Panel panelMap;
        private System.Windows.Forms.Label lblMapTrigger;
        private System.Windows.Forms.Label lblMapDone;
        private System.Windows.Forms.Label lblMapOk;
        private System.Windows.Forms.Label lblMapNg;
        private System.Windows.Forms.Label lblMapRx;
        private System.Windows.Forms.Label lblMapRy;
        private System.Windows.Forms.Label lblMapRa;
        private System.Windows.Forms.Label lblCommState;
        private System.Windows.Forms.Label lblLogHeader;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.FlowLayoutPanel connFlow;
        private System.Windows.Forms.Button btnConnPlc;
        private System.Windows.Forms.Button btnConnRobot;
        private System.Windows.Forms.Button btnRefresh;
    }
}
