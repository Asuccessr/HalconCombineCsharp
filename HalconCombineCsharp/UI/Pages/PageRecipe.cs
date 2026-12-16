#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI.Pages
{
    /// <summary>配方链路页（对齐图2）：左配方列表；右链路表 + 上移下移/应用 + 链路参数。</summary>
    public partial class PageRecipe : UserControl
    {
        private VisionApp _app;
        private RecipeModel _editing;
        private readonly List<StepConfig> _rows = new List<StepConfig>();
        private readonly Dictionary<string, string> _nodeMap = new Dictionary<string, string>();
        private bool _wired;

        public PageRecipe()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (AppServices.App == null) return;   // 设计器/未装配时直接退出
            if (_wired) return;
            _wired = true;
            _app = AppServices.App;

            Theme.Apply(this);   // 页面内部控件套深色，保证文字可读
            ColorLabels();

            InitGrid();
            lstRecipe.SelectedIndexChanged += (s, ev) => LoadSelected();
            dgvSteps.CellClick += (s, ev) => { if (ev.RowIndex >= 0) EditRow(ev.RowIndex); };
            btnNew.Click += (s, ev) => NewRecipe();
            btnSaveAs.Click += (s, ev) => SaveAs();
            btnDel.Click += (s, ev) => DeleteRecipe();
            btnLoad.Click += (s, ev) => LoadToApp();
            btnUp.Click += (s, ev) => MoveRow(-1);
            btnDown.Click += (s, ev) => MoveRow(1);
            btnApply.Click += (s, ev) => Apply();
            btnAddNode.Click += (s, ev) => AddNode();

            PopulateAddCombo();
            _app.RecipeChanged += RefreshList;
            RefreshList();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_wired && _app != null) _app.RecipeChanged -= RefreshList;
            base.OnHandleDestroyed(e);
        }

        /// <summary>标题用青蓝、正文/链路预览用白色，避免深底黑字看不清。</summary>
        private void ColorLabels()
        {
            lblListHeader.ForeColor = Theme.Accent;
            lblChainHeader.ForeColor = Theme.Accent;
            lblParamHeader.ForeColor = Theme.Text;
            lblChain.ForeColor = Theme.Text;
            lstRecipe.BackColor = Theme.Panel;
            lstRecipe.ForeColor = Theme.Text;
        }

        private void InitGrid()
        {
            if (dgvSteps.Columns.Count > 0) return;
            dgvSteps.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "启用", FillWeight = 12, Name = "colEnabled" });
            dgvSteps.Columns.Add("order", "顺序");
            dgvSteps.Columns.Add("node", "节点");
            dgvSteps.Columns.Add("name", "名称");
            dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>把可用节点填进"新增节点"下拉（显示名 → NodeId 映射）。</summary>
        private void PopulateAddCombo()
        {
            _nodeMap.Clear();
            cboAddNode.Items.Clear();
            foreach (var id in StepRegistry.AllIds)
            {
                string disp;
                try { disp = StepRegistry.Create(id).DisplayName; } catch { disp = id; }
                if (_nodeMap.ContainsKey(disp)) disp = $"{disp}({id})";
                _nodeMap[disp] = id;
                cboAddNode.Items.Add(disp);
            }
            if (cboAddNode.Items.Count > 0) cboAddNode.SelectedIndex = 0;
        }

        /// <summary>在当前配方链路末尾追加一个节点（默认参数），点"应用链路"落盘。</summary>
        private void AddNode()
        {
            if (_editing == null) { MessageBox.Show("请先选择配方"); return; }
            var disp = cboAddNode.SelectedItem as string;
            if (string.IsNullOrEmpty(disp) || !_nodeMap.TryGetValue(disp, out var nodeId)) return;

            IAlgorithmStep step;
            try { step = StepRegistry.Create(nodeId); }
            catch (Exception ex) { MessageBox.Show(ex.Message); return; }

            var cfg = new StepConfig { NodeId = nodeId, Order = _rows.Count + 1, Enabled = true, Param = Parse(step.SaveParam() ?? "{}") };
            _rows.Add(cfg);
            Populate();
            int idx = _rows.Count - 1;
            if (idx >= 0 && idx < dgvSteps.Rows.Count) dgvSteps.CurrentCell = dgvSteps.Rows[idx].Cells[0];
            EditRow(idx);
        }

        private void RefreshList()
        {
            var cur = lstRecipe.SelectedItem?.ToString();
            lstRecipe.Items.Clear();
            foreach (var n in _app.Recipes.List()) lstRecipe.Items.Add(n);
            if (cur != null && lstRecipe.Items.Contains(cur)) lstRecipe.SelectedItem = cur;
            else if (lstRecipe.Items.Count > 0) lstRecipe.SelectedIndex = 0;
        }

        private void LoadSelected()
        {
            if (lstRecipe.SelectedItem == null) return;
            try { _editing = _app.Recipes.Load(lstRecipe.SelectedItem.ToString()); }
            catch (Exception ex) { MessageBox.Show(ex.Message); return; }

            _rows.Clear();
            _rows.AddRange(_editing.Steps);
            _rows.Sort((a, b) => a.Order.CompareTo(b.Order));
            Populate();
            if (_rows.Count > 0) EditRow(0);
            else ShowParam(null, null);
        }

        private void Populate()
        {
            dgvSteps.Rows.Clear();
            foreach (var cfg in _rows)
            {
                int i = dgvSteps.Rows.Add();
                dgvSteps.Rows[i].Cells[0].Value = cfg.Enabled;
                dgvSteps.Rows[i].Cells[1].Value = i + 1;
                dgvSteps.Rows[i].Cells[2].Value = cfg.NodeId;
                dgvSteps.Rows[i].Cells[3].Value = StepName(cfg.NodeId);
            }
            UpdateChainPreview();
        }

        private static string StepName(string nodeId)
        {
            try { return StepRegistry.Create(nodeId).DisplayName; }
            catch { return nodeId; }
        }

        private void UpdateChainPreview()
        {
            var names = new List<string>();
            foreach (var cfg in _rows) names.Add(StepName(cfg.NodeId));
            lblChain.Text = "算法链路：" + string.Join(" → ", names);
        }

        private void EditRow(int i)
        {
            if (_editing == null || i < 0 || i >= _rows.Count) return;
            var cfg = _rows[i];
            IAlgorithmStep step;
            try { step = StepRegistry.Create(cfg.NodeId); }
            catch { ShowParam(null, null); return; }

            var json = cfg.Param.ValueKind == JsonValueKind.Undefined ? "{}" : cfg.Param.GetRawText();
            step.LoadParam(json);
            var pProp = step.GetType().GetProperty("P");
            object paramObj = pProp?.GetValue(step);

            ShowParam(paramObj, () => { cfg.Param = Parse(step.SaveParam()); });
        }

        private void ShowParam(object paramObj, Action onChanged)
        {
            paramHost.Controls.Clear();
            var editor = ParamEditor.Build(paramObj, onChanged);
            editor.Dock = DockStyle.Fill;
            paramHost.Controls.Add(editor);
        }

        private static JsonElement Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) json = "{}";
            using (var doc = JsonDocument.Parse(json))
                return doc.RootElement.Clone();
        }

        private void MoveRow(int dir)
        {
            int idx = dgvSteps.CurrentRow?.Index ?? -1;
            int ni = idx + dir;
            if (idx < 0 || ni < 0 || ni >= _rows.Count) return;
            var tmp = _rows[idx]; _rows[idx] = _rows[ni]; _rows[ni] = tmp;
            Populate();
            if (ni < dgvSteps.Rows.Count) dgvSteps.CurrentCell = dgvSteps.Rows[ni].Cells[0];
            EditRow(ni);
        }

        private void Apply()
        {
            if (_editing == null) return;
            dgvSteps.EndEdit();
            for (int i = 0; i < _rows.Count && i < dgvSteps.Rows.Count; i++)
            {
                var cfg = _rows[i];
                try { cfg.Enabled = Convert.ToBoolean(dgvSteps.Rows[i].Cells[0].Value ?? true); }
                catch { cfg.Enabled = true; }
                cfg.Order = i + 1;
            }
            _editing.Steps = _rows;
            _app.Recipes.Save(_editing);
            _app.LoadRecipe(_editing.RecipeName);
            MessageBox.Show("链路已应用并保存");
        }

        private void NewRecipe()
        {
            var name = InputDialog.Show("新建配方", "新配方");
            if (string.IsNullOrWhiteSpace(name)) return;
            var r = new RecipeModel { RecipeName = name };
            r.Steps.Add(new StepConfig { NodeId = "Gray", Order = 1, Enabled = true, Param = Parse("{}") });
            _app.Recipes.Save(r);
            RefreshList();
            lstRecipe.SelectedItem = name;
        }

        private void SaveAs()
        {
            if (_editing == null) { MessageBox.Show("请先选择配方"); return; }
            var name = InputDialog.Show("另存为", _editing.RecipeName + "_副本");
            if (string.IsNullOrWhiteSpace(name)) return;
            _editing.RecipeName = name;
            _app.Recipes.Save(_editing);
            RefreshList();
            lstRecipe.SelectedItem = name;
        }

        private void DeleteRecipe()
        {
            if (lstRecipe.SelectedItem == null) return;
            var name = lstRecipe.SelectedItem.ToString();
            if (MessageBox.Show($"确定删除配方「{name}」？", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var path = Path.Combine(_app.Recipes.Dir, name + ".json");
            try { if (File.Exists(path)) File.Delete(path); } catch (Exception ex) { MessageBox.Show(ex.Message); return; }
            RefreshList();
        }

        private void LoadToApp()
        {
            if (lstRecipe.SelectedItem == null) return;
            try { _app.LoadRecipe(lstRecipe.SelectedItem.ToString()); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
