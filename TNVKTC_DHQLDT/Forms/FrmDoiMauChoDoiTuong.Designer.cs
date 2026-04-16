namespace TNVKTC_DHQLDT
{
	// Token: 0x02000014 RID: 20
	public partial class FrmDoiMauChoDoiTuong : global::System.Windows.Forms.Form
	{
		// Token: 0x0600012D RID: 301 RVA: 0x0002424C File Offset: 0x0002244C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00024284 File Offset: 0x00022484
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.MauDoi = new global::System.Windows.Forms.ComboBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.pn_MauThayThe = new global::System.Windows.Forms.Panel();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(12, 18);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(261, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "ĐỔI MÀU CHO ĐỐI TƯỢNG";
			this.MauDoi.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.MauDoi.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.MauDoi.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.MauDoi.FormattingEnabled = true;
			this.MauDoi.Location = new global::System.Drawing.Point(130, 88);
			this.MauDoi.Name = "MauDoi";
			this.MauDoi.Size = new global::System.Drawing.Size(141, 30);
			this.MauDoi.TabIndex = 22;
			this.label13.AutoSize = true;
			this.label13.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(12, 96);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(112, 22);
			this.label13.TabIndex = 23;
			this.label13.Text = "Màu cần đổi";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(12, 137);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(118, 22);
			this.label2.TabIndex = 23;
			this.label2.Text = "Màu thay thế";
			this.pn_MauThayThe.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.pn_MauThayThe.Location = new global::System.Drawing.Point(130, 126);
			this.pn_MauThayThe.Name = "pn_MauThayThe";
			this.pn_MauThayThe.Size = new global::System.Drawing.Size(141, 33);
			this.pn_MauThayThe.TabIndex = 24;
			this.b_ChapNhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(79, 177);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(133, 35);
			this.b_ChapNhan.TabIndex = 25;
			this.b_ChapNhan.Text = "Chấp nhận";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(285, 224);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.pn_MauThayThe);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label13);
			base.Controls.Add(this.MauDoi);
			base.Controls.Add(this.label1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmDoiMauChoDoiTuong";
			this.Text = "Đổi màu cho đối tượng";
			base.Load += new global::System.EventHandler(this.FrmDoiMauChoDoiTuong_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000C6 RID: 198
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000C7 RID: 199
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000C8 RID: 200
		private global::System.Windows.Forms.ComboBox MauDoi;

		// Token: 0x040000C9 RID: 201
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040000CA RID: 202
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000CB RID: 203
		private global::System.Windows.Forms.Panel pn_MauThayThe;

		// Token: 0x040000CC RID: 204
		private global::System.Windows.Forms.Button b_ChapNhan;
	}
}
