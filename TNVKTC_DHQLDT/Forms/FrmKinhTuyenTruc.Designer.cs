namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002D RID: 45
	public partial class FrmKinhTuyenTruc : global::System.Windows.Forms.Form
	{
		// Token: 0x060002FF RID: 767 RVA: 0x0003F7C4 File Offset: 0x0003D9C4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0003F7FC File Offset: 0x0003D9FC
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.tb_KinhTuyen = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.tb_TyLeBD = new global::System.Windows.Forms.TextBox();
			this.b_Thoat = new global::System.Windows.Forms.Button();
			this.b_ThucHien = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(67, 26);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(203, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "ĐẶT CÁC THÔNG SỐ";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label2.Location = new global::System.Drawing.Point(12, 79);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(90, 21);
			this.label2.TabIndex = 1;
			this.label2.Text = "Kinh tuyến";
			this.tb_KinhTuyen.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_KinhTuyen.Location = new global::System.Drawing.Point(176, 71);
			this.tb_KinhTuyen.Name = "tb_KinhTuyen";
			this.tb_KinhTuyen.Size = new global::System.Drawing.Size(166, 29);
			this.tb_KinhTuyen.TabIndex = 2;
			this.tb_KinhTuyen.Text = "108";
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label3.Location = new global::System.Drawing.Point(12, 110);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(105, 21);
			this.label3.TabIndex = 1;
			this.label3.Text = "Tỷ lệ bản đồ";
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label4.Location = new global::System.Drawing.Point(155, 104);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(24, 21);
			this.label4.TabIndex = 1;
			this.label4.Text = "1/";
			this.tb_TyLeBD.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_TyLeBD.Location = new global::System.Drawing.Point(176, 102);
			this.tb_TyLeBD.Name = "tb_TyLeBD";
			this.tb_TyLeBD.Size = new global::System.Drawing.Size(166, 29);
			this.tb_TyLeBD.TabIndex = 2;
			this.tb_TyLeBD.Text = "50.000";
			this.b_Thoat.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.b_Thoat.Location = new global::System.Drawing.Point(185, 153);
			this.b_Thoat.Name = "b_Thoat";
			this.b_Thoat.Size = new global::System.Drawing.Size(120, 33);
			this.b_Thoat.TabIndex = 6;
			this.b_Thoat.Text = "Thoát";
			this.b_Thoat.UseVisualStyleBackColor = true;
			this.b_Thoat.Click += new global::System.EventHandler(this.b_Thoat_Click);
			this.b_ThucHien.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.b_ThucHien.Location = new global::System.Drawing.Point(60, 153);
			this.b_ThucHien.Name = "b_ThucHien";
			this.b_ThucHien.Size = new global::System.Drawing.Size(120, 33);
			this.b_ThucHien.TabIndex = 5;
			this.b_ThucHien.Text = "Chấp nhận";
			this.b_ThucHien.UseVisualStyleBackColor = true;
			this.b_ThucHien.Click += new global::System.EventHandler(this.b_ThucHien_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(354, 192);
			base.Controls.Add(this.b_Thoat);
			base.Controls.Add(this.b_ThucHien);
			base.Controls.Add(this.tb_TyLeBD);
			base.Controls.Add(this.tb_KinhTuyen);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmKinhTuyenTruc";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn các thông số";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000297 RID: 663
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000298 RID: 664
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000299 RID: 665
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400029A RID: 666
		private global::System.Windows.Forms.TextBox tb_KinhTuyen;

		// Token: 0x0400029B RID: 667
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400029C RID: 668
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400029D RID: 669
		private global::System.Windows.Forms.TextBox tb_TyLeBD;

		// Token: 0x0400029E RID: 670
		private global::System.Windows.Forms.Button b_Thoat;

		// Token: 0x0400029F RID: 671
		private global::System.Windows.Forms.Button b_ThucHien;
	}
}
