using System.ComponentModel;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000005 RID: 5
	public partial class ConvertTo3D : global::System.Windows.Forms.Form
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00015B78 File Offset: 0x00013D78
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00015BB0 File Offset: 0x00013DB0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			ComponentResourceManager resources = new ComponentResourceManager(typeof(global::TNVKTC_DHQLDT.ConvertTo3D));
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.axTEInformationWindow1 = new global::AxTerraExplorerX.AxTEInformationWindow();
			this.axTE3DWindow1 = new global::AxTerraExplorerX.AxTE3DWindow();
			this.menuStrip1 = new global::System.Windows.Forms.MenuStrip();
			this.lưuFileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_Open = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SaveFile = new global::System.Windows.Forms.ToolStripMenuItem();
			this.côngCụToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toànMànHìnhToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.thanhĐiềuKhiểnSángTốiToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator8 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_DoiMauDem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.điểmChuẩnToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_MoFileDoLech = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_QuetDiemChuan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_TinhDoLech = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_DatLaiThongTinChuyenDoi = new global::System.Windows.Forms.ToolStripMenuItem();
			this.chuyểnĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ChuyenDoiTuong2DThanh3D = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ChuyenDoiTuong3DThanh2D = new global::System.Windows.Forms.ToolStripMenuItem();
			this.updateToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ChuyenToanBo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ChuyenCacDoiTuongDuocChon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator6 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_Update = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CapNhatCacDoiTuongDuocChon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator7 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_XoaCacDoiTuongDuocChon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hiệuỨngTrìnhChiếuToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_TaoTrinhChieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_MoTrinhChieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_TrinhChieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.tắtTrìnhChiếuToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.findObjectsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_AnHienDoiTuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ẩnĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hiệnĐốiTượngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.axTEInformationWindow1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.axTE3DWindow1).BeginInit();
			this.menuStrip1.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(this.splitContainer1, "splitContainer1");
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.axTEInformationWindow1);
			this.splitContainer1.Panel2.Controls.Add(this.axTE3DWindow1);
			resources.ApplyResources(this.axTEInformationWindow1, "axTEInformationWindow1");
			this.axTEInformationWindow1.Name = "axTEInformationWindow1";
			this.axTEInformationWindow1.OcxState = (global::System.Windows.Forms.AxHost.State)resources.GetObject("axTEInformationWindow1.OcxState");
			resources.ApplyResources(this.axTE3DWindow1, "axTE3DWindow1");
			this.axTE3DWindow1.Name = "axTE3DWindow1";
			this.axTE3DWindow1.OcxState = (global::System.Windows.Forms.AxHost.State)resources.GetObject("axTE3DWindow1.OcxState");
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.lưuFileToolStripMenuItem,
				this.côngCụToolStripMenuItem,
				this.điểmChuẩnToolStripMenuItem,
				this.updateToolStripMenuItem,
				this.chuyểnĐốiTượngToolStripMenuItem,
				this.toolStripMenuItem1,
				this.hiệuỨngTrìnhChiếuToolStripMenuItem,
				this.mnu_AnHienDoiTuong
			});
			resources.ApplyResources(this.menuStrip1, "menuStrip1");
			this.menuStrip1.Name = "menuStrip1";
			this.lưuFileToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_Open,
				this.mnu_SaveFile
			});
			this.lưuFileToolStripMenuItem.Name = "lưuFileToolStripMenuItem";
			resources.ApplyResources(this.lưuFileToolStripMenuItem, "lưuFileToolStripMenuItem");
			this.lưuFileToolStripMenuItem.Click += new global::System.EventHandler(this.lưuFileToolStripMenuItem_Click);
			this.mnu_Open.Name = "mnu_Open";
			resources.ApplyResources(this.mnu_Open, "mnu_Open");
			this.mnu_Open.Click += new global::System.EventHandler(this.mnu_Open_Click);
			this.mnu_SaveFile.Name = "mnu_SaveFile";
			resources.ApplyResources(this.mnu_SaveFile, "mnu_SaveFile");
			this.mnu_SaveFile.Click += new global::System.EventHandler(this.mnu_SaveFile_Click);
			this.côngCụToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toànMànHìnhToolStripMenuItem,
				this.toolStripSeparator4,
				this.thanhĐiềuKhiểnSángTốiToolStripMenuItem,
				this.toolStripSeparator8,
				this.mnu_DoiMauDem
			});
			this.côngCụToolStripMenuItem.Name = "côngCụToolStripMenuItem";
			resources.ApplyResources(this.côngCụToolStripMenuItem, "côngCụToolStripMenuItem");
			this.toànMànHìnhToolStripMenuItem.Name = "toànMànHìnhToolStripMenuItem";
			resources.ApplyResources(this.toànMànHìnhToolStripMenuItem, "toànMànHìnhToolStripMenuItem");
			this.toànMànHìnhToolStripMenuItem.Click += new global::System.EventHandler(this.toànMànHìnhToolStripMenuItem_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
			this.thanhĐiềuKhiểnSángTốiToolStripMenuItem.Name = "thanhĐiềuKhiểnSángTốiToolStripMenuItem";
			resources.ApplyResources(this.thanhĐiềuKhiểnSángTốiToolStripMenuItem, "thanhĐiềuKhiểnSángTốiToolStripMenuItem");
			this.thanhĐiềuKhiểnSángTốiToolStripMenuItem.Click += new global::System.EventHandler(this.thanhĐiềuKhiểnSángTốiToolStripMenuItem_Click);
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			resources.ApplyResources(this.toolStripSeparator8, "toolStripSeparator8");
			this.mnu_DoiMauDem.Name = "mnu_DoiMauDem";
			resources.ApplyResources(this.mnu_DoiMauDem, "mnu_DoiMauDem");
			this.mnu_DoiMauDem.Click += new global::System.EventHandler(this.mnu_DoiMauDem_Click);
			this.điểmChuẩnToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_MoFileDoLech,
				this.toolStripSeparator1,
				this.mnu_QuetDiemChuan,
				this.mnu_TinhDoLech,
				this.toolStripSeparator2,
				this.mnu_DatLaiThongTinChuyenDoi
			});
			this.điểmChuẩnToolStripMenuItem.Name = "điểmChuẩnToolStripMenuItem";
			resources.ApplyResources(this.điểmChuẩnToolStripMenuItem, "điểmChuẩnToolStripMenuItem");
			this.điểmChuẩnToolStripMenuItem.Click += new global::System.EventHandler(this.điểmChuẩnToolStripMenuItem_Click);
			this.mnu_MoFileDoLech.Name = "mnu_MoFileDoLech";
			resources.ApplyResources(this.mnu_MoFileDoLech, "mnu_MoFileDoLech");
			this.mnu_MoFileDoLech.Click += new global::System.EventHandler(this.mnu_MoFileDoLech_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
			this.mnu_QuetDiemChuan.Name = "mnu_QuetDiemChuan";
			resources.ApplyResources(this.mnu_QuetDiemChuan, "mnu_QuetDiemChuan");
			this.mnu_QuetDiemChuan.Click += new global::System.EventHandler(this.mnu_QuetDiemChuan_Click);
			this.mnu_TinhDoLech.Name = "mnu_TinhDoLech";
			resources.ApplyResources(this.mnu_TinhDoLech, "mnu_TinhDoLech");
			this.mnu_TinhDoLech.Click += new global::System.EventHandler(this.mnu_TinhDoLech_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
			this.mnu_DatLaiThongTinChuyenDoi.Name = "mnu_DatLaiThongTinChuyenDoi";
			resources.ApplyResources(this.mnu_DatLaiThongTinChuyenDoi, "mnu_DatLaiThongTinChuyenDoi");
			this.mnu_DatLaiThongTinChuyenDoi.Click += new global::System.EventHandler(this.mnu_DatLaiThongTinChuyenDoi_Click);
			this.chuyểnĐốiTượngToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_ChuyenDoiTuong2DThanh3D,
				this.mnu_ChuyenDoiTuong3DThanh2D
			});
			this.chuyểnĐốiTượngToolStripMenuItem.Name = "chuyểnĐốiTượngToolStripMenuItem";
			resources.ApplyResources(this.chuyểnĐốiTượngToolStripMenuItem, "chuyểnĐốiTượngToolStripMenuItem");
			this.mnu_ChuyenDoiTuong2DThanh3D.Name = "mnu_ChuyenDoiTuong2DThanh3D";
			resources.ApplyResources(this.mnu_ChuyenDoiTuong2DThanh3D, "mnu_ChuyenDoiTuong2DThanh3D");
			this.mnu_ChuyenDoiTuong2DThanh3D.Click += new global::System.EventHandler(this.mnu_ChuyenDoiTuong2DThanh3D_Click);
			this.mnu_ChuyenDoiTuong3DThanh2D.Name = "mnu_ChuyenDoiTuong3DThanh2D";
			resources.ApplyResources(this.mnu_ChuyenDoiTuong3DThanh2D, "mnu_ChuyenDoiTuong3DThanh2D");
			this.mnu_ChuyenDoiTuong3DThanh2D.Click += new global::System.EventHandler(this.mnu_ChuyenDoiTuong3DThanh2D_Click);
			this.updateToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_ChuyenToanBo,
				this.mnu_ChuyenCacDoiTuongDuocChon,
				this.toolStripSeparator6,
				this.mnu_Update,
				this.mnu_CapNhatCacDoiTuongDuocChon,
				this.toolStripSeparator7,
				this.mnu_XoaCacDoiTuongDuocChon
			});
			this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
			resources.ApplyResources(this.updateToolStripMenuItem, "updateToolStripMenuItem");
			this.updateToolStripMenuItem.Click += new global::System.EventHandler(this.updateToolStripMenuItem_Click);
			this.mnu_ChuyenToanBo.Name = "mnu_ChuyenToanBo";
			resources.ApplyResources(this.mnu_ChuyenToanBo, "mnu_ChuyenToanBo");
			this.mnu_ChuyenToanBo.Click += new global::System.EventHandler(this.mnu_ChuyenNhanh_Click);
			this.mnu_ChuyenCacDoiTuongDuocChon.Name = "mnu_ChuyenCacDoiTuongDuocChon";
			resources.ApplyResources(this.mnu_ChuyenCacDoiTuongDuocChon, "mnu_ChuyenCacDoiTuongDuocChon");
			this.mnu_ChuyenCacDoiTuongDuocChon.Click += new global::System.EventHandler(this.mnu_ChuyenCacDoiTuongDuocChon_Click);
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			resources.ApplyResources(this.toolStripSeparator6, "toolStripSeparator6");
			this.mnu_Update.Name = "mnu_Update";
			resources.ApplyResources(this.mnu_Update, "mnu_Update");
			this.mnu_Update.Click += new global::System.EventHandler(this.mnu_Update_Click);
			this.mnu_CapNhatCacDoiTuongDuocChon.Name = "mnu_CapNhatCacDoiTuongDuocChon";
			resources.ApplyResources(this.mnu_CapNhatCacDoiTuongDuocChon, "mnu_CapNhatCacDoiTuongDuocChon");
			this.mnu_CapNhatCacDoiTuongDuocChon.Click += new global::System.EventHandler(this.mnu_CapNhatCacDoiTuongDuocChon_Click);
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			resources.ApplyResources(this.toolStripSeparator7, "toolStripSeparator7");
			this.mnu_XoaCacDoiTuongDuocChon.Name = "mnu_XoaCacDoiTuongDuocChon";
			resources.ApplyResources(this.mnu_XoaCacDoiTuongDuocChon, "mnu_XoaCacDoiTuongDuocChon");
			this.mnu_XoaCacDoiTuongDuocChon.Click += new global::System.EventHandler(this.mnu_XoaCacDoiTuongDuocChon_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			resources.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
			this.hiệuỨngTrìnhChiếuToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_TaoTrinhChieu,
				this.mnu_MoTrinhChieu,
				this.toolStripSeparator3,
				this.mnu_TrinhChieu,
				this.toolStripSeparator5,
				this.tắtTrìnhChiếuToolStripMenuItem,
				this.findObjectsToolStripMenuItem
			});
			this.hiệuỨngTrìnhChiếuToolStripMenuItem.Name = "hiệuỨngTrìnhChiếuToolStripMenuItem";
			resources.ApplyResources(this.hiệuỨngTrìnhChiếuToolStripMenuItem, "hiệuỨngTrìnhChiếuToolStripMenuItem");
			this.mnu_TaoTrinhChieu.Name = "mnu_TaoTrinhChieu";
			resources.ApplyResources(this.mnu_TaoTrinhChieu, "mnu_TaoTrinhChieu");
			this.mnu_TaoTrinhChieu.Click += new global::System.EventHandler(this.mnu_TaoTrinhChieu_Click);
			this.mnu_MoTrinhChieu.Name = "mnu_MoTrinhChieu";
			resources.ApplyResources(this.mnu_MoTrinhChieu, "mnu_MoTrinhChieu");
			this.mnu_MoTrinhChieu.Click += new global::System.EventHandler(this.mnu_MoTrinhChieu_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			resources.ApplyResources(this.toolStripSeparator3, "toolStripSeparator3");
			this.mnu_TrinhChieu.Name = "mnu_TrinhChieu";
			resources.ApplyResources(this.mnu_TrinhChieu, "mnu_TrinhChieu");
			this.mnu_TrinhChieu.Click += new global::System.EventHandler(this.mnu_TrinhChieu_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			resources.ApplyResources(this.toolStripSeparator5, "toolStripSeparator5");
			this.tắtTrìnhChiếuToolStripMenuItem.Name = "tắtTrìnhChiếuToolStripMenuItem";
			resources.ApplyResources(this.tắtTrìnhChiếuToolStripMenuItem, "tắtTrìnhChiếuToolStripMenuItem");
			this.tắtTrìnhChiếuToolStripMenuItem.Click += new global::System.EventHandler(this.tắtTrìnhChiếuToolStripMenuItem_Click);
			this.findObjectsToolStripMenuItem.Name = "findObjectsToolStripMenuItem";
			resources.ApplyResources(this.findObjectsToolStripMenuItem, "findObjectsToolStripMenuItem");
			this.findObjectsToolStripMenuItem.Click += new global::System.EventHandler(this.findObjectsToolStripMenuItem_Click);
			this.mnu_AnHienDoiTuong.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.ẩnĐốiTượngToolStripMenuItem,
				this.hiệnĐốiTượngToolStripMenuItem
			});
			this.mnu_AnHienDoiTuong.Name = "mnu_AnHienDoiTuong";
			resources.ApplyResources(this.mnu_AnHienDoiTuong, "mnu_AnHienDoiTuong");
			this.ẩnĐốiTượngToolStripMenuItem.Name = "ẩnĐốiTượngToolStripMenuItem";
			resources.ApplyResources(this.ẩnĐốiTượngToolStripMenuItem, "ẩnĐốiTượngToolStripMenuItem");
			this.ẩnĐốiTượngToolStripMenuItem.Click += new global::System.EventHandler(this.ẩnĐốiTượngToolStripMenuItem_Click);
			this.hiệnĐốiTượngToolStripMenuItem.Name = "hiệnĐốiTượngToolStripMenuItem";
			resources.ApplyResources(this.hiệnĐốiTượngToolStripMenuItem, "hiệnĐốiTượngToolStripMenuItem");
			this.hiệnĐốiTượngToolStripMenuItem.Click += new global::System.EventHandler(this.hiệnĐốiTượngToolStripMenuItem_Click);
			this.timer1.Interval = 120000;
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			resources.ApplyResources(this, "$this");
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.menuStrip1);
			base.Name = "ConvertTo3D";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.ConvertTo3D_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.axTEInformationWindow1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.axTE3DWindow1).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000024 RID: 36
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000025 RID: 37
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000026 RID: 38
		private global::AxTerraExplorerX.AxTEInformationWindow axTEInformationWindow1;

		// Token: 0x04000027 RID: 39
		private global::AxTerraExplorerX.AxTE3DWindow axTE3DWindow1;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.MenuStrip menuStrip1;

		// Token: 0x04000029 RID: 41
		private global::System.Windows.Forms.ToolStripMenuItem điểmChuẩnToolStripMenuItem;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.ToolStripMenuItem mnu_MoFileDoLech;

		// Token: 0x0400002B RID: 43
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuetDiemChuan;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.ToolStripMenuItem mnu_TinhDoLech;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.ToolStripMenuItem lưuFileToolStripMenuItem;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.ToolStripMenuItem mnu_DatLaiThongTinChuyenDoi;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.ToolStripMenuItem mnu_AnHienDoiTuong;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.ToolStripMenuItem ẩnĐốiTượngToolStripMenuItem;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.ToolStripMenuItem hiệnĐốiTượngToolStripMenuItem;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.ToolStripMenuItem mnu_Open;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.ToolStripMenuItem mnu_SaveFile;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.ToolStripMenuItem chuyểnĐốiTượngToolStripMenuItem;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenDoiTuong2DThanh3D;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenDoiTuong3DThanh2D;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.ToolStripMenuItem hiệuỨngTrìnhChiếuToolStripMenuItem;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.ToolStripMenuItem côngCụToolStripMenuItem;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.ToolStripMenuItem toànMànHìnhToolStripMenuItem;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.ToolStripMenuItem mnu_TaoTrinhChieu;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.ToolStripMenuItem mnu_MoTrinhChieu;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.ToolStripMenuItem mnu_TrinhChieu;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.ToolStripMenuItem thanhĐiềuKhiểnSángTốiToolStripMenuItem;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.ToolStripMenuItem tắtTrìnhChiếuToolStripMenuItem;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenToanBo;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenCacDoiTuongDuocChon;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.ToolStripMenuItem mnu_Update;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.ToolStripMenuItem findObjectsToolStripMenuItem;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator6;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.ToolStripMenuItem mnu_XoaCacDoiTuongDuocChon;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator7;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.ToolStripMenuItem mnu_CapNhatCacDoiTuongDuocChon;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator8;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.ToolStripMenuItem mnu_DoiMauDem;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.Timer timer1;
	}
}
