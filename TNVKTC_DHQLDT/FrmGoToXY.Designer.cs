namespace TNVKTC_DHQLDT
{
	// Token: 0x02000018 RID: 24
	public partial class FrmGoToXY : global::System.Windows.Forms.Form
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000267C8 File Offset: 0x000249C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00026800 File Offset: 0x00024A00
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmGoToXY));
			this.label1 = new global::System.Windows.Forms.Label();
			this.tb_ToaDo = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.b_ThucHien = new global::System.Windows.Forms.Button();
			this.b_Thoat = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(31, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(141, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "NHẬP TỌA ĐỘ";
			this.tb_ToaDo.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tb_ToaDo.Location = new global::System.Drawing.Point(12, 68);
			this.tb_ToaDo.Name = "tb_ToaDo";
			this.tb_ToaDo.Size = new global::System.Drawing.Size(181, 29);
			this.tb_ToaDo.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(45, 40);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(103, 19);
			this.label2.TabIndex = 2;
			this.label2.Text = "(Chỉ nhập 4 số)";
			this.b_ThucHien.Font = new global::System.Drawing.Font("Times New Roman", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ThucHien.Location = new global::System.Drawing.Point(2, 105);
			this.b_ThucHien.Name = "b_ThucHien";
			this.b_ThucHien.Size = new global::System.Drawing.Size(98, 33);
			this.b_ThucHien.TabIndex = 3;
			this.b_ThucHien.Text = "Thực hiện";
			this.b_ThucHien.UseVisualStyleBackColor = true;
			this.b_ThucHien.Click += new global::System.EventHandler(this.b_ThucHien_Click);
			this.b_Thoat.Font = new global::System.Drawing.Font("Times New Roman", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_Thoat.Location = new global::System.Drawing.Point(106, 105);
			this.b_Thoat.Name = "b_Thoat";
			this.b_Thoat.Size = new global::System.Drawing.Size(98, 33);
			this.b_Thoat.TabIndex = 4;
			this.b_Thoat.Text = "Thoát";
			this.b_Thoat.UseVisualStyleBackColor = true;
			this.b_Thoat.Click += new global::System.EventHandler(this.b_Thoat_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(205, 138);
			base.Controls.Add(this.b_Thoat);
			base.Controls.Add(this.b_ThucHien);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.tb_ToaDo);
			base.Controls.Add(this.label1);
// 			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmGoToXY";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhảy đến tọa độ";
			base.Load += new global::System.EventHandler(this.FrmGoToXY_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000EE RID: 238
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000EF RID: 239
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000F0 RID: 240
		private global::System.Windows.Forms.TextBox tb_ToaDo;

		// Token: 0x040000F1 RID: 241
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000F2 RID: 242
		private global::System.Windows.Forms.Button b_ThucHien;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.Button b_Thoat;
	}
}
