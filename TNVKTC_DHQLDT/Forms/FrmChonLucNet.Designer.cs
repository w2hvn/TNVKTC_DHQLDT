using System.ComponentModel;
using System.Drawing;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000C RID: 12
	public partial class FrmChonLucNet : global::System.Windows.Forms.Form
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0001EB58 File Offset: 0x0001CD58
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0001EB90 File Offset: 0x0001CD90
		private void InitializeComponent()
		{
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmMain));
            this.label1 = new System.Windows.Forms.Label();
            this.tb_BeRong = new System.Windows.Forms.TextBox();
            this.b_ChapNhan = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_ThamSo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(92, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "CHỌN BỀ RỘNG";
            // 
            // tb_BeRong
            // 
            this.tb_BeRong.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_BeRong.Location = new System.Drawing.Point(222, 55);
            this.tb_BeRong.Name = "tb_BeRong";
            this.tb_BeRong.Size = new System.Drawing.Size(100, 29);
            this.tb_BeRong.TabIndex = 1;
            this.tb_BeRong.Text = "40";
            this.tb_BeRong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // b_ChapNhan
            // 
            this.b_ChapNhan.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_ChapNhan.Location = new System.Drawing.Point(109, 144);
            this.b_ChapNhan.Name = "b_ChapNhan";
            this.b_ChapNhan.Size = new System.Drawing.Size(113, 37);
            this.b_ChapNhan.TabIndex = 2;
            this.b_ChapNhan.Text = "Chấp nhận";
            this.b_ChapNhan.UseVisualStyleBackColor = true;
            this.b_ChapNhan.Click += new System.EventHandler(this.b_ChapNhan_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(12, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "Bề rộng đường đệm";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(12, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(210, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tham số (loại bỏ điểm dư)";
            // 
            // tb_ThamSo
            // 
            this.tb_ThamSo.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_ThamSo.Location = new System.Drawing.Point(222, 88);
            this.tb_ThamSo.Name = "tb_ThamSo";
            this.tb_ThamSo.Size = new System.Drawing.Size(100, 29);
            this.tb_ThamSo.TabIndex = 1;
            this.tb_ThamSo.Text = "5";
            this.tb_ThamSo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FrmChonLucNet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 181);
            this.Icon = (Icon)resources.GetObject("$this.Icon");
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.b_ChapNhan);
            this.Controls.Add(this.tb_ThamSo);
            this.Controls.Add(this.tb_BeRong);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(350, 220);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(350, 220);
            this.Name = "FrmChonLucNet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn bề rộng";
            this.Load += new System.EventHandler(this.FrmChonLucNet_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		// Token: 0x0400007D RID: 125
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400007E RID: 126
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.TextBox tb_BeRong;

		// Token: 0x04000080 RID: 128
		private global::System.Windows.Forms.Button b_ChapNhan;

		// Token: 0x04000081 RID: 129
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000082 RID: 130
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000083 RID: 131
		private global::System.Windows.Forms.TextBox tb_ThamSo;
	}
}
