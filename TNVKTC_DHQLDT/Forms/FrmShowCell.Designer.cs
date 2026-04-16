namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001D RID: 29
	public partial class FrmShowCell : global::System.Windows.Forms.Form
	{
		// Token: 0x06000210 RID: 528 RVA: 0x00033D48 File Offset: 0x00031F48
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00033D80 File Offset: 0x00031F80
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmShowCell));
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnu_25 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_30 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_35 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_40 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_45 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_50 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_25,
				this.mnu_30,
				this.mnu_35,
				this.mnu_40,
				this.mnu_45,
				this.mnu_50
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(176, 148);
			this.mnu_25.Name = "mnu_25";
			this.mnu_25.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_25.Text = "25x25 điểm ảnh";
			this.mnu_25.Click += new global::System.EventHandler(this.mnu_25_Click);
			this.mnu_30.Name = "mnu_30";
			this.mnu_30.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_30.Text = "30x30 điểm ảnh";
			this.mnu_30.Click += new global::System.EventHandler(this.mnu_30_Click);
			this.mnu_35.Name = "mnu_35";
			this.mnu_35.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_35.Text = "35x35 điểm ảnh";
			this.mnu_35.Click += new global::System.EventHandler(this.mnu_35_Click);
			this.mnu_40.Name = "mnu_40";
			this.mnu_40.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_40.Text = "40x40 điểm ảnh";
			this.mnu_40.Click += new global::System.EventHandler(this.mnu_40_Click);
			this.mnu_45.Name = "mnu_45";
			this.mnu_45.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_45.Text = "45x45 điểm ảnh";
			this.mnu_45.Click += new global::System.EventHandler(this.mnu_45_Click);
			this.mnu_50.Name = "mnu_50";
			this.mnu_50.Size = new global::System.Drawing.Size(175, 24);
			this.mnu_50.Text = "50x50 điểm ảnh";
			this.mnu_50.Click += new global::System.EventHandler(this.mnu_50_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.AutoScroll = true;
			this.AutoSize = true;
			base.ClientSize = new global::System.Drawing.Size(528, 272);
			this.ContextMenuStrip = this.contextMenuStrip1;
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "FrmShowCell";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Ký hiệu quân sự";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040001C4 RID: 452
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001C5 RID: 453
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x040001C6 RID: 454
		private global::System.Windows.Forms.ToolStripMenuItem mnu_25;

		// Token: 0x040001C7 RID: 455
		private global::System.Windows.Forms.ToolStripMenuItem mnu_30;

		// Token: 0x040001C8 RID: 456
		private global::System.Windows.Forms.ToolStripMenuItem mnu_35;

		// Token: 0x040001C9 RID: 457
		private global::System.Windows.Forms.ToolStripMenuItem mnu_40;

		// Token: 0x040001CA RID: 458
		private global::System.Windows.Forms.ToolStripMenuItem mnu_45;

		// Token: 0x040001CB RID: 459
		private global::System.Windows.Forms.ToolStripMenuItem mnu_50;
	}
}
