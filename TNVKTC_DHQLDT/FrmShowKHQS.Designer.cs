namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001F RID: 31
	public partial class FrmShowKHQS : global::System.Windows.Forms.Form
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00034EA4 File Offset: 0x000330A4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00034EDC File Offset: 0x000330DC
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(650, 308);
			base.Name = "FrmShowKHQS";
			this.Text = "Danh mục các ký hiệu quân sự";
			base.Load += new global::System.EventHandler(this.FrmShowKHQS_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040001D6 RID: 470
		private global::System.ComponentModel.IContainer components = null;
	}
}
