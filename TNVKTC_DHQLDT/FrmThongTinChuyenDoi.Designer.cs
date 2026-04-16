namespace TNVKTC_DHQLDT
{
	// Token: 0x02000021 RID: 33
	public partial class FrmThongTinChuyenDoi : global::System.Windows.Forms.Form
	{
		// Token: 0x0600025F RID: 607 RVA: 0x0003B37C File Offset: 0x0003957C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0003B3B4 File Offset: 0x000395B4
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
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.tb_LechX = new global::System.Windows.Forms.TextBox();
			this.tb_LechY = new global::System.Windows.Forms.TextBox();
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
			this.b_Thoat.Location = new global::System.Drawing.Point(176, 221);
			this.b_Thoat.Name = "b_Thoat";
			this.b_Thoat.Size = new global::System.Drawing.Size(120, 33);
			this.b_Thoat.TabIndex = 6;
			this.b_Thoat.Text = "Thoát";
			this.b_Thoat.UseVisualStyleBackColor = true;
			this.b_Thoat.Click += new global::System.EventHandler(this.b_Thoat_Click);
			this.b_ThucHien.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.b_ThucHien.Location = new global::System.Drawing.Point(51, 221);
			this.b_ThucHien.Name = "b_ThucHien";
			this.b_ThucHien.Size = new global::System.Drawing.Size(120, 33);
			this.b_ThucHien.TabIndex = 5;
			this.b_ThucHien.Text = "Chấp nhận";
			this.b_ThucHien.UseVisualStyleBackColor = true;
			this.b_ThucHien.Click += new global::System.EventHandler(this.b_ThucHien_Click);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label5.Location = new global::System.Drawing.Point(12, 142);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(156, 21);
			this.label5.TabIndex = 1;
			this.label5.Text = "Độ lệch bản đồ (X)";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label6.Location = new global::System.Drawing.Point(12, 173);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(156, 21);
			this.label6.TabIndex = 1;
			this.label6.Text = "Độ lệch bản đồ (Y)";
			this.tb_LechX.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LechX.Location = new global::System.Drawing.Point(176, 134);
			this.tb_LechX.Name = "tb_LechX";
			this.tb_LechX.Size = new global::System.Drawing.Size(166, 29);
			this.tb_LechX.TabIndex = 2;
			this.tb_LechX.Text = "0.00226013425363902";
			this.tb_LechY.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LechY.Location = new global::System.Drawing.Point(176, 165);
			this.tb_LechY.Name = "tb_LechY";
			this.tb_LechY.Size = new global::System.Drawing.Size(166, 29);
			this.tb_LechY.TabIndex = 2;
			this.tb_LechY.Text = "0.00114881981177876";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(354, 266);
			base.Controls.Add(this.b_Thoat);
			base.Controls.Add(this.b_ThucHien);
			base.Controls.Add(this.tb_LechY);
			base.Controls.Add(this.tb_LechX);
			base.Controls.Add(this.tb_TyLeBD);
			base.Controls.Add(this.tb_KinhTuyen);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmThongTinChuyenDoi";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn các thông số";
			base.Load += new global::System.EventHandler(this.FrmThongTinChuyenDoi_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000242 RID: 578
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000243 RID: 579
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000244 RID: 580
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000245 RID: 581
		private global::System.Windows.Forms.TextBox tb_KinhTuyen;

		// Token: 0x04000246 RID: 582
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000247 RID: 583
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000248 RID: 584
		private global::System.Windows.Forms.TextBox tb_TyLeBD;

		// Token: 0x04000249 RID: 585
		private global::System.Windows.Forms.Button b_Thoat;

		// Token: 0x0400024A RID: 586
		private global::System.Windows.Forms.Button b_ThucHien;

		// Token: 0x0400024B RID: 587
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400024C RID: 588
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400024D RID: 589
		private global::System.Windows.Forms.TextBox tb_LechX;

		// Token: 0x0400024E RID: 590
		private global::System.Windows.Forms.TextBox tb_LechY;
	}
}
