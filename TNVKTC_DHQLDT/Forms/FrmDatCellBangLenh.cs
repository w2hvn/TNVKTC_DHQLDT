using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using DrawCells;
using MaHoaDuLieu;
using NumberBusiness;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000011 RID: 17
	public partial class FrmDatCellBangLenh : Form
	{
		// Token: 0x06000110 RID: 272 RVA: 0x00002219 File Offset: 0x00000419
		public FrmDatCellBangLenh()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmDatCellBangLenh_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00020994 File Offset: 0x0001EB94
		protected bool LoadInofCell(string FileCell)
		{
			bool result;
			try
			{
				 StaticObjects.DefineObject.MicroApp.AttachCellLibrary(FileCell, MsdConversionMode.Always);
				if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000209F8 File Offset: 0x0001EBF8
		private void DatCell(string FileCell, string CellName, string ToaDo, string GiaiDoan)
		{
			try
			{
				CheckData checkData = new CheckData();
				if (ToaDo.Trim() == "")
				{
					MessageBox.Show("Chưa nhập tọa độ để đặt ký hiệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!checkData.CheckNumber(ToaDo))
				{
					MessageBox.Show("Thông số về tọa độ không chính xác", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string number2;
					string number = number2 = "0";
					TextBox textBox = new TextBox();
					textBox.Text = ToaDo;
					if (! StaticObjects.DefineObject.cVungTacNgiep.LayToaDoDayDuTrongKhuVucTacNghiep(textBox, ref number2, ref number))
					{
						MessageBox.Show("Tọa độ không nằm trong khu vực tác nghiệp", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						Point3d point3d = default(Point3d);
						point3d.X = ConvertNumber.ConvertToDouble(number2);
						point3d.Y = ConvertNumber.ConvertToDouble(number);
						point3d.Z = 0.0;
						Point3d point3d2 = default(Point3d);
						point3d2.X = 0.07;
						point3d2.Y = 0.07;
						point3d2.Z = 1.0;
						Matrix3d matrix3d = default(Matrix3d);
						matrix3d.RowX = default(Point3d);
						matrix3d.RowY = default(Point3d);
						matrix3d.RowZ = default(Point3d);
						matrix3d.RowX.X = 1.0;
						matrix3d.RowX.Y = 0.0;
						matrix3d.RowX.Z = 0.0;
						matrix3d.RowY.X = 0.0;
						matrix3d.RowY.Y = 1.0;
						matrix3d.RowY.Z = 0.0;
						matrix3d.RowZ.X = 0.0;
						matrix3d.RowZ.Y = 0.0;
						matrix3d.RowZ.Z = 1.0;
						if (!this.LoadInofCell(FileCell))
						{
							MessageBox.Show("Không load được file chứa ký kiệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
							CellElement cellElement =  StaticObjects.DefineObject.MicroApp.CreateCellElement2(CellName, ref point3d, ref point3d2, true, ref matrix3d);
							 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(cellElement);
							cellElement.Redraw(MsdDrawingMode.Normal);
							for (int i = 1; i < 9; i++)
							{
								 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].ZoomAboutPoint(ref point3d, 0.5);
								StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].set_Center(ref point3d);
								StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].Redraw();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi khi đặt ký hiệu", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00020D24 File Offset: 0x0001EF24
		private void DatCell(CellInfo elem, string ToaDo)
		{
			try
			{
				CheckData checkData = new CheckData();
				if (ToaDo.Trim() == "")
				{
					MessageBox.Show("Chưa nhập tọa độ để đặt ký hiệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!checkData.CheckNumber(ToaDo))
				{
					MessageBox.Show("Thông số về tọa độ không chính xác", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string number2;
					string number = number2 = "0";
					TextBox textBox = new TextBox();
					textBox.Text = ToaDo;
					if (! StaticObjects.DefineObject.cVungTacNgiep.LayToaDoDayDuTrongKhuVucTacNghiep(textBox, ref number2, ref number))
					{
						MessageBox.Show("Tọa độ không nằm trong khu vực tác nghiệp", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						Point3d point3d = default(Point3d);
						point3d.X = ConvertNumber.ConvertToDouble(number2);
						point3d.Y = ConvertNumber.ConvertToDouble(number);
						point3d.Z = 0.0;
						Point3d point3d2 = default(Point3d);
						point3d2.X = ConvertNumber.ConvertToDouble(elem.TyLe);
						point3d2.Y = ConvertNumber.ConvertToDouble(elem.TyLe);
						point3d2.Z = 1.0;
						Matrix3d matrix3d = default(Matrix3d);
						matrix3d.RowX = default(Point3d);
						matrix3d.RowY = default(Point3d);
						matrix3d.RowZ = default(Point3d);
						matrix3d.RowX.X = 1.0;
						matrix3d.RowX.Y = 0.0;
						matrix3d.RowX.Z = 0.0;
						matrix3d.RowY.X = 0.0;
						matrix3d.RowY.Y = 1.0;
						matrix3d.RowY.Z = 0.0;
						matrix3d.RowZ.X = 0.0;
						matrix3d.RowZ.Y = 0.0;
						matrix3d.RowZ.Z = 1.0;
						if (!this.LoadThuVienCell( StaticObjects.DefineObject.DirectoryInstall, elem))
						{
							MessageBox.Show("Không load được file chứa ký kiệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
							CellElement cellElement =  StaticObjects.DefineObject.MicroApp.CreateCellElement2(elem.TenCellChinh, ref point3d, ref point3d2, true, ref matrix3d);
							 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(cellElement);
							cellElement.Redraw(MsdDrawingMode.Normal);
							for (int i = 1; i < 9; i++)
							{
								 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].ZoomAboutPoint(ref point3d, 0.5);
								StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].set_Center(ref point3d);

								StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].Redraw();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi khi đặt ký hiệu", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00021060 File Offset: 0x0001F260
		private bool LoadThuVienCell(string DirInst, CellInfo cell)
		{
			bool result;
			try
			{
				if (cell == null)
				{
					result = false;
				}
				else
				{
					SecurityAES securityAES = new SecurityAES();
					string text = string.Concat(new string[]
					{
						DirInst,
						"\\cell\\",
						cell.ThuMuc,
						"\\",
						cell.TenCell,
						".khqs"
					});
					text = text.Replace("\\\\", "\\");
					FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes(Convert.ToInt32(fileStream.Length));
					binaryReader.Close();
					fileStream.Close();
					if (array.Length > 0)
					{
						byte[] array2 = securityAES.Decrypt1(array, "q1l2@d3t4", 256);
						if (array2.Length > 0)
						{
							string text2 = Path.GetTempPath() + DateTime.Now.Ticks.ToString() + ".khqs";
							if (File.Exists(text2))
							{
								MessageBox.Show(text2 + " already exists!");
								return false;
							}
							FileStream output = new FileStream(text2, FileMode.CreateNew);
							BinaryWriter binaryWriter = new BinaryWriter(output);
							binaryWriter.Write(array2);
							binaryWriter.Close();
							fileStream.Close();
							 StaticObjects.DefineObject.MicroApp.AttachCellLibrary(text2, MsdConversionMode.Always);
							if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
							{
								string[] files = Directory.GetFiles(Path.GetTempPath(), "*.khqs", SearchOption.AllDirectories);
								if (files != null && files.Length > 0)
								{
									for (int i = 0; i < files.Length; i++)
									{
										try
										{
											if (text2 != files[i])
											{
												File.Delete(files[i]);
											}
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
									}
								}
								return true;
							}
						}
					}
					result = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Load Thu vien cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000212C0 File Offset: 0x0001F4C0
		protected string LayTenCell(string TenCell)
		{
			string result;
			try
			{
				if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
				{
					CellInformationEnumerator cellInformationEnumerator =  StaticObjects.DefineObject.MicroApp.GetCellInformationEnumerator(false, false);
					while (cellInformationEnumerator.MoveNext())
					{
						if (TenCell.ToUpper() + "_C" == cellInformationEnumerator.Current.Name.ToUpper())
						{
							return cellInformationEnumerator.Current.Name;
						}
					}
					result = TenCell;
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = "";
			}
			return result;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00021380 File Offset: 0x0001F580
		private void LoadCell(CellInfo elem)
		{
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				if (elem == null)
				{
					MessageBox.Show("Không tìm thấy cell", "Lỗi khi chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (drawCells.LoaiCell(elem.TenCell) == 1)
					{
						 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
					}
					else if (drawCells.LoaiCell(elem.TenCell) == 3)
					{
						 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
					}
					else if (drawCells.LoaiCell(elem.TenCell) == 2)
					{
						 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauDem_Ta;
					}
					else if (drawCells.LoaiCell(elem.TenCell) == 4)
					{
						 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauDem_Dich;
					}
					else if (drawCells.LoaiCell(elem.TenCell) == 5)
					{
						if (StaticObjects.DefineObject.DichTa == 2)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
						}
						else
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
						}
					}
					else if (drawCells.LoaiCell(elem.TenCell) == 6)
					{
						if (StaticObjects.DefineObject.DichTa == 2)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauDem_Dich;
						}
						else
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
					}
					if (!this.LoadThuVienCell( StaticObjects.DefineObject.DirectoryInstall, elem))
					{
						MessageBox.Show("Không load được ký hiệu quân sư: " + elem.GhiChu, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
						string str = this.LayTenCell(elem.TenCell);
						 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("ac=" + str + ";set item toolsettings");
						DefineObject.dlgDatCell.CellActive = elem;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000215EC File Offset: 0x0001F7EC
		private void tb_KeyIn_KeyUp(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyData == Keys.Return)
				{
					if (this.tb_KeyIn.Text.Trim() != "")
					{
						string[] array = this.tb_KeyIn.Text.Trim().Split(new char[]
						{
							' '
						});
						CellInfo cellInfo = new CellInfo();
						CheckData checkData = new CheckData();
						switch (array.Length)
						{
						case 1:
							cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim());
							if (cellInfo != null)
							{
								this.LoadCell(cellInfo);
								this.tb_KeyIn.Text = "";
							}
							else
							{
								MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							break;
						case 2:
							if (checkData.CheckNumber(array[1]))
							{
								cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim());
								if (cellInfo != null)
								{
									this.DatCell(cellInfo, array[1]);
									this.tb_KeyIn.Text = "";
								}
								else
								{
									MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
							}
							else
							{
								cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim(), array[1].Trim());
								if (cellInfo != null)
								{
									this.LoadCell(cellInfo);
									this.tb_KeyIn.Text = "";
								}
								else
								{
									MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
							}
							break;
						case 3:
							if (checkData.CheckNumber(array[1]))
							{
								cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim());
								if (cellInfo != null)
								{
									this.LoadCell(cellInfo);
									this.tb_KeyIn.Text = "";
								}
								else
								{
									MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
							}
							else if (checkData.CheckNumber(array[2]))
							{
								cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim(), array[1].Trim());
								if (cellInfo != null)
								{
									this.DatCell(cellInfo, array[2]);
									this.tb_KeyIn.Text = "";
								}
								else
								{
									MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
							}
							else
							{
								MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							break;
						case 4:
							if (!checkData.CheckNumber(array[2]))
							{
								MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							else
							{
								cellInfo =  StaticObjects.DefineObject.cBangLenh.LayLenhTheoKyHieu(array[0].Trim(), array[1].Trim());
								if (cellInfo != null)
								{
									this.DatCell(cellInfo, array[2]);
									this.tb_KeyIn.Text = "";
									this.tb_KeyIn.Text = "";
								}
								else
								{
									MessageBox.Show("Lệnh đặt ký hiệu chưa được định nghĩa", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								}
							}
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002069 File Offset: 0x00000269
		private void tb_KeyIn_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0400009B RID: 155
		public bool isShow = false;
	}
}
