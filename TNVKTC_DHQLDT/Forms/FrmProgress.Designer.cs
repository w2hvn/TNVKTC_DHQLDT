namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001B RID: 27
	public partial class FrmProgress : global::System.Windows.Forms.Form
	{
		// Token: 0x060001EE RID: 494 RVA: 0x000303C8 File Offset: 0x0002E5C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00030400 File Offset: 0x0002E600
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmProgress));
			this.l_Tite = new global::System.Windows.Forms.Label();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			base.SuspendLayout();
			this.l_Tite.Font = new global::System.Drawing.Font("Times New Roman", 12f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.l_Tite.Location = new global::System.Drawing.Point(3, 7);
			this.l_Tite.Name = "l_Tite";
			this.l_Tite.Size = new global::System.Drawing.Size(480, 19);
			this.l_Tite.TabIndex = 0;
			this.l_Tite.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.progressBar1.Location = new global::System.Drawing.Point(0, 29);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(483, 23);
			this.progressBar1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(484, 52);
			base.Controls.Add(this.progressBar1);
			base.Controls.Add(this.l_Tite);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(500, 90);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(500, 90);
			base.Name = "FrmProgress";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xin hãy đợi";
			base.TopMost = true;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.FrmProgress_FormClosing);
			base.Load += new global::System.EventHandler(this.FrmProgress_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000196 RID: 406
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000197 RID: 407
		private global::System.Windows.Forms.Label l_Tite;

		// Token: 0x04000198 RID: 408
		private global::System.Windows.Forms.ProgressBar progressBar1;
	}
}
