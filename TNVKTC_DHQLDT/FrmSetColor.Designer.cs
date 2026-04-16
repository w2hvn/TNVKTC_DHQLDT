namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001C RID: 28
	public partial class FrmSetColor : global::System.Windows.Forms.Form
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x000313EC File Offset: 0x0002F5EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00031424 File Offset: 0x0002F624
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.FrmSetColor));
			this.label1 = new global::System.Windows.Forms.Label();
			this.b_ChapNhan = new global::System.Windows.Forms.Button();
			this.b_Thoat = new global::System.Windows.Forms.Button();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.Chinh_Ta = new global::System.Windows.Forms.ComboBox();
			this.Chinh_Dich = new global::System.Windows.Forms.ComboBox();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.Ta_GD1 = new global::System.Windows.Forms.ComboBox();
			this.Dich_GD7 = new global::System.Windows.Forms.ComboBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.Dich_GD6 = new global::System.Windows.Forms.ComboBox();
			this.Ta_GD2 = new global::System.Windows.Forms.ComboBox();
			this.Dich_GD5 = new global::System.Windows.Forms.ComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.Dich_GD4 = new global::System.Windows.Forms.ComboBox();
			this.Ta_GD3 = new global::System.Windows.Forms.ComboBox();
			this.Dich_GD3 = new global::System.Windows.Forms.ComboBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.Dich_GD2 = new global::System.Windows.Forms.ComboBox();
			this.Ta_GD4 = new global::System.Windows.Forms.ComboBox();
			this.Dich_GD1 = new global::System.Windows.Forms.ComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.Ta_GD7 = new global::System.Windows.Forms.ComboBox();
			this.Ta_GD5 = new global::System.Windows.Forms.ComboBox();
			this.Ta_GD6 = new global::System.Windows.Forms.ComboBox();
			this.cb_BinhChung = new global::System.Windows.Forms.ComboBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(65, 10);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(379, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "ĐẶT MÀU ĐỆM THEO TỪNG GIAI ĐOẠN";
			this.b_ChapNhan.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.b_ChapNhan.Location = new global::System.Drawing.Point(133, 491);
			this.b_ChapNhan.Name = "b_ChapNhan";
			this.b_ChapNhan.Size = new global::System.Drawing.Size(120, 35);
			this.b_ChapNhan.TabIndex = 3;
			this.b_ChapNhan.Text = "Chấp nhận";
			this.b_ChapNhan.UseVisualStyleBackColor = true;
			this.b_ChapNhan.Click += new global::System.EventHandler(this.b_ChapNhan_Click);
			this.b_Thoat.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.b_Thoat.Location = new global::System.Drawing.Point(259, 491);
			this.b_Thoat.Name = "b_Thoat";
			this.b_Thoat.Size = new global::System.Drawing.Size(120, 35);
			this.b_Thoat.TabIndex = 3;
			this.b_Thoat.Text = "Thoát";
			this.b_Thoat.UseVisualStyleBackColor = true;
			this.b_Thoat.Click += new global::System.EventHandler(this.b_Thoat_Click);
			this.groupBox1.Controls.Add(this.label11);
			this.groupBox1.Controls.Add(this.label13);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.cb_BinhChung);
			this.groupBox1.Controls.Add(this.Chinh_Ta);
			this.groupBox1.Controls.Add(this.Chinh_Dich);
			this.groupBox1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 43);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(478, 116);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Màu chính";
			this.label11.AutoSize = true;
			this.label11.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label11.ForeColor = global::System.Drawing.Color.Blue;
			this.label11.Location = new global::System.Drawing.Point(272, 57);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(48, 22);
			this.label11.TabIndex = 2;
			this.label11.Text = "Địch";
			this.label12.AutoSize = true;
			this.label12.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label12.ForeColor = global::System.Drawing.Color.Red;
			this.label12.Location = new global::System.Drawing.Point(6, 41);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(31, 22);
			this.label12.TabIndex = 3;
			this.label12.Text = "Ta";
			this.Chinh_Ta.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Chinh_Ta.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Chinh_Ta.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Chinh_Ta.FormattingEnabled = true;
			this.Chinh_Ta.Location = new global::System.Drawing.Point(111, 39);
			this.Chinh_Ta.Name = "Chinh_Ta";
			this.Chinh_Ta.Size = new global::System.Drawing.Size(141, 30);
			this.Chinh_Ta.TabIndex = 21;
			this.Chinh_Dich.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Chinh_Dich.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Chinh_Dich.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Chinh_Dich.FormattingEnabled = true;
			this.Chinh_Dich.Location = new global::System.Drawing.Point(326, 55);
			this.Chinh_Dich.Name = "Chinh_Dich";
			this.Chinh_Dich.Size = new global::System.Drawing.Size(141, 30);
			this.Chinh_Dich.TabIndex = 11;
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.Ta_GD1);
			this.groupBox2.Controls.Add(this.Dich_GD7);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.Dich_GD6);
			this.groupBox2.Controls.Add(this.Ta_GD2);
			this.groupBox2.Controls.Add(this.Dich_GD5);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.Dich_GD4);
			this.groupBox2.Controls.Add(this.Ta_GD3);
			this.groupBox2.Controls.Add(this.Dich_GD3);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.Dich_GD2);
			this.groupBox2.Controls.Add(this.Ta_GD4);
			this.groupBox2.Controls.Add(this.Dich_GD1);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Controls.Add(this.Ta_GD7);
			this.groupBox2.Controls.Add(this.Ta_GD5);
			this.groupBox2.Controls.Add(this.Ta_GD6);
			this.groupBox2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.groupBox2.Location = new global::System.Drawing.Point(12, 165);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(478, 318);
			this.groupBox2.TabIndex = 4;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Màu đệm";
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label4.ForeColor = global::System.Drawing.Color.Blue;
			this.label4.Location = new global::System.Drawing.Point(372, 39);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(48, 22);
			this.label4.TabIndex = 24;
			this.label4.Text = "Địch";
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(178, 39);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(31, 22);
			this.label3.TabIndex = 25;
			this.label3.Text = "Ta";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label6.Location = new global::System.Drawing.Point(10, 146);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(100, 21);
			this.label6.TabIndex = 3;
			this.label6.Text = "Giai đoạn 3:";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label2.Location = new global::System.Drawing.Point(10, 76);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(100, 21);
			this.label2.TabIndex = 4;
			this.label2.Text = "Giai đoạn 1:";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label5.Location = new global::System.Drawing.Point(10, 111);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(100, 21);
			this.label5.TabIndex = 5;
			this.label5.Text = "Giai đoạn 2:";
			this.Ta_GD1.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD1.FormattingEnabled = true;
			this.Ta_GD1.Location = new global::System.Drawing.Point(132, 73);
			this.Ta_GD1.Name = "Ta_GD1";
			this.Ta_GD1.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD1.TabIndex = 21;
			this.Dich_GD7.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD7.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD7.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD7.FormattingEnabled = true;
			this.Dich_GD7.Location = new global::System.Drawing.Point(326, 283);
			this.Dich_GD7.Name = "Dich_GD7";
			this.Dich_GD7.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD7.TabIndex = 20;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label7.Location = new global::System.Drawing.Point(10, 181);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(100, 21);
			this.label7.TabIndex = 7;
			this.label7.Text = "Giai đoạn 4:";
			this.Dich_GD6.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD6.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD6.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD6.FormattingEnabled = true;
			this.Dich_GD6.Location = new global::System.Drawing.Point(326, 248);
			this.Dich_GD6.Name = "Dich_GD6";
			this.Dich_GD6.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD6.TabIndex = 19;
			this.Ta_GD2.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD2.FormattingEnabled = true;
			this.Ta_GD2.Location = new global::System.Drawing.Point(132, 108);
			this.Ta_GD2.Name = "Ta_GD2";
			this.Ta_GD2.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD2.TabIndex = 18;
			this.Dich_GD5.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD5.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD5.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD5.FormattingEnabled = true;
			this.Dich_GD5.Location = new global::System.Drawing.Point(326, 213);
			this.Dich_GD5.Name = "Dich_GD5";
			this.Dich_GD5.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD5.TabIndex = 17;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label8.Location = new global::System.Drawing.Point(10, 216);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(100, 21);
			this.label8.TabIndex = 8;
			this.label8.Text = "Giai đoạn 5:";
			this.Dich_GD4.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD4.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD4.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD4.FormattingEnabled = true;
			this.Dich_GD4.Location = new global::System.Drawing.Point(326, 178);
			this.Dich_GD4.Name = "Dich_GD4";
			this.Dich_GD4.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD4.TabIndex = 15;
			this.Ta_GD3.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD3.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD3.FormattingEnabled = true;
			this.Ta_GD3.Location = new global::System.Drawing.Point(132, 143);
			this.Ta_GD3.Name = "Ta_GD3";
			this.Ta_GD3.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD3.TabIndex = 22;
			this.Dich_GD3.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD3.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD3.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD3.FormattingEnabled = true;
			this.Dich_GD3.Location = new global::System.Drawing.Point(326, 143);
			this.Dich_GD3.Name = "Dich_GD3";
			this.Dich_GD3.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD3.TabIndex = 14;
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label9.Location = new global::System.Drawing.Point(10, 251);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(100, 21);
			this.label9.TabIndex = 9;
			this.label9.Text = "Giai đoạn 6:";
			this.Dich_GD2.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD2.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD2.FormattingEnabled = true;
			this.Dich_GD2.Location = new global::System.Drawing.Point(326, 108);
			this.Dich_GD2.Name = "Dich_GD2";
			this.Dich_GD2.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD2.TabIndex = 13;
			this.Ta_GD4.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD4.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD4.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD4.FormattingEnabled = true;
			this.Ta_GD4.Location = new global::System.Drawing.Point(132, 178);
			this.Ta_GD4.Name = "Ta_GD4";
			this.Ta_GD4.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD4.TabIndex = 12;
			this.Dich_GD1.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Dich_GD1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Dich_GD1.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Dich_GD1.FormattingEnabled = true;
			this.Dich_GD1.Location = new global::System.Drawing.Point(326, 73);
			this.Dich_GD1.Name = "Dich_GD1";
			this.Dich_GD1.Size = new global::System.Drawing.Size(141, 30);
			this.Dich_GD1.TabIndex = 11;
			this.label10.AutoSize = true;
			this.label10.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label10.Location = new global::System.Drawing.Point(10, 286);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(100, 21);
			this.label10.TabIndex = 6;
			this.label10.Text = "Giai đoạn 7:";
			this.Ta_GD7.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD7.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD7.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD7.FormattingEnabled = true;
			this.Ta_GD7.Location = new global::System.Drawing.Point(132, 283);
			this.Ta_GD7.Name = "Ta_GD7";
			this.Ta_GD7.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD7.TabIndex = 10;
			this.Ta_GD5.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD5.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD5.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD5.FormattingEnabled = true;
			this.Ta_GD5.Location = new global::System.Drawing.Point(132, 213);
			this.Ta_GD5.Name = "Ta_GD5";
			this.Ta_GD5.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD5.TabIndex = 16;
			this.Ta_GD6.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.Ta_GD6.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Ta_GD6.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Ta_GD6.FormattingEnabled = true;
			this.Ta_GD6.Location = new global::System.Drawing.Point(132, 248);
			this.Ta_GD6.Name = "Ta_GD6";
			this.Ta_GD6.Size = new global::System.Drawing.Size(141, 30);
			this.Ta_GD6.TabIndex = 23;
			this.cb_BinhChung.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.cb_BinhChung.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cb_BinhChung.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.cb_BinhChung.FormattingEnabled = true;
			this.cb_BinhChung.Location = new global::System.Drawing.Point(111, 75);
			this.cb_BinhChung.Name = "cb_BinhChung";
			this.cb_BinhChung.Size = new global::System.Drawing.Size(141, 30);
			this.cb_BinhChung.TabIndex = 21;
			this.label13.AutoSize = true;
			this.label13.Font = new global::System.Drawing.Font("Times New Roman", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(6, 77);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(102, 22);
			this.label13.TabIndex = 3;
			this.label13.Text = "Binh chủng";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(504, 532);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.b_Thoat);
			base.Controls.Add(this.b_ChapNhan);
			base.Controls.Add(this.label1);
		//	base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(520, 570);
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(520, 570);
			base.Name = "FrmSetColor";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đặt màu đệm theo từng giai đoạn";
			base.Load += new global::System.EventHandler(this.FrmSetColor_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400019C RID: 412
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400019D RID: 413
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400019E RID: 414
		private global::System.Windows.Forms.Button b_ChapNhan;

		// Token: 0x0400019F RID: 415
		private global::System.Windows.Forms.Button b_Thoat;

		// Token: 0x040001A0 RID: 416
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040001A1 RID: 417
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040001A2 RID: 418
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040001A3 RID: 419
		private global::System.Windows.Forms.ComboBox Chinh_Ta;

		// Token: 0x040001A4 RID: 420
		private global::System.Windows.Forms.ComboBox Chinh_Dich;

		// Token: 0x040001A5 RID: 421
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x040001A6 RID: 422
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040001A7 RID: 423
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040001A8 RID: 424
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040001A9 RID: 425
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040001AA RID: 426
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040001AB RID: 427
		private global::System.Windows.Forms.ComboBox Ta_GD1;

		// Token: 0x040001AC RID: 428
		private global::System.Windows.Forms.ComboBox Dich_GD7;

		// Token: 0x040001AD RID: 429
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040001AE RID: 430
		private global::System.Windows.Forms.ComboBox Dich_GD6;

		// Token: 0x040001AF RID: 431
		private global::System.Windows.Forms.ComboBox Ta_GD2;

		// Token: 0x040001B0 RID: 432
		private global::System.Windows.Forms.ComboBox Dich_GD5;

		// Token: 0x040001B1 RID: 433
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040001B2 RID: 434
		private global::System.Windows.Forms.ComboBox Dich_GD4;

		// Token: 0x040001B3 RID: 435
		private global::System.Windows.Forms.ComboBox Ta_GD3;

		// Token: 0x040001B4 RID: 436
		private global::System.Windows.Forms.ComboBox Dich_GD3;

		// Token: 0x040001B5 RID: 437
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040001B6 RID: 438
		private global::System.Windows.Forms.ComboBox Dich_GD2;

		// Token: 0x040001B7 RID: 439
		private global::System.Windows.Forms.ComboBox Ta_GD4;

		// Token: 0x040001B8 RID: 440
		private global::System.Windows.Forms.ComboBox Dich_GD1;

		// Token: 0x040001B9 RID: 441
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040001BA RID: 442
		private global::System.Windows.Forms.ComboBox Ta_GD7;

		// Token: 0x040001BB RID: 443
		private global::System.Windows.Forms.ComboBox Ta_GD5;

		// Token: 0x040001BC RID: 444
		private global::System.Windows.Forms.ComboBox Ta_GD6;

		// Token: 0x040001BD RID: 445
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040001BE RID: 446
		private global::System.Windows.Forms.ComboBox cb_BinhChung;
	}
}
