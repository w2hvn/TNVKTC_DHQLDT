namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000D RID: 13
	public partial class FrmChuyenFont : global::System.Windows.Forms.Form
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x0001F21C File Offset: 0x0001D41C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0001F254 File Offset: 0x0001D454
		private void InitializeComponent()
		{
			this.cb_Fonts = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.cb_Fonts.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.cb_Fonts.FormattingEnabled = true;
			this.cb_Fonts.Location = new global::System.Drawing.Point(109, 81);
			this.cb_Fonts.Name = "cb_Fonts";
			this.cb_Fonts.Size = new global::System.Drawing.Size(322, 29);
			this.cb_Fonts.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(45, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(373, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "CHUYỂN FONT CHO ĐỐI TƯỢNG TEXT";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label2.Location = new global::System.Drawing.Point(12, 89);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(91, 21);
			this.label2.TabIndex = 4;
			this.label2.Text = "Chọn Font";
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Times New Roman", 12f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(12, 124);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(390, 19);
			this.label3.TabIndex = 4;
			this.label3.Text = "Chú ý: Chọn đối tượng cần chuyển, kích vào \"Chuyển đối\"";
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(165, 156);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(113, 37);
			this.b_ChapNhan.TabIndex = 5;
			this.b_ChapNhan.Text = "Chuyển đổi";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(443, 200);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cb_Fonts);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmChuyenFont";
			this.Text = "Chuyển Font chữ";
			base.Load += new global::System.EventHandler(this.FrmChuyenFont_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000084 RID: 132
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000085 RID: 133
		private global::System.Windows.Forms.ComboBox cb_Fonts;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000087 RID: 135
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000088 RID: 136
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000089 RID: 137
		private global::System.Windows.Forms.Button b_ChapNhan;
	}
}
