using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Hnbc.DSMain.PrintTemplate.Controls;
using Hnbc.DSMain.PrintTemplate.Helpers;
using Hnbc.DSMain.Common;
using System.Drawing.Printing;  

namespace Hnbc.DSMain.PrintTemplate
{
    public partial class FrmPrintSet : Form
    {
        private DrawPage currentPage = null;
        private TreeNodeData sample = new TreeNodeData();
        List<TreeNodeData> list = new List<TreeNodeData>();
        string path = Environment.CurrentDirectory + "\\ReportTemplate";
        private int unit = 1;
        bool previewing = false;
        Font defaultFont = null;
        Color defaultColor = Color.Black;
        Point defaultLocation = new Point();
        List<Control> selecteds = new List<Control>();
        private string currentLabel = string.Empty;
        Dictionary<string, string> CurrentPrint = new Dictionary<string, string>();
        private bool isManualClear = false;

        int multipleX = ConfigUtil.Instance.PrintTemplateX;
        int multipleY = ConfigUtil.Instance.PrintTemplateY;
        int fontMultiple = ConfigUtil.Instance.PrintTemplateSize;
        public FrmPrintSet(Dictionary<string, string> printSet, string labelName)
        {
            InitializeComponent();
            labelName = "Default";
            CurrentPrint = printSet;
            currentLabel = labelName;
            LoadItems();
            InitTreeNode(CurrentPrint);
            print_width.ValueChanged += PrintSize_ValueChanged;
            print_height.ValueChanged += PrintSize_ValueChanged;
            print_width.TextChanged += PrintWidth_TextChanged;
            print_height.Value = print_width.Value;
        }

        /// <summary>
        /// 处理宽度文本框的文本改变事件
        /// </summary>
        private void PrintWidth_TextChanged(object sender, EventArgs e)
        {
            // 延迟处理，避免频繁触发
            if (!print_width.Focused)
                return;

            // 尝试解析当前文本值
            if (decimal.TryParse(print_width.Text, out decimal widthValue))
            {
                // 确保值在有效范围内
                if (widthValue >= print_width.Minimum && widthValue <= print_width.Maximum)
                {
                    // 同步高度值
                    print_height.Value = widthValue;

                    // 自动计算缩放比例
                    float scale = (float)widthValue / 901f;
                    txtZoomScale.Text = scale.ToString("F5");
                }
            }
        }

        private void PrintSize_ValueChanged(object sender, EventArgs e)
        {
            if (sender == print_width)
            {
                // 高度自动同步为宽度的值
                print_height.Value = print_width.Value;
            }

            // 自动计算缩放比例
            if (print_width.Value > 0)
            {
                // 计算比例：目标尺寸(毫米) / 设计尺寸(像素)
                // 假设设计尺寸是901像素对应实际打印
                float scale = (float)print_width.Value / 901f;
                txtZoomScale.Text = scale.ToString("F5");  // 显示5位小数
            }
        }

