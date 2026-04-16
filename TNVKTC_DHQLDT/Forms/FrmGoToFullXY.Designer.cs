namespace TNVKTC_DHQLDT
{
	// Token: 0x02000017 RID: 23
	public partial class FrmGoToFullXY : global::System.Windows.Forms.Form
	{
		// Token: 0x06000146 RID: 326 RVA: 0x000262C0 File Offset: 0x000244C0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000262F8 File Offset: 0x000244F8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmGoToFullXY));
			this.label1 = new global::System.Windows.Forms.Label();
			this.t_XLeft = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.t_YLeft = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(16, 19);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(264, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "NHẢY ĐẾN TỌA ĐỘ ĐẦY ĐỦ";
			this.t_XLeft.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.t_XLeft.Location = new global::System.Drawing.Point(71, 93);
			this.t_XLeft.Name = "t_XLeft";
			this.t_XLeft.Size = new global::System.Drawing.Size(209, 29);
			this.t_XLeft.TabIndex = 1;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(16, 101);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(38, 21);
			this.label3.TabIndex = 0;
			this.label3.Text = "Cột";
			this.t_YLeft.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.t_YLeft.Location = new global::System.Drawing.Point(71, 58);
			this.t_YLeft.Name = "t_YLeft";
			this.t_YLeft.Size = new global::System.Drawing.Size(209, 29);
			this.t_YLeft.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(16, 66);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(49, 21);
			this.label2.TabIndex = 0;
			this.label2.Text = "Hàng";
			this.b_ChapNhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(87, 144);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(133, 35);
			this.b_ChapNhan.TabIndex = 4;
			this.b_ChapNhan.Text = "Chấp nhận";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(290, 188);
			base.Controls.Add(this.t_XLeft);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.t_YLeft);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmGoToFullXY";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cài đặt vùng tác nghiệp";
			base.Load += new global::System.EventHandler(this.FrmDatVungTacChien_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000E5 RID: 229
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000E6 RID: 230
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000E7 RID: 231
		private global::System.Windows.Forms.TextBox t_XLeft;

		// Token: 0x040000E8 RID: 232
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000E9 RID: 233
		private global::System.Windows.Forms.TextBox t_YLeft;

		// Token: 0x040000EA RID: 234
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000EB RID: 235
		private global::System.Windows.Forms.Button b_ChapNhan;
	}
}
