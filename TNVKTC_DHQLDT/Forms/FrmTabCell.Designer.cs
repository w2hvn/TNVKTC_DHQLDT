namespace TNVKTC_DHQLDT
{
	// Token: 0x02000020 RID: 32
	public partial class FrmTabCell : global::System.Windows.Forms.Form
	{
		// Token: 0x06000257 RID: 599 RVA: 0x00039814 File Offset: 0x00037A14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0003984C File Offset: 0x00037A4C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.Tab_Main = new global::System.Windows.Forms.TabControl();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnu_ShowTop = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowButtom = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowLeft = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowRight = new global::System.Windows.Forms.ToolStripMenuItem();
			this.t_KHQSTD = new global::System.Windows.Forms.TabPage();
			this.t_HDTC = new global::System.Windows.Forms.TabPage();
			this.t_CoChiHuyTa = new global::System.Windows.Forms.TabPage();
			this.t_CoChiHuyDich = new global::System.Windows.Forms.TabPage();
			this.t_CoBinhChung = new global::System.Windows.Forms.TabPage();
			this.t_SCHPT = new global::System.Windows.Forms.TabPage();
			this.t_SCHPS = new global::System.Windows.Forms.TabPage();
			this.t_BB = new global::System.Windows.Forms.TabPage();
			this.t_TTG = new global::System.Windows.Forms.TabPage();
			this.t_PB = new global::System.Windows.Forms.TabPage();
			this.t_PK = new global::System.Windows.Forms.TabPage();
			this.t_KQ = new global::System.Windows.Forms.TabPage();
			this.t_TS = new global::System.Windows.Forms.TabPage();
			this.t_DC = new global::System.Windows.Forms.TabPage();
			this.t_TT = new global::System.Windows.Forms.TabPage();
			this.t_TCDT = new global::System.Windows.Forms.TabPage();
			this.t_CB = new global::System.Windows.Forms.TabPage();
			this.t_HH = new global::System.Windows.Forms.TabPage();
			this.t_HQ = new global::System.Windows.Forms.TabPage();
			this.t_QSDP = new global::System.Windows.Forms.TabPage();
			this.t_DBDV = new global::System.Windows.Forms.TabPage();
			this.t_BDBP = new global::System.Windows.Forms.TabPage();
			this.t_BLLD = new global::System.Windows.Forms.TabPage();
			this.t_HC = new global::System.Windows.Forms.TabPage();
			this.t_KT = new global::System.Windows.Forms.TabPage();
			this.t_QY = new global::System.Windows.Forms.TabPage();
			this.t_CHCN = new global::System.Windows.Forms.TabPage();
			this.t_TBTTHL = new global::System.Windows.Forms.TabPage();
			this.mnu_Hide = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.Tab_Main.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.Tab_Main.ContextMenuStrip = this.contextMenuStrip1;
			this.Tab_Main.Controls.Add(this.t_KHQSTD);
			this.Tab_Main.Controls.Add(this.t_HDTC);
			this.Tab_Main.Controls.Add(this.t_CoChiHuyTa);
			this.Tab_Main.Controls.Add(this.t_CoChiHuyDich);
			this.Tab_Main.Controls.Add(this.t_CoBinhChung);
			this.Tab_Main.Controls.Add(this.t_SCHPT);
			this.Tab_Main.Controls.Add(this.t_SCHPS);
			this.Tab_Main.Controls.Add(this.t_BB);
			this.Tab_Main.Controls.Add(this.t_TTG);
			this.Tab_Main.Controls.Add(this.t_PB);
			this.Tab_Main.Controls.Add(this.t_PK);
			this.Tab_Main.Controls.Add(this.t_KQ);
			this.Tab_Main.Controls.Add(this.t_TS);
			this.Tab_Main.Controls.Add(this.t_DC);
			this.Tab_Main.Controls.Add(this.t_TT);
			this.Tab_Main.Controls.Add(this.t_TCDT);
			this.Tab_Main.Controls.Add(this.t_CB);
			this.Tab_Main.Controls.Add(this.t_HH);
			this.Tab_Main.Controls.Add(this.t_HQ);
			this.Tab_Main.Controls.Add(this.t_QSDP);
			this.Tab_Main.Controls.Add(this.t_DBDV);
			this.Tab_Main.Controls.Add(this.t_BDBP);
			this.Tab_Main.Controls.Add(this.t_BLLD);
			this.Tab_Main.Controls.Add(this.t_HC);
			this.Tab_Main.Controls.Add(this.t_KT);
			this.Tab_Main.Controls.Add(this.t_QY);
			this.Tab_Main.Controls.Add(this.t_CHCN);
			this.Tab_Main.Controls.Add(this.t_TBTTHL);
			this.Tab_Main.Location = new global::System.Drawing.Point(12, 12);
			this.Tab_Main.Name = "Tab_Main";
			this.Tab_Main.SelectedIndex = 0;
			this.Tab_Main.ShowToolTips = true;
			this.Tab_Main.Size = new global::System.Drawing.Size(599, 85);
			this.Tab_Main.TabIndex = 2;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_ShowTop,
				this.mnu_ShowButtom,
				this.mnu_ShowLeft,
				this.mnu_ShowRight,
				this.toolStripSeparator1,
				this.mnu_Hide
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(186, 152);
			this.mnu_ShowTop.Name = "mnu_ShowTop";
			this.mnu_ShowTop.Size = new global::System.Drawing.Size(185, 24);
			this.mnu_ShowTop.Text = "Hiển thị phía trên";
			this.mnu_ShowTop.Click += new global::System.EventHandler(this.mnu_ShowTop_Click);
			this.mnu_ShowButtom.Name = "mnu_ShowButtom";
			this.mnu_ShowButtom.Size = new global::System.Drawing.Size(185, 24);
			this.mnu_ShowButtom.Text = "Hiển thị phía dưới";
			this.mnu_ShowButtom.Click += new global::System.EventHandler(this.mnu_ShowButtom_Click);
			this.mnu_ShowLeft.Name = "mnu_ShowLeft";
			this.mnu_ShowLeft.Size = new global::System.Drawing.Size(185, 24);
			this.mnu_ShowLeft.Text = "Hiển thị bên trái";
			this.mnu_ShowLeft.Click += new global::System.EventHandler(this.mnu_ShowLeft_Click);
			this.mnu_ShowRight.Name = "mnu_ShowRight";
			this.mnu_ShowRight.Size = new global::System.Drawing.Size(185, 24);
			this.mnu_ShowRight.Text = "Hiển thị bên phải";
			this.mnu_ShowRight.Click += new global::System.EventHandler(this.mnu_ShowRight_Click);
			this.t_KHQSTD.AutoScroll = true;
			this.t_KHQSTD.Location = new global::System.Drawing.Point(4, 22);
			this.t_KHQSTD.Name = "t_KHQSTD";
			this.t_KHQSTD.Size = new global::System.Drawing.Size(591, 59);
			this.t_KHQSTD.TabIndex = 5;
			this.t_KHQSTD.Text = "Thường dùng";
			this.t_KHQSTD.ToolTipText = "Một số ký hiệu thường dùng";
			this.t_KHQSTD.UseVisualStyleBackColor = true;
			this.t_HDTC.AutoScroll = true;
			this.t_HDTC.Location = new global::System.Drawing.Point(4, 22);
			this.t_HDTC.Name = "t_HDTC";
			this.t_HDTC.Size = new global::System.Drawing.Size(591, 59);
			this.t_HDTC.TabIndex = 24;
			this.t_HDTC.Text = "HĐTC";
			this.t_HDTC.ToolTipText = "Hành động tác chiến";
			this.t_HDTC.UseVisualStyleBackColor = true;
			this.t_CoChiHuyTa.AutoScroll = true;
			this.t_CoChiHuyTa.Location = new global::System.Drawing.Point(4, 22);
			this.t_CoChiHuyTa.Name = "t_CoChiHuyTa";
			this.t_CoChiHuyTa.Padding = new global::System.Windows.Forms.Padding(3);
			this.t_CoChiHuyTa.Size = new global::System.Drawing.Size(591, 59);
			this.t_CoChiHuyTa.TabIndex = 0;
			this.t_CoChiHuyTa.Text = "Cờ ta";
			this.t_CoChiHuyTa.ToolTipText = "Sở chỉ huy, vị trí chỉ huy của ta";
			this.t_CoChiHuyTa.UseVisualStyleBackColor = true;
			this.t_CoChiHuyDich.AutoScroll = true;
			this.t_CoChiHuyDich.Location = new global::System.Drawing.Point(4, 22);
			this.t_CoChiHuyDich.Name = "t_CoChiHuyDich";
			this.t_CoChiHuyDich.Padding = new global::System.Windows.Forms.Padding(3);
			this.t_CoChiHuyDich.Size = new global::System.Drawing.Size(591, 59);
			this.t_CoChiHuyDich.TabIndex = 1;
			this.t_CoChiHuyDich.Text = "Cờ địch";
			this.t_CoChiHuyDich.ToolTipText = "Sở chỉ huy, vị trí chỉ huy của địch";
			this.t_CoChiHuyDich.UseVisualStyleBackColor = true;
			this.t_CoBinhChung.AutoScroll = true;
			this.t_CoBinhChung.Location = new global::System.Drawing.Point(4, 22);
			this.t_CoBinhChung.Name = "t_CoBinhChung";
			this.t_CoBinhChung.Size = new global::System.Drawing.Size(591, 59);
			this.t_CoBinhChung.TabIndex = 4;
			this.t_CoBinhChung.Text = "Cờ B.chủng";
			this.t_CoBinhChung.ToolTipText = "Sở chỉ huy, vị trí chỉ huy của các binh chủng, ngành";
			this.t_CoBinhChung.UseVisualStyleBackColor = true;
			this.t_SCHPT.AutoScroll = true;
			this.t_SCHPT.Location = new global::System.Drawing.Point(4, 22);
			this.t_SCHPT.Name = "t_SCHPT";
			this.t_SCHPT.Size = new global::System.Drawing.Size(591, 59);
			this.t_SCHPT.TabIndex = 2;
			this.t_SCHPT.Text = "SCH phía trước";
			this.t_SCHPT.ToolTipText = "Sở chỉ huy phía trước";
			this.t_SCHPT.UseVisualStyleBackColor = true;
			this.t_SCHPS.Location = new global::System.Drawing.Point(4, 22);
			this.t_SCHPS.Name = "t_SCHPS";
			this.t_SCHPS.Size = new global::System.Drawing.Size(591, 59);
			this.t_SCHPS.TabIndex = 25;
			this.t_SCHPS.Text = "SCH phía sau";
			this.t_SCHPS.ToolTipText = "Sở chỉ huy phía sau";
			this.t_SCHPS.UseVisualStyleBackColor = true;
			this.t_BB.Location = new global::System.Drawing.Point(4, 22);
			this.t_BB.Name = "t_BB";
			this.t_BB.Size = new global::System.Drawing.Size(591, 59);
			this.t_BB.TabIndex = 30;
			this.t_BB.Text = "BB";
			this.t_BB.UseVisualStyleBackColor = true;
			this.t_TTG.AutoScroll = true;
			this.t_TTG.Location = new global::System.Drawing.Point(4, 22);
			this.t_TTG.Name = "t_TTG";
			this.t_TTG.Size = new global::System.Drawing.Size(591, 59);
			this.t_TTG.TabIndex = 7;
			this.t_TTG.Text = "TTG";
			this.t_TTG.ToolTipText = "Binh chủng Tăng, thiết giáp";
			this.t_TTG.UseVisualStyleBackColor = true;
			this.t_PB.AutoScroll = true;
			this.t_PB.Location = new global::System.Drawing.Point(4, 22);
			this.t_PB.Name = "t_PB";
			this.t_PB.Size = new global::System.Drawing.Size(591, 59);
			this.t_PB.TabIndex = 8;
			this.t_PB.Text = "PB";
			this.t_PB.ToolTipText = "Binh chủng Pháo binh";
			this.t_PB.UseVisualStyleBackColor = true;
			this.t_PK.AutoScroll = true;
			this.t_PK.Location = new global::System.Drawing.Point(4, 22);
			this.t_PK.Name = "t_PK";
			this.t_PK.Size = new global::System.Drawing.Size(591, 59);
			this.t_PK.TabIndex = 9;
			this.t_PK.Text = "PK";
			this.t_PK.ToolTipText = "Phòng không";
			this.t_PK.UseVisualStyleBackColor = true;
			this.t_KQ.AutoScroll = true;
			this.t_KQ.Location = new global::System.Drawing.Point(4, 22);
			this.t_KQ.Name = "t_KQ";
			this.t_KQ.Size = new global::System.Drawing.Size(591, 59);
			this.t_KQ.TabIndex = 10;
			this.t_KQ.Text = "KQ";
			this.t_KQ.ToolTipText = "Không quân";
			this.t_KQ.UseVisualStyleBackColor = true;
			this.t_TS.Location = new global::System.Drawing.Point(4, 22);
			this.t_TS.Name = "t_TS";
			this.t_TS.Size = new global::System.Drawing.Size(591, 59);
			this.t_TS.TabIndex = 26;
			this.t_TS.Text = "TS,QB";
			this.t_TS.ToolTipText = "Trinh sát";
			this.t_TS.UseVisualStyleBackColor = true;
			this.t_DC.AutoScroll = true;
			this.t_DC.Location = new global::System.Drawing.Point(4, 22);
			this.t_DC.Name = "t_DC";
			this.t_DC.Size = new global::System.Drawing.Size(591, 59);
			this.t_DC.TabIndex = 12;
			this.t_DC.Text = "ĐC";
			this.t_DC.ToolTipText = "Binh chủng Đặc công";
			this.t_DC.UseVisualStyleBackColor = true;
			this.t_TT.AutoScroll = true;
			this.t_TT.Location = new global::System.Drawing.Point(4, 22);
			this.t_TT.Name = "t_TT";
			this.t_TT.Size = new global::System.Drawing.Size(591, 59);
			this.t_TT.TabIndex = 13;
			this.t_TT.Text = "TT";
			this.t_TT.ToolTipText = "Binh chủng Thông tin liên lạc";
			this.t_TT.UseVisualStyleBackColor = true;
			this.t_TCDT.AutoScroll = true;
			this.t_TCDT.Location = new global::System.Drawing.Point(4, 22);
			this.t_TCDT.Name = "t_TCDT";
			this.t_TCDT.Size = new global::System.Drawing.Size(591, 59);
			this.t_TCDT.TabIndex = 14;
			this.t_TCDT.Text = "TCĐT";
			this.t_TCDT.ToolTipText = "Tác chiến điện tử";
			this.t_TCDT.UseVisualStyleBackColor = true;
			this.t_CB.AutoScroll = true;
			this.t_CB.Location = new global::System.Drawing.Point(4, 22);
			this.t_CB.Name = "t_CB";
			this.t_CB.Size = new global::System.Drawing.Size(591, 59);
			this.t_CB.TabIndex = 15;
			this.t_CB.Text = "CB";
			this.t_CB.ToolTipText = "Binh chủng Công binh";
			this.t_CB.UseVisualStyleBackColor = true;
			this.t_HH.AutoScroll = true;
			this.t_HH.Location = new global::System.Drawing.Point(4, 22);
			this.t_HH.Name = "t_HH";
			this.t_HH.Size = new global::System.Drawing.Size(591, 59);
			this.t_HH.TabIndex = 16;
			this.t_HH.Text = "HH";
			this.t_HH.ToolTipText = "Binh chủng Hóa học";
			this.t_HH.UseVisualStyleBackColor = true;
			this.t_HQ.AutoScroll = true;
			this.t_HQ.Location = new global::System.Drawing.Point(4, 22);
			this.t_HQ.Name = "t_HQ";
			this.t_HQ.Size = new global::System.Drawing.Size(591, 59);
			this.t_HQ.TabIndex = 17;
			this.t_HQ.Text = "HQ";
			this.t_HQ.ToolTipText = "Quân chủng Hải quân";
			this.t_HQ.UseVisualStyleBackColor = true;
			this.t_QSDP.AutoScroll = true;
			this.t_QSDP.Location = new global::System.Drawing.Point(4, 22);
			this.t_QSDP.Name = "t_QSDP";
			this.t_QSDP.Size = new global::System.Drawing.Size(591, 59);
			this.t_QSDP.TabIndex = 18;
			this.t_QSDP.Text = "QSĐP";
			this.t_QSDP.ToolTipText = "Lực lượng vũ trang địa phương";
			this.t_QSDP.UseVisualStyleBackColor = true;
			this.t_DBDV.AutoScroll = true;
			this.t_DBDV.Location = new global::System.Drawing.Point(4, 22);
			this.t_DBDV.Name = "t_DBDV";
			this.t_DBDV.Size = new global::System.Drawing.Size(591, 59);
			this.t_DBDV.TabIndex = 19;
			this.t_DBDV.Text = "DBĐV";
			this.t_DBDV.ToolTipText = "Dự bị động viên";
			this.t_DBDV.UseVisualStyleBackColor = true;
			this.t_BDBP.AutoScroll = true;
			this.t_BDBP.Location = new global::System.Drawing.Point(4, 22);
			this.t_BDBP.Name = "t_BDBP";
			this.t_BDBP.Size = new global::System.Drawing.Size(591, 59);
			this.t_BDBP.TabIndex = 20;
			this.t_BDBP.Text = "BĐBP";
			this.t_BDBP.ToolTipText = "Bộ đội Biên phòng";
			this.t_BDBP.UseVisualStyleBackColor = true;
			this.t_BLLD.AutoScroll = true;
			this.t_BLLD.Location = new global::System.Drawing.Point(4, 22);
			this.t_BLLD.Name = "t_BLLD";
			this.t_BLLD.Size = new global::System.Drawing.Size(591, 59);
			this.t_BLLD.TabIndex = 21;
			this.t_BLLD.Text = "BLLĐ";
			this.t_BLLD.ToolTipText = "Bạo loạn lật đổ và chống bạo loạn lật đổ";
			this.t_BLLD.UseVisualStyleBackColor = true;
			this.t_HC.AutoScroll = true;
			this.t_HC.Location = new global::System.Drawing.Point(4, 22);
			this.t_HC.Name = "t_HC";
			this.t_HC.Size = new global::System.Drawing.Size(591, 59);
			this.t_HC.TabIndex = 22;
			this.t_HC.Text = "HC";
			this.t_HC.ToolTipText = "Hậu cần";
			this.t_HC.UseVisualStyleBackColor = true;
			this.t_KT.AutoScroll = true;
			this.t_KT.Location = new global::System.Drawing.Point(4, 22);
			this.t_KT.Name = "t_KT";
			this.t_KT.Size = new global::System.Drawing.Size(591, 59);
			this.t_KT.TabIndex = 23;
			this.t_KT.Text = "KT";
			this.t_KT.ToolTipText = "Kỹ thuật";
			this.t_KT.UseVisualStyleBackColor = true;
			this.t_QY.Location = new global::System.Drawing.Point(4, 22);
			this.t_QY.Name = "t_QY";
			this.t_QY.Size = new global::System.Drawing.Size(591, 59);
			this.t_QY.TabIndex = 27;
			this.t_QY.Text = "QY";
			this.t_QY.ToolTipText = "Quân y";
			this.t_QY.UseVisualStyleBackColor = true;
			this.t_CHCN.Location = new global::System.Drawing.Point(4, 22);
			this.t_CHCN.Name = "t_CHCN";
			this.t_CHCN.Size = new global::System.Drawing.Size(591, 59);
			this.t_CHCN.TabIndex = 28;
			this.t_CHCN.Text = "CHCN";
			this.t_CHCN.ToolTipText = "Cứu hộ, cứu nạn";
			this.t_CHCN.UseVisualStyleBackColor = true;
			this.t_TBTTHL.Location = new global::System.Drawing.Point(4, 22);
			this.t_TBTTHL.Name = "t_TBTTHL";
			this.t_TBTTHL.Size = new global::System.Drawing.Size(591, 59);
			this.t_TBTTHL.TabIndex = 29;
			this.t_TBTTHL.Text = "TBTTHL";
			this.t_TBTTHL.ToolTipText = "Trường bắn, thao trường huấn luyện";
			this.t_TBTTHL.UseVisualStyleBackColor = true;
			this.mnu_Hide.Name = "mnu_Hide";
			this.mnu_Hide.Size = new global::System.Drawing.Size(185, 24);
			this.mnu_Hide.Text = "Ẩn bảng ký hiệu ";
			this.mnu_Hide.Click += new global::System.EventHandler(this.mnu_Hide_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(182, 6);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(663, 148);
			base.Controls.Add(this.Tab_Main);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmTabCell";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "FrmTabCell";
			base.Load += new global::System.EventHandler(this.FrmTabCell_Load);
			this.Tab_Main.ResumeLayout(false);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400021A RID: 538
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400021B RID: 539
		private global::System.Windows.Forms.TabControl Tab_Main;

		// Token: 0x0400021C RID: 540
		private global::System.Windows.Forms.TabPage t_KHQSTD;

		// Token: 0x0400021D RID: 541
		private global::System.Windows.Forms.TabPage t_HDTC;

		// Token: 0x0400021E RID: 542
		private global::System.Windows.Forms.TabPage t_CoChiHuyTa;

		// Token: 0x0400021F RID: 543
		private global::System.Windows.Forms.TabPage t_CoChiHuyDich;

		// Token: 0x04000220 RID: 544
		private global::System.Windows.Forms.TabPage t_CoBinhChung;

		// Token: 0x04000221 RID: 545
		private global::System.Windows.Forms.TabPage t_SCHPT;

		// Token: 0x04000222 RID: 546
		private global::System.Windows.Forms.TabPage t_SCHPS;

		// Token: 0x04000223 RID: 547
		private global::System.Windows.Forms.TabPage t_BB;

		// Token: 0x04000224 RID: 548
		private global::System.Windows.Forms.TabPage t_TTG;

		// Token: 0x04000225 RID: 549
		private global::System.Windows.Forms.TabPage t_PB;

		// Token: 0x04000226 RID: 550
		private global::System.Windows.Forms.TabPage t_PK;

		// Token: 0x04000227 RID: 551
		private global::System.Windows.Forms.TabPage t_KQ;

		// Token: 0x04000228 RID: 552
		private global::System.Windows.Forms.TabPage t_TS;

		// Token: 0x04000229 RID: 553
		private global::System.Windows.Forms.TabPage t_DC;

		// Token: 0x0400022A RID: 554
		private global::System.Windows.Forms.TabPage t_TT;

		// Token: 0x0400022B RID: 555
		private global::System.Windows.Forms.TabPage t_TCDT;

		// Token: 0x0400022C RID: 556
		private global::System.Windows.Forms.TabPage t_CB;

		// Token: 0x0400022D RID: 557
		private global::System.Windows.Forms.TabPage t_HH;

		// Token: 0x0400022E RID: 558
		private global::System.Windows.Forms.TabPage t_HQ;

		// Token: 0x0400022F RID: 559
		private global::System.Windows.Forms.TabPage t_QSDP;

		// Token: 0x04000230 RID: 560
		private global::System.Windows.Forms.TabPage t_DBDV;

		// Token: 0x04000231 RID: 561
		private global::System.Windows.Forms.TabPage t_BDBP;

		// Token: 0x04000232 RID: 562
		private global::System.Windows.Forms.TabPage t_BLLD;

		// Token: 0x04000233 RID: 563
		private global::System.Windows.Forms.TabPage t_HC;

		// Token: 0x04000234 RID: 564
		private global::System.Windows.Forms.TabPage t_KT;

		// Token: 0x04000235 RID: 565
		private global::System.Windows.Forms.TabPage t_QY;

		// Token: 0x04000236 RID: 566
		private global::System.Windows.Forms.TabPage t_CHCN;

		// Token: 0x04000237 RID: 567
		private global::System.Windows.Forms.TabPage t_TBTTHL;

		// Token: 0x04000238 RID: 568
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000239 RID: 569
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowTop;

		// Token: 0x0400023A RID: 570
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowButtom;

		// Token: 0x0400023B RID: 571
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowLeft;

		// Token: 0x0400023C RID: 572
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowRight;

		// Token: 0x0400023D RID: 573
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400023E RID: 574
		private global::System.Windows.Forms.ToolStripMenuItem mnu_Hide;
	}
}