        private void InitTreeNode(Dictionary<string, string> printSet)
        {
            list.Clear();
            teNode.Nodes.Clear();
            list.Add(new TreeNodeData { id = "1", fid = "0", title = "信息" });
            list.Add(new TreeNodeData { id = "2", fid = "0", title = "二维码" });
            // 添加旋转文本节点
            TreeNodeData rotateNode = new TreeNodeData { id = "rotate", fid = "0", title = "旋转180°" };
            list.Add(rotateNode);

            foreach (string item in printSet.Keys)
            {
                list.Add(new TreeNodeData { id = printSet[item], fid = "1", title = item });
                if (printSet[item] == "LabelBarCode")
                {
                    list.Add(new TreeNodeData { id = printSet[item], fid = "2", title = item });
                }

                // 旋转文本（关键：通过id添加"_rotate"后缀来区分）
                list.Add(new TreeNodeData
                {
                    id = printSet[item] + "_rotate",
                    fid = "rotate",  // 父节点是旋转文本
                    title = item + " (180°)"
                });
            }
            Display("0");
            teNode.ExpandAll();
        }
        //递归
        void Display(string fid, TreeNode node = null)
        {
            foreach (TreeNodeData s in list.Where(i => i.fid == fid))
            {
                TreeNodeCollection tnc = (node == null ? teNode.Nodes : node.Nodes);
                TreeNode nod = tnc.Add(s.id, s.title);
                Display(s.id, nod);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            List<DrawItem> items = GetDrawItem();
            DrawHelper.SaveToFile(string.Format(path + "\\{0}.xml", currentLabel), items.ToArray());
            //this.panel1.Controls.Clear();
            //LoadItems();
        }
        private void btnDesign_Click(object sender, EventArgs e)
        {
            previewing = false;
            LoadItems();
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                if (e.KeyCode == Keys.A)
                {
                    foreach (Control c in this.panel1.Controls)
                    {
                        selecteds.Add(c);
                    }
                }
                else if (e.KeyCode == Keys.Right)
                {
                    foreach (Control c in selecteds)
                    {
                        c.Location = new Point(c.Location.X + unit, c.Location.Y);
                    }
                }
                else if (e.KeyCode == Keys.Left)
                {
                    foreach (Control c in selecteds)
                    {
                        c.Location = new Point(c.Location.X - unit, c.Location.Y);
                    }
                }
                else if (e.KeyCode == Keys.Up)
                {
                    foreach (Control c in selecteds)
                    {
                        c.Location = new Point(c.Location.X, c.Location.Y - unit);
                    }
                }
                else if (e.KeyCode == Keys.Down)
                {
                    foreach (Control c in selecteds)
                    {
                        c.Location = new Point(c.Location.X, c.Location.Y + unit);
                    }
                }
            }
        }
        private void menuItemDelete_Click(object sender, EventArgs e)
        {
            Control ctl = this.contextMenuStrip1.SourceControl;
            if (ctl.Parent.Equals(panel1))
            {
                this.panel1.Controls.Remove(ctl);
            }
        }
        private void menuItemFont_Click(object sender, EventArgs e)
        {
            FontDialog dlg = new FontDialog();
            dlg.Font = defaultFont;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Control ctl = this.contextMenuStrip1.SourceControl;
                if (ctl.Equals(this.panel1))
                {
                    foreach (Control item in this.panel1.Controls)
                    {
                        item.Font = dlg.Font;
                    }
                }
                else if (ctl is TextBoxExt)
                {
                    ctl.Font = dlg.Font;
                }
                else if (ctl is LabelHeader)
                {
                    ctl.Font = dlg.Font;
                }
                else if (ctl is LabelExt)
                {
                    if (ctl.Width > ctl.Height)
                        ctl.Height = Convert.ToInt32(dlg.Font.Size);
                    else
                        ctl.Width = Convert.ToInt32(dlg.Font.Size);
                }
                else if (ctl is LabelBarCode)
                {
                    ctl.Font = dlg.Font;
                }
            }
        }
        private void menuItemColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            dlg.Color = defaultColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Control ctl = this.contextMenuStrip1.SourceControl;
                if (ctl.Equals(this.panel1))
                {
                    foreach (Control item in this.panel1.Controls)
                    {
                        item.ForeColor = dlg.Color;
                    }
                }
                else if (ctl is TextBoxExt)
                {
                    ctl.ForeColor = dlg.Color;
                }
                else if (ctl is LabelExt)
                {
                    ctl.BackColor = dlg.Color;
                }
                else if (ctl is LabelHeader)
                {
                    ctl.ForeColor = dlg.Color;
                }
                else if (ctl is LabelBarCode)
                {
                    ctl.ForeColor = dlg.Color;
                }
            }
        }
        private void menuItemBgImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "(*.jpg)|*.jpg|(*.png)|*.png";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                PictureBox pic = new PictureBox();
                pic.Image = Image.FromFile(dlg.FileName);
                pic.Width = pic.Image.Width;
                pic.Height = pic.Image.Height;
                pic.ContextMenuStrip = this.contextMenuStrip1;
                WinHelper helper = new WinHelper(pic);
                this.panel1.Controls.Add(pic);
            }
        }
        private void menuItemText_Click(object sender, EventArgs e)
        {
            TextBoxExt txt = new TextBoxExt();
            txt.Text = "新增文本内容";
            txt.Location = defaultLocation;
            txt.ContextMenuStrip = this.contextMenuStrip1;
            this.panel1.Controls.Add(txt);
        }
        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            defaultLocation = e.Location;
            AutoCancelPreview();
        }
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            Control ctl = this.contextMenuStrip1.SourceControl;
            defaultFont = ctl.Font;
            defaultColor = ctl.ForeColor;
            bool visible = ctl == this.panel1;
            this.menuItemDelete.Visible = !visible;
            //this.menuItemText.Visible = visible;
            this.menuItemBgImage.Visible = visible;
            this.menuItemColor.Visible = !visible;
            this.menuItemLineH.Visible = visible;
            this.menuItemLineV.Visible = visible;
        }

        /// <summary>
        /// 预览
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (!previewing)
            {
                btnSave_Click(sender, e);
                previewing = true;
                // 确保模板目录存在
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // 核心优化：直接获取绘制项，无需先保存再读取（移除冗余IO）
                List<DrawItem> items = GetDrawItem();

                // 清空面板控件，准备绘制预览图
                this.panel1.Controls.Clear();
                // 创建与面板等大的位图用于绘制预览
                Bitmap bmp = new Bitmap(this.panel1.Width, this.panel1.Height);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    // 开启所有抗锯齿+文本优化，确保旋转后文字清晰
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    // 清空画布为面板背景色
                    g.Clear(this.panel1.BackColor);

                    // 优化：合并所有元素的绘制循环（减少一次遍历）
                    foreach (var item in items)
                    {
                        // 绘制非文本元素（直线/图片）
                        if (item is DrawLine line)
                        {
                            using (Pen pen = new Pen(line.Color, line.Width))
                            {
                                g.DrawLine(pen, line.Point1, line.Point2);
                            }
                        }
                        else if (item is DrawImage image && image.Image != null)
                        {
                            g.DrawImage(image.Image, image.Location);
                        }
                        // 绘制文本元素（普通文本/旋转文本/条形码）
                        else if (item is DrawLabel label)
                        {
                            using (Brush brush = new SolidBrush(label.Color))
                            {
                                if (label.Rotation == 180)
                                {
                                    // 调试提示（可选，可注释）
                                    //MessageBox.Show($"文本：{label.Text}，旋转角度：{label.Rotation}");

                                    // 步骤1：保存当前绘图状态
                                    var state = g.Save();

                                    // 核心：绕文本自身中心旋转180°且位置不变的三步法
                                    PointF labelCenter = new PointF(
                                        label.Location.X + label.Size.Width / 2,
                                        label.Location.Y + label.Size.Height / 2
                                    );
                                    // 平移到文本中心
                                    g.TranslateTransform(labelCenter.X, labelCenter.Y);
                                    // 绕中心旋转180°
                                    g.RotateTransform(180);
                                    // 平移回原位置
                                    g.TranslateTransform(-labelCenter.X, -labelCenter.Y);

                                    // 绘制旋转后的文字（居中显示）
                                    StringFormat format = new StringFormat
                                    {
                                        Alignment = StringAlignment.Center,
                                        LineAlignment = StringAlignment.Center
                                    };
                                    g.DrawString(label.Text, label.Font, brush,
                                        new RectangleF(label.Location, label.Size), format);

                                    // 恢复绘图状态，避免影响后续元素
                                    g.Restore(state);
                                }
                                else
                                {
                                    // 普通文字绘制（左上对齐）
                                    StringFormat format = new StringFormat
                                    {
                                        Alignment = StringAlignment.Near,
                                        LineAlignment = StringAlignment.Near
                                    };
                                    g.DrawString(label.Text, label.Font, brush, label.Location, format);
                                }
                            }
                        }
                        else if (item is DrawText text)
                        {
                            using (Brush brush = new SolidBrush(text.Color))
                            {
                                g.DrawString(text.Text, text.Font, brush, text.Location);
                            }
                        }
                        else if (item is DrawBarCode code)
                        {
                            using (Brush brush = new SolidBrush(code.Color))
                            {
                                // 绘制条形码文本
                                g.DrawString(code.Text, code.Font, brush, code.Location);
                                // 绘制条形码边框（辅助预览）
                                Rectangle rect = new Rectangle(code.Location, code.Size);
                                g.DrawRectangle(Pens.Black, rect);
                            }
                        }
                    }
                }

                // 将绘制好的位图设为面板背景，实现预览效果
                this.panel1.BackgroundImage = bmp;
                this.panel1.BackgroundImageLayout = ImageLayout.None;
                // 修改按钮文本为“取消预览”
                btnPreview.Text = "取消预览";
            }
            else
            {
                // 退出预览模式
                previewing = false;
                // 清空面板背景图
                this.panel1.BackgroundImage = null;
                // 重新加载模板控件，恢复设计模式
                LoadItems();
                // 恢复按钮文本
                btnPreview.Text = "预览";
            }
        }

        private void menuItemLine_Click(object sender, EventArgs e)
        {
            LabelExt lbl = new LabelExt();
            lbl.AutoSize = false;
            lbl.Location = defaultLocation;
            if (sender == menuItemLineH)
            {
                lbl.Size = new Size(400, 5);
            }
            else
            {
                lbl.Size = new Size(5, 400);
            }
            this.panel1.Controls.Add(lbl);
        }
        private void btnFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "(*.xml)|*.xml";
            dlg.InitialDirectory = ".";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                path = dlg.FileName;
                LoadItems();
            }
        }
        private void btnViewCode_Click(object sender, EventArgs e)
        {
            //CodeView cv = null;
            //if (!previewing)
            //{
            //    cv = new CodeView(DrawHelper.GetXmlString(GetDrawItem().ToArray()));
            //}
            //else
            //{
            //    previewing = false;
            //    string xml = string.Empty;
            //    cv = new CodeView(File.ReadAllText(path, Encoding.Default));
            //}
            //if (cv.ShowDialog() == DialogResult.OK)
            //{
            //    List<DrawItem> items = DrawHelper.GetDrawItemFromXmlString(cv.Code);
            //    DrawHelper.SaveToFile(path, items.ToArray());
            //    LoadItems();
            //}
        }
        private void LoadItems()
        {
            // 如果不是手动清除，且有控件，询问用户是否保存
            if (!isManualClear && this.panel1.Controls.Count > 0)
            {
                var result = MessageBox.Show("加载新模板会覆盖当前设计，是否继续？",
                    "确认",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }
            }
            //string strPath= App.g
            string p = string.Format(path + "\\{0}.xml", currentLabel);
            if (!File.Exists(p))
            {
                return;
            }
            this.panel1.Controls.Clear();

            List<DrawItem> items = DrawHelper.GetDrawItem(p);
            foreach (var item in items)
            {
                if (item is DrawPage)
                {
                    // 保存页面信息并更新UI
                    currentPage = item as DrawPage;
                    print_width.Value = currentPage.PrintWidth;
                    print_height.Value = currentPage.PrintHeight;
                    txtZoomScale.Text = currentPage.PrintScale.ToString("F5");
                }
                else if (item is DrawText)
                {
                    #region 文本
                    DrawText di = item as DrawText;
                    TextBoxExt txt = new TextBoxExt();
                    txt.Name = di.Id;
                    txt.Text = di.Text;
                    txt.Font = di.Font;
                    txt.ForeColor = di.Color;
                    txt.Location = di.Location;
                    txt.Size = di.Size;
                    txt.ContextMenuStrip = this.contextMenuStrip1;
                    this.panel1.Controls.Add(txt);
                    #endregion
                }
                else if (item is DrawLabel)
                {
                    DrawLabel di = item as DrawLabel;
                    // 检查是否有旋转角度
                    if (di.Rotation != 0)
                    {
                        LabelHeaderRotated txt = new LabelHeaderRotated();
                        txt.Name = di.Id;
                        txt.Text = di.Text;
                        txt.Font = di.Font;
                        txt.ForeColor = di.Color;
                        txt.Location = di.Location;
                        txt.Size = di.Size;
                        txt.SetRotation(di.Rotation); // 设置旋转角度
                        txt.ContextMenuStrip = this.contextMenuStrip1;
                        this.panel1.Controls.Add(txt);
                    }
                    else
                    {
                        LabelHeader txt = new LabelHeader();
                        txt.Name = di.Id;
                        txt.Text = di.Text;
                        txt.Font = di.Font;
                        txt.ForeColor = di.Color;
                        txt.Location = di.Location;
                        txt.Size = di.Size;
                        txt.ContextMenuStrip = this.contextMenuStrip1;
                        this.panel1.Controls.Add(txt);
                    }
                }
                else if (item is DrawBarCode)
                {
                    DrawBarCode di = item as DrawBarCode;
                    LabelBarCode txt = new LabelBarCode();
                    txt.Name = di.Id;
                    txt.Text = di.Text;
                    txt.Font = di.Font;
                    txt.ForeColor = di.Color;
                    txt.Location = di.Location;
                    txt.Size = di.Size;
                    txt.ContextMenuStrip = this.contextMenuStrip1;
                    this.panel1.Controls.Add(txt);
                }
                else if (item is DrawLine)
                {
                    #region 直线
                    DrawLine di = item as DrawLine;
                    LabelExt lbl = new LabelExt();
                    lbl.Location = di.Point1;
                    int width = Math.Abs(di.Point2.X - di.Point1.X);
                    int height = Math.Abs(di.Point2.Y - di.Point1.Y);
                    if (width > height)
                        lbl.Size = new Size(width, Convert.ToInt32(di.Width));
                    else
                        lbl.Size = new Size(Convert.ToInt32(di.Width), height);
                    lbl.BackColor = di.Color;
                    lbl.ContextMenuStrip = this.contextMenuStrip1;
                    this.panel1.Controls.Add(lbl);
                    #endregion
                }
                else if (item is DrawImage)
                {
                    #region 图片
                    DrawImage di = item as DrawImage;
                    PictureBox pic = new PictureBox();
                    pic.Image = di.Image;
                    pic.Location = di.Location;
                    pic.ContextMenuStrip = this.contextMenuStrip1;
                    WinHelper helper = new WinHelper(pic);
                    this.panel1.Controls.Add(pic);
                    #endregion
                }
            }
        }

        /// <summary>
        /// 获取面板上所有控件对应的绘制项
        /// </summary>
        /// <returns></returns>
        private List<DrawItem> GetDrawItem()
        {
            List<DrawItem> items = new List<DrawItem>();

            // 创建或更新DrawPage
            if (currentPage == null)
            {
                currentPage = new DrawPage();
            }

            // 更新页面尺寸和缩放比例
            currentPage.PrintWidth = (int)print_width.Value;
            currentPage.PrintHeight = (int)print_height.Value;
            float printScale = 1.0f;
            if (!float.TryParse(txtZoomScale.Text, out printScale))
            {
                printScale = 1.0f;
            }
            currentPage.PrintScale = printScale;

            items.Add(currentPage);

            // 遍历面板上的所有控件，转换为DrawItem对象
            foreach (Control ctl in panel1.Controls)
            {
                if (ctl is TextBoxExt)
                {
                    DrawText lbl = new DrawText();
                    lbl.Id = ctl.Name;
                    lbl.Location = ctl.Location;
                    lbl.Font = ctl.Font;
                    lbl.Text = ctl.Text;
                    lbl.Size = ctl.Size;
                    lbl.Color = ctl.ForeColor;
                    items.Add(lbl);
                }
                else if (ctl is LabelHeaderRotated)
                {
                    DrawLabel lbl = new DrawLabel();
                    lbl.Id = ctl.Name;
                    lbl.Location = ctl.Location;
                    lbl.Font = ctl.Font;
                    lbl.Text = ctl.Text;
                    lbl.Size = ctl.Size;
                    lbl.Color = ctl.ForeColor;
                    // 保存旋转角度（核心：确保预览能读取到180°）
                    lbl.Rotation = ((LabelHeaderRotated)ctl).GetRotation();
                    items.Add(lbl);
                }
                else if (ctl is LabelHeader)
                {
                    DrawLabel lbl = new DrawLabel();
                    lbl.Id = ctl.Name;
                    lbl.Location = ctl.Location;
                    lbl.Font = ctl.Font;
                    lbl.Text = ctl.Text;
                    lbl.Size = ctl.Size;
                    lbl.Color = ctl.ForeColor;
                    items.Add(lbl);
                }
                else if (ctl is LabelBarCode)
                {
                    DrawBarCode code = new DrawBarCode();
                    code.Id = ctl.Name;
                    code.Location = ctl.Location;
                    code.Font = ctl.Font;
                    code.Text = ctl.Text;
                    code.Size = ctl.Size;
                    code.Color = ctl.ForeColor;
                    items.Add(code);
                }
                else if (ctl is LabelExt)
                {
                    DrawLine lbl = new DrawLine();
                    int width = Math.Abs(ctl.Size.Width);
                    int height = Math.Abs(ctl.Size.Height);
                    lbl.Point1 = ctl.Location;
                    lbl.Color = ctl.BackColor;
                    if (width > height)
                    {
                        lbl.Width = ctl.Height;
                        lbl.Point2 = new Point(ctl.Location.X + ctl.Width, lbl.Point1.Y);
                    }
                    else
                    {
                        lbl.Width = ctl.Width;
                        lbl.Point2 = new Point(lbl.Point1.X, ctl.Location.Y + ctl.Height);
                    }
                    items.Add(lbl);
                }
                else if (ctl is PictureBox)
                {
                    DrawImage image = new DrawImage();
                    image.Location = ctl.Location;
                    image.Image = ((PictureBox)ctl).Image;
                    // 修复冗余：补充Add操作，确保图片能被预览/保存
                    items.Add(image);
                }
            }
            return items;
        }

        /// <summary>
        /// 打印
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            // 开发测试
            //PrintWithWindowsPrinter();
            //return;
            // 计算当前缩放比例
            float printScale = 1.0f;
            if (!float.TryParse(txtZoomScale.Text, out printScale))
            {
                printScale = 1.0f;
            }

            Graphics g = Graphics.FromHwnd(panel1.Handle);
            PointF pf = new PointF(panel1.Location.X, panel1.Location.Y);
            pf = MillimetersToPixelsHepler.PixelsToMillmeters(g, pf);

            if (Hnbc.Protocol.SerialCode.DS.TSCLib.openport("TSC TTP-344M Pro") == 1)
            {
                Hnbc.Protocol.SerialCode.DS.TSCLib.clearbuffer();
                List<DrawItem> items = GetDrawItem();

                foreach (DrawItem item in items)
                {
                    if (item.Type == DrawItemType.Text)
                    {
                        DrawText tt = item as DrawText;
                        int printX = (int)(tt.Location.X * printScale * multipleX);
                        int printY = (int)(tt.Location.Y * printScale * multipleY);
                        int fontSize = (int)(Convert.ToInt32(tt.Font.Size) * fontMultiple * printScale);

                        Hnbc.Protocol.SerialCode.DS.TSCLib.Instance.Windowsfont(
                        printX, printY, fontSize, 0, 0, 0, tt.Font.Name, tt.Text);
                    }
                    else if (item.Type == DrawItemType.BarCode)
                    {
                        DrawBarCode tt = item as DrawBarCode;
                        int printX = (int)(tt.Location.X * printScale * multipleX);
                        int printY = (int)(tt.Location.Y * printScale * multipleY);

                        StringBuilder sb = new StringBuilder("QRCODE");
                        sb.Append(" ");
                        sb.Append(printX + ",");  // X QRCODE條碼左上角X座標
                        sb.Append(printY + ",");  // Y QRCODE條碼左上角Y座標
                        sb.Append("H,");//ECC level 錯誤糾正能力等級 L 7% M 15% Q 25% H 30%
                        sb.Append("4,");//cell width    1~10
                        sb.Append("A,");//mode  自動生成編碼/手動生成編碼 A Auto M Manual
                        sb.Append("0,");//rotation  順時針旋轉角度 0 不旋轉 90    順時針旋轉90度 180   順時針旋轉180度 270   順時針旋轉270度
                        sb.Append("M2,");//model 條碼生成樣式 1 (預設), 原始版本 2 擴大版本
                        sb.Append("S4,");//mask  範圍：0~8，預設7
                        sb.Append("\"");
                        sb.Append(tt.Text);//Data string   二维码內容
                        sb.Append("\"");
                        string cmd = sb.ToString();
                        Hnbc.Protocol.SerialCode.DS.TSCLib.sendcommand(cmd);
                    }
                    else if (item.Type == DrawItemType.Label)
                    {
                        DrawLabel lbl = item as DrawLabel;
                        // 核心修改：复用已验证的Windowsfont旋转方案
                        int rotationAngle = lbl.Rotation == 180 ? 180 : 0; // 判断是否旋转180°
                                                                           // 应用缩放
                        int printX = (int)(lbl.Location.X * printScale * multipleX);
                        int printY = (int)(lbl.Location.Y * printScale * multipleY);
                        int fontSize = (int)(Convert.ToInt32(lbl.Font.Size) * fontMultiple * printScale);

                        // 调用已验证的Windowsfont方法，直接设置旋转角度
                        Hnbc.Protocol.SerialCode.DS.TSCLib.Instance.Windowsfont(
                            printX,          // 横坐标（应用缩放）
                            printY,          // 纵坐标（应用缩放）
                            fontSize,        // 字体大小（应用缩放）
                            rotationAngle,   // 旋转角度：180°或0°
                            2,               // 加粗
                            0,               // 倾斜
                            lbl.Font.Name,   // 字体名称
                            lbl.Text         // 待打印文本
                        );
                    }
                    else if (item.Type == DrawItemType.Line)
                    {
                        DrawLine ll = item as DrawLine;
                        // 应用缩放
                        int printX1 = (int)(ll.Point1.X * printScale * multipleX);
                        int printY1 = (int)(ll.Point1.Y * printScale * multipleY);
                        int printX2 = (int)(ll.Point2.X * printScale * multipleX);
                        int printY2 = (int)(ll.Point2.Y * printScale * multipleY);

                        string msg = string.Empty;
                        if (ll.Point2.X == ll.Point1.X)
                        {
                            // 垂直线
                            msg = " BAR  " + printX1 + "," + printY1 + "," + 10 + "," + (printY2 - printY1) * 2;
                        }
                        else
                        {
                            // 水平线
                            msg = " BAR  " + printX1 + "," + printY1 + "," + (printX2 - printX1) * 2 + "," + 10;
                        }
                        Hnbc.Protocol.SerialCode.DS.TSCLib.sendcommand(msg);
                    }
                    else if (item.Type == DrawItemType.Image)
                    {
                        // 如需支持图片打印可补充逻辑，当前保留空实现
                    }
                }
                Hnbc.Protocol.SerialCode.DS.TSCLib.printlabel("1", "1");
                Hnbc.Protocol.SerialCode.DS.TSCLib.Instance.ClosePort();
            }
        }
        private void teNode_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // 开始拖拽时取消预览
            AutoCancelPreview();
            // 开始进行拖放操作，并将拖放的效果设置成移动。
            sample.title = ((TreeNode)e.Item).Text;
            sample.id = ((TreeNode)e.Item).Name;
            sample.fid = ((TreeNode)e.Item).Parent.Name;
            //sample.id = 
            this.DoDragDrop(e.Item, DragDropEffects.Move);
        }
        private void teNode_DragDrop(object sender, DragEventArgs e)
        {
            // 检查是否是有效的拖拽
            if (sample == null || string.IsNullOrEmpty(sample.id))
            {
                return; // 不是从树节点开始的拖拽，直接返回
            }
            // 检查是否是旋转文本
            if (sample.fid == "rotate" || sample.id.EndsWith("_rotate"))
            {
                Point t = new Point(e.X, e.Y);
                Point pt = this.panel1.PointToScreen(this.panel1.Location);
                Point location = new Point(e.X - pt.X, e.Y - pt.Y);

                // 创建旋转控件（清理冗余的Invalidate/Update）
                LabelHeaderRotated rotatedLabel = new LabelHeaderRotated();
                rotatedLabel.Name = sample.id;
                rotatedLabel.Text = sample.title.Replace(" (180°)", "");
                rotatedLabel.SetRotation(180);
                rotatedLabel.Location = location;
                rotatedLabel.Size = new Size(100, 30);
                rotatedLabel.ContextMenuStrip = this.contextMenuStrip1;

                // 冗余清理：移除无效的Invalidate/Update（控件未添加到面板，调用无意义）
                this.panel1.Controls.Add(rotatedLabel);
            }
            else if (sample.fid == "2" && sample.id == "LabelBarCode")
            {
                LabelBarCode txt = new LabelBarCode();
                txt.Name = sample.id;
                txt.Text = sample.title;
                Point t = new Point(e.X, e.Y);
                Point pt = this.panel1.PointToScreen(this.panel1.Location);
                txt.Location = new Point(e.X - pt.X, e.Y - pt.Y);
                txt.ContextMenuStrip = this.contextMenuStrip1;
                this.panel1.Controls.Add(txt);
            }
            else
            {
                LabelHeader txt = new LabelHeader();
                txt.Name = sample.id;
                txt.Text = sample.title;
                Point t = new Point(e.X, e.Y);
                Point pt = this.panel1.PointToScreen(this.panel1.Location);
                txt.Location = new Point(e.X - pt.X, e.Y - pt.Y);
                txt.ContextMenuStrip = this.contextMenuStrip1;
                this.panel1.Controls.Add(txt);
            }
        }
        private void teNode_DragEnter(object sender, DragEventArgs e)
        {
            // 拖动效果设成移动
            e.Effect = DragDropEffects.Move;
        }
        private void tlLabelHeader_Click(object sender, EventArgs e)
        {
            // 添加控件时取消预览
            AutoCancelPreview();

            LabelHeader txt = new LabelHeader();
            txt.Name = "label";
            txt.Text = "新增文本内容";
            txt.Location = defaultLocation;
            txt.ContextMenuStrip = this.contextMenuStrip1;
            this.panel1.Controls.Add(txt);
        }

        /// <summary>
        /// 清除模板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            // 确认用户是否真的要清除
            if (MessageBox.Show("确定要清除当前模板吗？此操作不可撤销。",
                               "确认清除",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ClearCurrentTemplate();
            }
        }

        /// <summary>
        /// 清除模板方法
        /// </summary>
        private void ClearCurrentTemplate()
        {
            isManualClear = true;  // 标记是手动清除

            // 首先退出预览模式（如果正在预览）
            if (previewing)
            {
                previewing = false;
                btnPreview.Text = "预览";
            }

            // 清空画布上的所有控件
            this.panel1.Controls.Clear();

            // 可选：重置默认位置和字体
            defaultLocation = new Point();
            defaultFont = null;
            defaultColor = Color.Black;

            // 清空选择列表
            selecteds.Clear();

            isManualClear = false;  // 清除标记
        }

        /// <summary>
        /// 自动取消预览
        /// </summary>
        private void AutoCancelPreview()
        {
            if (previewing)
            {
                previewing = false;
                this.panel1.BackgroundImage = null;
                //LoadItems();
                btnPreview.Text = "预览";
            }
        }

        /// <summary>
        /// 最简单的打印方法 - 一步调用Windows标准打印，开发测试效果
        /// </summary>
        private void PrintWithWindowsPrinter()
        {
            try
            {
                // 创建打印文档
                PrintDocument printDoc = new PrintDocument();

                // 设置打印事件
                printDoc.PrintPage += (sender, e) =>
                {
                    // 计算缩放比例
                    float printScale = 1.0f;
                    if (!float.TryParse(txtZoomScale.Text, out printScale))
                    {
                        printScale = 1.0f;
                    }

                    // 获取绘制项
                    List<DrawItem> items = GetDrawItem();

                    // 设置高质量打印
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    // 计算打印比例（从屏幕到打印机）
                    float scaleX = e.Graphics.DpiX / 96f;
                    float scaleY = e.Graphics.DpiY / 96f;

                    // 绘制所有项
                    foreach (DrawItem item in items)
                    {
                        if (item.Type == DrawItemType.Text)
                        {
                            DrawText tt = item as DrawText;
                            float x = tt.Location.X * printScale * scaleX;
                            float y = tt.Location.Y * printScale * scaleY;
                            float fontSize = tt.Font.Size * printScale * scaleX;

                            using (Font printFont = new Font(tt.Font.FontFamily, fontSize, tt.Font.Style))
                            using (Brush brush = new SolidBrush(tt.Color))
                            {
                                e.Graphics.DrawString(tt.Text, printFont, brush, x, y);
                            }
                        }
                        else if (item.Type == DrawItemType.Label)
                        {
                            DrawLabel lbl = item as DrawLabel;
                            float x = lbl.Location.X * printScale * scaleX;
                            float y = lbl.Location.Y * printScale * scaleY;
                            float fontSize = lbl.Font.Size * printScale * scaleX;

                            using (Font printFont = new Font(lbl.Font.FontFamily, fontSize, lbl.Font.Style))
                            using (Brush brush = new SolidBrush(lbl.Color))
                            {
                                if (lbl.Rotation == 180)
                                {
                                    var state = e.Graphics.Save();
                                    float centerX = x + lbl.Size.Width * printScale * scaleX / 2;
                                    float centerY = y + lbl.Size.Height * printScale * scaleY / 2;

                                    e.Graphics.TranslateTransform(centerX, centerY);
                                    e.Graphics.RotateTransform(180);
                                    e.Graphics.TranslateTransform(-centerX, -centerY);

                                    e.Graphics.DrawString(lbl.Text, printFont, brush, x, y);
                                    e.Graphics.Restore(state);
                                }
                                else
                                {
                                    e.Graphics.DrawString(lbl.Text, printFont, brush, x, y);
                                }
                            }
                        }
                        else if (item.Type == DrawItemType.Line)
                        {
                            DrawLine line = item as DrawLine;
                            float x1 = line.Point1.X * printScale * scaleX;
                            float y1 = line.Point1.Y * printScale * scaleY;
                            float x2 = line.Point2.X * printScale * scaleX;
                            float y2 = line.Point2.Y * printScale * scaleY;

                            using (Pen pen = new Pen(line.Color, line.Width * printScale * scaleX))
                            {
                                e.Graphics.DrawLine(pen, x1, y1, x2, y2);
                            }
                        }
                        else if (item.Type == DrawItemType.Image)
                        {
                            DrawImage img = item as DrawImage;
                            if (img.Image != null)
                            {
                                float x = img.Location.X * printScale * scaleX;
                                float y = img.Location.Y * printScale * scaleY;
                                float width = img.Image.Width * printScale * scaleX;
                                float height = img.Image.Height * printScale * scaleY;

                                e.Graphics.DrawImage(img.Image, x, y, width, height);
                            }
                        }
                    }

                    e.HasMorePages = false;
                };

                // 显示打印对话框
                PrintDialog printDialog = new PrintDialog
                {
                    Document = printDoc,
                    AllowSomePages = true
                };

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    // 开始打印
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    public class TreeNodeData
    {
        public string fid = "0";//父id
        public string id = "0";
        public string title = "";//节点名
    }

    public class LabelHeaderRotated : LabelHeader
    {
        private int rotationAngle = 0;

        public int Rotation
        {
            get { return rotationAngle; }
            set
            {
                rotationAngle = value;
                // 冗余清理：只保留Invalidate()，移除Update()
                this.Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (rotationAngle != 180)
            {
                base.OnPaint(e);
                return;
            }

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var state = e.Graphics.Save();
            PointF center = new PointF(this.Width / 2, this.Height / 2);
            System.Drawing.Drawing2D.Matrix matrix = new System.Drawing.Drawing2D.Matrix();
            matrix.RotateAt(180, center);
            e.Graphics.Transform = matrix;

            using (Brush brush = new SolidBrush(this.ForeColor))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(this.Text, this.Font, brush, new RectangleF(0, 0, this.Width, this.Height), sf);
            }

            e.Graphics.Restore(state);
        }

        public int GetRotation() { return rotationAngle; }
        public void SetRotation(int angle)
        {
            rotationAngle = angle;
            // 冗余清理：只保留Invalidate()
            this.Invalidate();
        }
    }
}
