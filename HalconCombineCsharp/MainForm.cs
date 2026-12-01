using HalconCombineCsharp.attrs;
using HalconCombineCsharp.tools;
using HalconDotNet;
using System;
using System.IO;
using System.Windows.Forms;


namespace HalconCombineCsharp
{
    public partial class PG : Form
    {
        private HWindow window_handle;
        private HImage ho_Image;

        // 只保留流水线上下游需要传递的【结果变量】，中间临时区域不再放全局
        private HObject GrayImage;
        private HObject thRegions;
        private HObject ReConnections;
        private HObject selectedRegions;
        private HObject regionOpening; // 给后面仿射变换使用
        private HObject imageAffine;
        private HObject regionAffine;
        private HObject reducedImage;
        private HObject cropImage;
        //blob相关变量
        private BlobParam blobParam = new BlobParam();
        private BlobDetects blobTool = new BlobDetects();
        // 定位结果缓存（Blob / 模板匹配 共用一套输出）
        public bool bFindTarget = false;
        public double targetRow, targetCol, targetPhi;
        // 手动卡尺缓存
        public HTuple hMeasureHandle;   // 手动卡尺句柄
        public bool bUseManualCaliper = false; // true=手动卡尺模式，false=自动跟随卡尺模式
        // 模板句柄，全局缓存，只加载/训练一次，反复给 FindShapeModel 使用
        HTuple hModelID = new HTuple();
        // 标记：模板是否已经就绪
        bool bModelReady = false;
        //保存模板正式半宽半高
        private double _tplLen1;
        private double _tplLen2;
        private bool _haveTplSize;

        /// <summary>形状模板默认存放目录，训练与启动自动加载共用</summary>
        private const string ModelDir = @"E:\HALCON-24.11-Progress-Steady\Model\";

        /// <summary>默认形状模板完整路径，启动时若存在则自动加载</summary>
        private const string DefaultModelPath = ModelDir + "manual_shape.shm";

        public enum PoseSource
        {
            None,
            FromBlob,
            FromShapeMatch,
            FromManualCaliper
        }

        // 全局缓存位姿
        private PoseSource _poseSource = PoseSource.None;
        private HTuple _poseRow;
        private HTuple _poseCol;
        private HTuple _posePhi;
        private HTuple _poseLen1;
        private HTuple _poseLen2;
        private HTuple _measureHandle = new HTuple();
        private bool _haveManualCaliper = false;


        public PG()
        {
            InitializeComponent();
            Load += MainForm_Load;
        }

        #region 工具方法
        /// <summary>
        /// 切换功能：清空PropertyGrid全部事件，防止事件叠加，多个回调同时执行
        /// </summary>
        private void ClearProGEvent()
        {
            ProG.SelectedGridItemChanged -= ProG_SelectedGridItemChanged;
            ProG.PropertyValueChanged -= ProG_PropertyValueChanged;
            ProG.PropertyValueChanged -= ProG_PropertyValueChanged_Radius;
        }

        /// <summary>
        /// 安全赋值HObject：赋值前先释放旧对象，避免内存泄漏、野指针
        /// </summary>
        private void SafeAssignHObject(ref HObject globalObj, HObject newObj)
        {
            if (globalObj != null)
            {
                globalObj.Dispose();
            }
            if (newObj != null && !HObjectIsEmpty(newObj))
            {
                globalObj = newObj.CopyObj(1, -1);
            }
            else
            {
                globalObj = new HObject();
            }
        }

        /// <summary>
        /// 从 .shm 模板的伴随尺寸文件恢复模板半宽/半高。
        /// .shm 内部不保存训练时框选的 ROI 尺寸，故训练时另存同名 .txt（首行 Len1、次行 Len2）。
        /// </summary>
        /// <param name="shmPath">.shm 模板文件完整路径</param>
        /// <returns>true=成功恢复尺寸；false=伴随文件缺失或内容非法，此时不应绘制匹配框</returns>
        private bool TryLoadTplSize(string shmPath)
        {
            // 与模型文件同目录同名，仅扩展名换成 .txt
            string sizePath = Path.ChangeExtension(shmPath, ".txt");
            if (!File.Exists(sizePath))
            {
                return false;
            }

            string[] lines = File.ReadAllLines(sizePath);
            if (lines.Length < 2)
            {
                return false;
            }

            // 用 TryParse 而非 Parse：文件可能被手工改坏，解析失败应走降级分支而不是抛异常
            if (!double.TryParse(lines[0], out double len1) || !double.TryParse(lines[1], out double len2))
            {
                return false;
            }

            _tplLen1 = len1;
            _tplLen2 = len2;
            _haveTplSize = true;
            return true;
        }
        #endregion

