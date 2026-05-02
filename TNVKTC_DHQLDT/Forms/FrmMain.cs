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
	public partial class FrmMain : Form
	{
		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
		private static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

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

		private void t_GiaiDoan_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.t_GiaiDoan_SelectedIndexChanged(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private void t_DichTa_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.t_DichTa_SelectedIndexChanged(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private void t_ConvertElementTo3DObject_Tick(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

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

		private void t_DichTa_Click(object sender, EventArgs e)
		{
		}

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

		private void mnu_TaoVung_Click(object sender, EventArgs e)
		{
			this.t_TaoVung_Click(sender, e);
		}

		private void mnu_DemMau_Click(object sender, EventArgs e)
		{
			this.t_DemMau_Click(sender, e);
		}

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

		private void mnu_XacDinhToaDo_Click(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("dialog toolbox -541 toggle; Label Point Coordinate");
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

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

		private void mnu_About_Click(object sender, EventArgs e)
		{
			AboutBox1 aboutBox = new AboutBox1();
			aboutBox.ShowDialog(this);
		}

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

		private void mnu_NamAnh_Click(object sender, EventArgs e)
		{
			Transform transform = new Transform();
			transform.RunImageTransform(this);
		}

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

		private void mnu_DatKhoGiay_Click(object sender, EventArgs e)
		{
			FrmDatKhoGiay frmDatKhoGiay = new FrmDatKhoGiay();
			frmDatKhoGiay.Show(this);
		}

		private void mnu_ChuyenSang3D_Click(object sender, EventArgs e)
		{
		}

		private void mnu_DatCacDiemChuan_Click(object sender, EventArgs e)
		{
		}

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

		private void mnu_ChuanHoa_Click(object sender, EventArgs e)
		{
		}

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

		private void t_GiaiDoan_Click(object sender, EventArgs e)
		{
		}

		public void TestParen()
		{
			MessageBox.Show("Testparen");
		}

		private void thanhStartToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void mnu_ChuyenFont_Click(object sender, EventArgs e)
		{
			try
			{
				FrmChuyenFont frmChuyenFont = new FrmChuyenFont();
				frmChuyenFont.Show(this);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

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

		private void timer_DichTa_Tick(object sender, EventArgs e)
		{
			try
			{
				this.t_DichTa_SelectedIndexChanged(null, null);
				this.t_GiaiDoan_SelectedIndexChanged(null, null);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private Timer t_ShowTabCell = new Timer();

        private void mnu_ChuyendoiToado_Click(object sender, EventArgs e)
        {
            try
            {
                new FrmThongTinChuyenDoi().Show(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            
        }

      
    }
}
