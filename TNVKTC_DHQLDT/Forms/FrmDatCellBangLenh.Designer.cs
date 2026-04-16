namespace TNVKTC_DHQLDT
{
	// Token: 0x02000011 RID: 17
	public partial class FrmDatCellBangLenh : global::System.Windows.Forms.Form
	{
		// Token: 0x0600011A RID: 282 RVA: 0x0002199C File Offset: 0x0001FB9C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000219D4 File Offset: 0x0001FBD4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmDatCellBangLenh));
			this.label1 = new global::System.Windows.Forms.Label();
			this.tb_KeyIn = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(4, 4);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(252, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "ĐẶT KÝ HIỆU BẰNG LỆNH";
			this.tb_KeyIn.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tb_KeyIn.Location = new global::System.Drawing.Point(1, 32);
			this.tb_KeyIn.Name = "tb_KeyIn";
			this.tb_KeyIn.Size = new global::System.Drawing.Size(252, 29);
			this.tb_KeyIn.TabIndex = 2;
			this.tb_KeyIn.TextChanged += new global::System.EventHandler(this.tb_KeyIn_TextChanged);
			this.tb_KeyIn.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.tb_KeyIn_KeyUp);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(254, 62);
			base.Controls.Add(this.tb_KeyIn);
			base.Controls.Add(this.label1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(270, 100);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(270, 100);
			base.Name = "FrmDatCellBangLenh";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Lệnh đặt ký hiệu";
			base.Load += new global::System.EventHandler(this.FrmDatCellBangLenh_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400009C RID: 156
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400009D RID: 157
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400009E RID: 158
		private global::System.Windows.Forms.TextBox tb_KeyIn;
	}
}
