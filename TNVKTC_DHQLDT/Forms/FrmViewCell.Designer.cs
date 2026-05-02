namespace TNVKTC_DHQLDT
{
	public partial class FrmViewCell : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.show = false;
			base.Dispose(disposing);
		}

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

		public bool show = false;

		private global::System.ComponentModel.IContainer components = null;

		private global::System.Windows.Forms.ListView listview;
	}
}