        #region 主窗口加载后执行的逻辑
        private void MainForm_Load(object? sender, EventArgs e)
        {
            window_handle = myHsmartWindowControl1.HalconWindow;
            //注册鼠标滚轮事件
            myHsmartWindowControl1.MouseWheel += MyHsmartWindowControl1_MouseWheel;

            // 上次训练过的模板若仍存在则自动恢复，省去每次重启都要重新训练或手动加载
            if (File.Exists(DefaultModelPath))
            {
                try
                {
                    LoadTemplateFrom(DefaultModelPath);
                }
                catch (Exception ex)
                {
                    // 自动恢复只是便利功能，失败不应阻塞主窗体启动，仅记录日志供排查
                    AddLog($"自动加载模板失败：{ex.Message}");
                }
            }
        }
        #endregion

        #region 完成显示空间内的图像缩放操作
        private void MyHsmartWindowControl1_MouseWheel(object? sender, MouseEventArgs e)
        {
            myHsmartWindowControl1.HSmartWindowControl_MouseWheel(sender, e);
        }
        #endregion

        #region 采集图像（本地图像）
        private void btnGrabImage_Click(object sender, EventArgs e)
        {
            //清空控件信息
            window_handle.ClearWindow();
            //创建资源对话框
            var dialog = new OpenFileDialog();
            dialog.Filter = "图像文件|*.bmp;*.jpg;*.png;*.tif;*.jpeg";
            dialog.RestoreDirectory = true;//设置对话框是否记忆上次打开的目录
            //判断对话框是否正常打开
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //获取图像路径
                string imagePath = dialog.FileName;
                //创建halcon图像对象
                ho_Image = new HImage(imagePath);
                //显示图像
                window_handle.DispObj(ho_Image);
                //实现图像自适应窗口大小
                myHsmartWindowControl1.SetFullImagePart();
            }
        }
        #endregion

        #region 灰度化图像
        private void btnGrayImage_Click(object sender, EventArgs e)
        {
            if (ho_Image == null || HObjectIsEmpty(ho_Image))
            {
                MessageBox.Show("请先采集图像！");
                return;
            }
            HObject tempGray = new HObject();
            try
            {
                HOperatorSet.Rgb1ToGray(ho_Image, out tempGray);
                SafeAssignHObject(ref GrayImage, tempGray);
                window_handle.DispObj(GrayImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"灰度化异常：{ex.Message}");
            }
            finally
            {
                tempGray.Dispose();
            }
        }
        #endregion

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        #region 图像二值化操作
        private void btnThreshold_Click(object sender, EventArgs e)
        {
            ClearProGEvent();
            if (GrayImage == null || HObjectIsEmpty(GrayImage))
            {
                MessageBox.Show("请先灰度化！");
                return;
            }
            ProG.SelectedObject = new Threshold();
            ProG.SelectedGridItemChanged += ProG_SelectedGridItemChanged;
        }

        private void ProG_SelectedGridItemChanged(object sender, SelectedGridItemChangedEventArgs e)
        {
            var threshold = ((PropertyGrid)sender).SelectedObject as Threshold;
            if (threshold == null) return;

            var minGray = threshold.MinGray < 0 ? 0 : (threshold.MinGray > 255 ? 255 : threshold.MinGray);
            var maxGray = threshold.MaxGray < 0 ? 0 : (threshold.MaxGray > 255 ? 255 : threshold.MaxGray);
            minGray = Math.Min(minGray, maxGray);
            threshold.MinGray = minGray;
            threshold.MaxGray = maxGray;
            ProG.SelectedObject = threshold;

            HObject tempTh = new HObject();
            try
            {
                HOperatorSet.Threshold(GrayImage, out tempTh, minGray, maxGray);
                SafeAssignHObject(ref thRegions, tempTh);

                window_handle.ClearWindow();
                window_handle.SetColor("red");
                window_handle.DispObj(GrayImage);
                window_handle.DispObj(thRegions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"二值化异常：{ex.Message}");
            }
            finally
            {
                tempTh.Dispose();
            }
        }
        #endregion

