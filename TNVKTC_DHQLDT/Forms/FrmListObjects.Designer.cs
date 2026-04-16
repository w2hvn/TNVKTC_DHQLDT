namespace TNVKTC_DHQLDT
{
	// Token: 0x02000019 RID: 25
	public partial class FrmListObjects : global::System.Windows.Forms.Form
	{
		// Token: 0x0600016C RID: 364 RVA: 0x0002804C File Offset: 0x0002624C
		protected override void Dispose(bool disposing)
		{
			disposing = false;
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00028088 File Offset: 0x00026288
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmListObjects));
			this.mnu_ListObjects = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnu_AddGroupElem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SaveObjects = new global::System.Windows.Forms.ToolStripMenuItem();
			this.t_Save = new global::System.Windows.Forms.Timer(this.components);
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.tv_ListObjects = new global::TNVKTC_DHQLDT.MultiSelectTreeview();
			this.tb_KeyIn = new global::System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.mnu_ListObjects.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.mnu_ListObjects.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_AddGroupElem,
				this.mnu_SaveObjects
			});
			this.mnu_ListObjects.Name = "mnu_ListObjects";
			this.mnu_ListObjects.Size = new global::System.Drawing.Size(212, 52);
			this.mnu_AddGroupElem.Name = "mnu_AddGroupElem";
			this.mnu_AddGroupElem.Size = new global::System.Drawing.Size(211, 24);
			this.mnu_AddGroupElem.Text = "Thêm nhóm đối tượng";
			this.mnu_AddGroupElem.Click += new global::System.EventHandler(this.mnu_AddGroupElem_Click);
			this.mnu_SaveObjects.Name = "mnu_SaveObjects";
			this.mnu_SaveObjects.Size = new global::System.Drawing.Size(211, 24);
			this.mnu_SaveObjects.Text = "Lưu";
			this.mnu_SaveObjects.Click += new global::System.EventHandler(this.mnu_SaveObjects_Click);
			this.t_Save.Interval = 30000;
			this.t_Save.Tick += new global::System.EventHandler(this.t_Save_Tick);
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "Cut.png");
			this.imageList1.Images.SetKeyName(1, "Paste.png");
			this.tv_ListObjects.CheckBoxes = true;
			this.tv_ListObjects.ContextMenuStrip = this.mnu_ListObjects;
			this.tv_ListObjects.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tv_ListObjects.Location = new global::System.Drawing.Point(3, 3);
			this.tv_ListObjects.Name = "tv_ListObjects";
			this.tv_ListObjects.SelectedNodes = (global::System.Collections.Generic.List<global::System.Windows.Forms.TreeNode>)componentResourceManager.GetObject("tv_ListObjects.SelectedNodes");
			this.tv_ListObjects.Size = new global::System.Drawing.Size(230, 396);
			this.tv_ListObjects.TabIndex = 3;
			this.tv_ListObjects.AfterLabelEdit += new global::System.Windows.Forms.NodeLabelEditEventHandler(this.tv_ListObjects_AfterLabelEdit);
			this.tv_ListObjects.AfterCheck += new global::System.Windows.Forms.TreeViewEventHandler(this.tv_ListObjects_AfterCheck);
			this.tv_ListObjects.AfterSelect += new global::System.Windows.Forms.TreeViewEventHandler(this.tv_ListObjects_AfterSelect);
			this.tv_ListObjects.NodeMouseClick += new global::System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tv_ListObjects_NodeMouseClick);
			this.tv_ListObjects.NodeMouseDoubleClick += new global::System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tv_ListObjects_NodeMouseDoubleClick);
			this.tv_ListObjects.DragDrop += new global::System.Windows.Forms.DragEventHandler(this.tv_ListObjects_DragDrop);
			this.tv_ListObjects.DragOver += new global::System.Windows.Forms.DragEventHandler(this.tv_ListObjects_DragOver);
			this.tv_ListObjects.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.tv_ListObjects_MouseClick);
			this.tv_ListObjects.MouseDoubleClick += new global::System.Windows.Forms.MouseEventHandler(this.tv_ListObjects_MouseDoubleClick);
			this.tv_ListObjects.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.tv_ListObjects_MouseDown);
			this.tb_KeyIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tb_KeyIn.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tb_KeyIn.Location = new global::System.Drawing.Point(3, 405);
			this.tb_KeyIn.Name = "tb_KeyIn";
			this.tb_KeyIn.Size = new global::System.Drawing.Size(230, 29);
			this.tb_KeyIn.TabIndex = 4;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.tb_KeyIn, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.tv_ListObjects, 0, 0);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Absolute, 35f));
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(236, 437);
			this.tableLayoutPanel1.TabIndex = 5;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(236, 437);
			base.Controls.Add(this.tableLayoutPanel1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmListObjects";
			this.Text = "Danh sách các đối tượng";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.FrmListObjects_FormClosing);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.FrmListObjects_FormClosed);
			base.Load += new global::System.EventHandler(this.FrmListObjects_Load);
			this.mnu_ListObjects.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000F9 RID: 249
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000FA RID: 250
		private global::System.Windows.Forms.Timer t_Save;

		// Token: 0x040000FB RID: 251
		private global::System.Windows.Forms.ContextMenuStrip mnu_ListObjects;

		// Token: 0x040000FC RID: 252
		private global::System.Windows.Forms.ToolStripMenuItem mnu_AddGroupElem;

		// Token: 0x040000FD RID: 253
		private global::System.Windows.Forms.ToolStripMenuItem mnu_SaveObjects;

		// Token: 0x040000FE RID: 254
		private global::TNVKTC_DHQLDT.MultiSelectTreeview tv_ListObjects;

		// Token: 0x040000FF RID: 255
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.TextBox tb_KeyIn;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
	}
}
