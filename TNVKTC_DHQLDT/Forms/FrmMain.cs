using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using Bentley.UI.Controls.WinForms;
using CellBusiness;
using ChangeTrackEvents;
using ColorBusiness;
using DataBase;
using ImageTransform;
using LineStyleBusiness;
using RegEdit;
using StartBar;
using StaticObjects;
using TaoVungVaDemMau;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001A RID: 26
	public partial class FrmMain : Form
	{
		// Token: 0x06000170 RID: 368
		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		// Token: 0x06000171 RID: 369
		[DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
		private static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

		// Token: 0x06000172 RID: 370 RVA: 0x00028698 File Offset: 0x00026898
		public FrmMain()
		{
			try
			{
				this.InitializeComponent();
				base.Resize += this.FrmMain_Resize;
				this.t_DichTa.TextChanged += this.t_DichTa_TextChanged;
				this.t_GiaiDoan.TextChanged += this.t_GiaiDoan_TextChanged;
				this.t_ShowTabCell = new Timer();
				this.t_ShowTabCell.Interval = 3000;
				this.t_ShowTabCell.Tick += this.t_ShowTabCell_Tick;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00028778 File Offset: 0x00026978
		private void t_GiaiDoan_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.t_GiaiDoan_SelectedIndexChanged(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000287AC File Offset: 0x000269AC
		private void t_DichTa_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.t_DichTa_SelectedIndexChanged(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001FD50 File Offset: 0x0001DF50
		private void t_ConvertElementTo3DObject_Tick(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000287E0 File Offset: 0x000269E0
		public bool Init()
		{
			bool result;
			try
			{
				 StaticObjects.DefineObject.MicroApp = new ApplicationClass();
				if ( StaticObjects.DefineObject.MicroApp == null)
				{
					MessageBox.Show("Không khởi tạo được MicroStation Application", "Khởi tạo chương trình chính gặp sự cố", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					 StaticObjects.DefineObject.MicroApp.Quit();
					result = false;
				}
				else
				{
					StaticObjects.DefineObject.handle = FrmMain.FindWindow(null,  StaticObjects.DefineObject.MicroApp.Caption);
					StaticObjects.DefineObject.Handle = Control.FromHandle(StaticObjects.DefineObject.handle);
					DefineObject.convert.showdialogwait = false;
					RegEdit.RegEdit regEdit = new RegEdit.RegEdit();
					 StaticObjects.DefineObject.DirectoryInstall = regEdit.GetDir();
					if ( StaticObjects.DefineObject.DirectoryInstall == null ||  StaticObjects.DefineObject.DirectoryInstall.Trim() == "")
					{
						MessageBox.Show("Không tìm thấy thư mục cài đặt", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						result = false;
					}
					else if (!StaticObjects.DefineObject.cDataBase.Init( StaticObjects.DefineObject.DirectoryInstall))
					{
						MessageBox.Show("Không kết nối được với cơ sở dữ liệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						result = false;
					}
					else
					{
						StaticObjects.DefineObject.Conn = StaticObjects.DefineObject.cDataBase.Conn;
						StaticObjects.DefineObject.cThuMuc = new ThuMucCaiDat(StaticObjects.DefineObject.cDataBase.Conn);
						 StaticObjects.DefineObject.cBangLenh = new BangLenh(StaticObjects.DefineObject.cDataBase.Conn);
						StaticObjects.DefineObject.cShowTab = new ShowTabControl(StaticObjects.DefineObject.cDataBase.Conn);
						 StaticObjects.DefineObject.cVungTacNgiep = new KhuVucTacNghiep(StaticObjects.DefineObject.cDataBase.Conn);
						StaticObjects.DefineObject.cMauTheoGiaiDoan = new MauTheoGiaiDoan(StaticObjects.DefineObject.cDataBase.Conn);
						StaticObjects.DefineObject.cBangMau = new BangMau(StaticObjects.DefineObject.cDataBase.Conn);
						ColorBusiness.ColorBusiness colorBusiness = new ColorBusiness.ColorBusiness();
						int num =colorBusiness.CheckColor();
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayMauChinh(ref StaticObjects.DefineObject.MauChinh_Ta, ref  StaticObjects.DefineObject.MauChinh_Dich);
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan1(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayMauBinhChung(ref StaticObjects.DefineObject.MauBinhChung);
						string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
						char[] separator = new char[]
						{
							'.'
						};
						string[] array = text.Split(separator);
						if (array.Length >= 2)
						{
							text = "";
							for (int i = 0; i < array.Length - 1; i++)
							{
								if (text == "")
								{
									text = array[i];
								}
								else
								{
									text = text + "." + array[i];
								}
							}
						}
						string text2 = string.Concat(new string[]
						{
							 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
							"\\",
							text,
							"\\",
							 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
							".Zone"
						});
						text2 = text2.Replace("\\\\", "\\");
						if (!Directory.Exists( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text))
						{
							Directory.CreateDirectory( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text);
						}
						if (!File.Exists(text2))
						{
							string text3 =  StaticObjects.DefineObject.DirectoryInstall + "\\LechToaDo.zone";
							text3 = text3.Replace("\\\\", "\\");
							File.Copy(text3, text2, true);
						}
						try
						{
							ElementMicroStationToObjectSkyLine elementMicroStationToObjectSkyLine = new ElementMicroStationToObjectSkyLine();
							elementMicroStationToObjectSkyLine.MoFileDoLech(text2);
							 StaticObjects.DefineObject.KinhTuyenTruc = elementMicroStationToObjectSkyLine.kinhtuyen;
							 StaticObjects.DefineObject.Zone = elementMicroStationToObjectSkyLine.zone;
							 StaticObjects.DefineObject.TrungBinhLechX = elementMicroStationToObjectSkyLine.LechTrungBinhX;
							 StaticObjects.DefineObject.TrungBinhLechY = elementMicroStationToObjectSkyLine.LechTrungBinhY;
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
						DefineObject.ChangeTracker = new ChangeTrackEvents.ChangeTrackEvents();
						 StaticObjects.DefineObject.MicroApp.AddChangeTrackEventsHandler(DefineObject.ChangeTracker);
						FrmWait frmWait = new FrmWait();
						frmWait.Init(7);
						frmWait.Show(StaticObjects.DefineObject.Handle);
						frmWait.SetValue(1);
						 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("MDL KEYIN BENTLEY.VIEWATTRIBUTESDIALOG,VAD VIEWATTRIBUTESDIALOG SETATTRIBUTE 0 Fill True");
						frmWait.SetValue(2);
						LoadLineStyle loadLineStyle = new LoadLineStyle();
						frmWait.SetValue(3);
						if (!loadLineStyle.CheckLineStyle_HDTCHIEN())
						{
							text = string.Concat(new object[]
							{
								'"',
								 StaticObjects.DefineObject.DirectoryInstall,
								"\\LineStyle\\HDTCHIEN.RSC",
								'"'
							});
							text = text.Replace("\\\\", "\\");
							loadLineStyle.LoadLineStyleFromFile(text);
						}
						frmWait.SetValue(4);
						frmWait.SetValue(5);
						if (!loadLineStyle.CheckLineStyle_HVLQ())
						{
							text = string.Concat(new object[]
							{
								'"',
								 StaticObjects.DefineObject.DirectoryInstall,
								"\\LineStyle\\HVLQ.RSC",
								'"'
							});
							text = text.Replace("\\\\", "\\");
							loadLineStyle.LoadLineStyleFromFile(text);
						}
						frmWait.SetValue(6);
						frmWait.SetValue(7);
						frmWait.SetValue(7);
						frmWait.ExitProg();
						Screen primaryScreen = Screen.PrimaryScreen;
						int width = primaryScreen.WorkingArea.Width;
						int height = primaryScreen.WorkingArea.Height;
						base.Width = width;
						base.Height = 99;
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Khởi tạo chương trình chính gặp sự cố", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00028D70 File Offset: 0x00026F70
		private void t_GiaiDoan_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.t_GiaiDoan.SelectedIndex < 0 || this.t_GiaiDoan.SelectedIndex > 7 || this.t_GiaiDoan.Text.Trim() == "")
				{
					this.t_GiaiDoan.SelectedIndex = 0;
					StaticObjects.DefineObject.GiaiDoan = 0;
				}
				else
				{
					switch (this.t_GiaiDoan.SelectedIndex)
					{
					case 0:
						StaticObjects.DefineObject.GiaiDoan = 0;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan1(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 1:
						StaticObjects.DefineObject.GiaiDoan = 1;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan2(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 2:
						StaticObjects.DefineObject.GiaiDoan = 2;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan3(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 3:
						StaticObjects.DefineObject.GiaiDoan = 3;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan4(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 4:
						StaticObjects.DefineObject.GiaiDoan = 4;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan5(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 5:
						StaticObjects.DefineObject.GiaiDoan = 5;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan6(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 6:
						StaticObjects.DefineObject.GiaiDoan = 6;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan7(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					case 7:
						StaticObjects.DefineObject.DemMau = false;
						break;
					default:
						this.t_GiaiDoan.SelectedIndex = 0;
						StaticObjects.DefineObject.GiaiDoan = 0;
						StaticObjects.DefineObject.DemMau = true;
						StaticObjects.DefineObject.cMauTheoGiaiDoan.LayGiaiDoan1(ref StaticObjects.DefineObject.MauDem_Ta, ref  StaticObjects.DefineObject.MauDem_Dich);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00028F8C File Offset: 0x0002718C
		private void t_DichTa_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.t_DichTa.SelectedIndex < 0 || this.t_DichTa.SelectedIndex > 2 || this.t_DichTa.Text.Trim() == "")
				{
					this.t_DichTa.SelectedIndex = 0;
					StaticObjects.DefineObject.DichTa = 1;
				}
				else if (this.t_DichTa.Text.Trim() == "Ta")
				{
					StaticObjects.DefineObject.DichTa = 1;
				}
				else if (this.t_DichTa.Text.Trim() == "Địch")
				{
					StaticObjects.DefineObject.DichTa = 2;
				}
				else if (this.t_DichTa.Text.Trim() == "Binh chủng")
				{
					StaticObjects.DefineObject.DichTa = 3;
				}
				else if (this.t_DichTa.Text.Trim() == "Không chọn")
				{
					StaticObjects.DefineObject.MauVe = false;
				}
				else
				{
					this.t_DichTa.SelectedIndex = 0;
					StaticObjects.DefineObject.DichTa = 1;
					StaticObjects.DefineObject.MauVe = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00029104 File Offset: 0x00027304
		private void FrmMain_Resize(object sender, EventArgs e)
		{
			try
			{
				base.Height = 90;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00029154 File Offset: 0x00027354
		private void FrmMain_Load(object sender, EventArgs e)
		{
			try
			{
				this.t_DichTa.SelectedIndex = 0;
				this.t_GiaiDoan.SelectedIndex = 0;
				this.Init();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000291BC File Offset: 0x000273BC
		private void mnu_QuanLyMauSac_Click(object sender, EventArgs e)
		{
			try
			{
				new FrmSetColor( StaticObjects.DefineObject.MicroApp, StaticObjects.DefineObject.cMauTheoGiaiDoan)
				{
					MicroApp =  StaticObjects.DefineObject.MicroApp
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002069 File Offset: 0x00000269
		private void t_DichTa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00029224 File Offset: 0x00027424
		private void t_ShowControl_Click(object sender, EventArgs e)
		{
			try
			{
				if (!StaticObjects.DefineObject.ShowTableSymbol)
				{
					StaticObjects.DefineObject.ShowTableSymbol = true;
				}
				else
				{
					StaticObjects.DefineObject.ShowTableSymbol = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00029288 File Offset: 0x00027488
		private void mnu_UpdateColor_ToProgram_Click(object sender, EventArgs e)
		{
			try
			{
				ColorBusiness.ColorBusiness colorBusiness = new ColorBusiness.ColorBusiness();
				if (MessageBox.Show("Bạn có muốn chắc là tải lại bảng màu từ cơ sở dữ liệu không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					if (colorBusiness.UpdateToProgram())
					{
						MessageBox.Show("Cập nhật bảng màu từ cơ sở dữ liệu vào phần mềm vẽ thành công", "thông báo");
					}
					else
					{
						MessageBox.Show("Cập nhật bảng màu từ cơ sở dữ liệu vào phần mềm vẽ không thành công", "thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00029328 File Offset: 0x00027528
		private void mnu_UpdateColor_ToDataBase_Click(object sender, EventArgs e)
		{
			try
			{
				ColorBusiness.ColorBusiness colorBusiness = new ColorBusiness.ColorBusiness();
				if (MessageBox.Show("Bạn có muốn chắc là cấp nhật dữ liệu từ chương trình vẽ vào cơ sở dữ liệu không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					if (colorBusiness.UpdateToDataBase())
					{
						MessageBox.Show("Cập nhật bảng màu từ phần mềm vẽ vào cơ sở dữ liệu thành công", "thông báo");
					}
					else
					{
						MessageBox.Show("Cập nhật bảng màu từ phần mềm vẽ vào cơ sở dữ liệu không thành công", "thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000293C8 File Offset: 0x000275C8
		private void mnu_QuanLyKhuVuTacNghiep_Click(object sender, EventArgs e)
		{
			try
			{
				new FrmDatVungTacChien
				{
					MicroApp =  StaticObjects.DefineObject.MicroApp,
					cVungTacNgiep =  StaticObjects.DefineObject.cVungTacNgiep
				}.Show(this);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00029434 File Offset: 0x00027634
		private void mnu_HideStart_Click(object sender, EventArgs e)
		{
			try
			{
				StartBarBusiness startBarBusiness = new StartBarBusiness();
				startBarBusiness.SetHide();
				if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show && DefineObject.frmTabCell.state == 4)
				{
					this.t_ShowTabCell.Enabled = true;
					this.t_ShowTabCell.Start();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000294D0 File Offset: 0x000276D0
		private void mnu_ShowStart_Click(object sender, EventArgs e)
		{
			try
			{
				StartBarBusiness startBarBusiness = new StartBarBusiness();
				startBarBusiness.SetShow();
				if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show && DefineObject.frmTabCell.state == 4)
				{
					this.t_ShowTabCell.Enabled = true;
					this.t_ShowTabCell.Start();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0002956C File Offset: 0x0002776C
		private void mnu_DanhSachDoiTuong_Click(object sender, EventArgs e)
		{
			try
			{
				FrmListObjects frmListObjects = new FrmListObjects();
				frmListObjects.Show(this);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000295C0 File Offset: 0x000277C0
		private void mnu_ShowTop_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmTabCell == null)
				{
					DefineObject.frmTabCell = new FrmTabCell(1, Screen.PrimaryScreen.Bounds.Width, 100, 0, 28, 28);
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 1;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && !DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 1;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 1;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.ShowForm();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00029770 File Offset: 0x00027970
		private void mnu_ShowButtom_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmTabCell == null)
				{
					DefineObject.frmTabCell = new FrmTabCell(4, Screen.PrimaryScreen.Bounds.Width, 100, 0, 28, 28);
					DefineObject.frmTabCell.top = base.Height;
					DefineObject.frmTabCell.state = 4;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && !DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = base.Height;
					DefineObject.frmTabCell.state = 4;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = base.Height;
					DefineObject.frmTabCell.state = 4;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.ShowForm();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00029930 File Offset: 0x00027B30
		private void mnu_ShowLeft_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmTabCell == null)
				{
					DefineObject.frmTabCell = new FrmTabCell(2, 100, Screen.PrimaryScreen.Bounds.Height, 0, 28, 28);
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 2;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && !DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 2;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 2;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.ShowForm();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00029AE0 File Offset: 0x00027CE0
		private void mnu_ShowRight_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmTabCell == null)
				{
					DefineObject.frmTabCell = new FrmTabCell(2, 100, Screen.PrimaryScreen.Bounds.Height, 0, 28, 28);
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 3;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && !DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 3;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.Show(this);
					DefineObject.frmTabCell.ShowForm();
				}
				else if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show)
				{
					DefineObject.frmTabCell.top = 0;
					DefineObject.frmTabCell.state = 3;
					DefineObject.frmTabCell.height = 100;
					DefineObject.frmTabCell.IconWidth = 28;
					DefineObject.frmTabCell.IconHeight = 28;
					DefineObject.frmTabCell.ShowForm();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00029C90 File Offset: 0x00027E90
		private void t_TaoVung_Click(object sender, EventArgs e)
		{
			try
			{
				TaoVung taoVung = new TaoVung();
				FrmChonLucNet frmChonLucNet = new FrmChonLucNet();
				frmChonLucNet.ShowDialog();
				if (!frmChonLucNet.isCancel)
				{
					taoVung.KhoangCach = frmChonLucNet.Result;
					taoVung.ThamSo = frmChonLucNet.ThamSo;
					taoVung.TaoVungDoiTuong();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00029D18 File Offset: 0x00027F18
		private void t_DemMau_Click(object sender, EventArgs e)
		{
			try
			{
				DemMau demMau = new DemMau();
				FrmChonLucNet frmChonLucNet = new FrmChonLucNet();
				frmChonLucNet.ShowDialog();
				if (!frmChonLucNet.isCancel)
				{
					demMau.KhoangCach = frmChonLucNet.Result;
					if (StaticObjects.DefineObject.DichTa == 1)
					{
						demMau.MauDem = StaticObjects.DefineObject.MauDem_Ta;
					}
					else if (StaticObjects.DefineObject.DichTa == 2)
					{
						demMau.MauDem =  StaticObjects.DefineObject.MauDem_Dich;
					}
					else
					{
						demMau.MauDem = StaticObjects.DefineObject.MauDem_Ta;
					}
					demMau.ThamSo = frmChonLucNet.ThamSo;
					demMau.DemMauDoiTuong();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00029DE8 File Offset: 0x00027FE8
		private void t_ShowTabCell_Tick(object sender, EventArgs e)
		{
			try
			{
				this.t_ShowTabCell.Enabled = false;
				this.t_ShowTabCell.Stop();
				if (DefineObject.frmTabCell != null && DefineObject.frmTabCell.show && DefineObject.frmTabCell.state == 4)
				{
					DefineObject.frmTabCell.ShowForm();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00029E80 File Offset: 0x00028080
		private void mnu_DatKyHieuBangLenh_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.dlgDatCellBangLenh == null || !DefineObject.dlgDatCellBangLenh.isShow)
				{
					DefineObject.dlgDatCellBangLenh = new FrmDatCellBangLenh();
					DefineObject.dlgDatCellBangLenh.Show(this);
				}
				else
				{
					DefineObject.dlgDatCellBangLenh.Select();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002397 File Offset: 0x00000597
		private void mnu_TaoVung_Click(object sender, EventArgs e)
		{
			this.t_TaoVung_Click(sender, e);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000023A3 File Offset: 0x000005A3
		private void mnu_DemMau_Click(object sender, EventArgs e)
		{
			this.t_DemMau_Click(sender, e);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00029F08 File Offset: 0x00028108
		private void mnu_NhayDenToaDo_RutGon_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmGoToXY == null || !DefineObject.frmGoToXY.isShow)
				{
					DefineObject.frmGoToXY = new FrmGoToXY();
					DefineObject.frmGoToXY.Show(this);
				}
				else
				{
					DefineObject.frmGoToXY.Select();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00029F90 File Offset: 0x00028190
		private void mnu_NhayDenToaDo_DayDu_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmGoToFullXY == null || !DefineObject.frmGoToFullXY.isShow)
				{
					DefineObject.frmGoToFullXY = new FrmGoToFullXY();
					DefineObject.frmGoToFullXY.Show(this);
				}
				else
				{
					DefineObject.frmGoToFullXY.Select();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0002A018 File Offset: 0x00028218
		private void mnu_XacDinhToaDo_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("dialog toolbox -541 toggle; Label Point Coordinate");
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0002A058 File Offset: 0x00028258
		private void mnu_KHTD_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "td";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "td";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Activate();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0002A10C File Offset: 0x0002830C
		private void t_SelectObject_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("choose element");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0002A168 File Offset: 0x00028368
		private void t_BlackColor_Click(object sender, EventArgs e)
		{
			try
			{
				int top = base.Top + this.MainToolBar.Bottom + 15;
				int left = base.Left + 350;
				FrmColorTable frmColorTable = new FrmColorTable();
				frmColorTable.SetPostionShow(top, left);
				frmColorTable.ShowDialog();
				if (!frmColorTable.isCacel)
				{
					 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = frmColorTable.Result;
					 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("change color element");
					 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("choose none");
					this.t_BlackColor.BackColor = frmColorTable.MauThayThe;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0002A248 File Offset: 0x00028448
		private void t_RedColor_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("change color element");
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("choose none");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0002A2D0 File Offset: 0x000284D0
		private void t_BlueColor_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("change color element");
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("choose none");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0002A358 File Offset: 0x00028558
		private void t_DeletePartical_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("trim break");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0002A3B4 File Offset: 0x000285B4
		private void t_DropCell_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("drop element");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0002A410 File Offset: 0x00028610
		private void t_Rotation_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("rotate icon");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0002A46C File Offset: 0x0002866C
		private void t_Mirror_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("mirror icon");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0002A4C8 File Offset: 0x000286C8
		private void t_CopyElement_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("copy icon");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0002A524 File Offset: 0x00028724
		private void t_MoveElement_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("move icon");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0002A580 File Offset: 0x00028780
		private void t_ScaleElement_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("scale icon");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0002A5DC File Offset: 0x000287DC
		private void hànhĐộngTácChiếnToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "hdtc";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "hdtc";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Activate();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0002A690 File Offset: 0x00028890
		private void mnu_SoChiHuyTa_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "sch\\ta";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "sch\\ta";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Activate();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0002A744 File Offset: 0x00028944
		private void mnu_SoChiHuyDich_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "sch\\dich";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "sch\\dich";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0002A7F8 File Offset: 0x000289F8
		private void mnu_SoChiHuyBinhChung_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "sch\\bc";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "sch\\bc";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0002A8AC File Offset: 0x00028AAC
		private void mnu_SoChiHuyPhiaTruoc_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "sch\\pt";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "sch\\pt";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0002A960 File Offset: 0x00028B60
		private void mnu_SoChiHuyPhiaSau_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "sch\\ps";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "sch\\ps";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0002AA14 File Offset: 0x00028C14
		private void mnu_TangThietGiap_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "ttg";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "ttg";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0002AAC8 File Offset: 0x00028CC8
		private void mnu_PhaoBinh_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "pb";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "pb";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0002AB7C File Offset: 0x00028D7C
		private void mnu_PhongKhong_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "pk";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "pk";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0002AC30 File Offset: 0x00028E30
		private void mnu_KhongQuan_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "kq";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "kq";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0002ACE4 File Offset: 0x00028EE4
		private void mnu_TrinhSat_QuanBao_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "ts";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "ts";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0002AD98 File Offset: 0x00028F98
		private void mnu_DacCong_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "dc";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "dc";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0002AE4C File Offset: 0x0002904C
		private void mnu_HaiQuan_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "hq";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "hq";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0002AF00 File Offset: 0x00029100
		private void mnu_ThongTin_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "tt";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "tt";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0002AFB4 File Offset: 0x000291B4
		private void mnu_TacChienDienTu_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "tcdt";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "tcdt";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0002B068 File Offset: 0x00029268
		private void mnu_CongBinh_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "cb";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "cb";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0002B11C File Offset: 0x0002931C
		private void mnu_HoaHoc_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "hh";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "hh";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0002B1D0 File Offset: 0x000293D0
		private void mnu_QuanSuDiaPhuong_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "dp";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "dp";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0002B284 File Offset: 0x00029484
		private void mnu_DuBiDongVien_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "dbdv";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "dbdv";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0002B338 File Offset: 0x00029538
		private void mnu_BoDoiBienPhong_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "bp";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "bp";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0002B3EC File Offset: 0x000295EC
		private void mnu_BaoLoanLatDo_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "bl";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "bl";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0002B4A0 File Offset: 0x000296A0
		private void mnu_HauCan_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "hc";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "hc";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0002B554 File Offset: 0x00029754
		private void mnu_KyThuat_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "kt";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "kt";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0002B608 File Offset: 0x00029808
		private void mnu_QuanY_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "qy";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "qy";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0002B6BC File Offset: 0x000298BC
		private void mnu_CuuHoCuuNan_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "chcn";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "chcn";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0002B770 File Offset: 0x00029970
		private void mnu_TruongBanThaoTruongHuanLuyen_Click(object sender, EventArgs e)
		{
			try
			{
				if (DefineObject.frmViewCell == null || !DefineObject.frmViewCell.show)
				{
					FrmShowKHQS frmShowKHQS = new FrmShowKHQS();
					frmShowKHQS.ThuMuc = "tbtthl";
					frmShowKHQS.LoadCell(true);
					frmShowKHQS.Show(this);
					DefineObject.dlgShowCell = frmShowKHQS;
				}
				else
				{
					DefineObject.frmViewCell.ThuMuc = "tbtthl";
					DefineObject.frmViewCell.LoadCell(false);
					DefineObject.frmViewCell.Show(this);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0002B824 File Offset: 0x00029A24
		private void mnu_HuongTienCongChuYeu_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HuongTienCongChuYeu");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0002B87C File Offset: 0x00029A7C
		private void mnu_HuongTienCongChuYeu_ChienThuat_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HuongTienCongChuYeuCapChienThuat");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0002B8D4 File Offset: 0x00029AD4
		private void mnu_HuongTienCongThuYeu_NetDut_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HuongTienCongThuYeu_NetDut");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0002B92C File Offset: 0x00029B2C
		private void mnu_HuongTienCongThuYeu_NetManh_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HuongTienCongThuYeu_NetManh");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0002B984 File Offset: 0x00029B84
		private void mnu_HangRaoDayThepGaiBungNhung_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoDayThepGaiBungNhung");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0002B9DC File Offset: 0x00029BDC
		private void mnu_HangRaoVuongChan_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoVuongChan");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0002BA34 File Offset: 0x00029C34
		private void mnu_HangRaoThepGai_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoThepGai");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0002BA8C File Offset: 0x00029C8C
		private void mnu_HangRaoKemGai_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoKemGai");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0002BAE4 File Offset: 0x00029CE4
		private void mnu_HangRaoCayDo1_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoCayDo1");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0002BB3C File Offset: 0x00029D3C
		private void mnu_HangRaoCayDo2_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoCayDo2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0002BB94 File Offset: 0x00029D94
		private void mnu_HangRaoCayDoCoMin1_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoCayDoCoMin1");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0002BBEC File Offset: 0x00029DEC
		private void mnu_HangRaoCayDoCoMin2_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HangRaoCayDoCoMin2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0002BC44 File Offset: 0x00029E44
		private void mnu_HaoChongTang_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HaoChongTang");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0002BC9C File Offset: 0x00029E9C
		private void mnu_HaoChongBoBinh_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("HaoChongBoBinh");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0002BCF4 File Offset: 0x00029EF4
		private void mnu_DayHuuTuyenDien_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("DayHuuTuyen");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0002BD4C File Offset: 0x00029F4C
		private void mnu_CapDaChien_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("CapDaChienDuongDai");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0002BDA4 File Offset: 0x00029FA4
		private void mnu_RaDaPhatHienKhongLienTuc_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RaDaPhatHienKhongLienTuc");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0002BDFC File Offset: 0x00029FFC
		private void mnu_RanhGioiQuocGia_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("BienGioiQuocGia");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0002BE54 File Offset: 0x0002A054
		private void mnu_RanhGioiTinh_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RanhGioi2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0002BEAC File Offset: 0x0002A0AC
		private void mnu_RanhGioiHuyen_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RanhGioiHuyen");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0002BF04 File Offset: 0x0002A104
		private void mnu_RanhGioiXa_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RanhGioiXa");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0002BF5C File Offset: 0x0002A15C
		private void mnu_RanhGioi1_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RanhGioi6");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0002BE54 File Offset: 0x0002A054
		private void mnu_RanhGioi2_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("RanhGioi2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
		private void mnu_GioiHanKhuVucHiepDong_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("GioiHanKhuVucHiepDongChienDau");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0002C00C File Offset: 0x0002A20C
		private void mnu_DuongOngDanXangDau_CoDinh_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("DuongDanOngXangDauCoDinh");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0002C064 File Offset: 0x0002A264
		private void mnu_DuongOngDanXangDau_DaChien_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("DuongDanOngXangDauDaChien");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0002C0BC File Offset: 0x0002A2BC
		private void mnu_DoiHinhHanhQuan_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("DoiHinhHanhQuan");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0002C114 File Offset: 0x0002A314
		private void mnu_CanCuChienDau_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("CanCuChienDau");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0002C16C File Offset: 0x0002A36C
		private void mnu_CuaMo_Click(object sender, EventArgs e)
		{
			try
			{
				ShowLineStyle showLineStyle = new ShowLineStyle();
				showLineStyle.Show("CuaMo");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0002C1C4 File Offset: 0x0002A3C4
		private void mnu_About_Click(object sender, EventArgs e)
		{
			AboutBox1 aboutBox = new AboutBox1();
			aboutBox.ShowDialog(this);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0002C1E0 File Offset: 0x0002A3E0
		private void mnu_ShowLineStyleControl_Click(object sender, EventArgs e)
		{
			if (!StaticObjects.DefineObject.ShowLineStyleControl)
			{
				StaticObjects.DefineObject.ShowLineStyleControl = true;
				this.mnu_ShowLineStyleControl.Text = "Ẩn bảng điều khiển kiểu đường quân sự";
			}
			else
			{
				StaticObjects.DefineObject.ShowLineStyleControl = false;
				this.mnu_ShowLineStyleControl.Text = "Hiện bảng điều khiển kiểu đường quân sự";
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0002C22C File Offset: 0x0002A42C
		private void mnu_NamAnh_Click(object sender, EventArgs e)
		{
			Transform transform = new Transform();
			transform.RunImageTransform(this);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0002C248 File Offset: 0x0002A448
		private void testImageToolStripMenuItem_Click(object sender, EventArgs e)
		{
			ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
			selectedElements.MoveNext();
			Element[] array = new Element[]
			{
				selectedElements.Current
			};
			selectedElements.MoveNext();
			Element[] array2 = new Element[]
			{
				selectedElements.Current
			};
			ElementEnumerator regionDifference =  StaticObjects.DefineObject.MicroApp.GetRegionDifference(ref array2, ref array, null, MsdFillMode.NotFilled);
			while (regionDifference.MoveNext())
			{
				Element element = regionDifference.Current;
				element.Color = 3;
				regionDifference.Current.Redraw(MsdDrawingMode.Normal);
				 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(regionDifference.Current);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0002C2E8 File Offset: 0x0002A4E8
		private void mnu_DatKhoGiay_Click(object sender, EventArgs e)
		{
			FrmDatKhoGiay frmDatKhoGiay = new FrmDatKhoGiay();
			frmDatKhoGiay.Show(this);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002069 File Offset: 0x00000269
		private void mnu_ChuyenSang3D_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002069 File Offset: 0x00000269
		private void mnu_DatCacDiemChuan_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0002C304 File Offset: 0x0002A504
		private void mnu_ChuyenDiemChuanSangSkyLine_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "File bản đồ 3D|*.fly; *.mpt";
				openFileDialog.Title = "Mở file bản đồ 3D";
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					new ConvertTo3D
					{
						FileBanDo = openFileDialog.FileName
					}.Show(this);
				}
				else
				{
					MessageBox.Show("Không mở được file bản đồ 3D", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00002069 File Offset: 0x00000269
		private void mnu_ChuanHoa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0002C390 File Offset: 0x0002A590
		private void mnu_DatDiemChuan_Click(object sender, EventArgs e)
		{
			try
			{
				CellBusiness.LoadCell loadCell = new CellBusiness.LoadCell();
				if (!loadCell.LoadThuVienCellDiemChuan())
				{
					MessageBox.Show("Không tải được thư viện điểm chuẩn", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
					 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("ac= DiemChuan; set item toolsettings actvxscale=0.2; set item toolsettings celltruescaletoggle=1; aa=0");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0002C420 File Offset: 0x0002A620
		private void mnu_ChuyenSangSKL_Click(object sender, EventArgs e)
		{
			try
			{
				ConvertTo3D convertTo3D = new ConvertTo3D();
				DefineObject.dlgConvert = convertTo3D;
				convertTo3D.Show(this);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Chuyến sang 3D gặp sự cố: " + ex.Message, "Thông báo lỗ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0002C47C File Offset: 0x0002A67C
		private void toolStripButton_LoaiBoDiemThua_Click(object sender, EventArgs e)
		{
			try
			{
				new TaoVung
				{
					KhoangCach = 20.0,
					ThamSo = 10.0
				}.LoaiBoCacDiem();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002069 File Offset: 0x00000269
		private void t_GiaiDoan_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000023AF File Offset: 0x000005AF
		public void TestParen()
		{
			MessageBox.Show("Testparen");
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002069 File Offset: 0x00000269
		private void thanhStartToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0002C4F0 File Offset: 0x0002A6F0
		private void mnu_ChuyenFont_Click(object sender, EventArgs e)
		{
			try
			{
				FrmChuyenFont frmChuyenFont = new FrmChuyenFont();
				frmChuyenFont.Show(this);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0002C528 File Offset: 0x0002A728
		private void t_DoiMauDoiTuong_Click(object sender, EventArgs e)
		{
			try
			{
				ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				while (selectedElements.MoveNext())
				{
					Element element = selectedElements.Current;
					arrayList.Add(element.ID);
					if (selectedElements.Current.Type == MsdElementType.CellHeader)
					{
						ElementEnumerator subElements = selectedElements.Current.AsCellElement().GetSubElements();
						while (subElements.MoveNext())
						{
							bool flag = false;
							for (int i = 0; i < arrayList2.Count; i++)
							{
								if (arrayList2[i].ToString() == subElements.Current.Color.ToString())
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								arrayList2.Add(subElements.Current.Color);
							}
						}
					}
					else
					{
						bool flag = false;
						for (int i = 0; i < arrayList2.Count; i++)
						{
							if (arrayList2[i].ToString() == selectedElements.Current.Color.ToString())
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							arrayList2.Add(selectedElements.Current.Color);
						}
					}
				}
				if (arrayList2.Count > 0)
				{
					new FrmDoiMauChoElement
					{
						arrColor = arrayList2,
						IdElement = arrayList
					}.ShowDialog(this);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0002C708 File Offset: 0x0002A908
		private void timer_DichTa_Tick(object sender, EventArgs e)
		{
			try
			{
				this.t_DichTa_SelectedIndexChanged(null, null);
				this.t_GiaiDoan_SelectedIndexChanged(null, null);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x04000102 RID: 258
		private Timer t_ShowTabCell = new Timer();
	}
}
