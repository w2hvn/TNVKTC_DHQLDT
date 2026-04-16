namespace TNVKTC_DHQLDT
{
	// Token: 0x02000016 RID: 22
	public partial class FrmDSDoiTuongAn : global::System.Windows.Forms.Form
	{
		// Token: 0x0600013E RID: 318 RVA: 0x00025820 File Offset: 0x00023A20
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00025858 File Offset: 0x00023A58
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.dgr_DS = new global::System.Windows.Forms.DataGridView();
			this.Id = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TenDoiTuong = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Huy = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.dgr_DS).BeginInit();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(12, 13);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(371, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "DANH SÁCH CÁC ĐỐI TƯỢNG ẨN HIỆN";
			this.dgr_DS.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgr_DS.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.Id,
				this.TenDoiTuong,
				this.Huy
			});
			this.dgr_DS.Location = new global::System.Drawing.Point(2, 52);
			this.dgr_DS.Name = "dgr_DS";
			this.dgr_DS.Size = new global::System.Drawing.Size(381, 150);
			this.dgr_DS.TabIndex = 1;
			this.Id.HeaderText = "Mã đối tượng";
			this.Id.Name = "Id";
			this.Id.ReadOnly = true;
			this.TenDoiTuong.HeaderText = "Tên đối tượng";
			this.TenDoiTuong.Name = "TenDoiTuong";
			this.TenDoiTuong.ReadOnly = true;
			this.Huy.HeaderText = "Hủy đối tượng";
			this.Huy.Name = "Huy";
			this.Huy.ReadOnly = true;
			this.Huy.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.Huy.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			this.button1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.button1.ForeColor = global::System.Drawing.Color.Black;
			this.button1.Location = new global::System.Drawing.Point(64, 208);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(120, 35);
			this.button1.TabIndex = 2;
			this.button1.Text = "Chấp nhận";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.button2.ForeColor = global::System.Drawing.Color.Black;
			this.button2.Location = new global::System.Drawing.Point(202, 208);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(120, 35);
			this.button2.TabIndex = 2;
			this.button2.Text = "Thoát";
			this.button2.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(384, 247);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dgr_DS);
			base.Controls.Add(this.label1);
			this.ForeColor = global::System.Drawing.Color.Coral;
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(400, 285);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(400, 285);
			base.Name = "FrmDSDoiTuongAn";
			this.Text = "Danh sách các đối tượng ẩn hiện";
			base.Load += new global::System.EventHandler(this.FrmDSDoiTuongAn_Load);
			((global::System.ComponentModel.ISupportInitialize)this.dgr_DS).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000DC RID: 220
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000DD RID: 221
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000DE RID: 222
		private global::System.Windows.Forms.DataGridView dgr_DS;

		// Token: 0x040000DF RID: 223
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040000E0 RID: 224
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040000E1 RID: 225
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Id;

		// Token: 0x040000E2 RID: 226
		private global::System.Windows.Forms.DataGridViewTextBoxColumn TenDoiTuong;

		// Token: 0x040000E3 RID: 227
		private global::System.Windows.Forms.DataGridViewButtonColumn Huy;
	}
}
