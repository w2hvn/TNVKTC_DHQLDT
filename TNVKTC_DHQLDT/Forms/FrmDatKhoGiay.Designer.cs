namespace TNVKTC_DHQLDT
{
	// Token: 0x02000012 RID: 18
	public partial class FrmDatKhoGiay : global::System.Windows.Forms.Form
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00022320 File Offset: 0x00020520
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00022358 File Offset: 0x00020558
		private void InitializeComponent()
		{
			this.button1 = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cb_KhoGiay = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cb_NgangDoc = new global::System.Windows.Forms.ComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.tb_LeTrai = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.tb_LePhai = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.tb_LeTren = new global::System.Windows.Forms.TextBox();
			this.tb_LeDuoi = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.button1.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.button1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Location = new global::System.Drawing.Point(80, 275);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(157, 35);
			this.button1.TabIndex = 5;
			this.button1.Text = "Chấp nhận";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(76, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(151, 22);
			this.label1.TabIndex = 4;
			this.label1.Text = "ĐẶT KHỔ GIẤY";
			this.cb_KhoGiay.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.cb_KhoGiay.FormattingEnabled = true;
			this.cb_KhoGiay.Items.AddRange(new object[]
			{
				"A0",
				"A1",
				"A2",
				"A3",
				"A4"
			});
			this.cb_KhoGiay.Location = new global::System.Drawing.Point(113, 47);
			this.cb_KhoGiay.Name = "cb_KhoGiay";
			this.cb_KhoGiay.Size = new global::System.Drawing.Size(170, 29);
			this.cb_KhoGiay.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label2.Location = new global::System.Drawing.Point(12, 55);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(77, 21);
			this.label2.TabIndex = 7;
			this.label2.Text = "Khổ giấy";
			this.cb_NgangDoc.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.cb_NgangDoc.FormattingEnabled = true;
			this.cb_NgangDoc.Items.AddRange(new object[]
			{
				"Đặt nằm ngang",
				"Đặt nằm dọc"
			});
			this.cb_NgangDoc.Location = new global::System.Drawing.Point(113, 82);
			this.cb_NgangDoc.Name = "cb_NgangDoc";
			this.cb_NgangDoc.Size = new global::System.Drawing.Size(170, 29);
			this.cb_NgangDoc.TabIndex = 2;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label3.Location = new global::System.Drawing.Point(12, 90);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(95, 21);
			this.label3.TabIndex = 7;
			this.label3.Text = "Ngang/Dọc";
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label4.Location = new global::System.Drawing.Point(12, 124);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(57, 21);
			this.label4.TabIndex = 7;
			this.label4.Text = "Lề trái";
			this.tb_LeTrai.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LeTrai.Location = new global::System.Drawing.Point(113, 116);
			this.tb_LeTrai.Name = "tb_LeTrai";
			this.tb_LeTrai.Size = new global::System.Drawing.Size(114, 29);
			this.tb_LeTrai.TabIndex = 3;
			this.tb_LeTrai.Text = "35";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label5.Location = new global::System.Drawing.Point(233, 124);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(50, 21);
			this.label5.TabIndex = 7;
			this.label5.Text = "(mm)";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label6.Location = new global::System.Drawing.Point(12, 159);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(65, 21);
			this.label6.TabIndex = 7;
			this.label6.Text = "Lề phải";
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label7.Location = new global::System.Drawing.Point(233, 159);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(50, 21);
			this.label7.TabIndex = 7;
			this.label7.Text = "(mm)";
			this.tb_LePhai.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LePhai.Location = new global::System.Drawing.Point(113, 151);
			this.tb_LePhai.Name = "tb_LePhai";
			this.tb_LePhai.Size = new global::System.Drawing.Size(114, 29);
			this.tb_LePhai.TabIndex = 4;
			this.tb_LePhai.Text = "15";
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label8.Location = new global::System.Drawing.Point(12, 194);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(62, 21);
			this.label8.TabIndex = 7;
			this.label8.Text = "Lề trên";
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label9.Location = new global::System.Drawing.Point(233, 194);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(50, 21);
			this.label9.TabIndex = 7;
			this.label9.Text = "(mm)";
			this.label10.AutoSize = true;
			this.label10.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label10.Location = new global::System.Drawing.Point(12, 229);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(68, 21);
			this.label10.TabIndex = 7;
			this.label10.Text = "Lề dưới";
			this.label11.AutoSize = true;
			this.label11.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label11.Location = new global::System.Drawing.Point(233, 229);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(50, 21);
			this.label11.TabIndex = 7;
			this.label11.Text = "(mm)";
			this.tb_LeTren.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LeTren.Location = new global::System.Drawing.Point(113, 186);
			this.tb_LeTren.Name = "tb_LeTren";
			this.tb_LeTren.Size = new global::System.Drawing.Size(114, 29);
			this.tb_LeTren.TabIndex = 5;
			this.tb_LeTren.Text = "25";
			this.tb_LeDuoi.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.tb_LeDuoi.Location = new global::System.Drawing.Point(113, 221);
			this.tb_LeDuoi.Name = "tb_LeDuoi";
			this.tb_LeDuoi.Size = new global::System.Drawing.Size(114, 29);
			this.tb_LeDuoi.TabIndex = 6;
			this.tb_LeDuoi.Text = "20";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(304, 312);
			base.Controls.Add(this.tb_LeDuoi);
			base.Controls.Add(this.tb_LePhai);
			base.Controls.Add(this.tb_LeTren);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.tb_LeTrai);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.cb_NgangDoc);
			base.Controls.Add(this.cb_KhoGiay);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(320, 350);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(320, 350);
			base.Name = "FrmDatKhoGiay";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đặt khổ giấy";
			base.Load += new global::System.EventHandler(this.FrmDatKhoGiay_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400009F RID: 159
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000A0 RID: 160
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000A2 RID: 162
		private global::System.Windows.Forms.ComboBox cb_KhoGiay;

		// Token: 0x040000A3 RID: 163
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000A4 RID: 164
		private global::System.Windows.Forms.ComboBox cb_NgangDoc;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.TextBox tb_LeTrai;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.TextBox tb_LePhai;

		// Token: 0x040000AC RID: 172
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040000AF RID: 175
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040000B0 RID: 176
		private global::System.Windows.Forms.TextBox tb_LeTren;

		// Token: 0x040000B1 RID: 177
		private global::System.Windows.Forms.TextBox tb_LeDuoi;
	}
}
