namespace TNVKTC_DHQLDT
{
	// Token: 0x02000024 RID: 36
	public partial class FrmHieuUng : global::System.Windows.Forms.Form
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0003D8D4 File Offset: 0x0003BAD4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0003D90C File Offset: 0x0003BB0C
		private void InitializeComponent()
		{
			this.menuStrip1 = new global::System.Windows.Forms.MenuStrip();
			this.mnu_LuHieuUng = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_BayDenViTriHienTai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_QuayQuanhMotViTri = new global::System.Windows.Forms.ToolStripMenuItem();
			this.nhấpNháyĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.dgr_HieuUng = new global::System.Windows.Forms.DataGridView();
			this.ID = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Canh = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TenCanh = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.HieuUng = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Len = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.Xuong = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.Huy = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.ẩnĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hiệnĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dgr_HieuUng).BeginInit();
			base.SuspendLayout();
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_LuHieuUng,
				this.ẩnĐốiTượngToolStripMenuItem,
				this.hiệnĐốiTượngToolStripMenuItem,
				this.nhấpNháyĐốiTượngToolStripMenuItem,
				this.mnu_BayDenViTriHienTai,
				this.mnu_QuayQuanhMotViTri
			});
			this.menuStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new global::System.Drawing.Size(834, 27);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.mnu_LuHieuUng.Name = "mnu_LuHieuUng";
			this.mnu_LuHieuUng.Size = new global::System.Drawing.Size(101, 23);
			this.mnu_LuHieuUng.Text = "Lưu hiệu ứng";
			this.mnu_LuHieuUng.Click += new global::System.EventHandler(this.mnu_LuHieuUng_Click);
			this.mnu_BayDenViTriHienTai.Name = "mnu_BayDenViTriHienTai";
			this.mnu_BayDenViTriHienTai.Size = new global::System.Drawing.Size(147, 23);
			this.mnu_BayDenViTriHienTai.Text = "Bay đến vị trí hiện tại";
			this.mnu_BayDenViTriHienTai.Click += new global::System.EventHandler(this.mnu_BayDenViTriHienTai_Click);
			this.mnu_QuayQuanhMotViTri.Name = "mnu_QuayQuanhMotViTri";
			this.mnu_QuayQuanhMotViTri.Size = new global::System.Drawing.Size(151, 23);
			this.mnu_QuayQuanhMotViTri.Text = "Quay quanh một vị trí";
			this.mnu_QuayQuanhMotViTri.Click += new global::System.EventHandler(this.mnu_QuayQuanhMotViTri_Click);
			this.nhấpNháyĐốiTượngToolStripMenuItem.Name = "nhấpNháyĐốiTượngToolStripMenuItem";
			this.nhấpNháyĐốiTượngToolStripMenuItem.Size = new global::System.Drawing.Size(149, 23);
			this.nhấpNháyĐốiTượngToolStripMenuItem.Text = "Nhấp nháy đối tượng";
			this.nhấpNháyĐốiTượngToolStripMenuItem.Click += new global::System.EventHandler(this.nhấpNháyĐốiTượngToolStripMenuItem_Click);
			this.dgr_HieuUng.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgr_HieuUng.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.ID,
				this.Canh,
				this.TenCanh,
				this.HieuUng,
				this.Len,
				this.Xuong,
				this.Huy
			});
			this.dgr_HieuUng.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dgr_HieuUng.Location = new global::System.Drawing.Point(0, 27);
			this.dgr_HieuUng.Name = "dgr_HieuUng";
			this.dgr_HieuUng.Size = new global::System.Drawing.Size(834, 257);
			this.dgr_HieuUng.TabIndex = 1;
			this.dgr_HieuUng.CellContentClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dgr_HieuUng_CellContentClick_1);
			this.ID.FillWeight = 30f;
			this.ID.HeaderText = "ID";
			this.ID.Name = "ID";
			this.ID.ReadOnly = true;
			this.ID.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.ID.Width = 30;
			this.Canh.FillWeight = 50f;
			this.Canh.HeaderText = "Cảnh";
			this.Canh.Name = "Canh";
			this.Canh.ReadOnly = true;
			this.Canh.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Canh.Width = 50;
			this.TenCanh.HeaderText = "Tên cảnh";
			this.TenCanh.Name = "TenCanh";
			this.TenCanh.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.TenCanh.Width = 200;
			this.HieuUng.HeaderText = "Kiểu hiệu ứng";
			this.HieuUng.Name = "HieuUng";
			this.HieuUng.ReadOnly = true;
			this.HieuUng.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Len.HeaderText = "Di chuyển lên trên";
			this.Len.Name = "Len";
			this.Len.ReadOnly = true;
			this.Len.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.Len.Width = 120;
			this.Xuong.HeaderText = "Di chuyển xuống dưới";
			this.Xuong.Name = "Xuong";
			this.Xuong.ReadOnly = true;
			this.Xuong.Width = 130;
			this.Huy.HeaderText = "Hủy hiệu ứng";
			this.Huy.Name = "Huy";
			this.Huy.ReadOnly = true;
			this.Huy.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.ẩnĐốiTượngToolStripMenuItem.Name = "ẩnĐốiTượngToolStripMenuItem";
			this.ẩnĐốiTượngToolStripMenuItem.Size = new global::System.Drawing.Size(101, 23);
			this.ẩnĐốiTượngToolStripMenuItem.Text = "Ẩn đối tượng";
			this.ẩnĐốiTượngToolStripMenuItem.Click += new global::System.EventHandler(this.ẩnĐốiTượngToolStripMenuItem_Click);
			this.hiệnĐốiTượngToolStripMenuItem.Name = "hiệnĐốiTượngToolStripMenuItem";
			this.hiệnĐốiTượngToolStripMenuItem.Size = new global::System.Drawing.Size(111, 23);
			this.hiệnĐốiTượngToolStripMenuItem.Text = "Hiện đối tượng";
			this.hiệnĐốiTượngToolStripMenuItem.Click += new global::System.EventHandler(this.hiệnĐốiTượngToolStripMenuItem_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(834, 284);
			base.Controls.Add(this.dgr_HieuUng);
			base.Controls.Add(this.menuStrip1);
			base.MainMenuStrip = this.menuStrip1;
			base.Name = "FrmHieuUng";
			this.Text = "Tạo hiệu ứng, trình chiếu";
			base.Load += new global::System.EventHandler(this.FrmHieuUng_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dgr_HieuUng).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400025A RID: 602
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400025B RID: 603
		private global::System.Windows.Forms.MenuStrip menuStrip1;

		// Token: 0x0400025C RID: 604
		private global::System.Windows.Forms.ToolStripMenuItem mnu_BayDenViTriHienTai;

		// Token: 0x0400025D RID: 605
		private global::System.Windows.Forms.ToolStripMenuItem nhấpNháyĐốiTượngToolStripMenuItem;

		// Token: 0x0400025E RID: 606
		private global::System.Windows.Forms.DataGridView dgr_HieuUng;

		// Token: 0x0400025F RID: 607
		private global::System.Windows.Forms.ToolStripMenuItem mnu_LuHieuUng;

		// Token: 0x04000260 RID: 608
		private global::System.Windows.Forms.DataGridViewTextBoxColumn ID;

		// Token: 0x04000261 RID: 609
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Canh;

		// Token: 0x04000262 RID: 610
		private global::System.Windows.Forms.DataGridViewTextBoxColumn TenCanh;

		// Token: 0x04000263 RID: 611
		private global::System.Windows.Forms.DataGridViewTextBoxColumn HieuUng;

		// Token: 0x04000264 RID: 612
		private global::System.Windows.Forms.DataGridViewButtonColumn Len;

		// Token: 0x04000265 RID: 613
		private global::System.Windows.Forms.DataGridViewButtonColumn Xuong;

		// Token: 0x04000266 RID: 614
		private global::System.Windows.Forms.DataGridViewButtonColumn Huy;

		// Token: 0x04000267 RID: 615
		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuayQuanhMotViTri;

		// Token: 0x04000268 RID: 616
		private global::System.Windows.Forms.ToolStripMenuItem ẩnĐốiTượngToolStripMenuItem;

		// Token: 0x04000269 RID: 617
		private global::System.Windows.Forms.ToolStripMenuItem hiệnĐốiTượngToolStripMenuItem;
	}
}