        #region 区域分割
        private void BtnConnection_Click(object sender, EventArgs e)
        {
            //清空事件，防止事件叠加
            ClearProGEvent();
            if (thRegions == null || HObjectIsEmpty(thRegions))
            {
                MessageBox.Show("请先二值化！");
                return;
            }
            HObject tempConn = new HObject();
            try
            {
                HOperatorSet.Connection(thRegions, out tempConn);
                SafeAssignHObject(ref ReConnections, tempConn);

                window_handle.SetColored(12);
                window_handle.DispObj(GrayImage);
                window_handle.DispObj(ReConnections);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连通域分割异常：{ex.Message}");
            }
            finally
            {
                tempConn.Dispose();
            }
        }
        #endregion

        #region 特征筛选
        private void BtnSelect_Click(object sender, EventArgs e)
        {
            ClearProGEvent();
            if (ReConnections == null || HObjectIsEmpty(ReConnections))
            {
                MessageBox.Show("请先做区域分割！");
                return;
            }
            ProG.SelectedObject = new Feature();
            ProG.PropertyValueChanged += ProG_PropertyValueChanged;
        }

        private void ProG_PropertyValueChanged(object? sender, PropertyValueChangedEventArgs e)
        {
            var pg = sender as PropertyGrid;
            if (pg == null) return;
            var feature = pg.SelectedObject as Feature;
            if (feature == null) return;

            var min = feature.Min < 0 ? 0 : feature.Min;
            var max = feature.Max < 0 ? 0 : feature.Max;
            // 确保min不大于max
            min = Math.Min(min, max);
            feature.Min = min;
            feature.Max = max;
            // 重新设置SelectedObject，确保PropertyGrid显示更新后的值
            ProG.SelectedObject = feature;

            // 执行特征筛选
            HObject tempSelect = new HObject();
            try
            {
                HOperatorSet.SelectShape(ReConnections, out tempSelect, feature.FeatureName, feature.Operation, min, max);
                SafeAssignHObject(ref selectedRegions, tempSelect);

                window_handle.ClearWindow();
                window_handle.SetColored(12);
                window_handle.DispObj(selectedRegions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"特征筛选异常：{ex.Message}");
            }
            finally
            {
                tempSelect.Dispose();
            }
        }
        #endregion

        #region 形态学操作
        private void BtnOpening_Click(object sender, EventArgs e)
        {
            ClearProGEvent();
            if (selectedRegions == null || HObjectIsEmpty(selectedRegions))
            {
                MessageBox.Show("请先完成特征筛选！");
                return;
            }
            ProG.SelectedObject = new Radius();
            ProG.PropertyValueChanged += ProG_PropertyValueChanged_Radius;
        }

