namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000E RID: 14
	public partial class FrmColorTable : global::System.Windows.Forms.Form
	{
		// Token: 0x06000102 RID: 258 RVA: 0x0001FD78 File Offset: 0x0001DF78
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0001FDB0 File Offset: 0x0001DFB0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.pic_BangMau = new global::System.Windows.Forms.PictureBox();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnu_Thoat = new global::System.Windows.Forms.ToolStripMenuItem();
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.pic_BangMau).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.pic_BangMau.ContextMenuStrip = this.contextMenuStrip1;
			this.pic_BangMau.Location = new global::System.Drawing.Point(136, 78);
			this.pic_BangMau.Name = "pic_BangMau";
			this.pic_BangMau.Size = new global::System.Drawing.Size(100, 50);
			this.pic_BangMau.TabIndex = 0;
			this.pic_BangMau.TabStop = false;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_Thoat
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(114, 28);
			this.mnu_Thoat.Name = "mnu_Thoat";
			this.mnu_Thoat.Size = new global::System.Drawing.Size(152, 24);
			this.mnu_Thoat.Text = "Thoát";
			this.mnu_Thoat.Click += new global::System.EventHandler(this.mnu_Thoat_Click);
			this.timer1.Interval = 500;
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(566, 298);
			this.ContextMenuStrip = this.contextMenuStrip1;
			base.Controls.Add(this.pic_BangMau);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "FrmColorTable";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "FrmColorTable";
			base.Load += new global::System.EventHandler(this.FrmColorTable_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pic_BangMau).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400008F RID: 143
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000090 RID: 144
		private global::System.Windows.Forms.PictureBox pic_BangMau;

		// Token: 0x04000091 RID: 145
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.ToolStripMenuItem mnu_Thoat;

		// Token: 0x04000093 RID: 147
		private global::System.Windows.Forms.Timer timer1;
	}
}
