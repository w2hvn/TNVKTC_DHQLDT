using System.ComponentModel;
using System.Drawing;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000013 RID: 19
	public partial class FrmDatVungTacChien : global::System.Windows.Forms.Form
	{
		// Token: 0x06000125 RID: 293 RVA: 0x000234FC File Offset: 0x000216FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00023534 File Offset: 0x00021734
		private void InitializeComponent()
		{
			
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.t_XLeft = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.t_YLeft = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.t_XRight = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.t_YRight = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			this.b_Scan = new global::System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(34, 19);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(274, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "CÀI ĐẶT VÙNG TÁC NGHIỆP";
			this.groupBox1.Controls.Add(this.t_XLeft);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.t_YLeft);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 58);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(268, 111);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Tọa độ góc bên trái phía trên";
			this.t_XLeft.Location = new global::System.Drawing.Point(82, 70);
			this.t_XLeft.Name = "t_XLeft";
			this.t_XLeft.Size = new global::System.Drawing.Size(170, 29);
			this.t_XLeft.TabIndex = 1;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(22, 77);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(40, 22);
			this.label3.TabIndex = 0;
			this.label3.Text = "Cột";
			this.t_YLeft.Location = new global::System.Drawing.Point(82, 35);
			this.t_YLeft.Name = "t_YLeft";
			this.t_YLeft.Size = new global::System.Drawing.Size(170, 29);
			this.t_YLeft.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(22, 42);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(54, 22);
			this.label2.TabIndex = 0;
			this.label2.Text = "Hàng";
			this.groupBox2.Controls.Add(this.t_XRight);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.t_YRight);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox2.Location = new global::System.Drawing.Point(12, 175);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(268, 111);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Tọa độ góc bên phải bên dưới";
			this.t_XRight.Location = new global::System.Drawing.Point(82, 70);
			this.t_XRight.Name = "t_XRight";
			this.t_XRight.Size = new global::System.Drawing.Size(170, 29);
			this.t_XRight.TabIndex = 1;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(22, 77);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(40, 22);
			this.label4.TabIndex = 0;
			this.label4.Text = "Cột";
			this.t_YRight.Location = new global::System.Drawing.Point(82, 35);
			this.t_YRight.Name = "t_YRight";
			this.t_YRight.Size = new global::System.Drawing.Size(170, 29);
			this.t_YRight.TabIndex = 1;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(22, 42);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(54, 22);
			this.label5.TabIndex = 0;
			this.label5.Text = "Hàng";
			this.b_ChapNhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(70, 303);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(187, 35);
			this.b_ChapNhan.TabIndex = 4;
			this.b_ChapNhan.Text = "Chấp nhận";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			this.b_Scan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
		 //   this.b_Scan.BackgroundImage = TNVKTC_DHQLDT.Properties.Resources.Search;
			this.b_Scan.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.b_Scan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_Scan.Location = new global::System.Drawing.Point(286, 150);
			this.b_Scan.Name = "b_Scan";
			this.b_Scan.Size = new global::System.Drawing.Size(57, 51);
			this.b_Scan.TabIndex = 4;
			this.b_Scan.UseVisualStyleBackColor = true;
			this.b_Scan.Click += new global::System.EventHandler(this.b_Scan_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(344, 342);
			base.Controls.Add(this.b_Scan);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.label1);
			ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmDatVungTacChien));

			base.Icon = (Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(360, 380);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(360, 380);
			base.Name = "FrmDatVungTacChien";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cài đặt vùng tác nghiệp";
			base.Load += new global::System.EventHandler(this.FrmDatVungTacChien_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000B4 RID: 180
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000B5 RID: 181
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000B6 RID: 182
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040000B7 RID: 183
		private global::System.Windows.Forms.TextBox t_XLeft;

		// Token: 0x040000B8 RID: 184
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000B9 RID: 185
		private global::System.Windows.Forms.TextBox t_YLeft;

		// Token: 0x040000BA RID: 186
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000BB RID: 187
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x040000BC RID: 188
		private global::System.Windows.Forms.TextBox t_XRight;

		// Token: 0x040000BD RID: 189
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000BE RID: 190
		private global::System.Windows.Forms.TextBox t_YRight;

		// Token: 0x040000BF RID: 191
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040000C0 RID: 192
		private global::System.Windows.Forms.Button b_ChapNhan;

		// Token: 0x040000C1 RID: 193
		private global::System.Windows.Forms.Button b_Scan;
	}
}
