namespace HalconCombineCsharp.UI.Pages
{
    partial class PageRecipe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutRecipe = new System.Windows.Forms.TableLayoutPanel();
            this.panelList = new System.Windows.Forms.TableLayoutPanel();
            this.lblListHeader = new System.Windows.Forms.Label();
            this.lstRecipe = new System.Windows.Forms.ListBox();
            this.flowListBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.TableLayoutPanel();
            this.panelChain = new System.Windows.Forms.TableLayoutPanel();
            this.lblChainHeader = new System.Windows.Forms.Label();
            this.dgvSteps = new System.Windows.Forms.DataGridView();
            this.panelFoot = new System.Windows.Forms.TableLayoutPanel();
            this.flowFoot = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.cboAddNode = new System.Windows.Forms.ComboBox();
            this.btnAddNode = new System.Windows.Forms.Button();
            this.lblChain = new System.Windows.Forms.Label();
            this.panelParam = new System.Windows.Forms.TableLayoutPanel();
            this.lblParamHeader = new System.Windows.Forms.Label();
            this.paramHost = new System.Windows.Forms.Panel();
            this.layoutRecipe.SuspendLayout();
            this.panelList.SuspendLayout();
            this.flowListBtns.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelChain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).BeginInit();
            this.panelFoot.SuspendLayout();
            this.flowFoot.SuspendLayout();
            this.panelParam.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutRecipe
            //
            this.layoutRecipe.ColumnCount = 2;
            this.layoutRecipe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutRecipe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.layoutRecipe.Controls.Add(this.panelList, 0, 0);
            this.layoutRecipe.Controls.Add(this.panelRight, 1, 0);
            this.layoutRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutRecipe.Name = "layoutRecipe";
            this.layoutRecipe.RowCount = 1;
            this.layoutRecipe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // panelList
            //
            this.panelList.ColumnCount = 1;
            this.panelList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelList.Controls.Add(this.lblListHeader, 0, 0);
            this.panelList.Controls.Add(this.lstRecipe, 0, 1);
            this.panelList.Controls.Add(this.flowListBtns, 0, 2);
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Name = "panelList";
            this.panelList.RowCount = 3;
            this.panelList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            //
            // lblListHeader
            //
            this.lblListHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListHeader.Name = "lblListHeader";
            this.lblListHeader.Text = "配方列表";
            this.lblListHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lstRecipe
            //
            this.lstRecipe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstRecipe.IntegralHeight = false;
            this.lstRecipe.ItemHeight = 26;
            this.lstRecipe.Name = "lstRecipe";
            //
            // flowListBtns
            //
            this.flowListBtns.Controls.Add(this.btnNew);
            this.flowListBtns.Controls.Add(this.btnSaveAs);
            this.flowListBtns.Controls.Add(this.btnDel);
            this.flowListBtns.Controls.Add(this.btnLoad);
            this.flowListBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowListBtns.Name = "flowListBtns";
            this.btnNew.Name = "btnNew"; this.btnNew.Size = new System.Drawing.Size(70, 34); this.btnNew.Text = "新建";
            this.btnSaveAs.Name = "btnSaveAs"; this.btnSaveAs.Size = new System.Drawing.Size(70, 34); this.btnSaveAs.Text = "另存为";
            this.btnDel.Name = "btnDel"; this.btnDel.Size = new System.Drawing.Size(70, 34); this.btnDel.Text = "删除";
            this.btnLoad.Name = "btnLoad"; this.btnLoad.Size = new System.Drawing.Size(70, 34); this.btnLoad.Text = "加载";
            //
            // panelRight
            //
            this.panelRight.ColumnCount = 1;
            this.panelRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelRight.Controls.Add(this.panelChain, 0, 0);
            this.panelRight.Controls.Add(this.panelParam, 0, 1);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Name = "panelRight";
            this.panelRight.RowCount = 2;
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.panelRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            //
            // panelChain
            //
            this.panelChain.ColumnCount = 1;
            this.panelChain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelChain.Controls.Add(this.lblChainHeader, 0, 0);
            this.panelChain.Controls.Add(this.dgvSteps, 0, 1);
            this.panelChain.Controls.Add(this.panelFoot, 0, 2);
            this.panelChain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChain.Name = "panelChain";
            this.panelChain.RowCount = 3;
            this.panelChain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelChain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelChain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            //
            // lblChainHeader
            //
            this.lblChainHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChainHeader.Name = "lblChainHeader";
            this.lblChainHeader.Text = "算法链路编排（勾选启用 / 上移下移）";
            this.lblChainHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvSteps
            //
            this.dgvSteps.AllowUserToAddRows = false;
            this.dgvSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSteps.Name = "dgvSteps";
            this.dgvSteps.RowHeadersVisible = false;
            //
            // panelFoot
            //
            this.panelFoot.ColumnCount = 1;
            this.panelFoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelFoot.Controls.Add(this.flowFoot, 0, 0);
            this.panelFoot.Controls.Add(this.lblChain, 0, 1);
            this.panelFoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFoot.Name = "panelFoot";
            this.panelFoot.RowCount = 2;
            this.panelFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.panelFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // flowFoot
            //
            this.flowFoot.Controls.Add(this.btnUp);
            this.flowFoot.Controls.Add(this.btnDown);
            this.flowFoot.Controls.Add(this.btnApply);
            this.flowFoot.Controls.Add(this.cboAddNode);
            this.flowFoot.Controls.Add(this.btnAddNode);
            this.flowFoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFoot.Name = "flowFoot";
            this.btnUp.Name = "btnUp"; this.btnUp.Size = new System.Drawing.Size(70, 34); this.btnUp.Text = "上移";
            this.btnDown.Name = "btnDown"; this.btnDown.Size = new System.Drawing.Size(70, 34); this.btnDown.Text = "下移";
            this.btnApply.Name = "btnApply"; this.btnApply.Size = new System.Drawing.Size(100, 34); this.btnApply.Text = "应用链路";
            this.cboAddNode.Name = "cboAddNode"; this.cboAddNode.Size = new System.Drawing.Size(130, 25); this.cboAddNode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboAddNode.Margin = new System.Windows.Forms.Padding(12, 4, 4, 0);
            this.btnAddNode.Name = "btnAddNode"; this.btnAddNode.Size = new System.Drawing.Size(80, 34); this.btnAddNode.Text = "新增节点";
            //
            // lblChain
            //
            this.lblChain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChain.Name = "lblChain";
            this.lblChain.Text = "算法链路：";
            //
            // panelParam
            //
            this.panelParam.ColumnCount = 1;
            this.panelParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelParam.Controls.Add(this.lblParamHeader, 0, 0);
            this.panelParam.Controls.Add(this.paramHost, 0, 1);
            this.panelParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelParam.Name = "panelParam";
            this.panelParam.RowCount = 2;
            this.panelParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.panelParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // lblParamHeader
            //
            this.lblParamHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblParamHeader.Name = "lblParamHeader";
            this.lblParamHeader.Text = "链路参数（点击上方节点编辑）";
            this.lblParamHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // paramHost
            //
            this.paramHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paramHost.Name = "paramHost";
            //
            // PageRecipe
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutRecipe);
            this.Name = "PageRecipe";
            this.Size = new System.Drawing.Size(980, 360);
            this.layoutRecipe.ResumeLayout(false);
            this.panelList.ResumeLayout(false);
            this.flowListBtns.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelChain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).EndInit();
            this.panelFoot.ResumeLayout(false);
            this.flowFoot.ResumeLayout(false);
            this.panelParam.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutRecipe;
        private System.Windows.Forms.TableLayoutPanel panelList;
        private System.Windows.Forms.Label lblListHeader;
        private System.Windows.Forms.ListBox lstRecipe;
        private System.Windows.Forms.FlowLayoutPanel flowListBtns;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.TableLayoutPanel panelRight;
        private System.Windows.Forms.TableLayoutPanel panelChain;
        private System.Windows.Forms.Label lblChainHeader;
        private System.Windows.Forms.DataGridView dgvSteps;
        private System.Windows.Forms.TableLayoutPanel panelFoot;
        private System.Windows.Forms.FlowLayoutPanel flowFoot;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.ComboBox cboAddNode;
        private System.Windows.Forms.Button btnAddNode;
        private System.Windows.Forms.Label lblChain;
        private System.Windows.Forms.TableLayoutPanel panelParam;
        private System.Windows.Forms.Label lblParamHeader;
        private System.Windows.Forms.Panel paramHost;
    }
}
