#nullable disable
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.UI;
using HalconCombineCsharp.UI.Controls;
using HalconCombineCsharp.UI.Pages;

namespace HalconCombineCsharp
{
    /// <summary>
    /// 主窗体（设计器承载）：菜单 + 全局状态栏 + 图像区/Tab（5:5）。
    /// 设计态不创建服务/页面；页面运行时动态加入 Tab。
    /// </summary>
    public partial class MainForm : Form
    {
        private VisionApp _app;
        private System.Windows.Forms.Timer _statusTimer;
        private bool _syncingCombo;

        public MainForm()
        {
            InitializeComponent();

            if (IsDesignTime()) return;

            _app = new VisionApp();
            AppServices.App = _app;
            AppServices.Source = new HWindowHost(hwSource);
            AppServices.Result = new HWindowHost(hwResult);

            Theme.InitTabs(tabs);
            AddPagesAtRuntime();
            Theme.Apply(this);
            ColorStatusBar();

            InitRecipeCombo();
            cboRecipe.SelectedIndexChanged += (s, e) =>
            {
                if (_syncingCombo || _app == null) return;
                if (cboRecipe.SelectedItem is string name)
                {
                    try { _app.LoadRecipe(name); }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            };
            _app.RecipeChanged += OnRecipeChanged;

            _statusTimer = new System.Windows.Forms.Timer { Interval = 800 };
            _statusTimer.Tick += (s, e) => UpdateStatusBar();
            _statusTimer.Start();

            Shown += OnShown;
            FormClosing += OnClosing;
        }

        private void AddPagesAtRuntime()
        {
            tabInspect.Controls.Add(new PageInspect { Dock = DockStyle.Fill });
            tabRecipe.Controls.Add(new PageRecipe { Dock = DockStyle.Fill });
            tabDebug.Controls.Add(new PageDebug { Dock = DockStyle.Fill });
            tabTrace.Controls.Add(new PageTrace { Dock = DockStyle.Fill });
        }

        private void InitRecipeCombo()
        {
            _syncingCombo = true;
            cboRecipe.Items.Clear();
            foreach (var n in _app.Recipes.List()) cboRecipe.Items.Add(n);
            if (cboRecipe.Items.Count > 0) cboRecipe.SelectedIndex = 0;
            _syncingCombo = false;
        }

        private void OnRecipeChanged()
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(new Action(OnRecipeChanged)); return; }
            _syncingCombo = true;
            var cur = _app.Current?.RecipeName;
            if (cur != null && cboRecipe.Items.Contains(cur)) cboRecipe.SelectedItem = cur;
            _syncingCombo = false;
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            if (_app == null || IsDisposed) return;

            SetLamp(lblLampCam, _app.Camera.IsConnected, "● 相机");
            SetLamp(lblLampPlc, false, "● PLC");
            SetLamp(lblLampRobot, false, "● 机器人");

            bool run = _app.Inspection.IsRunning;
            lblLampRun.Text = run ? "● 运行中" : "● 待机";
            lblLampRun.ForeColor = run ? Theme.Ok : Theme.SubText;

            var hist = _app.Inspection.GetHistory();
            lblCycleTop.Text = hist.Count > 0 ? $"节拍 {hist[hist.Count - 1].CostMs} ms" : "节拍 - ms";
            lblYieldTop.Text = $"良率 {_app.Stats.Yield * 100:F1}%";
        }

        private static void SetLamp(Label lamp, bool on, string text)
        {
            lamp.Text = text;
            lamp.ForeColor = on ? Theme.Ok : Theme.SubText;
        }

        private void ColorStatusBar()
        {
            lblTopRecipe.ForeColor = Theme.SubText;
            cboRecipe.ForeColor = Theme.Text;
            cboRecipe.BackColor = Theme.Panel;
            lblCycleTop.ForeColor = Theme.SubText;
            lblYieldTop.ForeColor = Theme.Accent;
        }

        private static bool IsDesignTime()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            try
            {
                return string.Equals(Process.GetCurrentProcess().ProcessName, "devenv",
                                     StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private void OnShown(object sender, EventArgs e)
        {
            if (_app == null) return;
            var list = _app.Recipes.List();
            if (list.Count > 0) _app.LoadRecipe(list[0]);
            UpdateStatusBar();
        }

        private void OnClosing(object sender, FormClosingEventArgs e)
        {
            _statusTimer?.Stop();
            _app?.Shutdown();
        }
    }
}