        private void ProG_PropertyValueChanged_Radius(object? s, PropertyValueChangedEventArgs e)
        {
            var pg = s as PropertyGrid;
            if (pg == null) return;
            var radius = pg.SelectedObject as Radius;
            if (radius == null) return;

            if (radius.RadiusValue <= 0)
            {
                MessageBox.Show("半径必须大于0！");
                return;
            }

            HObject filledRegions = new HObject();
            HObject regionOpeningTemp = new HObject();
            HObject regionRect = new HObject();

            // 执行开运算
            try
            {
                HOperatorSet.FillUp(selectedRegions, out filledRegions);
                HOperatorSet.OpeningCircle(filledRegions, out regionOpeningTemp, radius.RadiusValue);
                HOperatorSet.ShapeTrans(regionOpeningTemp, out regionRect, "rectangle2");

                // 保存矩形结果给后面仿射变换使用
                SafeAssignHObject(ref regionOpening, regionRect);

                window_handle.ClearWindow();
                window_handle.SetColor("red");
                window_handle.DispObj(regionRect);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"开运算异常：{ex.Message}");
            }
            finally
            {
                filledRegions.Dispose();
                regionOpeningTemp.Dispose();
                regionRect.Dispose();
            }
        }
        #endregion

        #region 反射变换（刚性仿射摆正，自动判断是否翻转180°）
        private void BtnVector_Click(object sender, EventArgs e)
        {
            ClearProGEvent();
            if (regionOpening == null || HObjectIsEmpty(regionOpening))
            {
                MessageBox.Show("请先做形态学开运算！");
                return;
            }
            try
            {
                HOperatorSet.AreaCenter(regionOpening, out HTuple area, out HTuple row, out HTuple column);
                HOperatorSet.OrientationRegion(regionOpening, out HTuple phi);

                // ========== 核心:判断是否需要翻转180度 ==========
                double phiVal = phi.D;
                double targetAngle = 0;
                // 角度绝对值大于90°（π/2）代表颠倒，目标角度设180°
                if (Math.Abs(phiVal) > Math.PI / 2)
                {
                    targetAngle = Math.PI;
                }
                // ======================================================

                // 创建刚性仿射变换矩阵
                HOperatorSet.VectorAngleToRigid(row, column, phi, row, column, targetAngle, out HTuple homMat2D);

                // 执行仿射变换
                HObject tempImgAffine = new HObject();
                HObject tempRegAffine = new HObject();
                try
                {
                    HOperatorSet.AffineTransImage(GrayImage, out tempImgAffine, homMat2D, "constant", "false");
                    HOperatorSet.AffineTransRegion(regionOpening, out tempRegAffine, homMat2D, "nearest_neighbor");
                    //校验变量没问题后
                    // 保存仿射变换结果给全局，供后续使用
                    SafeAssignHObject(ref imageAffine, tempImgAffine);
                    SafeAssignHObject(ref regionAffine, tempRegAffine);

                    window_handle.ClearWindow();
                    window_handle.SetColor("red");
                    window_handle.DispObj(imageAffine);
                    window_handle.DispObj(regionAffine);
                }
                finally
                {
                    tempImgAffine.Dispose();
                    tempRegAffine.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"仿射摆正异常：{ex.Message}");
            }
        }
        #endregion


        #region 提取目标区域
        private void BtnReduce_Click(object sender, EventArgs e)
        {
            ClearProGEvent();
            if (imageAffine == null || HObjectIsEmpty(imageAffine) || regionAffine == null || HObjectIsEmpty(regionAffine))
            {
                MessageBox.Show("请先做仿射变换！");
                return;
            }
            HObject tempReduce = new HObject();
            HObject tempCrop = new HObject();
            try
            {
                HOperatorSet.ReduceDomain(imageAffine, regionAffine, out tempReduce);
                HOperatorSet.CropDomain(tempReduce, out tempCrop);
                SafeAssignHObject(ref cropImage, tempCrop);

                window_handle.ClearWindow();
                window_handle.DispObj(ho_Image);
                window_handle.DispObj(cropImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"抠图异常：{ex.Message}");
            }
            finally
            {
                tempReduce.Dispose();
                tempCrop.Dispose();
            }
        }
        #endregion

        #region Blob检测
        private void BtnBlobParam_Click(object sender, EventArgs e)
        {
            // 绑定参数到属性面板

            ProG.SelectedObject = blobParam;
            // 自动切到参数配置Tab
            tabControl1.SelectedTab = propPram;
            AddLog("打开Blob参数配置面板");
        }

        private async void executeBlob_Click(object sender, EventArgs e)
        {
            //进入光标等待状态
            this.Cursor = Cursors.WaitCursor;
            //输出区域：用out带出，用完必须释放
            HObject blobOkRegion = null;

            try
            {
                //前置校验
                if (!CheckBlobInput())
                {
                    return;
                }

                //选择最终的Blbo输入区域
                HObject regionForBlob;
                bool flowControl = GetRegionForBlob(out regionForBlob);
                if (!flowControl)
                {
                    return;
                }

                AddLog($"Blob输入区域：{regionForBlob.GetType().Name}");

                //调用runblob拿到结果列表
                List<BlobResultItem> blobResultList = await Task.Run(() =>
                {
                    return blobTool.RunBlob(GrayImage, regionForBlob, blobParam, out blobOkRegion);
                });
                //显示结果到DataGridView
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = blobResultList;
                tabControl1.SelectedTab = detectResult;

                //绘图：清窗->显示原图->画合格区域->画中心点
                window_handle.ClearWindow();
                if (GrayImage == null || !GrayImage.IsInitialized())
                {
                    AddLog("【致命】全局GrayImage已经被释放/未初始化！");
                    MessageBox.Show("灰度图句柄失效，请重新采集图像、重新灰度化");
                    return;
                }
                window_handle.DispObj(GrayImage);
                AddLog("原图绘制成功");
                //合格合并区域（绿色轮廓）
                if (blobOkRegion != null && blobOkRegion.IsInitialized())
                {
                    window_handle.SetColor("green");
                    window_handle.DispObj(blobOkRegion);
                    AddLog("合格区域显示成功");
                }
                else
                {
                    AddLog("警告：blobOkRegion 句柄为空");
                }

                //循环画每个Blob的中心点
                foreach (var item in blobResultList)
                {
                    if (blobResultList.Count > 0)
                    {
                        var firstOk = blobResultList.FirstOrDefault(x => x.IsNG == "OK");
                        if (firstOk != null)
                        {
                            _poseRow = firstOk.Row;
                            _poseCol = firstOk.Col;
                            _posePhi = firstOk.Phi; // 你的BlobResultItem里面要有Phi角度！
                            _poseSource = PoseSource.FromBlob;
                            AddLog($"Blob自动定位完成，角度：{firstOk.Phi:F3}");
                        }
                    }
                    window_handle.SetColor(item.IsNG == "OK" ? "green" : "red");
                    HOperatorSet.DispCross(window_handle, item.Row, item.Col, 15, 0);
                }

                //统计+日志
                int okCount = blobResultList.Count(x => x.IsNG == "OK");
                int ngCount = blobResultList.Count - okCount;
                AddLog($"Blob检测完成：总数={blobResultList.Count}，OK={okCount}，NG={ngCount}");
            }
            catch (Exception ex)
            {
                AddLog($"Blob检测异常：{ex.Message}");
                MessageBox.Show("Blob检测报错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //释放输出区域
                blobOkRegion?.Dispose();
                //恢复光标
                this.Cursor = Cursors.Default;
            }

        }
        #endregion


        /// <summary>判断HObject里面有没有对象（0=空）</summary>
        private bool HObjectIsEmpty(HObject ho)
        {
            if (ho == null) return true;
            HOperatorSet.CountObj(ho, out HTuple count);
            return count.I == 0;
        }

        /// <summary>
        /// 统一日志输出，自带时间戳，自动滚动到底
        /// </summary>
        private void AddLog(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                // 跨线程安全（后面async异步调用必须要这个，防止报错）
                txtLog.Invoke(new Action(() => AddLog(msg)));
                return;
            }
            string logLine = $"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}";
            txtLog.AppendText(logLine);
            txtLog.ScrollToCaret();
        }

        private void myHsmartWindowControl1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }



        /// <summary>
        /// 校验灰度图、二值区域是否有效
        /// </summary>
        /// <returns>true=合法，可以执行Blob</returns>
        private bool CheckBlobInput()
        {
            if (GrayImage == null || GrayImage.IsInitialized() == false)
            {
                AddLog("错误：灰度图GrayImage为空，请先加载图片、灰度化");
                MessageBox.Show("灰度图为空，请先加载图像！");
                return false;
            }
            if (thRegions == null || thRegions.IsInitialized() == false)
            {
                AddLog("错误：二值区域thRegions为空，请先执行二值化");
                MessageBox.Show("二值区域为空，请先做二值化！");
                return false;
            }
            return true;
        }



        private bool GetRegionForBlob(out HObject regionForBlob)
        {
            regionForBlob = regionAffine;
            if (regionForBlob == null || HObjectIsEmpty(regionForBlob))
            {
                regionForBlob = selectedRegions;
            }
            if (regionForBlob == null || HObjectIsEmpty(regionForBlob))
            {
                regionForBlob = regionOpening;
            }
            if (regionForBlob == null || HObjectIsEmpty(regionForBlob))
            {
                regionForBlob = thRegions;
            }

            if (regionForBlob == null || HObjectIsEmpty(regionForBlob))
            {
                AddLog("错误：没有可用于Blob检测的区域，请先完成车牌定位");
                MessageBox.Show("请先完成车牌区域定位！", "提示");
                this.Cursor = Cursors.Default;
                return false;
            }

            return true;
        }


        #region 执行匹配
        //自动生成句柄，根据blob分析后框住位置
        private void executMatch_Click(object sender, EventArgs e)
        {
            if (ho_Image == null || !bModelReady)
            {
                MessageBox.Show("请先加载模板！");
                return;
            }
            if (!bModelReady || hModelID == null || hModelID.TupleLength() <= 0)
            {
                MessageBox.Show("请先训练或加载有效模板！");
                return;
            }
            try
            {
                HObject ho_Gray;
                // ========== 先判断通道，灰度图不重复转灰度 ==========
                HOperatorSet.CountChannels(ho_Image, out HTuple channels);
                if (channels[0].I == 3)
                {
                    HOperatorSet.Rgb1ToGray(ho_Image, out ho_Gray);
                }
                else
                {
                    ho_Gray = ho_Image;
                }

                HTuple row, col, angle, score;
                // 模板匹配，角度范围和训练时保持一致
                HOperatorSet.FindShapeModel(
                    ho_Gray,
                    hModelID,
                     -3.1416, 6.2832,
                    0.6,  // 最小分数
                    1, 0,
                    "interpolation",
                    0,
                    0.7,
                    out row, out col, out angle, out score);

                // ========== 修复2：先判断数组长度，防止索引越界 ==========
                if (score.TupleLength() > 0 && score[0].D > 0.5)
                {
                    // 缓存位姿
                    _poseRow = row[0];
                    _poseCol = col[0];
                    _posePhi = angle[0];
                    _poseSource = PoseSource.FromShapeMatch;

                    // 绘制匹配框
                    DrawMatchResult(row[0], col[0], angle[0]);
                    AddLog($"模板匹配成功，分数：{score[0].D:F3}");
                }
                else
                {
                    _poseSource = PoseSource.None;
                    MessageBox.Show("未匹配到目标，请检查模板或图像角度");
                    AddLog("模板匹配失败：未找到目标");
                }
            }
            catch (Exception ex)
            {
                // ========== 修复3：捕获异常，弹出具体原因 ==========
                MessageBox.Show($"执行匹配异常：{ex.Message}\n{ex.StackTrace}", "错误");
                AddLog($"匹配异常：{ex.Message}");
            }
        }
        #endregion

        #region 绘制卡尺ROI
        //手动绘制卡尺，生成句柄
        private void drawCalliper_Click(object sender, EventArgs e)
        {
            if (ho_Image == null)
            {
                MessageBox.Show("请先采集图像！");
                return;
            }

            // 交互期间禁用按钮，防止重复点击叠加多个交互
            Button btn = sender as Button;
            if (btn != null) btn.Enabled = false;

            // 句柄先取到局部变量，子线程不直接访问窗体字段
            HTuple wnd = window_handle;

            Task.Run(() =>
            {
                HTuple row, col, phi, len1, len2;
                try
                {
                    // 阻塞式鼠标交互移到后台线程，UI 线程得以继续处理消息
                    HOperatorSet.DrawRectangle2(wnd, out row, out col, out phi, out len1, out len2);
                }
                catch (Exception ex)
                {
                    // ESC / 右键取消时 HALCON 抛异常，属正常操作
                    this.Invoke(new Action(() =>
                    {
                        AddLog($"卡尺绘制已取消：{ex.Message}");
                        if (btn != null) btn.Enabled = true;
                    }));
                    return;
                }

                // 校验与状态更新切回 UI 线程，保证与界面操作顺序一致
                this.Invoke(new Action(() =>
                {
                    try
                    {
                        if (len1.TupleLength() == 0 || len2.TupleLength() == 0 || len1[0].D < 1 || len2[0].D < 1)
                        {
                            MessageBox.Show("卡尺区域太小，请重新绘制并拖开一定范围！");
                            AddLog("卡尺绘制失败：ROI 尺寸过小");
                            return;
                        }

                        _poseRow = row;
                        _poseCol = col;
                        _posePhi = phi;
                        _poseLen1 = len1;
                        _poseLen2 = len2;
                        _poseSource = PoseSource.FromManualCaliper;
                        _haveManualCaliper = true;

                        // 此处不创建 measure 句柄，交给 executMsm_Click 用 GetImageSize 创建
                        AddLog($"卡尺已就绪：中心=({row[0].D:F1},{col[0].D:F1})，Len1={len1[0].D:F1}，Len2={len2[0].D:F1}");
                    }
                    finally
                    {
                        if (btn != null) btn.Enabled = true;
                    }
                }));
            });
        }
        #endregion

        #region 执行测量
        //判断是手动绘制，还是自动执行匹配，再生成卡尺
        private void executMsm_Click(object sender, EventArgs e)
        {
            if (ho_Image == null) return;
            if (_poseSource == PoseSource.None)
            {
                MessageBox.Show("请先定位（Blob / 模板匹配）或者手动绘制卡尺！");
                return;
            }

            HObject ho_Gray = null;
            try
            {
                // 与模板匹配处保持一致：先判通道，灰度图直接拷贝，避免 Rgb1ToGray 对单通道图抛异常
                HOperatorSet.CountChannels(ho_Image, out HTuple channels);
                if (channels[0].I == 3)
                {
                    HOperatorSet.Rgb1ToGray(ho_Image, out ho_Gray);
                }
                else
                {
                    HOperatorSet.CopyImage(ho_Image, out ho_Gray);
                }

                // 关键：句柄尺寸必须来自图像本身，不能用 Form 的 Width/Height，否则报 #8554
                HOperatorSet.GetImageSize(ho_Gray, out HTuple imgWidth, out HTuple imgHeight);

                // 旧句柄先关闭再置空，防止重复释放或后续误用失效句柄
                if (_measureHandle != null && _measureHandle.TupleLength() > 0)
                {
                    HOperatorSet.CloseMeasure(_measureHandle);
                }
                _measureHandle = new HTuple();

                double measRow, measCol, measPhi, caliperLen1, caliperLen2;

                if (_poseSource == PoseSource.FromManualCaliper)
                {
                    // 手动模式：沿用用户绘制的方向与半轴，句柄在此刻按真实图像尺寸重建
                    measRow = _poseRow[0].D;
                    measCol = _poseCol[0].D;
                    measPhi = _posePhi[0].D;
                    caliperLen1 = _poseLen1[0].D;
                    caliperLen2 = _poseLen2[0].D;
                }
                else
                {
                    // 自动定位模式：沿用模板匹配位姿与模板半轴
                    measRow = _poseRow[0].D;
                    measCol = _poseCol[0].D;
                    measPhi = _posePhi[0].D;
                    caliperLen1 = _tplLen1;
                    caliperLen2 = _tplLen2;
                }

                HOperatorSet.GenMeasureRectangle2(measRow, measCol, measPhi, caliperLen1, caliperLen2,
                                                  imgWidth, imgHeight, "nearest_neighbor", out _measureHandle);

                // 回写缓存，保证 DrawCaliperAndEdge 画出的蓝框与实际测量区域完全重合
                _poseRow = measRow;
                _poseCol = measCol;
                _posePhi = measPhi;
                _poseLen1 = caliperLen1;
                _poseLen2 = caliperLen2;

                HOperatorSet.MeasurePairs(ho_Gray, _measureHandle, 1, 20, "all", "first",
                    out HTuple rowEdge1, out HTuple colEdge1, out HTuple amp1,
                    out HTuple rowEdge2, out HTuple colEdge2, out HTuple amp2,
                    out HTuple intraDist, out HTuple interDist);

                ShowMeasureResult(intraDist);
                DrawCaliperAndEdge();
            }
            catch (Exception ex)
            {
                // 打印 HALCON 错误信息，句柄/尺寸类问题可快速定位
                AddLog($"测量异常：{ex.Message}");
                MessageBox.Show($"测量失败：{ex.Message}", "错误");
            }
            finally
            {
                // 原代码未释放，每次点击都会泄漏一个 HObject
                ho_Gray?.Dispose();
            }
        }

        #endregion

        #region
        private void loadTemplate_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            // 末尾原先多写了一个反斜杠，会让"所有文件"筛选项失效导致目录里列不出任何文件
            ofd.Filter = "Shape模板文件(*.shm)|*.shm|所有文件(*.*)|*.*";
            ofd.Title = "选择shm模板文件";
            ofd.InitialDirectory = ModelDir;
            if (ofd.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            try
            {
                LoadTemplateFrom(ofd.FileName);
                MessageBox.Show("模板加载成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载模板失败：" + ex.Message);
            }

        }
        /// <summary>
        /// 加载形状模板并恢复绘制匹配框所需的模板宽高。
        /// 手动"加载模板"与启动自动恢复共用此方法，避免两条路径行为不一致。
        /// </summary>
        /// <param name="shmPath">.shm 模板文件完整路径</param>
        /// <exception cref="HalconDotNet.HOperatorException">模板文件不存在或格式非法时由 HALCON 抛出</exception>
        private void LoadTemplateFrom(string shmPath)
        {
            // 换模板前先释放旧模型句柄，避免 HALCON 侧模型资源泄漏
            if (bModelReady && hModelID != null && hModelID.TupleLength() > 0)
            {
                HOperatorSet.ClearShapeModel(hModelID);
            }

            HOperatorSet.ReadShapeModel(shmPath, out hModelID);
            bModelReady = true;

            // 尺寸标记必须先重置：否则换模板时会沿用上一个模板的旧尺寸，框会画错
            _haveTplSize = false;
            if (TryLoadTplSize(shmPath))
            {
                AddLog($"模板加载成功：{Path.GetFileName(shmPath)}，Len1={_tplLen1:F1}, Len2={_tplLen2:F1}");
            }
            else
            {
                // 缺尺寸文件时模型仍可匹配，但 DrawMatchResult 会跳过画框，必须明确告知原因
                AddLog($"模板已加载（{Path.GetFileName(shmPath)}），但缺少尺寸文件 "
                    + $"{Path.GetFileNameWithoutExtension(shmPath)}.txt，本次无法绘制匹配框，请重新训练一次以生成该文件");
            }
        }
        #endregion

        private void TrainTemplate_Click(object sender, EventArgs e)
        {
            if (ho_Image == null)
            {
                MessageBox.Show("请先采集图像！");
                return;
            }
            // 禁用按钮，防止重复点击
            TrainTemplate.Enabled = false;
            HTuple wnd = window_handle;
            HObject imgClone;
            // 克隆图像，防止主线程图像被篡改
            HOperatorSet.CopyImage(ho_Image, out imgClone);

            // 启动后台线程，只负责鼠标拉框
            Task.Run(() =>
            {
                HTuple row, col, phi, len1, len2;
                try
                {
                    // 【这里是阻塞的鼠标拉框，在子线程跑】
                    HOperatorSet.DrawRectangle2(wnd, out row, out col, out phi, out len1, out len2);
                    _tplLen1 = len1[0].D;
                    _tplLen2 = len2[0].D;
                    _haveTplSize = true;

                    // 拉框完成，切回UI主线程，执行后面训练逻辑
                    this.Invoke(new Action(() =>
                    {
                        try
                        {
                            HObject ho_GrayImg;
                            HTuple channels;
                            HOperatorSet.CountChannels(imgClone, out channels);
                            if (channels[0].I == 3)
                            {
                                HOperatorSet.Rgb1ToGray(imgClone, out ho_GrayImg);
                            }
                            else
                            {
                                ho_GrayImg = imgClone;
                            }

                            HObject ho_TrainImg;
                            HOperatorSet.CropRectangle2(ho_GrayImg, out ho_TrainImg, row, col, phi, len1, len2, "true", "nearest_neighbor");
                            // 诊断用：确认模板究竟裁到了什么，验证完可删除
                            HOperatorSet.WriteImage(ho_TrainImg, "png", 0, @"E:\HALCON-24.11-Progress-Steady\Model\_tpl_debug.png");


                            if (bModelReady)
                            {
                                HOperatorSet.ClearShapeModel(hModelID);
                            }
                            HOperatorSet.CreateShapeModel(ho_TrainImg, 3, -3.1416, 6.2832, "auto", "none", "use_polarity", 15, 10, out hModelID);
                            bModelReady = true;
                            // 训练与启动自动加载统一走常量路径，避免两处硬编码不一致
                            HOperatorSet.WriteShapeModel(hModelID, DefaultModelPath);
                            // .shm 内部不保存训练时框选的 ROI 尺寸，另存同名 .txt（首行 Len1、次行 Len2），
                            // 使下次启动只加载模板即可正确画框，无需重新训练
                            File.WriteAllLines(
                                Path.ChangeExtension(DefaultModelPath, ".txt"),
                                new[] { _tplLen1.ToString("F6"), _tplLen2.ToString("F6") });
                            MessageBox.Show("模板训练保存成功");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("训练异常：" + ex.Message);
                        }
                        finally
                        {
                            TrainTemplate.Enabled = true;
                            HOperatorSet.ClearObj(imgClone);
                        }
                    }));
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show("框选失败：" + ex.Message);
                        TrainTemplate.Enabled = true;
                    }));
                }
            });
        }


        /// <summary>绘制模板匹配的矩形框</summary>
        private void DrawMatchResult(HTuple row, HTuple col, HTuple phi)
        {
            if (!_haveTplSize)
            {
                AddLog("警告：模板尺寸未知，请先训练模板");
                return;
            }
            // 模板框大小，和你训练模板时保持一致，这里先写死，后续可以放参数面板
            double len1 = 20;
            double len2 = 90;
            HOperatorSet.GenRectangle2ContourXld(out HObject matchXld, row, col, phi, _tplLen1, _tplLen2);
            window_handle.SetColor("yellow");
            window_handle.DispObj(matchXld);
            HOperatorSet.ClearObj(matchXld);
        }

        /// <summary>测量结果展示，输出到日志+表格，intraDist是像素距离</summary>
        private void ShowMeasureResult(HTuple intraDist)
        {
            if (intraDist.TupleLength() <= 0)
            {
                AddLog("卡尺未找到成对边缘！");
                return;
            }
            double distPixel = intraDist[0].D;
            AddLog($"卡尺测量像素距离：{distPixel:F3} px");
            // 后续标定之后：distMM = distPixel * scale;
            // 你可以在这里追加写入dataGridView
        }

 
        /// <summary>绘制卡尺矩形轮廓</summary>
        private void DrawCaliperAndEdge()
        {
            // 直接用全局缓存的卡尺参数生成轮廓，不需要从 measure 句柄读取
            HOperatorSet.GenRectangle2ContourXld(
                out HObject measureXld,
                _poseRow, _poseCol, _posePhi,
                _poseLen1, _poseLen2);

            window_handle.SetColor("blue");
            window_handle.DispObj(measureXld);
            measureXld.Dispose();
        }


    }
}
