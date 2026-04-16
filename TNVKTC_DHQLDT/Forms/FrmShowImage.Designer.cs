namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001E RID: 30
	public partial class FrmShowImage : global::System.Windows.Forms.Form
	{
		// Token: 0x06000218 RID: 536 RVA: 0x00034128 File Offset: 0x00032328
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00034160 File Offset: 0x00032360
		private void InitializeComponent()
		{
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.button1 = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(12, 43);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(200, 21);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.pictureBox1.Location = new global::System.Drawing.Point(12, 93);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(490, 342);
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
			this.button1.Location = new global::System.Drawing.Point(343, 43);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(113, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "Refresh";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(514, 447);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.comboBox1);
			base.Name = "FrmShowImage";
			this.Text = "FrmShowImage";
			base.Load += new global::System.EventHandler(this.FrmShowImage_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040001CC RID: 460
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001CD RID: 461
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x040001CE RID: 462
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x040001CF RID: 463
		private global::System.Windows.Forms.Button button1;
	}
}
