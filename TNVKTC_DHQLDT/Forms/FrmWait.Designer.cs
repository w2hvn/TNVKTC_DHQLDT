namespace TNVKTC_DHQLDT
{
	// Token: 0x02000023 RID: 35
	public partial class FrmWait : global::System.Windows.Forms.Form
	{
		// Token: 0x06000272 RID: 626 RVA: 0x0003C3E4 File Offset: 0x0003A5E4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0003C41C File Offset: 0x0003A61C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmWait));
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			base.SuspendLayout();
			this.progressBar1.Location = new global::System.Drawing.Point(2, 5);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(512, 23);
			this.progressBar1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(514, 32);
			base.Controls.Add(this.progressBar1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(530, 70);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(530, 70);
			base.Name = "FrmWait";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hãy đợi trong giây lát để chương trình khởi tạo dữ liệu";
			base.Load += new global::System.EventHandler(this.FrmWait_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000257 RID: 599
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000258 RID: 600
		private global::System.Windows.Forms.ProgressBar progressBar1;
	}
}
