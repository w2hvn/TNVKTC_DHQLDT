namespace TNVKTC_DHQLDT
{
	public partial class FrmShowKHQS : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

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

		private global::System.ComponentModel.IContainer components = null;
	}
}
