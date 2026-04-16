namespace TNVKTC_DHQLDT
{
	// Token: 0x02000010 RID: 16
	public partial class FrmDatCell : global::System.Windows.Forms.Form
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00020608 File Offset: 0x0001E808
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.isShow = false;
			base.Dispose(disposing);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00020648 File Offset: 0x0001E848
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmDatCell));
			this.label1 = new global::System.Windows.Forms.Label();
			this.tb_ToaDo = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(4, 1);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(134, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "ĐẶT KÝ HIỆU";
			this.tb_ToaDo.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tb_ToaDo.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tb_ToaDo.Location = new global::System.Drawing.Point(4, 26);
			this.tb_ToaDo.Name = "tb_ToaDo";
			this.tb_ToaDo.Size = new global::System.Drawing.Size(137, 29);
			this.tb_ToaDo.TabIndex = 2;
			this.tb_ToaDo.TextChanged += new global::System.EventHandler(this.tb_ToaDo_TextChanged);
			this.tb_ToaDo.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.tb_ToaDo_KeyUp);
			this.button1.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.button1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Location = new global::System.Drawing.Point(2, 56);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(137, 35);
			this.button1.TabIndex = 3;
			this.button1.Text = "Chấp nhận";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(144, 92);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.tb_ToaDo);
			base.Controls.Add(this.label1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(160, 130);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(160, 130);
			base.Name = "FrmDatCell";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đặt ký hiệu QS";
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.FrmDatCell_FormClosed);
			base.Load += new global::System.EventHandler(this.FrmDatCell_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000095 RID: 149
		public bool isShow = false;

		// Token: 0x04000097 RID: 151
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000098 RID: 152
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000099 RID: 153
		private global::System.Windows.Forms.TextBox tb_ToaDo;

		// Token: 0x0400009A RID: 154
		private global::System.Windows.Forms.Button button1;
	}
}
