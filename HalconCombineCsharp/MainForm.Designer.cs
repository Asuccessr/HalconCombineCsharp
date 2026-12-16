namespace HalconCombineCsharp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.layoutOuter = new System.Windows.Forms.TableLayoutPanel();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCamera = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.panelStatus = new System.Windows.Forms.TableLayoutPanel();
            this.flowRecipe = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTopRecipe = new System.Windows.Forms.Label();
            this.cboRecipe = new System.Windows.Forms.ComboBox();
            this.flowLamps = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLampCam = new System.Windows.Forms.Label();
            this.lblLampPlc = new System.Windows.Forms.Label();
            this.lblLampRobot = new System.Windows.Forms.Label();
            this.lblLampRun = new System.Windows.Forms.Label();
            this.flowRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCycleTop = new System.Windows.Forms.Label();
            this.lblYieldTop = new System.Windows.Forms.Label();
            this.layoutRoot = new System.Windows.Forms.TableLayoutPanel();
            this.layoutImages = new System.Windows.Forms.TableLayoutPanel();
            this.hwSource = new HalconDotNet.HSmartWindowControl();
            this.hwResult = new HalconDotNet.HSmartWindowControl();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabInspect = new System.Windows.Forms.TabPage();
            this.tabRecipe = new System.Windows.Forms.TabPage();
            this.tabDebug = new System.Windows.Forms.TabPage();
            this.tabTrace = new System.Windows.Forms.TabPage();
            this.layoutOuter.SuspendLayout();
            this.menuMain.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.flowRecipe.SuspendLayout();
            this.flowLamps.SuspendLayout();
            this.flowRight.SuspendLayout();
            this.layoutRoot.SuspendLayout();
            this.layoutImages.SuspendLayout();
            this.tabs.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutOuter：菜单 / 全局状态栏 / 内容
            //
            this.layoutOuter.ColumnCount = 1;
            this.layoutOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutOuter.Controls.Add(this.menuMain, 0, 0);
            this.layoutOuter.Controls.Add(this.panelStatus, 0, 1);
            this.layoutOuter.Controls.Add(this.layoutRoot, 0, 2);
            this.layoutOuter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutOuter.Name = "layoutOuter";
            this.layoutOuter.RowCount = 3;
            this.layoutOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.layoutOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.layoutOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // menuMain
            //
            this.menuMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSystem, this.menuCamera, this.menuRecipe, this.menuTools, this.menuView, this.menuHelp});
            this.menuMain.Name = "menuMain";
            this.menuSystem.Name = "menuSystem"; this.menuSystem.Text = "系统";
            this.menuCamera.Name = "menuCamera"; this.menuCamera.Text = "相机";
            this.menuRecipe.Name = "menuRecipe"; this.menuRecipe.Text = "配方";
            this.menuTools.Name = "menuTools"; this.menuTools.Text = "工具";
            this.menuView.Name = "menuView"; this.menuView.Text = "视图";
            this.menuHelp.Name = "menuHelp"; this.menuHelp.Text = "帮助";
            //
            // panelStatus：左配方下拉 / 中4灯 / 右节拍良率
            //
            this.panelStatus.ColumnCount = 3;
            this.panelStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.panelStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.panelStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.panelStatus.Controls.Add(this.flowRecipe, 0, 0);
            this.panelStatus.Controls.Add(this.flowLamps, 1, 0);
            this.panelStatus.Controls.Add(this.flowRight, 2, 0);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.RowCount = 1;
            this.panelStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // flowRecipe
            //
            this.flowRecipe.Controls.Add(this.lblTopRecipe);
            this.flowRecipe.Controls.Add(this.cboRecipe);
            this.flowRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRecipe.Name = "flowRecipe";
            this.flowRecipe.Padding = new System.Windows.Forms.Padding(8, 7, 0, 0);
            this.lblTopRecipe.AutoSize = true;
            this.lblTopRecipe.Name = "lblTopRecipe";
            this.lblTopRecipe.Text = "当前配方：";
            this.lblTopRecipe.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboRecipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRecipe.Name = "cboRecipe";
            this.cboRecipe.Size = new System.Drawing.Size(180, 25);
            //
            // flowLamps
            //
            this.flowLamps.Controls.Add(this.lblLampCam);
            this.flowLamps.Controls.Add(this.lblLampPlc);
            this.flowLamps.Controls.Add(this.lblLampRobot);
            this.flowLamps.Controls.Add(this.lblLampRun);
            this.flowLamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLamps.Name = "flowLamps";
            this.flowLamps.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.lblLampCam.AutoSize = true; this.lblLampCam.Name = "lblLampCam"; this.lblLampCam.Text = "● 相机"; this.lblLampCam.Margin = new System.Windows.Forms.Padding(6, 6, 10, 0);
            this.lblLampPlc.AutoSize = true; this.lblLampPlc.Name = "lblLampPlc"; this.lblLampPlc.Text = "● PLC"; this.lblLampPlc.Margin = new System.Windows.Forms.Padding(6, 6, 10, 0);
            this.lblLampRobot.AutoSize = true; this.lblLampRobot.Name = "lblLampRobot"; this.lblLampRobot.Text = "● 机器人"; this.lblLampRobot.Margin = new System.Windows.Forms.Padding(6, 6, 10, 0);
            this.lblLampRun.AutoSize = true; this.lblLampRun.Name = "lblLampRun"; this.lblLampRun.Text = "● 待机"; this.lblLampRun.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            //
            // flowRight
            //
            this.flowRight.Controls.Add(this.lblYieldTop);
            this.flowRight.Controls.Add(this.lblCycleTop);
            this.flowRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowRight.Name = "flowRight";
            this.flowRight.Padding = new System.Windows.Forms.Padding(0, 7, 10, 0);
            this.lblCycleTop.AutoSize = true; this.lblCycleTop.Name = "lblCycleTop"; this.lblCycleTop.Text = "节拍 - ms"; this.lblCycleTop.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);
            this.lblYieldTop.AutoSize = true; this.lblYieldTop.Name = "lblYieldTop"; this.lblYieldTop.Text = "良率 -%"; this.lblYieldTop.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            //
            // layoutImages（全局双图像窗）
            //
            this.layoutImages.ColumnCount = 2;
            this.layoutImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.layoutImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.layoutImages.Controls.Add(this.hwSource, 0, 0);
            this.layoutImages.Controls.Add(this.hwResult, 1, 0);
            this.layoutImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutImages.Name = "layoutImages";
            this.layoutImages.RowCount = 1;
            this.layoutImages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.hwSource.BackColor = System.Drawing.Color.Black; this.hwSource.Dock = System.Windows.Forms.DockStyle.Fill; this.hwSource.Name = "hwSource";
            this.hwResult.BackColor = System.Drawing.Color.Black; this.hwResult.Dock = System.Windows.Forms.DockStyle.Fill; this.hwResult.Name = "hwResult";
            //
            // tab pages（内容运行时加入）
            //
            this.tabInspect.Name = "tabInspect"; this.tabInspect.Padding = new System.Windows.Forms.Padding(3); this.tabInspect.Text = "在线检测";
            this.tabRecipe.Name = "tabRecipe"; this.tabRecipe.Padding = new System.Windows.Forms.Padding(3); this.tabRecipe.Text = "配方链路配置";
            this.tabDebug.Name = "tabDebug"; this.tabDebug.Padding = new System.Windows.Forms.Padding(3); this.tabDebug.Text = "算法调试";
            this.tabTrace.Name = "tabTrace"; this.tabTrace.Padding = new System.Windows.Forms.Padding(3); this.tabTrace.Text = "通讯与结果";
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabInspect);
            this.tabs.Controls.Add(this.tabRecipe);
            this.tabs.Controls.Add(this.tabDebug);
            this.tabs.Controls.Add(this.tabTrace);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            //
            // layoutRoot：图像区 / Tab 区 = 5:5
            //
            this.layoutRoot.ColumnCount = 1;
            this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutRoot.Controls.Add(this.layoutImages, 0, 0);
            this.layoutRoot.Controls.Add(this.tabs, 0, 1);
            this.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.RowCount = 2;
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.layoutOuter);
            this.MainMenuStrip = this.menuMain;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "智能视觉检测系统 - VisionStation";
            this.layoutOuter.ResumeLayout(false);
            this.layoutOuter.PerformLayout();
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.flowRecipe.ResumeLayout(false);
            this.flowRecipe.PerformLayout();
            this.flowLamps.ResumeLayout(false);
            this.flowLamps.PerformLayout();
            this.flowRight.ResumeLayout(false);
            this.flowRight.PerformLayout();
            this.layoutRoot.ResumeLayout(false);
            this.layoutImages.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutOuter;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuCamera;
        private System.Windows.Forms.ToolStripMenuItem menuRecipe;
        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.TableLayoutPanel panelStatus;
        private System.Windows.Forms.FlowLayoutPanel flowRecipe;
        private System.Windows.Forms.Label lblTopRecipe;
        private System.Windows.Forms.ComboBox cboRecipe;
        private System.Windows.Forms.FlowLayoutPanel flowLamps;
        private System.Windows.Forms.Label lblLampCam;
        private System.Windows.Forms.Label lblLampPlc;
        private System.Windows.Forms.Label lblLampRobot;
        private System.Windows.Forms.Label lblLampRun;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private System.Windows.Forms.Label lblCycleTop;
        private System.Windows.Forms.Label lblYieldTop;
        private System.Windows.Forms.TableLayoutPanel layoutRoot;
        private System.Windows.Forms.TableLayoutPanel layoutImages;
        private HalconDotNet.HSmartWindowControl hwSource;
        private HalconDotNet.HSmartWindowControl hwResult;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabInspect;
        private System.Windows.Forms.TabPage tabRecipe;
        private System.Windows.Forms.TabPage tabDebug;
        private System.Windows.Forms.TabPage tabTrace;
    }
}
