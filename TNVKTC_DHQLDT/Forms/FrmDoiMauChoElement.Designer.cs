namespace TNVKTC_DHQLDT
{
	public partial class FrmDoiMauChoElement : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.MauChinh = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.MauThayThe = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.label1 = new global::System.Windows.Forms.Label();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.MauChinh,
				this.MauThayThe
			});
			this.dataGridView1.Location = new global::System.Drawing.Point(2, 50);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new global::System.Drawing.Size(280, 176);
			this.dataGridView1.TabIndex = 0;
			this.MauChinh.HeaderText = "Màu chính";
			this.MauChinh.Name = "MauChinh";
			this.MauChinh.ReadOnly = true;
			this.MauChinh.Width = 120;
			this.MauThayThe.HeaderText = "Màu thay thế";
			this.MauThayThe.Name = "MauThayThe";
			this.MauThayThe.ReadOnly = true;
			this.MauThayThe.Width = 120;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Blue;
			this.label1.Location = new global::System.Drawing.Point(16, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(261, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "ĐỔI MẦU CHO ĐỐI TƯỢNG";
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(82, 235);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(113, 37);
			this.b_ChapNhan.TabIndex = 3;
			this.b_ChapNhan.Text = "Chấp nhận";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(285, 272);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dataGridView1);
			base.Name = "FrmDoiMauChoElement";
			this.Text = "Đổi màu cho các đối tượng";
			base.Load += new global::System.EventHandler(this.FrmDoiMauChoElement_Load);
			((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private global::System.ComponentModel.IContainer components = null;

		private global::System.Windows.Forms.DataGridView dataGridView1;

		private global::System.Windows.Forms.DataGridViewTextBoxColumn MauChinh;

		private global::System.Windows.Forms.DataGridViewTextBoxColumn MauThayThe;

		private global::System.Windows.Forms.Label label1;

		private global::System.Windows.Forms.Button b_ChapNhan;
	}
}
