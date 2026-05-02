using System.ComponentModel;
using System.Drawing;

namespace TNVKTC_DHQLDT
{
	public partial class FrmMain : global::System.Windows.Forms.Form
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
			ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmMain));			
			this.MainMenu = new global::Bentley.UI.Controls.WinForms.BentleyMenuStrip();
			this.quảnLýToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_QuanLyMauSac = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_QuanLyKhuVuTacNghiep = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_UpdateColor_ToProgram = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_UpdateColor_ToDataBase = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.thanhStartToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HideStart = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowStart = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_DanhSachDoiTuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.côngCụToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_BangTongHopKyHieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowTop = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowButtom = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowLeft = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ShowRight = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_DatKyHieuBangLenh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_TaoVung = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DemMau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_NhayDenToaDo_RutGon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_NhayDenToaDo_DayDu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_XacDinhToaDo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator17 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_NamAnh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator18 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_DatKhoGiay = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator19 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_ChuyenSang3D = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator21 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_ChuyenFont = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HanhDongTacChien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_KHTD = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hànhĐộngTácChiếnToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator7 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_SoChiHuy = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SoChiHuyTa = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SoChiHuyDich = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SoChiHuyBinhChung = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SoChiHuyPhiaTruoc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_SoChiHuyPhiaSau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator6 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_TangThietGiap = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_PhaoBinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_PhongKhong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_KhongQuan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_TrinhSat_QuanBao = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DacCong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HaiQuan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator8 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_ThongTin = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_TacChienDienTu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CongBinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HoaHoc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_QuanSuDiaPhuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DuBiDongVien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_BoDoiBienPhong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_BaoLoanLatDo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hậuCầnKỹThuậtQuânYToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HauCan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_KyThuat = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_QuanY = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CuuHoCuuNan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_TruongBanThaoTruongHuanLuyen = new global::System.Windows.Forms.ToolStripMenuItem();
			this.kiểuĐườngQuânSựToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hướngTiếnCôngToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HuongTienCongChuYeu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HuongTienCongChuYeu_ChienThuat = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HuongTienCongThuYeu_NetDut = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HuongTienCongThuYeu_NetManh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hàngRàoToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoDayThepGaiBungNhung = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoVuongChan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoThepGai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoKemGai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoCayDo1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoCayDo2 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoCayDoCoMin1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HangRaoCayDoCoMin2 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.hàoToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HaoChongTang = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HaoChongBoBinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.đườngDâyThôngTinToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DayHuuTuyenDien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CapDaChien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RaDaPhatHienKhongLienTuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ranhGiớiToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RanhGioiQuocGia = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RanhGioiTinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RanhGioiHuyen = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RanhGioiXa = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator9 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_RanhGioi1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_RanhGioi2 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator10 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_GioiHanKhuVucHiepDong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.đườngỐngDẫnXăngDầuToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DuongOngDanXangDau_CoDinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DuongOngDanXangDau_DaChien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mộtSốKiểuĐườngKhácToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DoiHinhHanhQuan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CanCuChienDau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_CuaMo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator16 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_ShowLineStyleControl = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_ChuyenBanVeSang3D = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_DatDiemChuan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator20 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_ChuyenSangSKL = new global::System.Windows.Forms.ToolStripMenuItem();
			this.chuyểnSangGoogleEarthToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator22 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnu_CaiDatCheDoChuyenSang3D = new global::System.Windows.Forms.ToolStripMenuItem();
			this.trợGiúpToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_About = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnu_HDSD = new global::System.Windows.Forms.ToolStripMenuItem();
			this.testImageToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.MainToolBar = new global::Bentley.UI.Controls.WinForms.ToolBoxToolStrip();
			this.t_ShowControl = new global::System.Windows.Forms.ToolStripButton();
			this.t_DichTa = new global::System.Windows.Forms.ToolStripComboBox();
			this.t_GiaiDoan = new global::System.Windows.Forms.ToolStripComboBox();
			this.toolStripSeparator11 = new global::System.Windows.Forms.ToolStripSeparator();
			this.toolStripButton_LoaiBoDiemThua = new global::System.Windows.Forms.ToolStripButton();
			this.t_TaoVung = new global::System.Windows.Forms.ToolStripButton();
			this.t_DemMau = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator12 = new global::System.Windows.Forms.ToolStripSeparator();
			this.t_SelectObject = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator14 = new global::System.Windows.Forms.ToolStripSeparator();
			this.t_BlackColor = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator13 = new global::System.Windows.Forms.ToolStripSeparator();
			this.t_DeletePartical = new global::System.Windows.Forms.ToolStripButton();
			this.t_DropCell = new global::System.Windows.Forms.ToolStripButton();
			this.t_Rotation = new global::System.Windows.Forms.ToolStripButton();
			this.t_Mirror = new global::System.Windows.Forms.ToolStripButton();
			this.t_CopyElement = new global::System.Windows.Forms.ToolStripButton();
			this.t_MoveElement = new global::System.Windows.Forms.ToolStripButton();
			this.t_ScaleElement = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator15 = new global::System.Windows.Forms.ToolStripSeparator();
			this.t_DoiMauDoiTuong = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSplitButton1 = new global::System.Windows.Forms.ToolStripSplitButton();
			this.MainMenu.SuspendLayout();
			this.MainToolBar.SuspendLayout();
			base.SuspendLayout();
			this.MainMenu.AllowClickThrough = true;
			this.MainMenu.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.quảnLýToolStripMenuItem,
				this.côngCụToolStripMenuItem,
				this.mnu_HanhDongTacChien,
				this.kiểuĐườngQuânSựToolStripMenuItem,
				this.mnu_ChuyenBanVeSang3D,
				this.trợGiúpToolStripMenuItem
			});
			this.MainMenu.Location = new global::System.Drawing.Point(0, 0);
			this.MainMenu.Name = "MainMenu";
			this.MainMenu.Size = new global::System.Drawing.Size(1250, 27);
			this.MainMenu.TabIndex = 0;
			this.MainMenu.Text = "bentleyMenuStrip1";
			this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_QuanLyMauSac,
				this.mnu_QuanLyKhuVuTacNghiep,
				this.toolStripMenuItem1,
				this.toolStripSeparator1,
				this.thanhStartToolStripMenuItem,
				this.toolStripSeparator2,
				this.mnu_DanhSachDoiTuong
			});
			this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
			this.quảnLýToolStripMenuItem.Size = new global::System.Drawing.Size(68, 23);
			this.quảnLýToolStripMenuItem.Text = "Quản lý";
			this.mnu_QuanLyMauSac.Name = "mnu_QuanLyMauSac";
			this.mnu_QuanLyMauSac.Size = new global::System.Drawing.Size(266, 24);
			this.mnu_QuanLyMauSac.Text = "Quản lý màu sắc theo giai đoạn";
			this.mnu_QuanLyMauSac.Click += new global::System.EventHandler(this.mnu_QuanLyMauSac_Click);
			this.mnu_QuanLyKhuVuTacNghiep.Name = "mnu_QuanLyKhuVuTacNghiep";
			this.mnu_QuanLyKhuVuTacNghiep.Size = new global::System.Drawing.Size(266, 24);
			this.mnu_QuanLyKhuVuTacNghiep.Text = "Quản lý khu vực tác nghiệp";
			this.mnu_QuanLyKhuVuTacNghiep.Click += new global::System.EventHandler(this.mnu_QuanLyKhuVuTacNghiep_Click);
			this.toolStripMenuItem1.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_UpdateColor_ToProgram,
				this.mnu_UpdateColor_ToDataBase
			});
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(266, 24);
			this.toolStripMenuItem1.Text = "Cập nhật màu sắc";
			this.mnu_UpdateColor_ToProgram.Name = "mnu_UpdateColor_ToProgram";
			this.mnu_UpdateColor_ToProgram.Size = new global::System.Drawing.Size(288, 24);
			this.mnu_UpdateColor_ToProgram.Text = "Từ cơ sở dữ liệu vào phần mềm vẽ";
			this.mnu_UpdateColor_ToProgram.Click += new global::System.EventHandler(this.mnu_UpdateColor_ToProgram_Click);
			this.mnu_UpdateColor_ToDataBase.Name = "mnu_UpdateColor_ToDataBase";
			this.mnu_UpdateColor_ToDataBase.Size = new global::System.Drawing.Size(288, 24);
			this.mnu_UpdateColor_ToDataBase.Text = "Từ phần mềm vẽ vào cơ sở dữ liệu";
			this.mnu_UpdateColor_ToDataBase.Click += new global::System.EventHandler(this.mnu_UpdateColor_ToDataBase_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(263, 6);
			this.thanhStartToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_HideStart,
				this.mnu_ShowStart
			});
			this.thanhStartToolStripMenuItem.Name = "thanhStartToolStripMenuItem";
			this.thanhStartToolStripMenuItem.Size = new global::System.Drawing.Size(266, 24);
			this.thanhStartToolStripMenuItem.Text = "Thanh \"Start\"";
			this.thanhStartToolStripMenuItem.Click += new global::System.EventHandler(this.thanhStartToolStripMenuItem_Click);
			this.mnu_HideStart.Name = "mnu_HideStart";
			this.mnu_HideStart.Size = new global::System.Drawing.Size(106, 24);
			this.mnu_HideStart.Text = "Ẩn";
			this.mnu_HideStart.Click += new global::System.EventHandler(this.mnu_HideStart_Click);
			this.mnu_ShowStart.Name = "mnu_ShowStart";
			this.mnu_ShowStart.Size = new global::System.Drawing.Size(106, 24);
			this.mnu_ShowStart.Text = "Hiện";
			this.mnu_ShowStart.Click += new global::System.EventHandler(this.mnu_ShowStart_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(263, 6);
			this.mnu_DanhSachDoiTuong.Name = "mnu_DanhSachDoiTuong";
			this.mnu_DanhSachDoiTuong.Size = new global::System.Drawing.Size(266, 24);
			this.mnu_DanhSachDoiTuong.Text = "Bảng danh sách các đối tượng";
			this.mnu_DanhSachDoiTuong.Click += new global::System.EventHandler(this.mnu_DanhSachDoiTuong_Click);
			this.côngCụToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_BangTongHopKyHieu,
				this.toolStripSeparator3,
				this.mnu_DatKyHieuBangLenh,
				this.toolStripSeparator4,
				this.mnu_TaoVung,
				this.mnu_DemMau,
				this.toolStripSeparator5,
				this.mnu_NhayDenToaDo_RutGon,
				this.mnu_NhayDenToaDo_DayDu,
				this.mnu_XacDinhToaDo,
				this.toolStripSeparator17,
				this.mnu_NamAnh,
				this.toolStripSeparator18,
				this.mnu_DatKhoGiay,
				this.toolStripSeparator19,
				this.mnu_ChuyenSang3D,
				this.toolStripSeparator21,
				this.mnu_ChuyenFont
			});
			this.côngCụToolStripMenuItem.Name = "côngCụToolStripMenuItem";
			this.côngCụToolStripMenuItem.Size = new global::System.Drawing.Size(72, 23);
			this.côngCụToolStripMenuItem.Text = "Công cụ";
			this.mnu_BangTongHopKyHieu.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_ShowTop,
				this.mnu_ShowButtom,
				this.mnu_ShowLeft,
				this.mnu_ShowRight
			});
			this.mnu_BangTongHopKyHieu.Name = "mnu_BangTongHopKyHieu";
			this.mnu_BangTongHopKyHieu.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_BangTongHopKyHieu.Text = "Bảng tổng hợp các ký hiệu ";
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
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_DatKyHieuBangLenh.Name = "mnu_DatKyHieuBangLenh";
			this.mnu_DatKyHieuBangLenh.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_DatKyHieuBangLenh.Text = "Đặt ký hiệu bằng lệnh";
			this.mnu_DatKyHieuBangLenh.Click += new global::System.EventHandler(this.mnu_DatKyHieuBangLenh_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_TaoVung.Name = "mnu_TaoVung";
			this.mnu_TaoVung.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_TaoVung.Text = "Tạo vùng cho đối tượng";
			this.mnu_TaoVung.Click += new global::System.EventHandler(this.mnu_TaoVung_Click);
			this.mnu_DemMau.Name = "mnu_DemMau";
			this.mnu_DemMau.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_DemMau.Text = "Đệm màu cho đối tượng";
			this.mnu_DemMau.Click += new global::System.EventHandler(this.mnu_DemMau_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_NhayDenToaDo_RutGon.Name = "mnu_NhayDenToaDo_RutGon";
			this.mnu_NhayDenToaDo_RutGon.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_NhayDenToaDo_RutGon.Text = "Nhảy đến tọa độ (Tọa độ rút gọn)";
			this.mnu_NhayDenToaDo_RutGon.Click += new global::System.EventHandler(this.mnu_NhayDenToaDo_RutGon_Click);
			this.mnu_NhayDenToaDo_DayDu.Name = "mnu_NhayDenToaDo_DayDu";
			this.mnu_NhayDenToaDo_DayDu.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_NhayDenToaDo_DayDu.Text = "Nhảy đến tọa độ (Tọa độ đầy đủ)";
			this.mnu_NhayDenToaDo_DayDu.Click += new global::System.EventHandler(this.mnu_NhayDenToaDo_DayDu_Click);
			this.mnu_XacDinhToaDo.Name = "mnu_XacDinhToaDo";
			this.mnu_XacDinhToaDo.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_XacDinhToaDo.Text = "Xác định tọa độ";
			this.mnu_XacDinhToaDo.Click += new global::System.EventHandler(this.mnu_XacDinhToaDo_Click);
			this.toolStripSeparator17.Name = "toolStripSeparator17";
			this.toolStripSeparator17.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_NamAnh.Name = "mnu_NamAnh";
			this.mnu_NamAnh.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_NamAnh.Text = "Nắn ảnh";
			this.mnu_NamAnh.Click += new global::System.EventHandler(this.mnu_NamAnh_Click);
			this.toolStripSeparator18.Name = "toolStripSeparator18";
			this.toolStripSeparator18.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_DatKhoGiay.Name = "mnu_DatKhoGiay";
			this.mnu_DatKhoGiay.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_DatKhoGiay.Text = "Đặt khổ giấy";
			this.mnu_DatKhoGiay.Click += new global::System.EventHandler(this.mnu_DatKhoGiay_Click);
			this.toolStripSeparator19.Name = "toolStripSeparator19";
			this.toolStripSeparator19.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_ChuyenSang3D.Name = "mnu_ChuyenSang3D";
			this.mnu_ChuyenSang3D.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_ChuyenSang3D.Text = "Chuyển sang 3D";
			this.mnu_ChuyenSang3D.Click += new global::System.EventHandler(this.mnu_ChuyenSang3D_Click);
			this.toolStripSeparator21.Name = "toolStripSeparator21";
			this.toolStripSeparator21.Size = new global::System.Drawing.Size(281, 6);
			this.mnu_ChuyenFont.Name = "mnu_ChuyenFont";
			this.mnu_ChuyenFont.Size = new global::System.Drawing.Size(284, 24);
			this.mnu_ChuyenFont.Text = "Chuyển Font";
			this.mnu_ChuyenFont.Click += new global::System.EventHandler(this.mnu_ChuyenFont_Click);
			this.mnu_HanhDongTacChien.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_KHTD,
				this.hànhĐộngTácChiếnToolStripMenuItem,
				this.toolStripSeparator7,
				this.mnu_SoChiHuy,
				this.toolStripSeparator6,
				this.mnu_TangThietGiap,
				this.mnu_PhaoBinh,
				this.mnu_PhongKhong,
				this.mnu_KhongQuan,
				this.mnu_TrinhSat_QuanBao,
				this.mnu_DacCong,
				this.mnu_HaiQuan,
				this.toolStripSeparator8,
				this.mnu_ThongTin,
				this.mnu_TacChienDienTu,
				this.mnu_CongBinh,
				this.mnu_HoaHoc,
				this.mnu_QuanSuDiaPhuong,
				this.mnu_DuBiDongVien,
				this.mnu_BoDoiBienPhong,
				this.mnu_BaoLoanLatDo,
				this.hậuCầnKỹThuậtQuânYToolStripMenuItem,
				this.mnu_CuuHoCuuNan,
				this.mnu_TruongBanThaoTruongHuanLuyen
			});
			this.mnu_HanhDongTacChien.Name = "mnu_HanhDongTacChien";
			this.mnu_HanhDongTacChien.Size = new global::System.Drawing.Size(120, 23);
			this.mnu_HanhDongTacChien.Text = "Ký hiệu quân sự";
			this.mnu_KHTD.Name = "mnu_KHTD";
			this.mnu_KHTD.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_KHTD.Text = "Ký hiệu thường dùng";
			this.mnu_KHTD.Click += new global::System.EventHandler(this.mnu_KHTD_Click);
			this.hànhĐộngTácChiếnToolStripMenuItem.Name = "hànhĐộngTácChiếnToolStripMenuItem";
			this.hànhĐộngTácChiếnToolStripMenuItem.Size = new global::System.Drawing.Size(293, 24);
			this.hànhĐộngTácChiếnToolStripMenuItem.Text = "Hành động tác chiến";
			this.hànhĐộngTácChiếnToolStripMenuItem.Click += new global::System.EventHandler(this.hànhĐộngTácChiếnToolStripMenuItem_Click);
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			this.toolStripSeparator7.Size = new global::System.Drawing.Size(290, 6);
			this.mnu_SoChiHuy.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_SoChiHuyTa,
				this.mnu_SoChiHuyDich,
				this.mnu_SoChiHuyBinhChung,
				this.mnu_SoChiHuyPhiaTruoc,
				this.mnu_SoChiHuyPhiaSau
			});
			this.mnu_SoChiHuy.Name = "mnu_SoChiHuy";
			this.mnu_SoChiHuy.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_SoChiHuy.Text = "Sở chỉ huy";
			this.mnu_SoChiHuyTa.Name = "mnu_SoChiHuyTa";
			this.mnu_SoChiHuyTa.Size = new global::System.Drawing.Size(381, 24);
			this.mnu_SoChiHuyTa.Text = "Sở chỉ huy, vị trí chỉ huy của ta";
			this.mnu_SoChiHuyTa.Click += new global::System.EventHandler(this.mnu_SoChiHuyTa_Click);
			this.mnu_SoChiHuyDich.Name = "mnu_SoChiHuyDich";
			this.mnu_SoChiHuyDich.Size = new global::System.Drawing.Size(381, 24);
			this.mnu_SoChiHuyDich.Text = "Sở chỉ huy, vị trí chỉ huy của địch";
			this.mnu_SoChiHuyDich.Click += new global::System.EventHandler(this.mnu_SoChiHuyDich_Click);
			this.mnu_SoChiHuyBinhChung.Name = "mnu_SoChiHuyBinhChung";
			this.mnu_SoChiHuyBinhChung.Size = new global::System.Drawing.Size(381, 24);
			this.mnu_SoChiHuyBinhChung.Text = "Sở chỉ huy, vị trí chỉ huy của các binh chủng, ngành";
			this.mnu_SoChiHuyBinhChung.Click += new global::System.EventHandler(this.mnu_SoChiHuyBinhChung_Click);
			this.mnu_SoChiHuyPhiaTruoc.Name = "mnu_SoChiHuyPhiaTruoc";
			this.mnu_SoChiHuyPhiaTruoc.Size = new global::System.Drawing.Size(381, 24);
			this.mnu_SoChiHuyPhiaTruoc.Text = "Sở chỉ huy, vị trí chỉ huy phia trước";
			this.mnu_SoChiHuyPhiaTruoc.Click += new global::System.EventHandler(this.mnu_SoChiHuyPhiaTruoc_Click);
			this.mnu_SoChiHuyPhiaSau.Name = "mnu_SoChiHuyPhiaSau";
			this.mnu_SoChiHuyPhiaSau.Size = new global::System.Drawing.Size(381, 24);
			this.mnu_SoChiHuyPhiaSau.Text = "Sở chỉ huy, vị trí chỉ huy phía sau";
			this.mnu_SoChiHuyPhiaSau.Click += new global::System.EventHandler(this.mnu_SoChiHuyPhiaSau_Click);
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			this.toolStripSeparator6.Size = new global::System.Drawing.Size(290, 6);
			this.mnu_TangThietGiap.Name = "mnu_TangThietGiap";
			this.mnu_TangThietGiap.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_TangThietGiap.Text = "Tăng thiết giáp";
			this.mnu_TangThietGiap.Click += new global::System.EventHandler(this.mnu_TangThietGiap_Click);
			this.mnu_PhaoBinh.Name = "mnu_PhaoBinh";
			this.mnu_PhaoBinh.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_PhaoBinh.Text = "Pháo binh";
			this.mnu_PhaoBinh.Click += new global::System.EventHandler(this.mnu_PhaoBinh_Click);
			this.mnu_PhongKhong.Name = "mnu_PhongKhong";
			this.mnu_PhongKhong.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_PhongKhong.Text = "Phòng không";
			this.mnu_PhongKhong.Click += new global::System.EventHandler(this.mnu_PhongKhong_Click);
			this.mnu_KhongQuan.Name = "mnu_KhongQuan";
			this.mnu_KhongQuan.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_KhongQuan.Text = "Không quân";
			this.mnu_KhongQuan.Click += new global::System.EventHandler(this.mnu_KhongQuan_Click);
			this.mnu_TrinhSat_QuanBao.Name = "mnu_TrinhSat_QuanBao";
			this.mnu_TrinhSat_QuanBao.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_TrinhSat_QuanBao.Text = "Trinh sát, quân báo";
			this.mnu_TrinhSat_QuanBao.Click += new global::System.EventHandler(this.mnu_TrinhSat_QuanBao_Click);
			this.mnu_DacCong.Name = "mnu_DacCong";
			this.mnu_DacCong.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_DacCong.Text = "Đặc công";
			this.mnu_DacCong.Click += new global::System.EventHandler(this.mnu_DacCong_Click);
			this.mnu_HaiQuan.Name = "mnu_HaiQuan";
			this.mnu_HaiQuan.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_HaiQuan.Text = "Hải quân";
			this.mnu_HaiQuan.Click += new global::System.EventHandler(this.mnu_HaiQuan_Click);
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			this.toolStripSeparator8.Size = new global::System.Drawing.Size(290, 6);
			this.mnu_ThongTin.Name = "mnu_ThongTin";
			this.mnu_ThongTin.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_ThongTin.Text = "Thông tin";
			this.mnu_ThongTin.Click += new global::System.EventHandler(this.mnu_ThongTin_Click);
			this.mnu_TacChienDienTu.Name = "mnu_TacChienDienTu";
			this.mnu_TacChienDienTu.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_TacChienDienTu.Text = "Tác chiến điện tử";
			this.mnu_TacChienDienTu.Click += new global::System.EventHandler(this.mnu_TacChienDienTu_Click);
			this.mnu_CongBinh.Name = "mnu_CongBinh";
			this.mnu_CongBinh.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_CongBinh.Text = "Công binh";
			this.mnu_CongBinh.Click += new global::System.EventHandler(this.mnu_CongBinh_Click);
			this.mnu_HoaHoc.Name = "mnu_HoaHoc";
			this.mnu_HoaHoc.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_HoaHoc.Text = "Hóa học";
			this.mnu_HoaHoc.Click += new global::System.EventHandler(this.mnu_HoaHoc_Click);
			this.mnu_QuanSuDiaPhuong.Name = "mnu_QuanSuDiaPhuong";
			this.mnu_QuanSuDiaPhuong.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_QuanSuDiaPhuong.Text = "Quân sự địa phương";
			this.mnu_QuanSuDiaPhuong.Click += new global::System.EventHandler(this.mnu_QuanSuDiaPhuong_Click);
			this.mnu_DuBiDongVien.Name = "mnu_DuBiDongVien";
			this.mnu_DuBiDongVien.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_DuBiDongVien.Text = "Dự bị động viên";
			this.mnu_DuBiDongVien.Click += new global::System.EventHandler(this.mnu_DuBiDongVien_Click);
			this.mnu_BoDoiBienPhong.Name = "mnu_BoDoiBienPhong";
			this.mnu_BoDoiBienPhong.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_BoDoiBienPhong.Text = "Bộ đội biên phòng";
			this.mnu_BoDoiBienPhong.Click += new global::System.EventHandler(this.mnu_BoDoiBienPhong_Click);
			this.mnu_BaoLoanLatDo.Name = "mnu_BaoLoanLatDo";
			this.mnu_BaoLoanLatDo.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_BaoLoanLatDo.Text = "Bạo loạn lật đổ";
			this.mnu_BaoLoanLatDo.Click += new global::System.EventHandler(this.mnu_BaoLoanLatDo_Click);
			this.hậuCầnKỹThuậtQuânYToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_HauCan,
				this.mnu_KyThuat,
				this.mnu_QuanY
			});
			this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Name = "hậuCầnKỹThuậtQuânYToolStripMenuItem";
			this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Size = new global::System.Drawing.Size(293, 24);
			this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Text = "Hậu cần - Kỹ thuật - Quân y";
			this.mnu_HauCan.Name = "mnu_HauCan";
			this.mnu_HauCan.Size = new global::System.Drawing.Size(130, 24);
			this.mnu_HauCan.Text = "Hậu cần";
			this.mnu_HauCan.Click += new global::System.EventHandler(this.mnu_HauCan_Click);
			this.mnu_KyThuat.Name = "mnu_KyThuat";
			this.mnu_KyThuat.Size = new global::System.Drawing.Size(130, 24);
			this.mnu_KyThuat.Text = "Kỹ thuật";
			this.mnu_KyThuat.Click += new global::System.EventHandler(this.mnu_KyThuat_Click);
			this.mnu_QuanY.Name = "mnu_QuanY";
			this.mnu_QuanY.Size = new global::System.Drawing.Size(130, 24);
			this.mnu_QuanY.Text = "Quân Y";
			this.mnu_QuanY.Click += new global::System.EventHandler(this.mnu_QuanY_Click);
			this.mnu_CuuHoCuuNan.Name = "mnu_CuuHoCuuNan";
			this.mnu_CuuHoCuuNan.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_CuuHoCuuNan.Text = "Cứu hộ, cứu nạn";
			this.mnu_CuuHoCuuNan.Click += new global::System.EventHandler(this.mnu_CuuHoCuuNan_Click);
			this.mnu_TruongBanThaoTruongHuanLuyen.Name = "mnu_TruongBanThaoTruongHuanLuyen";
			this.mnu_TruongBanThaoTruongHuanLuyen.Size = new global::System.Drawing.Size(293, 24);
			this.mnu_TruongBanThaoTruongHuanLuyen.Text = "Trường bắn, thao trường huấn luyện";
			this.mnu_TruongBanThaoTruongHuanLuyen.Click += new global::System.EventHandler(this.mnu_TruongBanThaoTruongHuanLuyen_Click);
			this.kiểuĐườngQuânSựToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.hướngTiếnCôngToolStripMenuItem,
				this.hàngRàoToolStripMenuItem,
				this.hàoToolStripMenuItem,
				this.đườngDâyThôngTinToolStripMenuItem,
				this.ranhGiớiToolStripMenuItem,
				this.đườngỐngDẫnXăngDầuToolStripMenuItem,
				this.mộtSốKiểuĐườngKhácToolStripMenuItem,
				this.toolStripSeparator16,
				this.mnu_ShowLineStyleControl
			});
			this.kiểuĐườngQuânSựToolStripMenuItem.Name = "kiểuĐườngQuânSựToolStripMenuItem";
			this.kiểuĐườngQuânSựToolStripMenuItem.Size = new global::System.Drawing.Size(145, 23);
			this.kiểuĐườngQuânSựToolStripMenuItem.Text = "Kiểu đường quân sự";
			this.hướngTiếnCôngToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_HuongTienCongChuYeu,
				this.mnu_HuongTienCongChuYeu_ChienThuat,
				this.mnu_HuongTienCongThuYeu_NetDut,
				this.mnu_HuongTienCongThuYeu_NetManh
			});
			this.hướngTiếnCôngToolStripMenuItem.Name = "hướngTiếnCôngToolStripMenuItem";
			this.hướngTiếnCôngToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.hướngTiếnCôngToolStripMenuItem.Text = "Hướng tiến công";
			this.mnu_HuongTienCongChuYeu.Name = "mnu_HuongTienCongChuYeu";
			this.mnu_HuongTienCongChuYeu.Size = new global::System.Drawing.Size(336, 24);
			this.mnu_HuongTienCongChuYeu.Text = "Hướng tiến công chủ yếu";
			this.mnu_HuongTienCongChuYeu.Click += new global::System.EventHandler(this.mnu_HuongTienCongChuYeu_Click);
			this.mnu_HuongTienCongChuYeu_ChienThuat.Name = "mnu_HuongTienCongChuYeu_ChienThuat";
			this.mnu_HuongTienCongChuYeu_ChienThuat.Size = new global::System.Drawing.Size(336, 24);
			this.mnu_HuongTienCongChuYeu_ChienThuat.Text = "Hướng tiến công chủ yếu (Cấp chiến thuật)";
			this.mnu_HuongTienCongChuYeu_ChienThuat.Click += new global::System.EventHandler(this.mnu_HuongTienCongChuYeu_ChienThuat_Click);
			this.mnu_HuongTienCongThuYeu_NetDut.Name = "mnu_HuongTienCongThuYeu_NetDut";
			this.mnu_HuongTienCongThuYeu_NetDut.Size = new global::System.Drawing.Size(336, 24);
			this.mnu_HuongTienCongThuYeu_NetDut.Text = "Hướng tiến công thứ yếu (Nét đứt)";
			this.mnu_HuongTienCongThuYeu_NetDut.Click += new global::System.EventHandler(this.mnu_HuongTienCongThuYeu_NetDut_Click);
			this.mnu_HuongTienCongThuYeu_NetManh.Name = "mnu_HuongTienCongThuYeu_NetManh";
			this.mnu_HuongTienCongThuYeu_NetManh.Size = new global::System.Drawing.Size(336, 24);
			this.mnu_HuongTienCongThuYeu_NetManh.Text = "Hướng tiến công thứ yếu (Nét mảnh)";
			this.mnu_HuongTienCongThuYeu_NetManh.Click += new global::System.EventHandler(this.mnu_HuongTienCongThuYeu_NetManh_Click);
			this.hàngRàoToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_HangRaoDayThepGaiBungNhung,
				this.mnu_HangRaoVuongChan,
				this.mnu_HangRaoThepGai,
				this.mnu_HangRaoKemGai,
				this.mnu_HangRaoCayDo1,
				this.mnu_HangRaoCayDo2,
				this.mnu_HangRaoCayDoCoMin1,
				this.mnu_HangRaoCayDoCoMin2
			});
			this.hàngRàoToolStripMenuItem.Name = "hàngRàoToolStripMenuItem";
			this.hàngRàoToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.hàngRàoToolStripMenuItem.Text = "Hàng rào";
			this.mnu_HangRaoDayThepGaiBungNhung.Name = "mnu_HangRaoDayThepGaiBungNhung";
			this.mnu_HangRaoDayThepGaiBungNhung.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoDayThepGaiBungNhung.Text = "Hàng rào dây thép gai bùng nhùng";
			this.mnu_HangRaoDayThepGaiBungNhung.Click += new global::System.EventHandler(this.mnu_HangRaoDayThepGaiBungNhung_Click);
			this.mnu_HangRaoVuongChan.Name = "mnu_HangRaoVuongChan";
			this.mnu_HangRaoVuongChan.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoVuongChan.Text = "Hàng rao vướng chân";
			this.mnu_HangRaoVuongChan.Click += new global::System.EventHandler(this.mnu_HangRaoVuongChan_Click);
			this.mnu_HangRaoThepGai.Name = "mnu_HangRaoThepGai";
			this.mnu_HangRaoThepGai.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoThepGai.Text = "Hàng rào thép gai";
			this.mnu_HangRaoThepGai.Click += new global::System.EventHandler(this.mnu_HangRaoThepGai_Click);
			this.mnu_HangRaoKemGai.Name = "mnu_HangRaoKemGai";
			this.mnu_HangRaoKemGai.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoKemGai.Text = "Hàng rào kẽm gai";
			this.mnu_HangRaoKemGai.Click += new global::System.EventHandler(this.mnu_HangRaoKemGai_Click);
			this.mnu_HangRaoCayDo1.Name = "mnu_HangRaoCayDo1";
			this.mnu_HangRaoCayDo1.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoCayDo1.Text = "Hàng rào cây đổ 1";
			this.mnu_HangRaoCayDo1.Click += new global::System.EventHandler(this.mnu_HangRaoCayDo1_Click);
			this.mnu_HangRaoCayDo2.Name = "mnu_HangRaoCayDo2";
			this.mnu_HangRaoCayDo2.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoCayDo2.Text = "Hàng rào cây đổ 2";
			this.mnu_HangRaoCayDo2.Click += new global::System.EventHandler(this.mnu_HangRaoCayDo2_Click);
			this.mnu_HangRaoCayDoCoMin1.Name = "mnu_HangRaoCayDoCoMin1";
			this.mnu_HangRaoCayDoCoMin1.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoCayDoCoMin1.Text = "Hàng rào cây đổ có mìn 1";
			this.mnu_HangRaoCayDoCoMin1.Click += new global::System.EventHandler(this.mnu_HangRaoCayDoCoMin1_Click);
			this.mnu_HangRaoCayDoCoMin2.Name = "mnu_HangRaoCayDoCoMin2";
			this.mnu_HangRaoCayDoCoMin2.Size = new global::System.Drawing.Size(283, 24);
			this.mnu_HangRaoCayDoCoMin2.Text = "Hàng rào cây đổ có mìn 2";
			this.mnu_HangRaoCayDoCoMin2.Click += new global::System.EventHandler(this.mnu_HangRaoCayDoCoMin2_Click);
			this.hàoToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_HaoChongTang,
				this.mnu_HaoChongBoBinh
			});
			this.hàoToolStripMenuItem.Name = "hàoToolStripMenuItem";
			this.hàoToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.hàoToolStripMenuItem.Text = "Hào";
			this.mnu_HaoChongTang.Name = "mnu_HaoChongTang";
			this.mnu_HaoChongTang.Size = new global::System.Drawing.Size(193, 24);
			this.mnu_HaoChongTang.Text = "Hào chống tăng";
			this.mnu_HaoChongTang.Click += new global::System.EventHandler(this.mnu_HaoChongTang_Click);
			this.mnu_HaoChongBoBinh.Name = "mnu_HaoChongBoBinh";
			this.mnu_HaoChongBoBinh.Size = new global::System.Drawing.Size(193, 24);
			this.mnu_HaoChongBoBinh.Text = "Hào chống bộ binh";
			this.mnu_HaoChongBoBinh.Click += new global::System.EventHandler(this.mnu_HaoChongBoBinh_Click);
			this.đườngDâyThôngTinToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_DayHuuTuyenDien,
				this.mnu_CapDaChien,
				this.mnu_RaDaPhatHienKhongLienTuc
			});
			this.đườngDâyThôngTinToolStripMenuItem.Name = "đườngDâyThôngTinToolStripMenuItem";
			this.đườngDâyThôngTinToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.đườngDâyThôngTinToolStripMenuItem.Text = "Đường dây thông tin";
			this.mnu_DayHuuTuyenDien.Name = "mnu_DayHuuTuyenDien";
			this.mnu_DayHuuTuyenDien.Size = new global::System.Drawing.Size(259, 24);
			this.mnu_DayHuuTuyenDien.Text = "Dây hữu tuyến điện";
			this.mnu_DayHuuTuyenDien.Click += new global::System.EventHandler(this.mnu_DayHuuTuyenDien_Click);
			this.mnu_CapDaChien.Name = "mnu_CapDaChien";
			this.mnu_CapDaChien.Size = new global::System.Drawing.Size(259, 24);
			this.mnu_CapDaChien.Text = "Cáp dã chiến";
			this.mnu_CapDaChien.Click += new global::System.EventHandler(this.mnu_CapDaChien_Click);
			this.mnu_RaDaPhatHienKhongLienTuc.Name = "mnu_RaDaPhatHienKhongLienTuc";
			this.mnu_RaDaPhatHienKhongLienTuc.Size = new global::System.Drawing.Size(259, 24);
			this.mnu_RaDaPhatHienKhongLienTuc.Text = "Ra đa phát hiện không liên tục";
			this.mnu_RaDaPhatHienKhongLienTuc.Click += new global::System.EventHandler(this.mnu_RaDaPhatHienKhongLienTuc_Click);
			this.ranhGiớiToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_RanhGioiQuocGia,
				this.mnu_RanhGioiTinh,
				this.mnu_RanhGioiHuyen,
				this.mnu_RanhGioiXa,
				this.toolStripSeparator9,
				this.mnu_RanhGioi1,
				this.mnu_RanhGioi2,
				this.toolStripSeparator10,
				this.mnu_GioiHanKhuVucHiepDong
			});
			this.ranhGiớiToolStripMenuItem.Name = "ranhGiớiToolStripMenuItem";
			this.ranhGiớiToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.ranhGiớiToolStripMenuItem.Text = "Ranh giới";
			this.mnu_RanhGioiQuocGia.Name = "mnu_RanhGioiQuocGia";
			this.mnu_RanhGioiQuocGia.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioiQuocGia.Text = "Ranh giới quốc gia";
			this.mnu_RanhGioiQuocGia.Click += new global::System.EventHandler(this.mnu_RanhGioiQuocGia_Click);
			this.mnu_RanhGioiTinh.Name = "mnu_RanhGioiTinh";
			this.mnu_RanhGioiTinh.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioiTinh.Text = "Ranh giới tỉnh";
			this.mnu_RanhGioiTinh.Click += new global::System.EventHandler(this.mnu_RanhGioiTinh_Click);
			this.mnu_RanhGioiHuyen.Name = "mnu_RanhGioiHuyen";
			this.mnu_RanhGioiHuyen.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioiHuyen.Text = "Ranh giới huyện";
			this.mnu_RanhGioiHuyen.Click += new global::System.EventHandler(this.mnu_RanhGioiHuyen_Click);
			this.mnu_RanhGioiXa.Name = "mnu_RanhGioiXa";
			this.mnu_RanhGioiXa.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioiXa.Text = "Ranh giới xã";
			this.mnu_RanhGioiXa.Click += new global::System.EventHandler(this.mnu_RanhGioiXa_Click);
			this.toolStripSeparator9.Name = "toolStripSeparator9";
			this.toolStripSeparator9.Size = new global::System.Drawing.Size(301, 6);
			this.mnu_RanhGioi1.Name = "mnu_RanhGioi1";
			this.mnu_RanhGioi1.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioi1.Text = "Ranh giới ( |----------| o |----------| )";
			this.mnu_RanhGioi1.Click += new global::System.EventHandler(this.mnu_RanhGioi1_Click);
			this.mnu_RanhGioi2.Name = "mnu_RanhGioi2";
			this.mnu_RanhGioi2.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_RanhGioi2.Text = "Ranh giới ( |----------| - |----------| )";
			this.mnu_RanhGioi2.Click += new global::System.EventHandler(this.mnu_RanhGioi2_Click);
			this.toolStripSeparator10.Name = "toolStripSeparator10";
			this.toolStripSeparator10.Size = new global::System.Drawing.Size(301, 6);
			this.mnu_GioiHanKhuVucHiepDong.Name = "mnu_GioiHanKhuVucHiepDong";
			this.mnu_GioiHanKhuVucHiepDong.Size = new global::System.Drawing.Size(304, 24);
			this.mnu_GioiHanKhuVucHiepDong.Text = "Giới hạn khu vực hiệp đồng";
			this.mnu_GioiHanKhuVucHiepDong.Click += new global::System.EventHandler(this.mnu_GioiHanKhuVucHiepDong_Click);
			this.đườngỐngDẫnXăngDầuToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_DuongOngDanXangDau_CoDinh,
				this.mnu_DuongOngDanXangDau_DaChien
			});
			this.đườngỐngDẫnXăngDầuToolStripMenuItem.Name = "đườngỐngDẫnXăngDầuToolStripMenuItem";
			this.đườngỐngDẫnXăngDầuToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.đườngỐngDẫnXăngDầuToolStripMenuItem.Text = "Đường ống dẫn xăng dầu";
			this.mnu_DuongOngDanXangDau_CoDinh.Name = "mnu_DuongOngDanXangDau_CoDinh";
			this.mnu_DuongOngDanXangDau_CoDinh.Size = new global::System.Drawing.Size(131, 24);
			this.mnu_DuongOngDanXangDau_CoDinh.Text = "Cố định";
			this.mnu_DuongOngDanXangDau_CoDinh.Click += new global::System.EventHandler(this.mnu_DuongOngDanXangDau_CoDinh_Click);
			this.mnu_DuongOngDanXangDau_DaChien.Name = "mnu_DuongOngDanXangDau_DaChien";
			this.mnu_DuongOngDanXangDau_DaChien.Size = new global::System.Drawing.Size(131, 24);
			this.mnu_DuongOngDanXangDau_DaChien.Text = "Dã chiến";
			this.mnu_DuongOngDanXangDau_DaChien.Click += new global::System.EventHandler(this.mnu_DuongOngDanXangDau_DaChien_Click);
			this.mộtSốKiểuĐườngKhácToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_DoiHinhHanhQuan,
				this.mnu_CanCuChienDau,
				this.mnu_CuaMo
			});
			this.mộtSốKiểuĐườngKhácToolStripMenuItem.Name = "mộtSốKiểuĐườngKhácToolStripMenuItem";
			this.mộtSốKiểuĐườngKhácToolStripMenuItem.Size = new global::System.Drawing.Size(346, 24);
			this.mộtSốKiểuĐườngKhácToolStripMenuItem.Text = "Một số kiểu đường khác";
			this.mnu_DoiHinhHanhQuan.Name = "mnu_DoiHinhHanhQuan";
			this.mnu_DoiHinhHanhQuan.Size = new global::System.Drawing.Size(193, 24);
			this.mnu_DoiHinhHanhQuan.Text = "Đội hình hành quân";
			this.mnu_DoiHinhHanhQuan.Click += new global::System.EventHandler(this.mnu_DoiHinhHanhQuan_Click);
			this.mnu_CanCuChienDau.Name = "mnu_CanCuChienDau";
			this.mnu_CanCuChienDau.Size = new global::System.Drawing.Size(193, 24);
			this.mnu_CanCuChienDau.Text = "Căn cứ chiến đấu";
			this.mnu_CanCuChienDau.Click += new global::System.EventHandler(this.mnu_CanCuChienDau_Click);
			this.mnu_CuaMo.Name = "mnu_CuaMo";
			this.mnu_CuaMo.Size = new global::System.Drawing.Size(193, 24);
			this.mnu_CuaMo.Text = "Cửa mở";
			this.mnu_CuaMo.Click += new global::System.EventHandler(this.mnu_CuaMo_Click);
			this.toolStripSeparator16.Name = "toolStripSeparator16";
			this.toolStripSeparator16.Size = new global::System.Drawing.Size(343, 6);
			this.mnu_ShowLineStyleControl.Name = "mnu_ShowLineStyleControl";
			this.mnu_ShowLineStyleControl.Size = new global::System.Drawing.Size(346, 24);
			this.mnu_ShowLineStyleControl.Text = "Hiển thị bảng điều khiển kiểu đường quân sự";
			this.mnu_ShowLineStyleControl.Click += new global::System.EventHandler(this.mnu_ShowLineStyleControl_Click);
			this.mnu_ChuyenBanVeSang3D.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_DatDiemChuan,
				this.toolStripSeparator20,
				this.mnu_ChuyenSangSKL,
				this.chuyểnSangGoogleEarthToolStripMenuItem,
				this.toolStripSeparator22,
				this.mnu_CaiDatCheDoChuyenSang3D
			});
			this.mnu_ChuyenBanVeSang3D.Name = "mnu_ChuyenBanVeSang3D";
			this.mnu_ChuyenBanVeSang3D.Size = new global::System.Drawing.Size(165, 23);
			this.mnu_ChuyenBanVeSang3D.Text = "Chuyển bản vẽ sang 3D";
			this.mnu_DatDiemChuan.Name = "mnu_DatDiemChuan";
			this.mnu_DatDiemChuan.Size = new global::System.Drawing.Size(267, 24);
			this.mnu_DatDiemChuan.Text = "Đặt các điểm chuẩn";
			this.mnu_DatDiemChuan.Click += new global::System.EventHandler(this.mnu_DatDiemChuan_Click);
			this.toolStripSeparator20.Name = "toolStripSeparator20";
			this.toolStripSeparator20.Size = new global::System.Drawing.Size(264, 6);
			this.mnu_ChuyenSangSKL.Name = "mnu_ChuyenSangSKL";
			this.mnu_ChuyenSangSKL.Size = new global::System.Drawing.Size(267, 24);
			this.mnu_ChuyenSangSKL.Text = "Chuyển sang SkyLine";
			this.mnu_ChuyenSangSKL.Click += new global::System.EventHandler(this.mnu_ChuyenSangSKL_Click);
			this.chuyểnSangGoogleEarthToolStripMenuItem.Name = "chuyểnSangGoogleEarthToolStripMenuItem";
			this.chuyểnSangGoogleEarthToolStripMenuItem.Size = new global::System.Drawing.Size(267, 24);
			this.chuyểnSangGoogleEarthToolStripMenuItem.Text = "Chuyển sang GoogleEarth";
			this.chuyểnSangGoogleEarthToolStripMenuItem.Visible = false;
			this.toolStripSeparator22.Name = "toolStripSeparator22";
			this.toolStripSeparator22.Size = new global::System.Drawing.Size(264, 6);
			this.mnu_CaiDatCheDoChuyenSang3D.Name = "mnu_CaiDatCheDoChuyenSang3D";
			this.mnu_CaiDatCheDoChuyenSang3D.Size = new global::System.Drawing.Size(267, 24);
			this.mnu_CaiDatCheDoChuyenSang3D.Text = "Cài đặt chế độ chuyển sang 3D";
			this.trợGiúpToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnu_About,
				this.mnu_HDSD,
				this.testImageToolStripMenuItem
			});
			this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
			this.trợGiúpToolStripMenuItem.Size = new global::System.Drawing.Size(71, 23);
			this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
			this.mnu_About.Name = "mnu_About";
			this.mnu_About.Size = new global::System.Drawing.Size(200, 24);
			this.mnu_About.Text = "Về chương trình này";
			this.mnu_About.Click += new global::System.EventHandler(this.mnu_About_Click);
			this.mnu_HDSD.Name = "mnu_HDSD";
			this.mnu_HDSD.Size = new global::System.Drawing.Size(200, 24);
			this.mnu_HDSD.Text = "Hướng dẫn sử dụng";
			this.testImageToolStripMenuItem.Name = "testImageToolStripMenuItem";
			this.testImageToolStripMenuItem.Size = new global::System.Drawing.Size(200, 24);
			this.testImageToolStripMenuItem.Text = "Test Image";
			this.testImageToolStripMenuItem.Click += new global::System.EventHandler(this.testImageToolStripMenuItem_Click);
			this.MainToolBar.AllowClickThrough = true;
			this.MainToolBar.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.MainToolBar.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.t_ShowControl,
				this.t_DichTa,
				this.t_GiaiDoan,
				this.toolStripSeparator11,
				this.toolStripButton_LoaiBoDiemThua,
				this.t_TaoVung,
				this.t_DemMau,
				this.toolStripSeparator12,
				this.t_SelectObject,
				this.toolStripSeparator14,
				this.t_BlackColor,
				this.toolStripSeparator13,
				this.t_DeletePartical,
				this.t_DropCell,
				this.t_Rotation,
				this.t_Mirror,
				this.t_CopyElement,
				this.t_MoveElement,
				this.t_ScaleElement,
				this.toolStripSeparator15,
				this.t_DoiMauDoiTuong,
				this.toolStripButton1,
				this.toolStripSplitButton1
			});
			this.MainToolBar.Location = new global::System.Drawing.Point(0, 27);
			this.MainToolBar.Name = "MainToolBar";
			this.MainToolBar.Padding = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.MainToolBar.Size = new global::System.Drawing.Size(1250, 41);
			this.MainToolBar.TabIndex = 2;
			this.MainToolBar.Text = "toolBoxToolStrip1";
			this.t_ShowControl.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_ShowControl.Image = (Image)resources.GetObject("t_ShowControl.Image");
			this.t_ShowControl.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_ShowControl.Name = "t_ShowControl";
			this.t_ShowControl.Size = new global::System.Drawing.Size(23, 38);
			this.t_ShowControl.Text = "Ẩn/Hiện bảng ký hiệu quân sự";
			this.t_ShowControl.Click += new global::System.EventHandler(this.t_ShowControl_Click);
			this.t_DichTa.Items.AddRange(new object[]
			{
				"Ta",
				"Địch",
				"Binh chủng",
				"Không chọn"
			});
			this.t_DichTa.Name = "t_DichTa";
			this.t_DichTa.Size = new global::System.Drawing.Size(75, 41);
			this.t_DichTa.ToolTipText = "Chọn tác nghiệp các ký hiệu quân sự của ta hoặc của địch";
			this.t_DichTa.Click += new global::System.EventHandler(this.t_DichTa_Click);
			this.t_GiaiDoan.AutoCompleteCustomSource.AddRange(new string[]
			{
				"Giai đoạn 1",
				"Giai đoạn 2",
				"Giai đoạn 3",
				"Giai đoạn 4",
				"Giai đoạn 5",
				"Giai đoạn 6",
				"Giai đoạn 7"
			});
			this.t_GiaiDoan.Items.AddRange(new object[]
			{
				"Giai đoạn 1",
				"Giai đoạn 2",
				"Giai đoạn 3",
				"Giai đoạn 4",
				"Giai đoạn 5",
				"Giai đoạn 6",
				"Giai đoạn 7",
				"Không chọn"
			});
			this.t_GiaiDoan.Name = "t_GiaiDoan";
			this.t_GiaiDoan.Size = new global::System.Drawing.Size(100, 41);
			this.t_GiaiDoan.ToolTipText = "Chọn giai đoạn tác nghiệp";
			this.t_GiaiDoan.Click += new global::System.EventHandler(this.t_GiaiDoan_Click);
			this.toolStripSeparator11.Name = "toolStripSeparator11";
			this.toolStripSeparator11.Size = new global::System.Drawing.Size(6, 41);
			this.toolStripButton_LoaiBoDiemThua.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.toolStripButton_LoaiBoDiemThua.Image = (Image)resources.GetObject("toolStripButton_LoaiBoDiemThua.Image");
			this.toolStripButton_LoaiBoDiemThua.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton_LoaiBoDiemThua.Name = "toolStripButton_LoaiBoDiemThua";
			this.toolStripButton_LoaiBoDiemThua.Size = new global::System.Drawing.Size(23, 38);
			this.toolStripButton_LoaiBoDiemThua.Text = "Loại bỏ các điểm thừa";
			this.toolStripButton_LoaiBoDiemThua.Click += new global::System.EventHandler(this.toolStripButton_LoaiBoDiemThua_Click);
			this.t_TaoVung.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_TaoVung.Image = (Image)resources.GetObject("t_TaoVung.Image");
			this.t_TaoVung.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_TaoVung.Name = "t_TaoVung";
			this.t_TaoVung.Size = new global::System.Drawing.Size(23, 38);
			this.t_TaoVung.Text = "Tạo vùng cho đối tượng";
			this.t_TaoVung.Click += new global::System.EventHandler(this.t_TaoVung_Click);
			this.t_DemMau.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			
			this.t_DemMau.Image = (Image)resources.GetObject("t_DemMau.Image");

			this.t_DemMau.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_DemMau.Name = "t_DemMau";
			this.t_DemMau.Size = new global::System.Drawing.Size(23, 38);
			this.t_DemMau.Text = "Đệm màu cho đối tượng";
			this.t_DemMau.Click += new global::System.EventHandler(this.t_DemMau_Click);
			this.toolStripSeparator12.Name = "toolStripSeparator12";
			this.toolStripSeparator12.Size = new global::System.Drawing.Size(6, 41);
			this.t_SelectObject.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_SelectObject.Image = (Image)resources.GetObject("t_SelectObject.Image");
			this.t_SelectObject.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_SelectObject.Name = "t_SelectObject";
			this.t_SelectObject.Size = new global::System.Drawing.Size(23, 38);
			this.t_SelectObject.Text = "Chọn đối tượng";
			this.t_SelectObject.Click += new global::System.EventHandler(this.t_SelectObject_Click);
			this.toolStripSeparator14.Name = "toolStripSeparator14";
			this.toolStripSeparator14.Size = new global::System.Drawing.Size(6, 41);
			this.t_BlackColor.BackColor = global::System.Drawing.Color.Red;
			this.t_BlackColor.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_BlackColor.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_BlackColor.Name = "t_BlackColor";
			this.t_BlackColor.Size = new global::System.Drawing.Size(23, 38);
			this.t_BlackColor.Text = "Chọn màu";
			this.t_BlackColor.Click += new global::System.EventHandler(this.t_BlackColor_Click);
			this.toolStripSeparator13.Name = "toolStripSeparator13";
			this.toolStripSeparator13.Size = new global::System.Drawing.Size(6, 41);
			this.t_DeletePartical.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.t_DeletePartical.Image = (Image)resources.GetObject("t_DeletePartical.Image");
			this.t_DeletePartical.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_DeletePartical.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_DeletePartical.Name = "t_DeletePartical";
			this.t_DeletePartical.Size = new global::System.Drawing.Size(36, 38);
			this.t_DeletePartical.Text = "Xóa một phần đối tượng";
			this.t_DeletePartical.Click += new global::System.EventHandler(this.t_DeletePartical_Click);
			this.t_DropCell.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_DropCell.Image = (Image)resources.GetObject("t_DropCell.Image");
			this.t_DropCell.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_DropCell.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_DropCell.Name = "t_DropCell";
			this.t_DropCell.Size = new global::System.Drawing.Size(36, 38);
			this.t_DropCell.Text = "Phá cell";
			this.t_DropCell.Click += new global::System.EventHandler(this.t_DropCell_Click);
			this.t_Rotation.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.t_Rotation.Image = (Image)resources.GetObject("t_Rotation.Image");
			this.t_Rotation.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_Rotation.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_Rotation.Name = "t_Rotation";
			this.t_Rotation.Size = new global::System.Drawing.Size(36, 38);
			this.t_Rotation.Text = "Xoay đối tượng";
			this.t_Rotation.Click += new global::System.EventHandler(this.t_Rotation_Click);
			this.t_Mirror.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_Mirror.Image = (Image)resources.GetObject("t_Mirror.Image");
			this.t_Mirror.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_Mirror.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_Mirror.Name = "t_Mirror";
			this.t_Mirror.Size = new global::System.Drawing.Size(36, 38);
			this.t_Mirror.Text = "Lật đối tượng";
			this.t_Mirror.Click += new global::System.EventHandler(this.t_Mirror_Click);
			this.t_CopyElement.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.t_CopyElement.Image = (Image)resources.GetObject("t_CopyElement.Image");
			this.t_CopyElement.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_CopyElement.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_CopyElement.Name = "t_CopyElement";
			this.t_CopyElement.Size = new global::System.Drawing.Size(36, 38);
			this.t_CopyElement.Text = "Copy đối tượng";
			this.t_CopyElement.Click += new global::System.EventHandler(this.t_CopyElement_Click);
			this.t_MoveElement.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_MoveElement.Image = (Image)resources.GetObject("t_MoveElement.Image");
			this.t_MoveElement.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_MoveElement.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_MoveElement.Name = "t_MoveElement";
			this.t_MoveElement.Size = new global::System.Drawing.Size(36, 38);
			this.t_MoveElement.Text = "Di chuyển đối tượng";
			this.t_MoveElement.Click += new global::System.EventHandler(this.t_MoveElement_Click);
			this.t_ScaleElement.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_ScaleElement.Image = (Image)resources.GetObject("t_ScaleElement.Image");
			this.t_ScaleElement.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_ScaleElement.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_ScaleElement.Name = "t_ScaleElement";
			this.t_ScaleElement.Size = new global::System.Drawing.Size(36, 38);
			this.t_ScaleElement.Text = "Phóng to, thu nhỏ đối tượng";
			this.t_ScaleElement.Click += new global::System.EventHandler(this.t_ScaleElement_Click);
			this.toolStripSeparator15.Name = "toolStripSeparator15";
			this.toolStripSeparator15.Size = new global::System.Drawing.Size(6, 41);
			this.t_DoiMauDoiTuong.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.t_DoiMauDoiTuong.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.t_DoiMauDoiTuong.Image = (Image)resources.GetObject("t_DoiMauDoiTuong.Image");
			this.t_DoiMauDoiTuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.t_DoiMauDoiTuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.t_DoiMauDoiTuong.Name = "t_DoiMauDoiTuong";
			this.t_DoiMauDoiTuong.Size = new global::System.Drawing.Size(38, 38);
			this.t_DoiMauDoiTuong.Text = "Đổi mày cho đối tượng";
			this.t_DoiMauDoiTuong.Click += new global::System.EventHandler(this.t_DoiMauDoiTuong_Click);
			this.toolStripButton1.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		    this.toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(23, 38);
			this.toolStripButton1.Text = "toolStripButton1";
			this.toolStripSplitButton1.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.toolStripSplitButton1.Image = (Image)resources.GetObject("toolStripSplitButton1.Image");
			this.toolStripSplitButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripSplitButton1.Name = "toolStripSplitButton1";
			this.toolStripSplitButton1.Size = new global::System.Drawing.Size(32, 38);
			this.toolStripSplitButton1.Text = "toolStripSplitButton1";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1250, 61);
			base.Controls.Add(this.MainToolBar);
			base.Controls.Add(this.MainMenu);
			base.Icon = (Icon)resources.GetObject("$this.Icon");
			base.MainMenuStrip = this.MainMenu;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmMain";
			this.Text = "Tác nghiệp văn kiện tác chiến, quản lý và điều hành diễn tập ";
			base.Load += new global::System.EventHandler(this.FrmMain_Load);
			this.MainMenu.ResumeLayout(false);
			this.MainMenu.PerformLayout();
			this.MainToolBar.ResumeLayout(false);
			this.MainToolBar.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private global::System.ComponentModel.IContainer components = null;

		private global::Bentley.UI.Controls.WinForms.BentleyMenuStrip MainMenu;

		private global::System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;

		private global::Bentley.UI.Controls.WinForms.ToolBoxToolStrip MainToolBar;

		private global::System.Windows.Forms.ToolStripButton t_ShowControl;

		private global::System.Windows.Forms.ToolStripComboBox t_DichTa;

		private global::System.Windows.Forms.ToolStripComboBox t_GiaiDoan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuanLyMauSac;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuanLyKhuVuTacNghiep;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		private global::System.Windows.Forms.ToolStripMenuItem thanhStartToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HideStart;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowStart;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DanhSachDoiTuong;

		private global::System.Windows.Forms.ToolStripMenuItem côngCụToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_BangTongHopKyHieu;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DatKyHieuBangLenh;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_TaoVung;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DemMau;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_NhayDenToaDo_RutGon;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_NhayDenToaDo_DayDu;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_XacDinhToaDo;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HanhDongTacChien;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_KHTD;

		private global::System.Windows.Forms.ToolStripMenuItem hànhĐộngTácChiếnToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator7;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuy;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuyTa;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuyDich;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuyBinhChung;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuyPhiaTruoc;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_SoChiHuyPhiaSau;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator6;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_TangThietGiap;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_PhaoBinh;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_PhongKhong;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_KhongQuan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_TrinhSat_QuanBao;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DacCong;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HaiQuan;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator8;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ThongTin;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_TacChienDienTu;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CongBinh;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HoaHoc;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuanSuDiaPhuong;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DuBiDongVien;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_BoDoiBienPhong;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_BaoLoanLatDo;

		private global::System.Windows.Forms.ToolStripMenuItem hậuCầnKỹThuậtQuânYToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HauCan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_KyThuat;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_QuanY;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CuuHoCuuNan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_TruongBanThaoTruongHuanLuyen;

		private global::System.Windows.Forms.ToolStripMenuItem kiểuĐườngQuânSựToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem hướngTiếnCôngToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HuongTienCongChuYeu;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HuongTienCongChuYeu_ChienThuat;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HuongTienCongThuYeu_NetDut;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HuongTienCongThuYeu_NetManh;

		private global::System.Windows.Forms.ToolStripMenuItem hàngRàoToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoDayThepGaiBungNhung;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoVuongChan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoThepGai;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoKemGai;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoCayDo1;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoCayDo2;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoCayDoCoMin1;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HangRaoCayDoCoMin2;

		private global::System.Windows.Forms.ToolStripMenuItem hàoToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HaoChongTang;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HaoChongBoBinh;

		private global::System.Windows.Forms.ToolStripMenuItem đườngDâyThôngTinToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DayHuuTuyenDien;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CapDaChien;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RaDaPhatHienKhongLienTuc;

		private global::System.Windows.Forms.ToolStripMenuItem ranhGiớiToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioiQuocGia;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioiTinh;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioiHuyen;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioiXa;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator9;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioi1;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_RanhGioi2;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator10;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_GioiHanKhuVucHiepDong;

		private global::System.Windows.Forms.ToolStripMenuItem đườngỐngDẫnXăngDầuToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DuongOngDanXangDau_CoDinh;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DuongOngDanXangDau_DaChien;

		private global::System.Windows.Forms.ToolStripMenuItem mộtSốKiểuĐườngKhácToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DoiHinhHanhQuan;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CanCuChienDau;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CuaMo;

		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_UpdateColor_ToProgram;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_UpdateColor_ToDataBase;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowTop;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowButtom;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowLeft;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowRight;

		private global::System.Windows.Forms.ToolStripButton t_TaoVung;

		private global::System.Windows.Forms.ToolStripButton t_DemMau;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator11;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator12;

		private global::System.Windows.Forms.ToolStripButton t_SelectObject;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator14;

		private global::System.Windows.Forms.ToolStripButton t_BlackColor;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator13;

		private global::System.Windows.Forms.ToolStripButton t_DeletePartical;

		private global::System.Windows.Forms.ToolStripButton t_DropCell;

		private global::System.Windows.Forms.ToolStripButton t_Rotation;

		private global::System.Windows.Forms.ToolStripButton t_Mirror;

		private global::System.Windows.Forms.ToolStripButton t_CopyElement;

		private global::System.Windows.Forms.ToolStripButton t_MoveElement;

		private global::System.Windows.Forms.ToolStripButton t_ScaleElement;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator15;

		private global::System.Windows.Forms.ToolStripMenuItem trợGiúpToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_About;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_HDSD;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator16;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ShowLineStyleControl;

		private global::System.Windows.Forms.ToolStripMenuItem testImageToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator17;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_NamAnh;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator18;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DatKhoGiay;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator19;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenSang3D;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenBanVeSang3D;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenSangSKL;

		private global::System.Windows.Forms.ToolStripMenuItem chuyểnSangGoogleEarthToolStripMenuItem;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator20;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_DatDiemChuan;

		private global::System.Windows.Forms.ToolStripButton toolStripButton_LoaiBoDiemThua;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator21;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_ChuyenFont;

		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator22;

		private global::System.Windows.Forms.ToolStripMenuItem mnu_CaiDatCheDoChuyenSang3D;

		private global::System.Windows.Forms.ToolStripButton t_DoiMauDoiTuong;

		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		private global::System.Windows.Forms.ToolStripSplitButton toolStripSplitButton1;
	}
}
