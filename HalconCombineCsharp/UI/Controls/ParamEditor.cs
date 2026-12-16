#nullable disable
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using HalconCombineCsharp.attrs;
using HalconCombineCsharp.Algorithm.Steps;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>
    /// 参数编辑器（按参数类型显式渲染）：
    /// - Threshold(二值化)：最小/最大灰度 滑块+数值，且 最小≤最大
    /// - Feature(特征筛选)：特征名/操作符 下拉 + Min/Max 数值，最小≤最大
    /// - Radius(形态学)：滑块+数值
    /// - BlobParam：面积范围/圆度/矩形度/孔洞/形态学类型 下拉/核
    /// - ShapeMatchParam：模板路径+选择、匹配分数滑块、角度
    /// - MeasureParam：Sigma/边缘阈值/极性/选择
    /// 未知类型回退到反射式编辑。改动都回调 onChanged。
    /// </summary>
    public static class ParamEditor
    {
        public static Control Build(object p, Action onChanged)
        {
            var host = Host();
            if (p == null) { host.Controls.Add(Msg("该节点无可编辑参数")); return host; }

            switch (p)
            {
                case Threshold t: BuildThreshold(host, t, onChanged); break;
                case Feature f: BuildFeature(host, f, onChanged); break;
                case Radius r: BuildRadius(host, r, onChanged); break;
                case BlobParam b: BuildBlob(host, b, onChanged); break;
                case ShapeMatchParam s: BuildShapeMatch(host, s, onChanged); break;
                case MeasureParam m: BuildMeasure(host, m, onChanged); break;
                case ConnectionParam c: BuildConnection(host, c, onChanged); break;
                case ReduceDomainParam rd: BuildReduceDomain(host, rd, onChanged); break;
                case DerivateGaussParam dg: BuildDerivateGauss(host, dg, onChanged); break;
                case FillUpParam fu: BuildFillUp(host, fu, onChanged); break;
                case DifferenceParam df: BuildDifference(host, df, onChanged); break;
                case RegionCountJudgeParam rj: BuildRegionCountJudge(host, rj, onChanged); break;
                default: BuildReflection(host, p, onChanged); break;
            }
            if (host.Controls.Count == 0) host.Controls.Add(Msg("该节点无可编辑参数"));
            return host;
        }

        // ---------------- 控件工厂 ----------------
        private static FlowLayoutPanel Host() => new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, BackColor = Theme.Panel, Padding = new Padding(8, 4, 0, 0)
        };
        private static Label Msg(string s) => new Label { Text = s, ForeColor = Theme.SubText, AutoSize = true };

        private static Panel Row(string name)
        {
            var row = new Panel { Width = 480, Height = 34, Margin = new Padding(0, 2, 0, 2) };
            row.Controls.Add(new Label { Text = name, ForeColor = Theme.Text, AutoSize = true, Location = new Point(0, 8), Width = 110 });
            return row;
        }
        private static NumericUpDown Nud(decimal min, decimal max, decimal val, decimal step, int dec)
        {
            return new NumericUpDown
            {
                Left = 116, Top = 5, Width = 100, Minimum = min, Maximum = max,
                Increment = step, DecimalPlaces = dec, Value = ClampDec(val, min, max)
            };
        }
        private static TrackBar Trk(int min, int max, int val)
        {
            return new TrackBar
            {
                Left = 116, Top = 0, Width = 250, Minimum = min, Maximum = max,
                Value = Math.Max(min, Math.Min(max, val)), TickStyle = TickStyle.None,
                AutoSize = false, Height = 28
            };
        }
        private static Label Val(string text) => new Label { Text = text, ForeColor = Theme.Text, AutoSize = true, Location = new Point(372, 8), Width = 70 };

        private static ComboBox Cmb(string[] items, string cur)
        {
            var cb = new ComboBox { Left = 116, Top = 3, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items);
            int idx = Array.IndexOf(items, cur);
            cb.SelectedIndex = idx >= 0 ? idx : 0;
            return cb;
        }

        private static decimal ClampDec(decimal v, decimal lo, decimal hi) => v < lo ? lo : (v > hi ? hi : v);

        // ---------------- 二值化 Threshold ----------------
        private static void BuildThreshold(FlowLayoutPanel host, Threshold t, Action onChanged)
        {
            bool guard = false;
            var rMin = Row("最小灰度"); var rMax = Row("最大灰度");
            var tbMin = Trk(0, 255, (int)Math.Round(t.MinGray));
            var nudMin = Nud(0, 255, (decimal)t.MinGray, 1, 0);
            var tbMax = Trk(0, 255, (int)Math.Round(t.MaxGray));
            var nudMax = Nud(0, 255, (decimal)t.MaxGray, 1, 0);

            void Apply(bool fromMin)
            {
                if (guard) return; guard = true;
                int mn = tbMin.Value, mx = tbMax.Value;
                if (fromMin && mn > mx) { mx = mn; tbMax.Value = mx; nudMax.Value = mx; }
                if (!fromMin && mx < mn) { mn = mx; tbMin.Value = mn; nudMin.Value = mn; }
                t.MinGray = mn; t.MaxGray = mx;
                nudMin.Value = mn; nudMax.Value = mx;
                guard = false; onChanged?.Invoke();
            }
            tbMin.ValueChanged += (s, e) => { if (guard) return; nudMin.Value = tbMin.Value; Apply(true); };
            nudMin.ValueChanged += (s, e) => { if (guard) return; tbMin.Value = (int)nudMin.Value; Apply(true); };
            tbMax.ValueChanged += (s, e) => { if (guard) return; nudMax.Value = tbMax.Value; Apply(false); };
            nudMax.ValueChanged += (s, e) => { if (guard) return; tbMax.Value = (int)nudMax.Value; Apply(false); };

            rMin.Controls.Add(tbMin); rMin.Controls.Add(nudMin);
            rMax.Controls.Add(tbMax); rMax.Controls.Add(nudMax);
            host.Controls.Add(rMin); host.Controls.Add(rMax);

            AddTextRow(host, "输入图像 key", t.InputImage, v => { t.InputImage = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出区域 key", t.OutputRegion, v => { t.OutputRegion = v; onChanged?.Invoke(); });
        }

        // ---------------- 特征筛选 Feature ----------------
        private static void BuildFeature(FlowLayoutPanel host, Feature f, Action onChanged)
        {
            var rName = Row("特征名");
            var cbName = Cmb(new[] { "area", "circularity", "roundness", "rectangularity", "row", "column", "row1", "column1" }, f.FeatureName);
            cbName.SelectedIndexChanged += (s, e) => { f.FeatureName = cbName.SelectedItem.ToString(); onChanged?.Invoke(); };
            rName.Controls.Add(cbName);

            var rOp = Row("操作符");
            var cbOp = Cmb(new[] { "and", "or" }, f.Operation);
            cbOp.SelectedIndexChanged += (s, e) => { f.Operation = cbOp.SelectedItem.ToString(); onChanged?.Invoke(); };
            rOp.Controls.Add(cbOp);

            host.Controls.Add(rName); host.Controls.Add(rOp);
            AddMinMaxRows(host, "最小值", "最大值", f.Min, f.Max, -1000000m, 1000000m, 2,
                (a, b) => { f.Min = a; f.Max = b; onChanged?.Invoke(); });

            // 第二特征（可选）
            var rF2 = Row("特征2(可无)");
            var opts = new[] { "(无)", "area", "circularity", "roundness", "rectangularity", "row", "column", "row1", "column1" };
            var cbF2 = Cmb(opts, string.IsNullOrEmpty(f.Feature2Name) ? "(无)" : f.Feature2Name);
            cbF2.SelectedIndexChanged += (s, e) =>
            {
                string v = cbF2.SelectedItem.ToString();
                f.Feature2Name = v == "(无)" ? "" : v;
                onChanged?.Invoke();
            };
            rF2.Controls.Add(cbF2);
            host.Controls.Add(rF2);
            AddMinMaxRows(host, "特征2下限", "特征2上限", f.Feature2Min, f.Feature2Max, -1000000m, 1000000m, 2,
                (a, b) => { f.Feature2Min = a; f.Feature2Max = b; onChanged?.Invoke(); });

            AddTextRow(host, "输入区域 key", f.InputRegion, v => { f.InputRegion = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出区域 key", f.OutputRegion, v => { f.OutputRegion = v; onChanged?.Invoke(); });
        }

        // ---------------- 形态学 Radius ----------------
        private static void BuildRadius(FlowLayoutPanel host, Radius r, Action onChanged)
        {
            var row = Row("开运算半径");
            var trk = Trk(1, 100, (int)Math.Round(r.RadiusValue));
            var val = Val(r.RadiusValue.ToString("F1"));
            trk.ValueChanged += (s, e) => { r.RadiusValue = trk.Value; val.Text = trk.Value.ToString("F1"); onChanged?.Invoke(); };
            row.Controls.Add(trk); row.Controls.Add(val);
            host.Controls.Add(row);
        }

        // ---------------- Blob ----------------
        private static void BuildBlob(FlowLayoutPanel host, BlobParam b, Action onChanged)
        {
            AddMinMaxRows(host, "面积下限", "面积上限", b.AreaMin, b.AreaMax, 0m, 100000000m, 0,
                (a, c) => { b.AreaMin = a; b.AreaMax = c; onChanged?.Invoke(); });

            AddUnitSlider(host, "圆度下限", b.RoundnessMin, v => { b.RoundnessMin = v; onChanged?.Invoke(); });
            AddUnitSlider(host, "矩形度下限", b.RectMin, v => { b.RectMin = v; onChanged?.Invoke(); });

            var rHole = Row("最大孔洞数");
            var nudHole = Nud(0, 1000, b.HoleMaxCount, 1, 0);
            nudHole.ValueChanged += (s, e) => { b.HoleMaxCount = (int)nudHole.Value; onChanged?.Invoke(); };
            rHole.Controls.Add(nudHole);

            var rType = Row("形态学类型");
            var cbType = Cmb(new[] { "None", "Opening", "Closing", "Erosion", "Dilation" }, b.MorphType);
            cbType.SelectedIndexChanged += (s, e) => { b.MorphType = cbType.SelectedItem.ToString(); onChanged?.Invoke(); };
            rType.Controls.Add(cbType);

            var rK = Row("结构元半径");
            var nudK = Nud(1, 101, b.MorphKernel, 2, 0);
            nudK.ValueChanged += (s, e) => { b.MorphKernel = (int)nudK.Value; onChanged?.Invoke(); };
            rK.Controls.Add(nudK);

            host.Controls.Add(rHole); host.Controls.Add(rType); host.Controls.Add(rK);

            AddIntRow(host, "期望数量下限", 0, 100000, b.ExpectedMin, v => { b.ExpectedMin = v; onChanged?.Invoke(); });
            AddIntRow(host, "期望数量上限", -1, 100000, b.ExpectedMax, v => { b.ExpectedMax = v; onChanged?.Invoke(); });
            AddIntRow(host, "允许NG数", -1, 100000, b.AllowedNg, v => { b.AllowedNg = v; onChanged?.Invoke(); });
        }

        // ---------------- 模板匹配 ----------------
        private static void BuildShapeMatch(FlowLayoutPanel host, ShapeMatchParam p, Action onChanged)
        {
            var rPath = Row("模板文件");
            var tb = new TextBox { Left = 116, Top = 5, Width = 240, Text = p.ModelPath ?? "" };
            tb.TextChanged += (s, e) => { p.ModelPath = tb.Text; onChanged?.Invoke(); };
            var btn = new Button { Text = "选择", Left = 362, Top = 4, Width = 56, Height = 24 };
            btn.Click += (s, e) =>
            {
                using (var d = new OpenFileDialog { Filter = "Shape 模板|*.shm|所有文件|*.*" })
                    if (d.ShowDialog() == DialogResult.OK) tb.Text = d.FileName;
            };
            rPath.Controls.Add(tb); rPath.Controls.Add(btn);

            AddUnitSlider(host, "匹配分数", p.MinScore, v => { p.MinScore = v; onChanged?.Invoke(); });

            AddIntRow(host, "最多个数", 1, 100, p.NumMatches, v => { p.NumMatches = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "起始角(rad)", -7, 7, p.AngleStart, 3, v => { p.AngleStart = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "角度范围(rad)", 0, 14, p.AngleExtent, 3, v => { p.AngleExtent = v; onChanged?.Invoke(); });

            host.Controls.Add(rPath);
        }

        // ---------------- 测量 ----------------
        private static void BuildMeasure(FlowLayoutPanel host, MeasureParam p, Action onChanged)
        {
            AddSimpleDoubleRow(host, "Sigma", 0.1, 50, p.Sigma, 2, v => { p.Sigma = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "边缘阈值", 1, 255, p.EdgeThreshold, 0, v => { p.EdgeThreshold = v; onChanged?.Invoke(); });

            var rT = Row("边缘极性");
            var cbT = Cmb(new[] { "all", "positive", "negative" }, p.Transition);
            cbT.SelectedIndexChanged += (s, e) => { p.Transition = cbT.SelectedItem.ToString(); onChanged?.Invoke(); };
            rT.Controls.Add(cbT);

            var rS = Row("边缘选择");
            var cbS = Cmb(new[] { "first", "last", "all" }, p.Select);
            cbS.SelectedIndexChanged += (s, e) => { p.Select = cbS.SelectedItem.ToString(); onChanged?.Invoke(); };
            rS.Controls.Add(cbS);

            host.Controls.Add(rT); host.Controls.Add(rS);

            AddSimpleDoubleRow(host, "目标值(px)", 0, 100000, p.Target, 3, v => { p.Target = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "公差±(px·>0判定)", 0, 100000, p.Tolerance, 3, v => { p.Tolerance = v; onChanged?.Invoke(); });
        }

        // ---------------- 通用小件 ----------------
        private static void AddMinMaxRows(FlowLayoutPanel host, string la, string lb,
            double a, double b, decimal min, decimal max, int dec, Action<double, double> set)
        {
            bool guard = false;
            var rA = Row(la); var rB = Row(lb);
            var nA = Nud(min, max, (decimal)a, 0.1m, dec);
            var nB = Nud(min, max, (decimal)b, 0.1m, dec);
            nA.ValueChanged += (s, e) =>
            {
                if (guard) return; guard = true;
                if (nA.Value > nB.Value) nB.Value = ClampDec(nA.Value, min, max);
                set((double)nA.Value, (double)nB.Value); guard = false;
            };
            nB.ValueChanged += (s, e) =>
            {
                if (guard) return; guard = true;
                if (nB.Value < nA.Value) nA.Value = ClampDec(nB.Value, min, max);
                set((double)nA.Value, (double)nB.Value); guard = false;
            };
            rA.Controls.Add(nA); rB.Controls.Add(nB);
            host.Controls.Add(rA); host.Controls.Add(rB);
        }

        private static void AddUnitSlider(FlowLayoutPanel host, string name, double val0, Action<double> set)
        {
            var row = Row(name);
            int iv = (int)Math.Round(Math.Max(0, Math.Min(1, val0)) * 100);
            var trk = Trk(0, 100, iv);
            var val = Val(val0.ToString("F2"));
            trk.ValueChanged += (s, e) => { double v = trk.Value / 100.0; val.Text = v.ToString("F2"); set(v); };
            row.Controls.Add(trk); row.Controls.Add(val);
            host.Controls.Add(row);
        }

        private static void AddIntRow(FlowLayoutPanel host, string name, int min, int max, int val0, Action<int> set)
        {
            var row = Row(name);
            var nud = Nud(min, max, val0, 1, 0);
            nud.ValueChanged += (s, e) => set((int)nud.Value);
            row.Controls.Add(nud);
            host.Controls.Add(row);
        }

        private static void AddSimpleDoubleRow(FlowLayoutPanel host, string name, double min, double max,
            double val0, int dec, Action<double> set)
        {
            var row = Row(name);
            var nud = Nud((decimal)min, (decimal)max, (decimal)val0, 0.1m, dec);
            nud.ValueChanged += (s, e) => set((double)nud.Value);
            row.Controls.Add(nud);
            host.Controls.Add(row);
        }

        // ---------------- 可配置端口节点 ----------------
        private static void AddTextRow(FlowLayoutPanel host, string name, string val, Action<string> set)
        {
            var row = Row(name);
            var tb = new TextBox { Left = 116, Top = 5, Width = 240, Text = val ?? "" };
            tb.TextChanged += (s, e) => set(tb.Text);
            row.Controls.Add(tb);
            host.Controls.Add(row);
        }

        private static void BuildConnection(FlowLayoutPanel host, ConnectionParam c, Action onChanged)
        {
            AddTextRow(host, "输入区域 key", c.InputRegion, v => { c.InputRegion = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出区域 key", c.OutputRegion, v => { c.OutputRegion = v; onChanged?.Invoke(); });
        }

        private static void BuildReduceDomain(FlowLayoutPanel host, ReduceDomainParam rd, Action onChanged)
        {
            AddTextRow(host, "输入图像 key", rd.InputImage, v => { rd.InputImage = v; onChanged?.Invoke(); });
            AddTextRow(host, "输入区域 key", rd.InputRegion, v => { rd.InputRegion = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出图像 key", rd.OutputImage, v => { rd.OutputImage = v; onChanged?.Invoke(); });
        }

        private static void BuildDerivateGauss(FlowLayoutPanel host, DerivateGaussParam dg, Action onChanged)
        {
            AddTextRow(host, "输入图像 key", dg.InputImage, v => { dg.InputImage = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出图像 key", dg.OutputImage, v => { dg.OutputImage = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "Sigma", 0.1, 50, dg.Sigma, 1, v => { dg.Sigma = v; onChanged?.Invoke(); });
            var r = Row("Component");
            var cb = Cmb(new[] { "gradient", "none", "x", "y", "laplace" }, dg.Component);
            cb.SelectedIndexChanged += (s, e) => { dg.Component = cb.SelectedItem.ToString(); onChanged?.Invoke(); };
            r.Controls.Add(cb); host.Controls.Add(r);
        }

        private static void BuildFillUp(FlowLayoutPanel host, FillUpParam fu, Action onChanged)
        {
            AddTextRow(host, "输入区域 key", fu.InputRegion, v => { fu.InputRegion = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出区域 key", fu.OutputRegion, v => { fu.OutputRegion = v; onChanged?.Invoke(); });
        }

        private static void BuildDifference(FlowLayoutPanel host, DifferenceParam df, Action onChanged)
        {
            AddTextRow(host, "输入区域1 key", df.InputRegion1, v => { df.InputRegion1 = v; onChanged?.Invoke(); });
            AddTextRow(host, "输入区域2 key", df.InputRegion2, v => { df.InputRegion2 = v; onChanged?.Invoke(); });
            AddTextRow(host, "输出区域 key", df.OutputRegion, v => { df.OutputRegion = v; onChanged?.Invoke(); });
        }

        private static void BuildRegionCountJudge(FlowLayoutPanel host, RegionCountJudgeParam rj, Action onChanged)
        {
            AddTextRow(host, "输入区域 key", rj.InputRegion, v => { rj.InputRegion = v; onChanged?.Invoke(); });
            AddTextRow(host, "测量名", rj.Name, v => { rj.Name = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "下限", 0, 100000, rj.Lower, 0, v => { rj.Lower = v; onChanged?.Invoke(); });
            AddSimpleDoubleRow(host, "上限", 0, 100000, rj.Upper, 0, v => { rj.Upper = v; onChanged?.Invoke(); });
        }

        // ---------------- 兜底：反射式（未知参数类型） ----------------
        private static void BuildReflection(FlowLayoutPanel host, object param, Action onChanged)
        {
            var props = param.GetType().GetProperties().Where(p => p.CanRead && p.CanWrite).ToArray();
            foreach (var pi in props)
            {
                if (pi.PropertyType == typeof(string)) host.Controls.Add(StringRow(param, pi, onChanged));
                else if (pi.PropertyType == typeof(double)) host.Controls.Add(DoubleRow(param, pi, onChanged));
                else if (pi.PropertyType == typeof(int)) host.Controls.Add(IntRow(param, pi, onChanged));
            }
        }

        private static Control StringRow(object obj, PropertyInfo pi, Action onChanged)
        {
            var row = Row(pi.Name);
            var tb = new TextBox { Left = 116, Top = 5, Width = 240, Text = pi.GetValue(obj) as string ?? "" };
            tb.TextChanged += (s, e) => { pi.SetValue(obj, tb.Text); onChanged?.Invoke(); };
            row.Controls.Add(tb);
            return row;
        }
        private static Control DoubleRow(object obj, PropertyInfo pi, Action onChanged)
        {
            double v = (double)pi.GetValue(obj);
            var row = Row(pi.Name);
            var nud = Nud(-100000, 100000, (decimal)v, 0.1m, 3);
            nud.ValueChanged += (s, e) => { pi.SetValue(obj, (double)nud.Value); onChanged?.Invoke(); };
            row.Controls.Add(nud);
            return row;
        }
        private static Control IntRow(object obj, PropertyInfo pi, Action onChanged)
        {
            int v = (int)pi.GetValue(obj);
            var row = Row(pi.Name);
            var nud = Nud(0, 1000000, v, 1, 0);
            nud.ValueChanged += (s, e) => { pi.SetValue(obj, (int)nud.Value); onChanged?.Invoke(); };
            row.Controls.Add(nud);
            return row;
        }
    }
}
