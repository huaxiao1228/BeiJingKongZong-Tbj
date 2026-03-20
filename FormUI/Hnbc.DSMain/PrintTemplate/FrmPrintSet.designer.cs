using System.Windows.Forms;

namespace Hnbc.DSMain.PrintTemplate
{
    partial class FrmPrintSet
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tlLabelHeader = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemText = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemFont = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemBgImage = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemLineH = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemLineV = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.teNode = new System.Windows.Forms.TreeView();
            this.btnClear = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.zoomScalelabel = new System.Windows.Forms.Label();
            this.print_width = new System.Windows.Forms.NumericUpDown();
            this.print_height = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtZoomScale = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.print_width)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.print_height)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.Location = new System.Drawing.Point(1240, 921);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panel1
            // 
            this.panel1.AllowDrop = true;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.ContextMenuStrip = this.contextMenuStrip1;
            this.panel1.Location = new System.Drawing.Point(9, 6);
            this.panel1.Margin = new System.Windows.Forms.Padding(6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(901, 901);
            this.panel1.TabIndex = 5;
            this.panel1.DragDrop += new System.Windows.Forms.DragEventHandler(this.teNode_DragDrop);
            this.panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.teNode_DragEnter);
            this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemDelete,
            this.tlLabelHeader,
            this.menuItemText,
            this.menuItemFont,
            this.menuItemColor,
            this.menuItemBgImage,
            this.menuItemLineH,
            this.menuItemLineV});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(159, 196);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // menuItemDelete
            // 
            this.menuItemDelete.Name = "menuItemDelete";
            this.menuItemDelete.Size = new System.Drawing.Size(158, 24);
            this.menuItemDelete.Text = "删除";
            this.menuItemDelete.Click += new System.EventHandler(this.menuItemDelete_Click);
            // 
            // tlLabelHeader
            // 
            this.tlLabelHeader.Name = "tlLabelHeader";
            this.tlLabelHeader.Size = new System.Drawing.Size(158, 24);
            this.tlLabelHeader.Text = "添加标题";
            this.tlLabelHeader.Click += new System.EventHandler(this.tlLabelHeader_Click);
            // 
            // menuItemText
            // 
            this.menuItemText.Name = "menuItemText";
            this.menuItemText.Size = new System.Drawing.Size(158, 24);
            this.menuItemText.Text = "添加文字";
            this.menuItemText.Visible = false;
            this.menuItemText.Click += new System.EventHandler(this.menuItemText_Click);
            // 
            // menuItemFont
            // 
            this.menuItemFont.Name = "menuItemFont";
            this.menuItemFont.Size = new System.Drawing.Size(158, 24);
            this.menuItemFont.Text = "字体";
            this.menuItemFont.Click += new System.EventHandler(this.menuItemFont_Click);
            // 
            // menuItemColor
            // 
            this.menuItemColor.Name = "menuItemColor";
            this.menuItemColor.Size = new System.Drawing.Size(158, 24);
            this.menuItemColor.Text = "颜色";
            this.menuItemColor.Click += new System.EventHandler(this.menuItemColor_Click);
            // 
            // menuItemBgImage
            // 
            this.menuItemBgImage.Name = "menuItemBgImage";
            this.menuItemBgImage.Size = new System.Drawing.Size(158, 24);
            this.menuItemBgImage.Text = "添加图片";
            this.menuItemBgImage.Click += new System.EventHandler(this.menuItemBgImage_Click);
            // 
            // menuItemLineH
            // 
            this.menuItemLineH.Name = "menuItemLineH";
            this.menuItemLineH.Size = new System.Drawing.Size(158, 24);
            this.menuItemLineH.Text = "添加横线 —";
            this.menuItemLineH.Click += new System.EventHandler(this.menuItemLine_Click);
            // 
            // menuItemLineV
            // 
            this.menuItemLineV.Name = "menuItemLineV";
            this.menuItemLineV.Size = new System.Drawing.Size(158, 24);
            this.menuItemLineV.Text = "添加竖线 |";
            this.menuItemLineV.Click += new System.EventHandler(this.menuItemLine_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPreview.Location = new System.Drawing.Point(1016, 921);
            this.btnPreview.Margin = new System.Windows.Forms.Padding(0);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(100, 35);
            this.btnPreview.TabIndex = 6;
            this.btnPreview.Text = "预览";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPrint.Location = new System.Drawing.Point(1134, 921);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.TabIndex = 9;
            this.btnPrint.Text = "打印";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1044, 1362);
            this.label8.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 15);
            this.label8.TabIndex = 20;
            this.label8.Text = "测试数据1";
            // 
            // teNode
            // 
            this.teNode.AllowDrop = true;
            this.teNode.Location = new System.Drawing.Point(922, 6);
            this.teNode.Margin = new System.Windows.Forms.Padding(6);
            this.teNode.Name = "teNode";
            this.teNode.Size = new System.Drawing.Size(418, 901);
            this.teNode.TabIndex = 21;
            this.teNode.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.teNode_ItemDrag);
            this.teNode.DragDrop += new System.Windows.Forms.DragEventHandler(this.teNode_DragDrop);
            this.teNode.DragEnter += new System.Windows.Forms.DragEventHandler(this.teNode_DragEnter);
            // 
            // btnClear
            // 
            this.btnClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClear.Location = new System.Drawing.Point(895, 921);
            this.btnClear.Margin = new System.Windows.Forms.Padding(0);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 35);
            this.btnClear.TabIndex = 22;
            this.btnClear.Text = "清除";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 941);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 23;
            this.label1.Text = "打印尺寸";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Enabled = false;
            this.label2.Location = new System.Drawing.Point(141, 941);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 24;
            this.label2.Text = "长：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Enabled = false;
            this.label3.Location = new System.Drawing.Point(361, 941);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 15);
            this.label3.TabIndex = 25;
            this.label3.Text = "宽：";
            // 
            // zoomScalelabel
            // 
            this.zoomScalelabel.AutoSize = true;
            this.zoomScalelabel.Enabled = false;
            this.zoomScalelabel.Location = new System.Drawing.Point(587, 941);
            this.zoomScalelabel.Name = "zoomScalelabel";
            this.zoomScalelabel.Size = new System.Drawing.Size(75, 15);
            this.zoomScalelabel.TabIndex = 26;
            this.zoomScalelabel.Text = "缩放比例:";
            // 
            // print_width
            // 
            this.print_width.Location = new System.Drawing.Point(176, 939);
            this.print_width.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.print_width.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.print_width.Name = "print_width";
            this.print_width.Size = new System.Drawing.Size(120, 25);
            this.print_width.TabIndex = 27;
            this.print_width.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.print_width.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // print_height
            // 
            this.print_height.Enabled = false;
            this.print_height.Location = new System.Drawing.Point(399, 939);
            this.print_height.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.print_height.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.print_height.Name = "print_height";
            this.print_height.ReadOnly = true;
            this.print_height.Size = new System.Drawing.Size(120, 25);
            this.print_height.TabIndex = 28;
            this.print_height.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.print_height.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(302, 941);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 15);
            this.label4.TabIndex = 29;
            this.label4.Text = "mm";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(525, 941);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 15);
            this.label5.TabIndex = 30;
            this.label5.Text = "mm";
            // 
            // txtZoomScale
            // 
            this.txtZoomScale.Enabled = false;
            this.txtZoomScale.Location = new System.Drawing.Point(697, 939);
            this.txtZoomScale.Name = "txtZoomScale";
            this.txtZoomScale.Size = new System.Drawing.Size(120, 25);
            this.txtZoomScale.TabIndex = 31;
            this.txtZoomScale.Text = "0.08879";
            this.txtZoomScale.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(9, 917);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(491, 13);
            this.label6.TabIndex = 32;
            this.label6.Text = "*注意：模板设计区域为正方形，实际打印区域为长方形时，请注意高度范围。";
            // 
            // FrmPrintSet
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1353, 967);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtZoomScale);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.print_height);
            this.Controls.Add(this.print_width);
            this.Controls.Add(this.zoomScalelabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.teNode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPrintSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "可视化打印设计 ";
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.Layout += new System.Windows.Forms.LayoutEventHandler(this.FrmPrintSet_Layout);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.print_width)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.print_height)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuItemDelete;
        private System.Windows.Forms.ToolStripMenuItem menuItemFont;
        private System.Windows.Forms.ToolStripMenuItem menuItemColor;
        private System.Windows.Forms.ToolStripMenuItem menuItemBgImage;
        private System.Windows.Forms.ToolStripMenuItem menuItemText;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.ToolStripMenuItem menuItemLineH;
        private System.Windows.Forms.ToolStripMenuItem menuItemLineV;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolStripMenuItem tlLabelHeader;
        private System.Windows.Forms.TreeView teNode;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label zoomScalelabel;
        private System.Windows.Forms.NumericUpDown print_width;
        private System.Windows.Forms.NumericUpDown print_height;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtZoomScale;

        // 新增：禁用布局调整的事件
        private void FrmPrintSet_Layout(object sender, LayoutEventArgs e)
        {
            // 取消所有布局自动调整
            e.AffectedControl.SuspendLayout();
            e.AffectedControl.ResumeLayout(false);
        }

        private Label label6;
    }
}