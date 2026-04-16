namespace TNVKTC_DHQLDT
{
	// Token: 0x02000022 RID: 34
	public partial class FrmViewCell : global::System.Windows.Forms.Form
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0003C0F4 File Offset: 0x0003A2F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.show = false;
			base.Dispose(disposing);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0003C134 File Offset: 0x0003A334
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmViewCell));
			this.listview = new global::System.Windows.Forms.ListView();
			base.SuspendLayout();
			this.listview.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listview.Location = new global::System.Drawing.Point(0, 0);
			this.listview.Name = "listview";
			this.listview.Size = new global::System.Drawing.Size(619, 356);
			this.listview.TabIndex = 0;
			this.listview.UseCompatibleStateImageBehavior = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(619, 356);
			base.Controls.Add(this.listview);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmViewCell";
			this.Text = "Bảng ký hiệu quân sự";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000250 RID: 592
		public bool show = false;

		// Token: 0x04000254 RID: 596
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000255 RID: 597
		private global::System.Windows.Forms.ListView listview;
	}
}
