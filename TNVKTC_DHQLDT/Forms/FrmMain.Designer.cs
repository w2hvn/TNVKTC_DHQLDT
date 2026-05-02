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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.MainMenu = new Bentley.UI.Controls.WinForms.BentleyMenuStrip();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_QuanLyMauSac = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_QuanLyKhuVuTacNghiep = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.thanhStartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HideStart = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ShowStart = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_DanhSachDoiTuong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ChuyendoiToado = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKhuVựcTácNghiệpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.côngCụToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_BangTongHopKyHieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ShowTop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ShowButtom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ShowLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ShowRight = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_DatKyHieuBangLenh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_TaoVung = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DemMau = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_NhayDenToaDo_RutGon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_NhayDenToaDo_DayDu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_XacDinhToaDo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_NamAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator18 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_DatKhoGiay = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator19 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_ChuyenSang3D = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator21 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_ChuyenFont = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HanhDongTacChien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_KHTD = new System.Windows.Forms.ToolStripMenuItem();
            this.hànhĐộngTácChiếnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_SoChiHuy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_SoChiHuyTa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_SoChiHuyDich = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_SoChiHuyBinhChung = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_SoChiHuyPhiaTruoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_SoChiHuyPhiaSau = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_TangThietGiap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_PhaoBinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_PhongKhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_KhongQuan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_TrinhSat_QuanBao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DacCong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HaiQuan = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_ThongTin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_TacChienDienTu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_CongBinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HoaHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_QuanSuDiaPhuong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DuBiDongVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_BoDoiBienPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_BaoLoanLatDo = new System.Windows.Forms.ToolStripMenuItem();
            this.hậuCầnKỹThuậtQuânYToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HauCan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_KyThuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_QuanY = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_CuuHoCuuNan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_TruongBanThaoTruongHuanLuyen = new System.Windows.Forms.ToolStripMenuItem();
            this.kiểuĐườngQuânSựToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hướngTiếnCôngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HuongTienCongChuYeu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HuongTienCongChuYeu_ChienThuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HuongTienCongThuYeu_NetDut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HuongTienCongThuYeu_NetManh = new System.Windows.Forms.ToolStripMenuItem();
            this.hàngRàoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoDayThepGaiBungNhung = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoVuongChan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoThepGai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoKemGai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoCayDo1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoCayDo2 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoCayDoCoMin1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HangRaoCayDoCoMin2 = new System.Windows.Forms.ToolStripMenuItem();
            this.hàoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HaoChongTang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HaoChongBoBinh = new System.Windows.Forms.ToolStripMenuItem();
            this.đườngDâyThôngTinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DayHuuTuyenDien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_CapDaChien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RaDaPhatHienKhongLienTuc = new System.Windows.Forms.ToolStripMenuItem();
            this.ranhGiớiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RanhGioiQuocGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RanhGioiTinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RanhGioiHuyen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RanhGioiXa = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_RanhGioi1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_RanhGioi2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_GioiHanKhuVucHiepDong = new System.Windows.Forms.ToolStripMenuItem();
            this.đườngỐngDẫnXăngDầuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DuongOngDanXangDau_CoDinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DuongOngDanXangDau_DaChien = new System.Windows.Forms.ToolStripMenuItem();
            this.mộtSốKiểuĐườngKhácToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DoiHinhHanhQuan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_CanCuChienDau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_CuaMo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator16 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_ShowLineStyleControl = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_ChuyenBanVeSang3D = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_DatDiemChuan = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator20 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_ChuyenSangSKL = new System.Windows.Forms.ToolStripMenuItem();
            this.chuyểnSangGoogleEarthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator22 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_CaiDatCheDoChuyenSang3D = new System.Windows.Forms.ToolStripMenuItem();
            this.trợGiúpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_About = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_HDSD = new System.Windows.Forms.ToolStripMenuItem();
            this.testImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_UpdateColor_ToProgram = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_UpdateColor_ToDataBase = new System.Windows.Forms.ToolStripMenuItem();
            this.MainToolBar = new Bentley.UI.Controls.WinForms.ToolBoxToolStrip();
            this.t_ShowControl = new System.Windows.Forms.ToolStripButton();
            this.t_DichTa = new System.Windows.Forms.ToolStripComboBox();
            this.t_GiaiDoan = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_LoaiBoDiemThua = new System.Windows.Forms.ToolStripButton();
            this.t_TaoVung = new System.Windows.Forms.ToolStripButton();
            this.t_DemMau = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this.t_SelectObject = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
            this.t_BlackColor = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
            this.t_DeletePartical = new System.Windows.Forms.ToolStripButton();
            this.t_DropCell = new System.Windows.Forms.ToolStripButton();
            this.t_Rotation = new System.Windows.Forms.ToolStripButton();
            this.t_Mirror = new System.Windows.Forms.ToolStripButton();
            this.t_CopyElement = new System.Windows.Forms.ToolStripButton();
            this.t_MoveElement = new System.Windows.Forms.ToolStripButton();
            this.t_ScaleElement = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
            this.t_DoiMauDoiTuong = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
            this.quảnLýToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu.SuspendLayout();
            this.MainToolBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainMenu
            // 
            this.MainMenu.AllowClickThrough = true;
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýToolStripMenuItem,
            this.côngCụToolStripMenuItem,
            this.mnu_HanhDongTacChien,
            this.kiểuĐườngQuânSựToolStripMenuItem,
            this.mnu_ChuyenBanVeSang3D,
            this.trợGiúpToolStripMenuItem});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Size = new System.Drawing.Size(1250, 24);
            this.MainMenu.TabIndex = 0;
            this.MainMenu.Text = "bentleyMenuStrip1";
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_QuanLyMauSac,
            this.mnu_QuanLyKhuVuTacNghiep,
             this.mnu_ChuyendoiToado,
             this.toolStripSeparator1,
            this.thanhStartToolStripMenuItem,
             });
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // mnu_QuanLyMauSac
            // 
            this.mnu_QuanLyMauSac.Name = "mnu_QuanLyMauSac";
            this.mnu_QuanLyMauSac.Size = new System.Drawing.Size(241, 22);
            this.mnu_QuanLyMauSac.Text = "Quản lý màu sắc theo giai đoạn";
            this.mnu_QuanLyMauSac.Click += new System.EventHandler(this.mnu_QuanLyMauSac_Click);
            // 
            // mnu_QuanLyKhuVuTacNghiep
            // 
            this.mnu_QuanLyKhuVuTacNghiep.Name = "mnu_QuanLyKhuVuTacNghiep";
            this.mnu_QuanLyKhuVuTacNghiep.Size = new System.Drawing.Size(241, 22);
            this.mnu_QuanLyKhuVuTacNghiep.Text = "Quản lý khu vực tác nghiệp";
            this.mnu_QuanLyKhuVuTacNghiep.Click += new System.EventHandler(this.mnu_QuanLyKhuVuTacNghiep_Click);
          
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(238, 6);
            // 
            // thanhStartToolStripMenuItem
            // 
            this.thanhStartToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_HideStart,
            this.mnu_ShowStart});
            this.thanhStartToolStripMenuItem.Name = "thanhStartToolStripMenuItem";
            this.thanhStartToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
            this.thanhStartToolStripMenuItem.Text = "Thanh \"Start\"";
            this.thanhStartToolStripMenuItem.Click += new System.EventHandler(this.thanhStartToolStripMenuItem_Click);
            // 
            // mnu_HideStart
            // 
            this.mnu_HideStart.Name = "mnu_HideStart";
            this.mnu_HideStart.Size = new System.Drawing.Size(99, 22);
            this.mnu_HideStart.Text = "Ẩn";
            this.mnu_HideStart.Click += new System.EventHandler(this.mnu_HideStart_Click);
            // 
            // mnu_ShowStart
            // 
            this.mnu_ShowStart.Name = "mnu_ShowStart";
            this.mnu_ShowStart.Size = new System.Drawing.Size(99, 22);
            this.mnu_ShowStart.Text = "Hiện";
            this.mnu_ShowStart.Click += new System.EventHandler(this.mnu_ShowStart_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(238, 6);
            // 
            // mnu_DanhSachDoiTuong
            // 
            this.mnu_DanhSachDoiTuong.Name = "mnu_DanhSachDoiTuong";
            this.mnu_DanhSachDoiTuong.Size = new System.Drawing.Size(241, 22);
            this.mnu_DanhSachDoiTuong.Text = "Bảng danh sách các đối tượng";
            this.mnu_DanhSachDoiTuong.Click += new System.EventHandler(this.mnu_DanhSachDoiTuong_Click);
            // 
            // mnu_ChuyendoiToado
            // 
            this.mnu_ChuyendoiToado.Name = "mnu_ChuyendoiToado";
            this.mnu_ChuyendoiToado.Size = new System.Drawing.Size(241, 22);
            this.mnu_ChuyendoiToado.Text = "Chuyển đổi tọa độ";
            this.mnu_ChuyendoiToado.Click += new System.EventHandler(this.mnu_ChuyendoiToado_Click);
            
            // 
            // côngCụToolStripMenuItem
            // 
            this.côngCụToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.mnu_ChuyenFont});
            this.côngCụToolStripMenuItem.Name = "côngCụToolStripMenuItem";
            this.côngCụToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.côngCụToolStripMenuItem.Text = "Công cụ";
            // 
            // mnu_BangTongHopKyHieu
            // 
            this.mnu_BangTongHopKyHieu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_ShowTop,
            this.mnu_ShowButtom,
            this.mnu_ShowLeft,
            this.mnu_ShowRight});
            this.mnu_BangTongHopKyHieu.Name = "mnu_BangTongHopKyHieu";
            this.mnu_BangTongHopKyHieu.Size = new System.Drawing.Size(251, 22);
            this.mnu_BangTongHopKyHieu.Text = "Bảng tổng hợp các ký hiệu ";
            // 
            // mnu_ShowTop
            // 
            this.mnu_ShowTop.Name = "mnu_ShowTop";
            this.mnu_ShowTop.Size = new System.Drawing.Size(169, 22);
            this.mnu_ShowTop.Text = "Hiển thị phía trên";
            this.mnu_ShowTop.Click += new System.EventHandler(this.mnu_ShowTop_Click);
            // 
            // mnu_ShowButtom
            // 
            this.mnu_ShowButtom.Name = "mnu_ShowButtom";
            this.mnu_ShowButtom.Size = new System.Drawing.Size(169, 22);
            this.mnu_ShowButtom.Text = "Hiển thị phía dưới";
            this.mnu_ShowButtom.Click += new System.EventHandler(this.mnu_ShowButtom_Click);
            // 
            // mnu_ShowLeft
            // 
            this.mnu_ShowLeft.Name = "mnu_ShowLeft";
            this.mnu_ShowLeft.Size = new System.Drawing.Size(169, 22);
            this.mnu_ShowLeft.Text = "Hiển thị bên trái";
            this.mnu_ShowLeft.Click += new System.EventHandler(this.mnu_ShowLeft_Click);
            // 
            // mnu_ShowRight
            // 
            this.mnu_ShowRight.Name = "mnu_ShowRight";
            this.mnu_ShowRight.Size = new System.Drawing.Size(169, 22);
            this.mnu_ShowRight.Text = "Hiển thị bên phải";
            this.mnu_ShowRight.Click += new System.EventHandler(this.mnu_ShowRight_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_DatKyHieuBangLenh
            // 
            this.mnu_DatKyHieuBangLenh.Name = "mnu_DatKyHieuBangLenh";
            this.mnu_DatKyHieuBangLenh.Size = new System.Drawing.Size(251, 22);
            this.mnu_DatKyHieuBangLenh.Text = "Đặt ký hiệu bằng lệnh";
            this.mnu_DatKyHieuBangLenh.Click += new System.EventHandler(this.mnu_DatKyHieuBangLenh_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_TaoVung
            // 
            this.mnu_TaoVung.Name = "mnu_TaoVung";
            this.mnu_TaoVung.Size = new System.Drawing.Size(251, 22);
            this.mnu_TaoVung.Text = "Tạo vùng cho đối tượng";
            this.mnu_TaoVung.Click += new System.EventHandler(this.mnu_TaoVung_Click);
            // 
            // mnu_DemMau
            // 
            this.mnu_DemMau.Name = "mnu_DemMau";
            this.mnu_DemMau.Size = new System.Drawing.Size(251, 22);
            this.mnu_DemMau.Text = "Đệm màu cho đối tượng";
            this.mnu_DemMau.Click += new System.EventHandler(this.mnu_DemMau_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_NhayDenToaDo_RutGon
            // 
            this.mnu_NhayDenToaDo_RutGon.Name = "mnu_NhayDenToaDo_RutGon";
            this.mnu_NhayDenToaDo_RutGon.Size = new System.Drawing.Size(251, 22);
            this.mnu_NhayDenToaDo_RutGon.Text = "Nhảy đến tọa độ (Tọa độ rút gọn)";
            this.mnu_NhayDenToaDo_RutGon.Click += new System.EventHandler(this.mnu_NhayDenToaDo_RutGon_Click);
            // 
            // mnu_NhayDenToaDo_DayDu
            // 
            this.mnu_NhayDenToaDo_DayDu.Name = "mnu_NhayDenToaDo_DayDu";
            this.mnu_NhayDenToaDo_DayDu.Size = new System.Drawing.Size(251, 22);
            this.mnu_NhayDenToaDo_DayDu.Text = "Nhảy đến tọa độ (Tọa độ đầy đủ)";
            this.mnu_NhayDenToaDo_DayDu.Click += new System.EventHandler(this.mnu_NhayDenToaDo_DayDu_Click);
            // 
            // mnu_XacDinhToaDo
            // 
            this.mnu_XacDinhToaDo.Name = "mnu_XacDinhToaDo";
            this.mnu_XacDinhToaDo.Size = new System.Drawing.Size(251, 22);
            this.mnu_XacDinhToaDo.Text = "Xác định tọa độ";
            this.mnu_XacDinhToaDo.Click += new System.EventHandler(this.mnu_XacDinhToaDo_Click);
            // 
            // toolStripSeparator17
            // 
            this.toolStripSeparator17.Name = "toolStripSeparator17";
            this.toolStripSeparator17.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_NamAnh
            // 
            this.mnu_NamAnh.Name = "mnu_NamAnh";
            this.mnu_NamAnh.Size = new System.Drawing.Size(251, 22);
            this.mnu_NamAnh.Text = "Nắn ảnh";
            this.mnu_NamAnh.Click += new System.EventHandler(this.mnu_NamAnh_Click);
            // 
            // toolStripSeparator18
            // 
            this.toolStripSeparator18.Name = "toolStripSeparator18";
            this.toolStripSeparator18.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_DatKhoGiay
            // 
            this.mnu_DatKhoGiay.Name = "mnu_DatKhoGiay";
            this.mnu_DatKhoGiay.Size = new System.Drawing.Size(251, 22);
            this.mnu_DatKhoGiay.Text = "Đặt khổ giấy";
            this.mnu_DatKhoGiay.Click += new System.EventHandler(this.mnu_DatKhoGiay_Click);
            // 
            // toolStripSeparator19
            // 
            this.toolStripSeparator19.Name = "toolStripSeparator19";
            this.toolStripSeparator19.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_ChuyenSang3D
            // 
            this.mnu_ChuyenSang3D.Name = "mnu_ChuyenSang3D";
            this.mnu_ChuyenSang3D.Size = new System.Drawing.Size(251, 22);
            this.mnu_ChuyenSang3D.Text = "Chuyển sang 3D";
            this.mnu_ChuyenSang3D.Click += new System.EventHandler(this.mnu_ChuyenSang3D_Click);
            // 
            // toolStripSeparator21
            // 
            this.toolStripSeparator21.Name = "toolStripSeparator21";
            this.toolStripSeparator21.Size = new System.Drawing.Size(248, 6);
            // 
            // mnu_ChuyenFont
            // 
            this.mnu_ChuyenFont.Name = "mnu_ChuyenFont";
            this.mnu_ChuyenFont.Size = new System.Drawing.Size(251, 22);
            this.mnu_ChuyenFont.Text = "Chuyển Font";
            this.mnu_ChuyenFont.Click += new System.EventHandler(this.mnu_ChuyenFont_Click);
            // 
            // mnu_HanhDongTacChien
            // 
            this.mnu_HanhDongTacChien.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.mnu_TruongBanThaoTruongHuanLuyen});
            this.mnu_HanhDongTacChien.Name = "mnu_HanhDongTacChien";
            this.mnu_HanhDongTacChien.Size = new System.Drawing.Size(102, 20);
            this.mnu_HanhDongTacChien.Text = "Ký hiệu quân sự";
            // 
            // mnu_KHTD
            // 
            this.mnu_KHTD.Name = "mnu_KHTD";
            this.mnu_KHTD.Size = new System.Drawing.Size(265, 22);
            this.mnu_KHTD.Text = "Ký hiệu thường dùng";
            this.mnu_KHTD.Click += new System.EventHandler(this.mnu_KHTD_Click);
            // 
            // hànhĐộngTácChiếnToolStripMenuItem
            // 
            this.hànhĐộngTácChiếnToolStripMenuItem.Name = "hànhĐộngTácChiếnToolStripMenuItem";
            this.hànhĐộngTácChiếnToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.hànhĐộngTácChiếnToolStripMenuItem.Text = "Hành động tác chiến";
            this.hànhĐộngTácChiếnToolStripMenuItem.Click += new System.EventHandler(this.hànhĐộngTácChiếnToolStripMenuItem_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(262, 6);
            // 
            // mnu_SoChiHuy
            // 
            this.mnu_SoChiHuy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_SoChiHuyTa,
            this.mnu_SoChiHuyDich,
            this.mnu_SoChiHuyBinhChung,
            this.mnu_SoChiHuyPhiaTruoc,
            this.mnu_SoChiHuyPhiaSau});
            this.mnu_SoChiHuy.Name = "mnu_SoChiHuy";
            this.mnu_SoChiHuy.Size = new System.Drawing.Size(265, 22);
            this.mnu_SoChiHuy.Text = "Sở chỉ huy";
            // 
            // mnu_SoChiHuyTa
            // 
            this.mnu_SoChiHuyTa.Name = "mnu_SoChiHuyTa";
            this.mnu_SoChiHuyTa.Size = new System.Drawing.Size(347, 22);
            this.mnu_SoChiHuyTa.Text = "Sở chỉ huy, vị trí chỉ huy của ta";
            this.mnu_SoChiHuyTa.Click += new System.EventHandler(this.mnu_SoChiHuyTa_Click);
            // 
            // mnu_SoChiHuyDich
            // 
            this.mnu_SoChiHuyDich.Name = "mnu_SoChiHuyDich";
            this.mnu_SoChiHuyDich.Size = new System.Drawing.Size(347, 22);
            this.mnu_SoChiHuyDich.Text = "Sở chỉ huy, vị trí chỉ huy của địch";
            this.mnu_SoChiHuyDich.Click += new System.EventHandler(this.mnu_SoChiHuyDich_Click);
            // 
            // mnu_SoChiHuyBinhChung
            // 
            this.mnu_SoChiHuyBinhChung.Name = "mnu_SoChiHuyBinhChung";
            this.mnu_SoChiHuyBinhChung.Size = new System.Drawing.Size(347, 22);
            this.mnu_SoChiHuyBinhChung.Text = "Sở chỉ huy, vị trí chỉ huy của các binh chủng, ngành";
            this.mnu_SoChiHuyBinhChung.Click += new System.EventHandler(this.mnu_SoChiHuyBinhChung_Click);
            // 
            // mnu_SoChiHuyPhiaTruoc
            // 
            this.mnu_SoChiHuyPhiaTruoc.Name = "mnu_SoChiHuyPhiaTruoc";
            this.mnu_SoChiHuyPhiaTruoc.Size = new System.Drawing.Size(347, 22);
            this.mnu_SoChiHuyPhiaTruoc.Text = "Sở chỉ huy, vị trí chỉ huy phia trước";
            this.mnu_SoChiHuyPhiaTruoc.Click += new System.EventHandler(this.mnu_SoChiHuyPhiaTruoc_Click);
            // 
            // mnu_SoChiHuyPhiaSau
            // 
            this.mnu_SoChiHuyPhiaSau.Name = "mnu_SoChiHuyPhiaSau";
            this.mnu_SoChiHuyPhiaSau.Size = new System.Drawing.Size(347, 22);
            this.mnu_SoChiHuyPhiaSau.Text = "Sở chỉ huy, vị trí chỉ huy phía sau";
            this.mnu_SoChiHuyPhiaSau.Click += new System.EventHandler(this.mnu_SoChiHuyPhiaSau_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(262, 6);
            // 
            // mnu_TangThietGiap
            // 
            this.mnu_TangThietGiap.Name = "mnu_TangThietGiap";
            this.mnu_TangThietGiap.Size = new System.Drawing.Size(265, 22);
            this.mnu_TangThietGiap.Text = "Tăng thiết giáp";
            this.mnu_TangThietGiap.Click += new System.EventHandler(this.mnu_TangThietGiap_Click);
            // 
            // mnu_PhaoBinh
            // 
            this.mnu_PhaoBinh.Name = "mnu_PhaoBinh";
            this.mnu_PhaoBinh.Size = new System.Drawing.Size(265, 22);
            this.mnu_PhaoBinh.Text = "Pháo binh";
            this.mnu_PhaoBinh.Click += new System.EventHandler(this.mnu_PhaoBinh_Click);
            // 
            // mnu_PhongKhong
            // 
            this.mnu_PhongKhong.Name = "mnu_PhongKhong";
            this.mnu_PhongKhong.Size = new System.Drawing.Size(265, 22);
            this.mnu_PhongKhong.Text = "Phòng không";
            this.mnu_PhongKhong.Click += new System.EventHandler(this.mnu_PhongKhong_Click);
            // 
            // mnu_KhongQuan
            // 
            this.mnu_KhongQuan.Name = "mnu_KhongQuan";
            this.mnu_KhongQuan.Size = new System.Drawing.Size(265, 22);
            this.mnu_KhongQuan.Text = "Không quân";
            this.mnu_KhongQuan.Click += new System.EventHandler(this.mnu_KhongQuan_Click);
            // 
            // mnu_TrinhSat_QuanBao
            // 
            this.mnu_TrinhSat_QuanBao.Name = "mnu_TrinhSat_QuanBao";
            this.mnu_TrinhSat_QuanBao.Size = new System.Drawing.Size(265, 22);
            this.mnu_TrinhSat_QuanBao.Text = "Trinh sát, quân báo";
            this.mnu_TrinhSat_QuanBao.Click += new System.EventHandler(this.mnu_TrinhSat_QuanBao_Click);
            // 
            // mnu_DacCong
            // 
            this.mnu_DacCong.Name = "mnu_DacCong";
            this.mnu_DacCong.Size = new System.Drawing.Size(265, 22);
            this.mnu_DacCong.Text = "Đặc công";
            this.mnu_DacCong.Click += new System.EventHandler(this.mnu_DacCong_Click);
            // 
            // mnu_HaiQuan
            // 
            this.mnu_HaiQuan.Name = "mnu_HaiQuan";
            this.mnu_HaiQuan.Size = new System.Drawing.Size(265, 22);
            this.mnu_HaiQuan.Text = "Hải quân";
            this.mnu_HaiQuan.Click += new System.EventHandler(this.mnu_HaiQuan_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(262, 6);
            // 
            // mnu_ThongTin
            // 
            this.mnu_ThongTin.Name = "mnu_ThongTin";
            this.mnu_ThongTin.Size = new System.Drawing.Size(265, 22);
            this.mnu_ThongTin.Text = "Thông tin";
            this.mnu_ThongTin.Click += new System.EventHandler(this.mnu_ThongTin_Click);
            // 
            // mnu_TacChienDienTu
            // 
            this.mnu_TacChienDienTu.Name = "mnu_TacChienDienTu";
            this.mnu_TacChienDienTu.Size = new System.Drawing.Size(265, 22);
            this.mnu_TacChienDienTu.Text = "Tác chiến điện tử";
            this.mnu_TacChienDienTu.Click += new System.EventHandler(this.mnu_TacChienDienTu_Click);
            // 
            // mnu_CongBinh
            // 
            this.mnu_CongBinh.Name = "mnu_CongBinh";
            this.mnu_CongBinh.Size = new System.Drawing.Size(265, 22);
            this.mnu_CongBinh.Text = "Công binh";
            this.mnu_CongBinh.Click += new System.EventHandler(this.mnu_CongBinh_Click);
            // 
            // mnu_HoaHoc
            // 
            this.mnu_HoaHoc.Name = "mnu_HoaHoc";
            this.mnu_HoaHoc.Size = new System.Drawing.Size(265, 22);
            this.mnu_HoaHoc.Text = "Hóa học";
            this.mnu_HoaHoc.Click += new System.EventHandler(this.mnu_HoaHoc_Click);
            // 
            // mnu_QuanSuDiaPhuong
            // 
            this.mnu_QuanSuDiaPhuong.Name = "mnu_QuanSuDiaPhuong";
            this.mnu_QuanSuDiaPhuong.Size = new System.Drawing.Size(265, 22);
            this.mnu_QuanSuDiaPhuong.Text = "Quân sự địa phương";
            this.mnu_QuanSuDiaPhuong.Click += new System.EventHandler(this.mnu_QuanSuDiaPhuong_Click);
            // 
            // mnu_DuBiDongVien
            // 
            this.mnu_DuBiDongVien.Name = "mnu_DuBiDongVien";
            this.mnu_DuBiDongVien.Size = new System.Drawing.Size(265, 22);
            this.mnu_DuBiDongVien.Text = "Dự bị động viên";
            this.mnu_DuBiDongVien.Click += new System.EventHandler(this.mnu_DuBiDongVien_Click);
            // 
            // mnu_BoDoiBienPhong
            // 
            this.mnu_BoDoiBienPhong.Name = "mnu_BoDoiBienPhong";
            this.mnu_BoDoiBienPhong.Size = new System.Drawing.Size(265, 22);
            this.mnu_BoDoiBienPhong.Text = "Bộ đội biên phòng";
            this.mnu_BoDoiBienPhong.Click += new System.EventHandler(this.mnu_BoDoiBienPhong_Click);
            // 
            // mnu_BaoLoanLatDo
            // 
            this.mnu_BaoLoanLatDo.Name = "mnu_BaoLoanLatDo";
            this.mnu_BaoLoanLatDo.Size = new System.Drawing.Size(265, 22);
            this.mnu_BaoLoanLatDo.Text = "Bạo loạn lật đổ";
            this.mnu_BaoLoanLatDo.Click += new System.EventHandler(this.mnu_BaoLoanLatDo_Click);
            // 
            // hậuCầnKỹThuậtQuânYToolStripMenuItem
            // 
            this.hậuCầnKỹThuậtQuânYToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_HauCan,
            this.mnu_KyThuat,
            this.mnu_QuanY});
            this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Name = "hậuCầnKỹThuậtQuânYToolStripMenuItem";
            this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.hậuCầnKỹThuậtQuânYToolStripMenuItem.Text = "Hậu cần - Kỹ thuật - Quân y";
            // 
            // mnu_HauCan
            // 
            this.mnu_HauCan.Name = "mnu_HauCan";
            this.mnu_HauCan.Size = new System.Drawing.Size(118, 22);
            this.mnu_HauCan.Text = "Hậu cần";
            this.mnu_HauCan.Click += new System.EventHandler(this.mnu_HauCan_Click);
            // 
            // mnu_KyThuat
            // 
            this.mnu_KyThuat.Name = "mnu_KyThuat";
            this.mnu_KyThuat.Size = new System.Drawing.Size(118, 22);
            this.mnu_KyThuat.Text = "Kỹ thuật";
            this.mnu_KyThuat.Click += new System.EventHandler(this.mnu_KyThuat_Click);
            // 
            // mnu_QuanY
            // 
            this.mnu_QuanY.Name = "mnu_QuanY";
            this.mnu_QuanY.Size = new System.Drawing.Size(118, 22);
            this.mnu_QuanY.Text = "Quân Y";
            this.mnu_QuanY.Click += new System.EventHandler(this.mnu_QuanY_Click);
            // 
            // mnu_CuuHoCuuNan
            // 
            this.mnu_CuuHoCuuNan.Name = "mnu_CuuHoCuuNan";
            this.mnu_CuuHoCuuNan.Size = new System.Drawing.Size(265, 22);
            this.mnu_CuuHoCuuNan.Text = "Cứu hộ, cứu nạn";
            this.mnu_CuuHoCuuNan.Click += new System.EventHandler(this.mnu_CuuHoCuuNan_Click);
            // 
            // mnu_TruongBanThaoTruongHuanLuyen
            // 
            this.mnu_TruongBanThaoTruongHuanLuyen.Name = "mnu_TruongBanThaoTruongHuanLuyen";
            this.mnu_TruongBanThaoTruongHuanLuyen.Size = new System.Drawing.Size(265, 22);
            this.mnu_TruongBanThaoTruongHuanLuyen.Text = "Trường bắn, thao trường huấn luyện";
            this.mnu_TruongBanThaoTruongHuanLuyen.Click += new System.EventHandler(this.mnu_TruongBanThaoTruongHuanLuyen_Click);
            // 
            // kiểuĐườngQuânSựToolStripMenuItem
            // 
            this.kiểuĐườngQuânSựToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hướngTiếnCôngToolStripMenuItem,
            this.hàngRàoToolStripMenuItem,
            this.hàoToolStripMenuItem,
            this.đườngDâyThôngTinToolStripMenuItem,
            this.ranhGiớiToolStripMenuItem,
            this.đườngỐngDẫnXăngDầuToolStripMenuItem,
            this.mộtSốKiểuĐườngKhácToolStripMenuItem,
            this.toolStripSeparator16,
            this.mnu_ShowLineStyleControl});
            this.kiểuĐườngQuânSựToolStripMenuItem.Name = "kiểuĐườngQuânSựToolStripMenuItem";
            this.kiểuĐườngQuânSựToolStripMenuItem.Size = new System.Drawing.Size(125, 20);
            this.kiểuĐườngQuânSựToolStripMenuItem.Text = "Kiểu đường quân sự";
            // 
            // hướngTiếnCôngToolStripMenuItem
            // 
            this.hướngTiếnCôngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_HuongTienCongChuYeu,
            this.mnu_HuongTienCongChuYeu_ChienThuat,
            this.mnu_HuongTienCongThuYeu_NetDut,
            this.mnu_HuongTienCongThuYeu_NetManh});
            this.hướngTiếnCôngToolStripMenuItem.Name = "hướngTiếnCôngToolStripMenuItem";
            this.hướngTiếnCôngToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.hướngTiếnCôngToolStripMenuItem.Text = "Hướng tiến công";
            // 
            // mnu_HuongTienCongChuYeu
            // 
            this.mnu_HuongTienCongChuYeu.Name = "mnu_HuongTienCongChuYeu";
            this.mnu_HuongTienCongChuYeu.Size = new System.Drawing.Size(304, 22);
            this.mnu_HuongTienCongChuYeu.Text = "Hướng tiến công chủ yếu";
            this.mnu_HuongTienCongChuYeu.Click += new System.EventHandler(this.mnu_HuongTienCongChuYeu_Click);
            // 
            // mnu_HuongTienCongChuYeu_ChienThuat
            // 
            this.mnu_HuongTienCongChuYeu_ChienThuat.Name = "mnu_HuongTienCongChuYeu_ChienThuat";
            this.mnu_HuongTienCongChuYeu_ChienThuat.Size = new System.Drawing.Size(304, 22);
            this.mnu_HuongTienCongChuYeu_ChienThuat.Text = "Hướng tiến công chủ yếu (Cấp chiến thuật)";
            this.mnu_HuongTienCongChuYeu_ChienThuat.Click += new System.EventHandler(this.mnu_HuongTienCongChuYeu_ChienThuat_Click);
            // 
            // mnu_HuongTienCongThuYeu_NetDut
            // 
            this.mnu_HuongTienCongThuYeu_NetDut.Name = "mnu_HuongTienCongThuYeu_NetDut";
            this.mnu_HuongTienCongThuYeu_NetDut.Size = new System.Drawing.Size(304, 22);
            this.mnu_HuongTienCongThuYeu_NetDut.Text = "Hướng tiến công thứ yếu (Nét đứt)";
            this.mnu_HuongTienCongThuYeu_NetDut.Click += new System.EventHandler(this.mnu_HuongTienCongThuYeu_NetDut_Click);
            // 
            // mnu_HuongTienCongThuYeu_NetManh
            // 
            this.mnu_HuongTienCongThuYeu_NetManh.Name = "mnu_HuongTienCongThuYeu_NetManh";
            this.mnu_HuongTienCongThuYeu_NetManh.Size = new System.Drawing.Size(304, 22);
            this.mnu_HuongTienCongThuYeu_NetManh.Text = "Hướng tiến công thứ yếu (Nét mảnh)";
            this.mnu_HuongTienCongThuYeu_NetManh.Click += new System.EventHandler(this.mnu_HuongTienCongThuYeu_NetManh_Click);
            // 
            // hàngRàoToolStripMenuItem
            // 
            this.hàngRàoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_HangRaoDayThepGaiBungNhung,
            this.mnu_HangRaoVuongChan,
            this.mnu_HangRaoThepGai,
            this.mnu_HangRaoKemGai,
            this.mnu_HangRaoCayDo1,
            this.mnu_HangRaoCayDo2,
            this.mnu_HangRaoCayDoCoMin1,
            this.mnu_HangRaoCayDoCoMin2});
            this.hàngRàoToolStripMenuItem.Name = "hàngRàoToolStripMenuItem";
            this.hàngRàoToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.hàngRàoToolStripMenuItem.Text = "Hàng rào";
            // 
            // mnu_HangRaoDayThepGaiBungNhung
            // 
            this.mnu_HangRaoDayThepGaiBungNhung.Name = "mnu_HangRaoDayThepGaiBungNhung";
            this.mnu_HangRaoDayThepGaiBungNhung.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoDayThepGaiBungNhung.Text = "Hàng rào dây thép gai bùng nhùng";
            this.mnu_HangRaoDayThepGaiBungNhung.Click += new System.EventHandler(this.mnu_HangRaoDayThepGaiBungNhung_Click);
            // 
            // mnu_HangRaoVuongChan
            // 
            this.mnu_HangRaoVuongChan.Name = "mnu_HangRaoVuongChan";
            this.mnu_HangRaoVuongChan.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoVuongChan.Text = "Hàng rao vướng chân";
            this.mnu_HangRaoVuongChan.Click += new System.EventHandler(this.mnu_HangRaoVuongChan_Click);
            // 
            // mnu_HangRaoThepGai
            // 
            this.mnu_HangRaoThepGai.Name = "mnu_HangRaoThepGai";
            this.mnu_HangRaoThepGai.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoThepGai.Text = "Hàng rào thép gai";
            this.mnu_HangRaoThepGai.Click += new System.EventHandler(this.mnu_HangRaoThepGai_Click);
            // 
            // mnu_HangRaoKemGai
            // 
            this.mnu_HangRaoKemGai.Name = "mnu_HangRaoKemGai";
            this.mnu_HangRaoKemGai.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoKemGai.Text = "Hàng rào kẽm gai";
            this.mnu_HangRaoKemGai.Click += new System.EventHandler(this.mnu_HangRaoKemGai_Click);
            // 
            // mnu_HangRaoCayDo1
            // 
            this.mnu_HangRaoCayDo1.Name = "mnu_HangRaoCayDo1";
            this.mnu_HangRaoCayDo1.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoCayDo1.Text = "Hàng rào cây đổ 1";
            this.mnu_HangRaoCayDo1.Click += new System.EventHandler(this.mnu_HangRaoCayDo1_Click);
            // 
            // mnu_HangRaoCayDo2
            // 
            this.mnu_HangRaoCayDo2.Name = "mnu_HangRaoCayDo2";
            this.mnu_HangRaoCayDo2.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoCayDo2.Text = "Hàng rào cây đổ 2";
            this.mnu_HangRaoCayDo2.Click += new System.EventHandler(this.mnu_HangRaoCayDo2_Click);
            // 
            // mnu_HangRaoCayDoCoMin1
            // 
            this.mnu_HangRaoCayDoCoMin1.Name = "mnu_HangRaoCayDoCoMin1";
            this.mnu_HangRaoCayDoCoMin1.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoCayDoCoMin1.Text = "Hàng rào cây đổ có mìn 1";
            this.mnu_HangRaoCayDoCoMin1.Click += new System.EventHandler(this.mnu_HangRaoCayDoCoMin1_Click);
            // 
            // mnu_HangRaoCayDoCoMin2
            // 
            this.mnu_HangRaoCayDoCoMin2.Name = "mnu_HangRaoCayDoCoMin2";
            this.mnu_HangRaoCayDoCoMin2.Size = new System.Drawing.Size(260, 22);
            this.mnu_HangRaoCayDoCoMin2.Text = "Hàng rào cây đổ có mìn 2";
            this.mnu_HangRaoCayDoCoMin2.Click += new System.EventHandler(this.mnu_HangRaoCayDoCoMin2_Click);
            // 
            // hàoToolStripMenuItem
            // 
            this.hàoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_HaoChongTang,
            this.mnu_HaoChongBoBinh});
            this.hàoToolStripMenuItem.Name = "hàoToolStripMenuItem";
            this.hàoToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.hàoToolStripMenuItem.Text = "Hào";
            // 
            // mnu_HaoChongTang
            // 
            this.mnu_HaoChongTang.Name = "mnu_HaoChongTang";
            this.mnu_HaoChongTang.Size = new System.Drawing.Size(177, 22);
            this.mnu_HaoChongTang.Text = "Hào chống tăng";
            this.mnu_HaoChongTang.Click += new System.EventHandler(this.mnu_HaoChongTang_Click);
            // 
            // mnu_HaoChongBoBinh
            // 
            this.mnu_HaoChongBoBinh.Name = "mnu_HaoChongBoBinh";
            this.mnu_HaoChongBoBinh.Size = new System.Drawing.Size(177, 22);
            this.mnu_HaoChongBoBinh.Text = "Hào chống bộ binh";
            this.mnu_HaoChongBoBinh.Click += new System.EventHandler(this.mnu_HaoChongBoBinh_Click);
            // 
            // đườngDâyThôngTinToolStripMenuItem
            // 
            this.đườngDâyThôngTinToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_DayHuuTuyenDien,
            this.mnu_CapDaChien,
            this.mnu_RaDaPhatHienKhongLienTuc});
            this.đườngDâyThôngTinToolStripMenuItem.Name = "đườngDâyThôngTinToolStripMenuItem";
            this.đườngDâyThôngTinToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.đườngDâyThôngTinToolStripMenuItem.Text = "Đường dây thông tin";
            // 
            // mnu_DayHuuTuyenDien
            // 
            this.mnu_DayHuuTuyenDien.Name = "mnu_DayHuuTuyenDien";
            this.mnu_DayHuuTuyenDien.Size = new System.Drawing.Size(235, 22);
            this.mnu_DayHuuTuyenDien.Text = "Dây hữu tuyến điện";
            this.mnu_DayHuuTuyenDien.Click += new System.EventHandler(this.mnu_DayHuuTuyenDien_Click);
            // 
            // mnu_CapDaChien
            // 
            this.mnu_CapDaChien.Name = "mnu_CapDaChien";
            this.mnu_CapDaChien.Size = new System.Drawing.Size(235, 22);
            this.mnu_CapDaChien.Text = "Cáp dã chiến";
            this.mnu_CapDaChien.Click += new System.EventHandler(this.mnu_CapDaChien_Click);
            // 
            // mnu_RaDaPhatHienKhongLienTuc
            // 
            this.mnu_RaDaPhatHienKhongLienTuc.Name = "mnu_RaDaPhatHienKhongLienTuc";
            this.mnu_RaDaPhatHienKhongLienTuc.Size = new System.Drawing.Size(235, 22);
            this.mnu_RaDaPhatHienKhongLienTuc.Text = "Ra đa phát hiện không liên tục";
            this.mnu_RaDaPhatHienKhongLienTuc.Click += new System.EventHandler(this.mnu_RaDaPhatHienKhongLienTuc_Click);
            // 
            // ranhGiớiToolStripMenuItem
            // 
            this.ranhGiớiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_RanhGioiQuocGia,
            this.mnu_RanhGioiTinh,
            this.mnu_RanhGioiHuyen,
            this.mnu_RanhGioiXa,
            this.toolStripSeparator9,
            this.mnu_RanhGioi1,
            this.mnu_RanhGioi2,
            this.toolStripSeparator10,
            this.mnu_GioiHanKhuVucHiepDong});
            this.ranhGiớiToolStripMenuItem.Name = "ranhGiớiToolStripMenuItem";
            this.ranhGiớiToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.ranhGiớiToolStripMenuItem.Text = "Ranh giới";
            // 
            // mnu_RanhGioiQuocGia
            // 
            this.mnu_RanhGioiQuocGia.Name = "mnu_RanhGioiQuocGia";
            this.mnu_RanhGioiQuocGia.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioiQuocGia.Text = "Ranh giới quốc gia";
            this.mnu_RanhGioiQuocGia.Click += new System.EventHandler(this.mnu_RanhGioiQuocGia_Click);
            // 
            // mnu_RanhGioiTinh
            // 
            this.mnu_RanhGioiTinh.Name = "mnu_RanhGioiTinh";
            this.mnu_RanhGioiTinh.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioiTinh.Text = "Ranh giới tỉnh";
            this.mnu_RanhGioiTinh.Click += new System.EventHandler(this.mnu_RanhGioiTinh_Click);
            // 
            // mnu_RanhGioiHuyen
            // 
            this.mnu_RanhGioiHuyen.Name = "mnu_RanhGioiHuyen";
            this.mnu_RanhGioiHuyen.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioiHuyen.Text = "Ranh giới huyện";
            this.mnu_RanhGioiHuyen.Click += new System.EventHandler(this.mnu_RanhGioiHuyen_Click);
            // 
            // mnu_RanhGioiXa
            // 
            this.mnu_RanhGioiXa.Name = "mnu_RanhGioiXa";
            this.mnu_RanhGioiXa.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioiXa.Text = "Ranh giới xã";
            this.mnu_RanhGioiXa.Click += new System.EventHandler(this.mnu_RanhGioiXa_Click);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(263, 6);
            // 
            // mnu_RanhGioi1
            // 
            this.mnu_RanhGioi1.Name = "mnu_RanhGioi1";
            this.mnu_RanhGioi1.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioi1.Text = "Ranh giới ( |----------| o |----------| )";
            this.mnu_RanhGioi1.Click += new System.EventHandler(this.mnu_RanhGioi1_Click);
            // 
            // mnu_RanhGioi2
            // 
            this.mnu_RanhGioi2.Name = "mnu_RanhGioi2";
            this.mnu_RanhGioi2.Size = new System.Drawing.Size(266, 22);
            this.mnu_RanhGioi2.Text = "Ranh giới ( |----------| - |----------| )";
            this.mnu_RanhGioi2.Click += new System.EventHandler(this.mnu_RanhGioi2_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(263, 6);
            // 
            // mnu_GioiHanKhuVucHiepDong
            // 
            this.mnu_GioiHanKhuVucHiepDong.Name = "mnu_GioiHanKhuVucHiepDong";
            this.mnu_GioiHanKhuVucHiepDong.Size = new System.Drawing.Size(266, 22);
            this.mnu_GioiHanKhuVucHiepDong.Text = "Giới hạn khu vực hiệp đồng";
            this.mnu_GioiHanKhuVucHiepDong.Click += new System.EventHandler(this.mnu_GioiHanKhuVucHiepDong_Click);
            // 
            // đườngỐngDẫnXăngDầuToolStripMenuItem
            // 
            this.đườngỐngDẫnXăngDầuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_DuongOngDanXangDau_CoDinh,
            this.mnu_DuongOngDanXangDau_DaChien});
            this.đườngỐngDẫnXăngDầuToolStripMenuItem.Name = "đườngỐngDẫnXăngDầuToolStripMenuItem";
            this.đườngỐngDẫnXăngDầuToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.đườngỐngDẫnXăngDầuToolStripMenuItem.Text = "Đường ống dẫn xăng dầu";
            // 
            // mnu_DuongOngDanXangDau_CoDinh
            // 
            this.mnu_DuongOngDanXangDau_CoDinh.Name = "mnu_DuongOngDanXangDau_CoDinh";
            this.mnu_DuongOngDanXangDau_CoDinh.Size = new System.Drawing.Size(120, 22);
            this.mnu_DuongOngDanXangDau_CoDinh.Text = "Cố định";
            this.mnu_DuongOngDanXangDau_CoDinh.Click += new System.EventHandler(this.mnu_DuongOngDanXangDau_CoDinh_Click);
            // 
            // mnu_DuongOngDanXangDau_DaChien
            // 
            this.mnu_DuongOngDanXangDau_DaChien.Name = "mnu_DuongOngDanXangDau_DaChien";
            this.mnu_DuongOngDanXangDau_DaChien.Size = new System.Drawing.Size(120, 22);
            this.mnu_DuongOngDanXangDau_DaChien.Text = "Dã chiến";
            this.mnu_DuongOngDanXangDau_DaChien.Click += new System.EventHandler(this.mnu_DuongOngDanXangDau_DaChien_Click);
            // 
            // mộtSốKiểuĐườngKhácToolStripMenuItem
            // 
            this.mộtSốKiểuĐườngKhácToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_DoiHinhHanhQuan,
            this.mnu_CanCuChienDau,
            this.mnu_CuaMo});
            this.mộtSốKiểuĐườngKhácToolStripMenuItem.Name = "mộtSốKiểuĐườngKhácToolStripMenuItem";
            this.mộtSốKiểuĐườngKhácToolStripMenuItem.Size = new System.Drawing.Size(312, 22);
            this.mộtSốKiểuĐườngKhácToolStripMenuItem.Text = "Một số kiểu đường khác";
            // 
            // mnu_DoiHinhHanhQuan
            // 
            this.mnu_DoiHinhHanhQuan.Name = "mnu_DoiHinhHanhQuan";
            this.mnu_DoiHinhHanhQuan.Size = new System.Drawing.Size(179, 22);
            this.mnu_DoiHinhHanhQuan.Text = "Đội hình hành quân";
            this.mnu_DoiHinhHanhQuan.Click += new System.EventHandler(this.mnu_DoiHinhHanhQuan_Click);
            // 
            // mnu_CanCuChienDau
            // 
            this.mnu_CanCuChienDau.Name = "mnu_CanCuChienDau";
            this.mnu_CanCuChienDau.Size = new System.Drawing.Size(179, 22);
            this.mnu_CanCuChienDau.Text = "Căn cứ chiến đấu";
            this.mnu_CanCuChienDau.Click += new System.EventHandler(this.mnu_CanCuChienDau_Click);
            // 
            // mnu_CuaMo
            // 
            this.mnu_CuaMo.Name = "mnu_CuaMo";
            this.mnu_CuaMo.Size = new System.Drawing.Size(179, 22);
            this.mnu_CuaMo.Text = "Cửa mở";
            this.mnu_CuaMo.Click += new System.EventHandler(this.mnu_CuaMo_Click);
            // 
            // toolStripSeparator16
            // 
            this.toolStripSeparator16.Name = "toolStripSeparator16";
            this.toolStripSeparator16.Size = new System.Drawing.Size(309, 6);
            // 
            // mnu_ShowLineStyleControl
            // 
            this.mnu_ShowLineStyleControl.Name = "mnu_ShowLineStyleControl";
            this.mnu_ShowLineStyleControl.Size = new System.Drawing.Size(312, 22);
            this.mnu_ShowLineStyleControl.Text = "Hiển thị bảng điều khiển kiểu đường quân sự";
            this.mnu_ShowLineStyleControl.Click += new System.EventHandler(this.mnu_ShowLineStyleControl_Click);
            // 
            // mnu_ChuyenBanVeSang3D
            // 
            this.mnu_ChuyenBanVeSang3D.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_DatDiemChuan,
            this.toolStripSeparator20,
            this.mnu_ChuyenSangSKL,
            this.chuyểnSangGoogleEarthToolStripMenuItem,
            this.toolStripSeparator22,
            this.mnu_CaiDatCheDoChuyenSang3D});
            this.mnu_ChuyenBanVeSang3D.Name = "mnu_ChuyenBanVeSang3D";
            this.mnu_ChuyenBanVeSang3D.Size = new System.Drawing.Size(143, 20);
            this.mnu_ChuyenBanVeSang3D.Text = "Chuyển bản vẽ sang 3D";
            // 
            // mnu_DatDiemChuan
            // 
            this.mnu_DatDiemChuan.Name = "mnu_DatDiemChuan";
            this.mnu_DatDiemChuan.Size = new System.Drawing.Size(237, 22);
            this.mnu_DatDiemChuan.Text = "Đặt các điểm chuẩn";
            this.mnu_DatDiemChuan.Click += new System.EventHandler(this.mnu_DatDiemChuan_Click);
            // 
            // toolStripSeparator20
            // 
            this.toolStripSeparator20.Name = "toolStripSeparator20";
            this.toolStripSeparator20.Size = new System.Drawing.Size(234, 6);
            // 
            // mnu_ChuyenSangSKL
            // 
            this.mnu_ChuyenSangSKL.Name = "mnu_ChuyenSangSKL";
            this.mnu_ChuyenSangSKL.Size = new System.Drawing.Size(237, 22);
            this.mnu_ChuyenSangSKL.Text = "Chuyển sang SkyLine";
            this.mnu_ChuyenSangSKL.Click += new System.EventHandler(this.mnu_ChuyenSangSKL_Click);
            // 
            // chuyểnSangGoogleEarthToolStripMenuItem
            // 
            this.chuyểnSangGoogleEarthToolStripMenuItem.Name = "chuyểnSangGoogleEarthToolStripMenuItem";
            this.chuyểnSangGoogleEarthToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.chuyểnSangGoogleEarthToolStripMenuItem.Text = "Chuyển sang GoogleEarth";
            this.chuyểnSangGoogleEarthToolStripMenuItem.Visible = false;
            // 
            // toolStripSeparator22
            // 
            this.toolStripSeparator22.Name = "toolStripSeparator22";
            this.toolStripSeparator22.Size = new System.Drawing.Size(234, 6);
            // 
            // mnu_CaiDatCheDoChuyenSang3D
            // 
            this.mnu_CaiDatCheDoChuyenSang3D.Name = "mnu_CaiDatCheDoChuyenSang3D";
            this.mnu_CaiDatCheDoChuyenSang3D.Size = new System.Drawing.Size(237, 22);
            this.mnu_CaiDatCheDoChuyenSang3D.Text = "Cài đặt chế độ chuyển sang 3D";
            // 
            // trợGiúpToolStripMenuItem
            // 
            this.trợGiúpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_About,
            this.mnu_HDSD,
            this.testImageToolStripMenuItem});
            this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            this.trợGiúpToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
            this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // mnu_About
            // 
            this.mnu_About.Name = "mnu_About";
            this.mnu_About.Size = new System.Drawing.Size(181, 22);
            this.mnu_About.Text = "Về chương trình này";
            this.mnu_About.Click += new System.EventHandler(this.mnu_About_Click);
            // 
            // mnu_HDSD
            // 
            this.mnu_HDSD.Name = "mnu_HDSD";
            this.mnu_HDSD.Size = new System.Drawing.Size(181, 22);
            this.mnu_HDSD.Text = "Hướng dẫn sử dụng";
            // 
            // testImageToolStripMenuItem
            // 
            this.testImageToolStripMenuItem.Name = "testImageToolStripMenuItem";
            this.testImageToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.testImageToolStripMenuItem.Text = "Test Image";
            this.testImageToolStripMenuItem.Click += new System.EventHandler(this.testImageToolStripMenuItem_Click);
            // 
            // mnu_UpdateColor_ToProgram
            // 
            this.mnu_UpdateColor_ToProgram.Name = "mnu_UpdateColor_ToProgram";
            this.mnu_UpdateColor_ToProgram.Size = new System.Drawing.Size(255, 22);
            this.mnu_UpdateColor_ToProgram.Text = "Từ cơ sở dữ liệu vào phần mềm vẽ";
            this.mnu_UpdateColor_ToProgram.Click += new System.EventHandler(this.mnu_UpdateColor_ToProgram_Click);
            // 
            // mnu_UpdateColor_ToDataBase
            // 
            this.mnu_UpdateColor_ToDataBase.Name = "mnu_UpdateColor_ToDataBase";
            this.mnu_UpdateColor_ToDataBase.Size = new System.Drawing.Size(255, 22);
            this.mnu_UpdateColor_ToDataBase.Text = "Từ phần mềm vẽ vào cơ sở dữ liệu";
            this.mnu_UpdateColor_ToDataBase.Click += new System.EventHandler(this.mnu_UpdateColor_ToDataBase_Click);
            // 
            // MainToolBar
            // 
            this.MainToolBar.AllowClickThrough = true;
            this.MainToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.MainToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.toolStripSplitButton1});
            this.MainToolBar.Location = new System.Drawing.Point(0, 24);
            this.MainToolBar.Name = "MainToolBar";
            this.MainToolBar.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.MainToolBar.Size = new System.Drawing.Size(1250, 41);
            this.MainToolBar.TabIndex = 2;
            this.MainToolBar.Text = "toolBoxToolStrip1";
            // 
            // t_ShowControl
            // 
            this.t_ShowControl.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_ShowControl.Image = ((System.Drawing.Image)(resources.GetObject("t_ShowControl.Image")));
            this.t_ShowControl.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_ShowControl.Name = "t_ShowControl";
            this.t_ShowControl.Size = new System.Drawing.Size(23, 38);
            this.t_ShowControl.Text = "Ẩn/Hiện bảng ký hiệu quân sự";
            this.t_ShowControl.Click += new System.EventHandler(this.t_ShowControl_Click);
            // 
            // t_DichTa
            // 
            this.t_DichTa.Items.AddRange(new object[] {
            "Ta",
            "Địch",
            "Binh chủng",
            "Không chọn"});
            this.t_DichTa.Name = "t_DichTa";
            this.t_DichTa.Size = new System.Drawing.Size(75, 41);
            this.t_DichTa.ToolTipText = "Chọn tác nghiệp các ký hiệu quân sự của ta hoặc của địch";
            this.t_DichTa.Click += new System.EventHandler(this.t_DichTa_Click);
            // 
            // t_GiaiDoan
            // 
            this.t_GiaiDoan.AutoCompleteCustomSource.AddRange(new string[] {
            "Giai đoạn 1",
            "Giai đoạn 2",
            "Giai đoạn 3",
            "Giai đoạn 4",
            "Giai đoạn 5",
            "Giai đoạn 6",
            "Giai đoạn 7"});
            this.t_GiaiDoan.Items.AddRange(new object[] {
            "Giai đoạn 1",
            "Giai đoạn 2",
            "Giai đoạn 3",
            "Giai đoạn 4",
            "Giai đoạn 5",
            "Giai đoạn 6",
            "Giai đoạn 7",
            "Không chọn"});
            this.t_GiaiDoan.Name = "t_GiaiDoan";
            this.t_GiaiDoan.Size = new System.Drawing.Size(100, 41);
            this.t_GiaiDoan.ToolTipText = "Chọn giai đoạn tác nghiệp";
            this.t_GiaiDoan.Click += new System.EventHandler(this.t_GiaiDoan_Click);
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(6, 41);
            // 
            // toolStripButton_LoaiBoDiemThua
            // 
            this.toolStripButton_LoaiBoDiemThua.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton_LoaiBoDiemThua.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_LoaiBoDiemThua.Image")));
            this.toolStripButton_LoaiBoDiemThua.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_LoaiBoDiemThua.Name = "toolStripButton_LoaiBoDiemThua";
            this.toolStripButton_LoaiBoDiemThua.Size = new System.Drawing.Size(23, 38);
            this.toolStripButton_LoaiBoDiemThua.Text = "Loại bỏ các điểm thừa";
            this.toolStripButton_LoaiBoDiemThua.Click += new System.EventHandler(this.toolStripButton_LoaiBoDiemThua_Click);
            // 
            // t_TaoVung
            // 
            this.t_TaoVung.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_TaoVung.Image = ((System.Drawing.Image)(resources.GetObject("t_TaoVung.Image")));
            this.t_TaoVung.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_TaoVung.Name = "t_TaoVung";
            this.t_TaoVung.Size = new System.Drawing.Size(23, 38);
            this.t_TaoVung.Text = "Tạo vùng cho đối tượng";
            this.t_TaoVung.Click += new System.EventHandler(this.t_TaoVung_Click);
            // 
            // t_DemMau
            // 
            this.t_DemMau.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_DemMau.Image = ((System.Drawing.Image)(resources.GetObject("t_DemMau.Image")));
            this.t_DemMau.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_DemMau.Name = "t_DemMau";
            this.t_DemMau.Size = new System.Drawing.Size(23, 38);
            this.t_DemMau.Text = "Đệm màu cho đối tượng";
            this.t_DemMau.Click += new System.EventHandler(this.t_DemMau_Click);
            // 
            // toolStripSeparator12
            // 
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new System.Drawing.Size(6, 41);
            // 
            // t_SelectObject
            // 
            this.t_SelectObject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_SelectObject.Image = ((System.Drawing.Image)(resources.GetObject("t_SelectObject.Image")));
            this.t_SelectObject.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_SelectObject.Name = "t_SelectObject";
            this.t_SelectObject.Size = new System.Drawing.Size(23, 38);
            this.t_SelectObject.Text = "Chọn đối tượng";
            this.t_SelectObject.Click += new System.EventHandler(this.t_SelectObject_Click);
            // 
            // toolStripSeparator14
            // 
            this.toolStripSeparator14.Name = "toolStripSeparator14";
            this.toolStripSeparator14.Size = new System.Drawing.Size(6, 41);
            // 
            // t_BlackColor
            // 
            this.t_BlackColor.BackColor = System.Drawing.Color.Red;
            this.t_BlackColor.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_BlackColor.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_BlackColor.Name = "t_BlackColor";
            this.t_BlackColor.Size = new System.Drawing.Size(23, 38);
            this.t_BlackColor.Text = "Chọn màu";
            this.t_BlackColor.Click += new System.EventHandler(this.t_BlackColor_Click);
            // 
            // toolStripSeparator13
            // 
            this.toolStripSeparator13.Name = "toolStripSeparator13";
            this.toolStripSeparator13.Size = new System.Drawing.Size(6, 41);
            // 
            // t_DeletePartical
            // 
            this.t_DeletePartical.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_DeletePartical.Image = ((System.Drawing.Image)(resources.GetObject("t_DeletePartical.Image")));
            this.t_DeletePartical.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_DeletePartical.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_DeletePartical.Name = "t_DeletePartical";
            this.t_DeletePartical.Size = new System.Drawing.Size(36, 38);
            this.t_DeletePartical.Text = "Xóa một phần đối tượng";
            this.t_DeletePartical.Click += new System.EventHandler(this.t_DeletePartical_Click);
            // 
            // t_DropCell
            // 
            this.t_DropCell.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_DropCell.Image = ((System.Drawing.Image)(resources.GetObject("t_DropCell.Image")));
            this.t_DropCell.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_DropCell.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_DropCell.Name = "t_DropCell";
            this.t_DropCell.Size = new System.Drawing.Size(36, 38);
            this.t_DropCell.Text = "Phá cell";
            this.t_DropCell.Click += new System.EventHandler(this.t_DropCell_Click);
            // 
            // t_Rotation
            // 
            this.t_Rotation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_Rotation.Image = ((System.Drawing.Image)(resources.GetObject("t_Rotation.Image")));
            this.t_Rotation.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_Rotation.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_Rotation.Name = "t_Rotation";
            this.t_Rotation.Size = new System.Drawing.Size(36, 38);
            this.t_Rotation.Text = "Xoay đối tượng";
            this.t_Rotation.Click += new System.EventHandler(this.t_Rotation_Click);
            // 
            // t_Mirror
            // 
            this.t_Mirror.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_Mirror.Image = ((System.Drawing.Image)(resources.GetObject("t_Mirror.Image")));
            this.t_Mirror.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_Mirror.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_Mirror.Name = "t_Mirror";
            this.t_Mirror.Size = new System.Drawing.Size(36, 38);
            this.t_Mirror.Text = "Lật đối tượng";
            this.t_Mirror.Click += new System.EventHandler(this.t_Mirror_Click);
            // 
            // t_CopyElement
            // 
            this.t_CopyElement.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_CopyElement.Image = ((System.Drawing.Image)(resources.GetObject("t_CopyElement.Image")));
            this.t_CopyElement.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_CopyElement.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_CopyElement.Name = "t_CopyElement";
            this.t_CopyElement.Size = new System.Drawing.Size(36, 38);
            this.t_CopyElement.Text = "Copy đối tượng";
            this.t_CopyElement.Click += new System.EventHandler(this.t_CopyElement_Click);
            // 
            // t_MoveElement
            // 
            this.t_MoveElement.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_MoveElement.Image = ((System.Drawing.Image)(resources.GetObject("t_MoveElement.Image")));
            this.t_MoveElement.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_MoveElement.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_MoveElement.Name = "t_MoveElement";
            this.t_MoveElement.Size = new System.Drawing.Size(36, 38);
            this.t_MoveElement.Text = "Di chuyển đối tượng";
            this.t_MoveElement.Click += new System.EventHandler(this.t_MoveElement_Click);
            // 
            // t_ScaleElement
            // 
            this.t_ScaleElement.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_ScaleElement.Image = ((System.Drawing.Image)(resources.GetObject("t_ScaleElement.Image")));
            this.t_ScaleElement.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_ScaleElement.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_ScaleElement.Name = "t_ScaleElement";
            this.t_ScaleElement.Size = new System.Drawing.Size(36, 38);
            this.t_ScaleElement.Text = "Phóng to, thu nhỏ đối tượng";
            this.t_ScaleElement.Click += new System.EventHandler(this.t_ScaleElement_Click);
            // 
            // toolStripSeparator15
            // 
            this.toolStripSeparator15.Name = "toolStripSeparator15";
            this.toolStripSeparator15.Size = new System.Drawing.Size(6, 41);
            // 
            // t_DoiMauDoiTuong
            // 
            this.t_DoiMauDoiTuong.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.t_DoiMauDoiTuong.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.t_DoiMauDoiTuong.Image = ((System.Drawing.Image)(resources.GetObject("t_DoiMauDoiTuong.Image")));
            this.t_DoiMauDoiTuong.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.t_DoiMauDoiTuong.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.t_DoiMauDoiTuong.Name = "t_DoiMauDoiTuong";
            this.t_DoiMauDoiTuong.Size = new System.Drawing.Size(38, 38);
            this.t_DoiMauDoiTuong.Text = "Đổi mày cho đối tượng";
            this.t_DoiMauDoiTuong.Click += new System.EventHandler(this.t_DoiMauDoiTuong_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 38);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripSplitButton1
            // 
            this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
            this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton1.Name = "toolStripSplitButton1";
            this.toolStripSplitButton1.Size = new System.Drawing.Size(32, 38);
            this.toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // quảnLýToolStripMenuItem1
            // 
            this.quảnLýToolStripMenuItem1.Name = "quảnLýToolStripMenuItem1";
            this.quảnLýToolStripMenuItem1.Size = new System.Drawing.Size(241, 22);
            this.quảnLýToolStripMenuItem1.Text = "Quản lý";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 61);
            this.Controls.Add(this.MainToolBar);
            this.Controls.Add(this.MainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMain";
            this.Text = "Tác nghiệp văn kiện tác chiến, quản lý và điều hành diễn tập ";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.MainToolBar.ResumeLayout(false);
            this.MainToolBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.ToolStripMenuItem mnu_ChuyendoiToado;
        private System.Windows.Forms.ToolStripMenuItem quảnLýKhuVựcTácNghiệpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem1;
    }
}
