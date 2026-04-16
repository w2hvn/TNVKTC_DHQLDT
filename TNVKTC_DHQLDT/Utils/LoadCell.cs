using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using DrawCells;
using MaHoaDuLieu;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000030 RID: 48
	public class LoadCell
	{
		// Token: 0x0600033A RID: 826 RVA: 0x00040518 File Offset: 0x0003E718
		public void Init(string _ThuMuc, int ButtonSize)
		{
			try
			{
				this.ThuMuc = _ThuMuc;
				this.b_Width = ButtonSize;
				this.b_Height = ButtonSize;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Sự cố khi khởi tạo tải cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00040574 File Offset: 0x0003E774
		protected bool LoadInofCell()
		{
			bool result;
			try
			{
				 StaticObjects.DefineObject.MicroApp.AttachCellLibrary(this.ThuMuc, MsdConversionMode.Always);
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
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000405E8 File Offset: 0x0003E7E8
		protected int SumCell()
		{
			int result;
			try
			{
				int num = 0;
				if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
				{
					CellInformationEnumerator cellInformationEnumerator =  StaticObjects.DefineObject.MicroApp.GetCellInformationEnumerator(false, false);
					while (cellInformationEnumerator.MoveNext())
					{
						num++;
					}
					result = num;
				}
				else
				{
					result = 0;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Lỗi khi tính tổng số cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0004066C File Offset: 0x0003E86C
		protected bool InsertControl(int numcell, TabPage tabpage)
		{
			bool result;
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				int num = Convert.ToInt32(tabpage.Height / this.b_Height);
				int num2;
				if (numcell % num != 0)
				{
					num2 = Convert.ToInt32(numcell / num) + 1;
				}
				else
				{
					num2 = Convert.ToInt32(numcell / num);
				}
				this.layout = new TableLayoutPanel();
				this.layout.ColumnCount = num2;
				this.layout.Width = num2 * (this.b_Width + 4);
				this.layout.Height = num * (this.b_Height + 4);
				for (int i = 0; i < num2; i++)
				{
					this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, (float)this.b_Width));
				}
				this.layout.RowCount = num;
				for (int i = 0; i < num; i++)
				{
					this.layout.RowStyles.Add(new RowStyle(SizeType.Absolute, (float)this.b_Height));
				}
				this.layout.MouseClick += this.layout_MouseClick;
				this.button = new Button[numcell];
				CellElement[] array = new CellElement[numcell];
				this.GetCell(ref array, numcell);
				if (array.Length == 0)
				{
					result = false;
				}
				else
				{
					int num3 = 0;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							if (drawCells.LoaiCell(array[i].Name) == 1 || drawCells.LoaiCell(array[i].Name) == 3 || drawCells.LoaiCell(array[i].Name) == 5)
							{
								this.button[num3] = new Button();
								this.button[num3].Name = "b_" + i.ToString();
								this.button[num3].Tag = array[i];
								this.button[num3].Text = "";
								this.button[num3].Size = new Size(this.b_Width, this.b_Height);
								this.button[num3].BackgroundImageLayout = ImageLayout.Center;
								this.button[num3].ImageAlign = ContentAlignment.MiddleCenter;
								this.DrawCell(this.button[num3], array[i], array);
								this.button[num3].Click += this.Button_Click;
								num3++;
							}
						}
					}
					for (int i = 0; i < num; i++)
					{
						for (int j = 0; j < num2; j++)
						{
							if (i * num2 + j < this.button.Length && this.button[i * num2 + j] != null)
							{
								this.layout.Controls.Add(this.button[i * num2 + j], j, i);
							}
						}
					}
					tabpage.Controls.Add(this.layout);
					result = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Lỗi khi thêm các control", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000409D0 File Offset: 0x0003EBD0
		private void layout_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000409F4 File Offset: 0x0003EBF4
		protected bool InsertControl(int sohang, ArrayList arrcellname, string ThuMuc, TabPage tabpage)
		{
			bool result;
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				int num;
				if (arrcellname.Count % sohang != 0)
				{
					num = Convert.ToInt32(arrcellname.Count / sohang) + 1;
				}
				else
				{
					num = Convert.ToInt32(arrcellname.Count / sohang);
				}
				this.layout = new TableLayoutPanel();
				this.layout.Name = "layout_" + ThuMuc.Replace("\\", "");
				this.layout.ColumnCount = num;
				this.layout.AutoSize = true;
				for (int i = 0; i < num; i++)
				{
					this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				}
				this.layout.RowCount = sohang;
				for (int i = 0; i < sohang; i++)
				{
					this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				}
				this.button = new Button[arrcellname.Count];
				this.tollTip = new ToolTip[arrcellname.Count];
				int num2 = 0;
				for (int i = 0; i < arrcellname.Count; i++)
				{
					if (arrcellname[i] != null && ((CellInfo)arrcellname[i]).TenCell.ToString().Trim() != "")
					{
						if (drawCells.LoaiCell(arrcellname[i].ToString()) == 1 || drawCells.LoaiCell(arrcellname[i].ToString()) == 3 || drawCells.LoaiCell(arrcellname[i].ToString()) == 5)
						{
							this.button[num2] = new Button();
							this.tollTip[num2] = new ToolTip();
							this.button[num2].Name = tabpage.Name + "_b_" + i.ToString();
							this.button[num2].Text = "";
							this.button[num2].Size = new Size(this.b_Width, this.b_Height);
							this.button[num2].FlatAppearance.BorderSize = 0;
							this.button[num2].FlatStyle = FlatStyle.Standard;
							try
							{
								this.button[num2].BackgroundImage = Image.FromFile(string.Concat(new string[]
								{
									 StaticObjects.DefineObject.DirectoryInstall,
									"cell\\",
									ThuMuc,
									"\\",
									((CellInfo)arrcellname[i]).TenCell.ToString(),
									".png"
								}));
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							this.button[num2].BackgroundImageLayout = ImageLayout.Stretch;
							this.button[num2].Tag = arrcellname[i];
							this.tollTip[num2].SetToolTip(this.button[num2], ((CellInfo)arrcellname[i]).GhiChu);
							this.button[num2].Click += this.Button_Click;
							num2++;
						}
					}
				}
				for (int i = 0; i < sohang; i++)
				{
					for (int j = 0; j < num; j++)
					{
						if (i * num + j < this.button.Length && this.button[i * num + j] != null)
						{
							this.layout.Controls.Add(this.button[i * num + j], j, i);
						}
					}
				}
				tabpage.Controls.Add(this.layout);
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Lỗi khi thêm các control", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00040E24 File Offset: 0x0003F024
		protected bool InsertControl(ArrayList arrcellname, string ThuMuc, Form tabpage)
		{
			bool result;
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				double num = Convert.ToDouble(Convert.ToDouble(3) / Convert.ToDouble(4));
				num *= Math.Sqrt(Convert.ToDouble(arrcellname.Count));
				double num2 = Convert.ToDouble(Convert.ToDouble(4) / Convert.ToDouble(3));
				num2 *= Math.Sqrt(Convert.ToDouble(arrcellname.Count));
				int num3 = Convert.ToInt32(num);
				int num4 = Convert.ToInt32(num2);
				double num5 = num - (double)num3;
				double num6 = num2 - (double)num4;
				if (num6 != 0.0 && num5 != 0.0)
				{
					if (num6 > num5)
					{
						num4++;
					}
					else
					{
						num3++;
					}
				}
				else if (num6 == 0.0 && num5 != 0.0)
				{
					num3++;
				}
				else if (num6 != 0.0 && num5 == 0.0)
				{
					num4++;
				}
				int num7 = num3;
				int num8 = num4;
				this.layout = new TableLayoutPanel();
				this.layout.Name = "layout_" + ThuMuc.Replace("\\", "");
				this.layout.ColumnCount = num8;
				this.layout.AutoSize = true;
				for (int i = 0; i < num8; i++)
				{
					this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				}
				this.layout.RowCount = num7;
				for (int i = 0; i < num7; i++)
				{
					this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				}
				this.button = new Button[arrcellname.Count];
				this.tollTip = new ToolTip[arrcellname.Count];
				int num9 = 0;
				for (int i = 0; i < arrcellname.Count; i++)
				{
					if (arrcellname[i] != null && ((CellInfo)arrcellname[i]).TenCell.ToString().Trim() != "")
					{
						if (drawCells.LoaiCell(arrcellname[i].ToString()) == 1 || drawCells.LoaiCell(arrcellname[i].ToString()) == 3 || drawCells.LoaiCell(arrcellname[i].ToString()) == 5)
						{
							this.button[num9] = new Button();
							this.tollTip[num9] = new ToolTip();
							this.button[num9].Name = tabpage.Name + "_b_" + i.ToString();
							this.button[num9].Text = "";
							this.button[num9].Size = new Size(this.b_Width, this.b_Height);
							this.button[num9].FlatAppearance.BorderSize = 0;
							this.button[num9].FlatStyle = FlatStyle.Standard;
							try
							{
								this.button[num9].BackgroundImage = Image.FromFile(string.Concat(new string[]
								{
									 StaticObjects.DefineObject.DirectoryInstall,
									"cell\\",
									ThuMuc,
									"\\",
									((CellInfo)arrcellname[i]).TenCell.ToString(),
									".png"
								}));
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							this.button[num9].BackgroundImageLayout = ImageLayout.Stretch;
							this.button[num9].Tag = arrcellname[i];
							this.tollTip[num9].SetToolTip(this.button[num9], ((CellInfo)arrcellname[i]).GhiChu);
							this.button[num9].Click += this.Button_Click;
							num9++;
						}
					}
				}
				for (int i = 0; i < num7; i++)
				{
					for (int j = 0; j < num8; j++)
					{
						if (i * num8 + j < this.button.Length && this.button[i * num8 + j] != null)
						{
							this.layout.Controls.Add(this.button[i * num8 + j], j, i);
						}
					}
				}
				tabpage.Controls.Add(this.layout);
				int right = this.button[num8 - 1].Right;
				int bottom = this.button[this.button.Length - 1].Bottom;
				tabpage.Height = bottom;
				tabpage.Width = right;
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Lỗi khi thêm các control", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00041390 File Offset: 0x0003F590
		public bool LoadThuVienCell(CellInfo cell)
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
					FileStream fileStream = new FileStream(string.Concat(new string[]
					{
						 StaticObjects.DefineObject.DirectoryInstall,
						"cell\\",
						cell.ThuMuc,
						"\\",
						cell.TenCell,
						".khqs"
					}), FileMode.Open, FileAccess.Read);
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes(Convert.ToInt32(fileStream.Length));
					binaryReader.Close();
					fileStream.Close();
					if (array.Length > 0)
					{
						byte[] array2 = securityAES.Decrypt1(array, "q1l2@d3t4", 256);
						if (array2.Length > 0)
						{
							string text = Path.GetTempPath() + DateTime.Now.Ticks.ToString() + ".khqs";
							if (File.Exists(text))
							{
								MessageBox.Show(text + " already exists!");
								return false;
							}
							FileStream output = new FileStream(text, FileMode.CreateNew);
							BinaryWriter binaryWriter = new BinaryWriter(output);
							binaryWriter.Write(array2);
							binaryWriter.Close();
							fileStream.Close();
							 StaticObjects.DefineObject.MicroApp.AttachCellLibrary(text, MsdConversionMode.Always);
							if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
							{
								string[] files = Directory.GetFiles(Path.GetTempPath(), "*.khqs", SearchOption.AllDirectories);
								if (files != null && files.Length > 0)
								{
									for (int i = 0; i < files.Length; i++)
									{
										try
										{
											if (text != files[i])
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
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function LoadThuVienCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000415E8 File Offset: 0x0003F7E8
		private void Button_Click(object sender, EventArgs e)
		{
			try
			{
				Button button = (Button)sender;
				CellInfo cellInfo = (CellInfo)button.Tag;
				if (cellInfo == null)
				{
					MessageBox.Show("Không tìm thấy cell", "Lỗi khi chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!this.LoadThuVienCell(cellInfo))
				{
					MessageBox.Show("Không load được ký hiệu quân sư: " + cellInfo.GhiChu, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
					string text = this.LayTenCell(cellInfo.TenCell);
					cellInfo.TenCellChinh = text;
					 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("ac=" + text + ";set item toolsettings actvxscale=" + cellInfo.TyLe);
					if (!DefineObject.dlgDatCell.isShow)
					{
						DefineObject.dlgDatCell = new FrmDatCell();
						DefineObject.dlgDatCell.Init(cellInfo);
						DefineObject.dlgDatCell.Show(StaticObjects.DefineObject.Handle);
						DefineObject.dlgDatCell.isShow = true;
					}
					else
					{
						DefineObject.dlgDatCell.CellActive = cellInfo;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Button_Click is error (Class LoadCell)", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00041748 File Offset: 0x0003F948
		protected void GetCellName(ref string[] cellname, int cellcount)
		{
			try
			{
				cellname = new string[cellcount];
				int num = 0;
				if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
				{
					CellInformationEnumerator cellInformationEnumerator =  StaticObjects.DefineObject.MicroApp.GetCellInformationEnumerator(false, false);
					while (cellInformationEnumerator.MoveNext())
					{
						CellInformation cellInformation = cellInformationEnumerator.Current;
						cellname[num] = cellInformation.Name;
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố:" + ex.Message, "Function GetCellName is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000417E0 File Offset: 0x0003F9E0
		protected void GetCell(ref CellElement[] cell, int cellcount)
		{
			try
			{
				cell = new CellElement[cellcount * 2];
				int num = 0;
				if ( StaticObjects.DefineObject.MicroApp.IsCellLibraryAttached)
				{
					CellInformationEnumerator cellInformationEnumerator =  StaticObjects.DefineObject.MicroApp.GetCellInformationEnumerator(false, false);
					while (cellInformationEnumerator.MoveNext())
					{
						CellInformation cellInformation = cellInformationEnumerator.Current;
						Point3d point3d =  StaticObjects.DefineObject.MicroApp.Point3dZero();
						cell[num] =  StaticObjects.DefineObject.MicroApp.CreateCellElement3(cellInformation.Name, ref point3d, false);
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00041894 File Offset: 0x0003FA94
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
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function LayTenCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = "";
			}
			return result;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00041960 File Offset: 0x0003FB60
		protected void DrawCell(Button button, CellElement ocell, CellElement[] allcell)
		{
			try
			{
				string tempEnhMetafile = this.GetTempEnhMetafile(ocell.Name);
				this.ArrFileName.Add(tempEnhMetafile);
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				arrayList2.Add(ocell);
				while (arrayList2.Count > 0)
				{
					Element element = (Element)arrayList2[0];
					arrayList2.RemoveAt(0);
					ElementEnumerator elementEnumerator = ((CellElement)element).Drop();
					while (elementEnumerator.MoveNext())
					{
						if (!elementEnumerator.Current.IsCellElement())
						{
							arrayList.Add(elementEnumerator.Current);
						}
						else
						{
							arrayList2.Add(elementEnumerator.Current);
						}
					}
				}
				Element[] array = new Element[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					array[i] = (Element)arrayList[i];
				}
				Point3d point3d =  StaticObjects.DefineObject.MicroApp.Point3dZero();
				Element element2 =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(ocell.Name.Substring(0, ocell.Name.Length - 1), ref array, ref point3d, false);
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				if (drawCells.LoaiCell(ocell.Name) == 5)
				{
					if (StaticObjects.DefineObject.DichTa == 1)
					{
						element2.Color = StaticObjects.DefineObject.MauChinh_Ta;
					}
					else if (StaticObjects.DefineObject.DichTa == 2)
					{
						element2.Color = StaticObjects.DefineObject.MauChinh_Dich;
					}
				}
				else if (drawCells.LoaiCell(ocell.Name) == 1)
				{
					element2.Color = StaticObjects.DefineObject.MauChinh_Ta;
				}
				else if (drawCells.LoaiCell(ocell.Name) == 3)
				{
					element2.Color = StaticObjects.DefineObject.MauChinh_Dich;
				}
				CellElement cellElement = null;
				for (int i = 0; i < allcell.Length; i++)
				{
					if (allcell[i] != null && allcell[i] != ocell)
					{
						if (ocell.Name.Substring(0, ocell.Name.Length - 1).Trim() == allcell[i].Name.Substring(0, allcell[i].Name.Length - 1).Trim())
						{
							cellElement = allcell[i];
							break;
						}
					}
				}
				if (cellElement == null)
				{
					this.DrawToFile(element2, tempEnhMetafile, (long)this.b_Width, (long)this.b_Height, false);
					button.Image = Image.FromFile(tempEnhMetafile);
				}
				else
				{
					ArrayList arrayList3 = new ArrayList();
					ArrayList arrayList4 = new ArrayList();
					arrayList4.Add(cellElement);
					while (arrayList4.Count > 0)
					{
						Element element = (Element)arrayList4[0];
						arrayList4.RemoveAt(0);
						ElementEnumerator elementEnumerator = ((CellElement)element).Drop();
						while (elementEnumerator.MoveNext())
						{
							if (!elementEnumerator.Current.IsCellElement())
							{
								arrayList3.Add(elementEnumerator.Current);
							}
							else
							{
								arrayList4.Add(elementEnumerator.Current);
							}
						}
					}
					Element[] array2 = new Element[arrayList3.Count];
					for (int i = 0; i < arrayList3.Count; i++)
					{
						array2[i] = (Element)arrayList3[i];
					}
					Element element3 =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(cellElement.Name.Substring(0, cellElement.Name.Length - 2), ref array2, ref point3d, false);
					if (drawCells.LoaiCell(cellElement.Name) == 6)
					{
						if (StaticObjects.DefineObject.DichTa == 1)
						{
							element3.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
						else if (StaticObjects.DefineObject.DichTa == 2)
						{
							element3.Color = StaticObjects.DefineObject.MauDem_Dich;
						}
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 2)
					{
						element3.Color = StaticObjects.DefineObject.MauDem_Ta;
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 4)
					{
						element3.Color = StaticObjects.DefineObject.MauDem_Dich;
					}
					ArrayList arrayList5 = new ArrayList();
					arrayList5.Add(element2);
					arrayList5.Add(element3);
					Element[] array3 = new Element[]
					{
						element2,
						element3
					};
					Element element4 =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(ocell.Name, ref array3, ref point3d, false);
					this.DrawToFile(element4, tempEnhMetafile, (long)this.b_Width, (long)this.b_Height, false);
					button.Image = Image.FromFile(tempEnhMetafile);
					button.Tag = element4;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "DrawCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				try
				{
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.Message, "DrawCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00041EBC File Offset: 0x000400BC
		protected string DrawCell(CellElement ocell, CellElement[] allcell)
		{
			string result;
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				string tempEnhMetafile = this.GetTempEnhMetafile(ocell.Name);
				this.ArrFileName.Add(tempEnhMetafile);
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				arrayList2.Add(ocell);
				while (arrayList2.Count > 0)
				{
					Element element = (Element)arrayList2[0];
					arrayList2.RemoveAt(0);
					ElementEnumerator elementEnumerator = ((CellElement)element).Drop();
					while (elementEnumerator.MoveNext())
					{
						if (!elementEnumerator.Current.IsCellElement())
						{
							arrayList.Add(elementEnumerator.Current);
						}
						else
						{
							arrayList2.Add(elementEnumerator.Current);
						}
					}
				}
				Element[] array = new Element[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					array[i] = (Element)arrayList[i];
				}
				Point3d point3d =  StaticObjects.DefineObject.MicroApp.Point3dZero();
				Element element2 =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(ocell.Name.Substring(0, ocell.Name.Length - 1), ref array, ref point3d, false);
				if (drawCells.LoaiCell(ocell.Name) == 5)
				{
					if (StaticObjects.DefineObject.DichTa == 1)
					{
						element2.Color = StaticObjects.DefineObject.MauChinh_Ta;
					}
					else if (StaticObjects.DefineObject.DichTa == 2)
					{
						element2.Color = StaticObjects.DefineObject.MauChinh_Dich;
					}
				}
				else if (drawCells.LoaiCell(ocell.Name) == 1)
				{
					element2.Color = StaticObjects.DefineObject.MauChinh_Ta;
				}
				else if (drawCells.LoaiCell(ocell.Name) == 3)
				{
					element2.Color = StaticObjects.DefineObject.MauChinh_Dich;
				}
				CellElement cellElement = null;
				for (int i = 0; i < allcell.Length; i++)
				{
					if (allcell[i] != null && allcell[i] != ocell)
					{
						if (ocell.Name.Substring(0, ocell.Name.Length - 1).Trim() == allcell[i].Name.Substring(0, allcell[i].Name.Length - 1).Trim())
						{
							cellElement = allcell[i];
							break;
						}
					}
				}
				if (cellElement == null)
				{
					this.DrawToFile(element2, tempEnhMetafile, (long)this.b_Width, (long)this.b_Height, false);
					result = tempEnhMetafile;
				}
				else
				{
					ArrayList arrayList3 = new ArrayList();
					ArrayList arrayList4 = new ArrayList();
					arrayList4.Add(cellElement);
					while (arrayList4.Count > 0)
					{
						Element element = (Element)arrayList4[0];
						arrayList4.RemoveAt(0);
						ElementEnumerator elementEnumerator = ((CellElement)element).Drop();
						while (elementEnumerator.MoveNext())
						{
							if (!elementEnumerator.Current.IsCellElement())
							{
								arrayList3.Add(elementEnumerator.Current);
							}
							else
							{
								arrayList4.Add(elementEnumerator.Current);
							}
						}
					}
					Element[] array2 = new Element[arrayList3.Count];
					for (int i = 0; i < arrayList3.Count; i++)
					{
						array2[i] = (Element)arrayList3[i];
					}
					Element element3 =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(cellElement.Name.Substring(0, cellElement.Name.Length - 2), ref array2, ref point3d, false);
					if (drawCells.LoaiCell(cellElement.Name) == 6)
					{
						if (StaticObjects.DefineObject.DichTa == 1)
						{
							element3.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
						else if (StaticObjects.DefineObject.DichTa == 2)
						{
							element3.Color = StaticObjects.DefineObject.MauDem_Dich;
						}
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 2)
					{
						element3.Color = StaticObjects.DefineObject.MauDem_Ta;
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 4)
					{
						element3.Color = StaticObjects.DefineObject.MauDem_Dich;
					}
					ArrayList arrayList5 = new ArrayList();
					arrayList5.Add(element2);
					arrayList5.Add(element3);
					Element[] array3 = new Element[]
					{
						element2,
						element3
					};
					Element ele =  StaticObjects.DefineObject.MicroApp.CreateCellElement1(ocell.Name, ref array3, ref point3d, false);
					this.DrawToFile(ele, tempEnhMetafile, (long)this.b_Width, (long)this.b_Height, false);
					result = tempEnhMetafile;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "DrawCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				try
				{
					result = null;
				}
				catch (Exception ex2)
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000423E8 File Offset: 0x000405E8
		public void ShowCell(TabPage tabpage)
		{
			try
			{
				if (!this.LoadInofCell())
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					int num = this.SumCell();
					if (num <= 0)
					{
						MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						int num2 = Convert.ToInt32(num / 2);
						if (num % 2 > 0)
						{
							num2++;
						}
						if (!this.InsertControl(num2, tabpage))
						{
							MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ShowCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000424B4 File Offset: 0x000406B4
		private void DeleteAllObject(TabPage tabpage)
		{
			try
			{
				for (int i = 0; i < this.button.Length; i++)
				{
					if (this.button[i] != null)
					{
						tabpage.Controls.Remove(this.button[i]);
					}
				}
				if (this.layout != null)
				{
					tabpage.Controls.Remove(this.layout);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Lỗi khi xóa các button", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00042558 File Offset: 0x00040758
		public void ReShowCell(TabPage tabpage)
		{
			try
			{
				this.DeleteAllObject(tabpage);
				if (!this.LoadInofCell())
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					int num = this.SumCell();
					if (num <= 0)
					{
						MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						int num2 = Convert.ToInt32(num / 2);
						if (num % 2 > 0)
						{
							num2++;
						}
						if (!this.InsertControl(num2, tabpage))
						{
							MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ReShowCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0004262C File Offset: 0x0004082C
		protected string GetTempEnhMetafile(string cellname)
		{
			string result;
			try
			{
				string temporaryPath =  StaticObjects.DefineObject.MicroApp.GetTemporaryPath();
				if (temporaryPath.Trim() != "")
				{
					result = temporaryPath + DateTime.Now.Ticks.ToString() + cellname + ".EMF";
				}
				else
				{
					MessageBox.Show("Get Temporary path failed", "GetTempEnhMetafile is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					result = "";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố:" + ex.Message, "Function GetTempEnhMetafile is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = "";
			}
			return result;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000426DC File Offset: 0x000408DC
		protected void DrawToFile(Element ele, string strEnhMetafileName, long Width, long Height, bool drawBG)
		{
			try
			{
				ele.DrawToFile(strEnhMetafileName, Convert.ToInt32(Width), Convert.ToInt32(Height), drawBG);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function DrawToFile is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0004273C File Offset: 0x0004093C
		public void EmptyObject()
		{
			try
			{
				for (int i = 0; i < this.button.Length; i++)
				{
					this.button[i].Image = null;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function EmptyObject is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000427A8 File Offset: 0x000409A8
		public ArrayList GetTempFile()
		{
			ArrayList result;
			try
			{
				result = this.ArrFileName;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetTempFile is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = null;
			}
			return result;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000427F8 File Offset: 0x000409F8
		public void ShowCell(TabPage tabpage, int sohang, string ThuMuc)
		{
			try
			{
				ArrayList arrayList =  StaticObjects.DefineObject.cBangLenh.TongTenCell(ThuMuc);
				if (arrayList == null || arrayList.Count <= 0)
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!this.InsertControl(sohang, arrayList, ThuMuc, tabpage))
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ShowCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0004289C File Offset: 0x00040A9C
		public void ShowCell(Form tabpage, string ThuMuc)
		{
			try
			{
				ArrayList arrayList =  StaticObjects.DefineObject.cBangLenh.TongTenCell(ThuMuc);
				if (arrayList == null || arrayList.Count <= 0)
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!this.InsertControl(arrayList, ThuMuc, tabpage))
				{
					MessageBox.Show("Không thể load được các cell", "Load cell error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ShowCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x040002B6 RID: 694
		public string ThuMuc = "";

		// Token: 0x040002B7 RID: 695
		private Button[] button;

		// Token: 0x040002B8 RID: 696
		private ToolTip[] tollTip;

		// Token: 0x040002B9 RID: 697
		private TableLayoutPanel layout;

		// Token: 0x040002BA RID: 698
		private ArrayList ArrFileName = new ArrayList();

		// Token: 0x040002BB RID: 699
		public int b_Width = 30;

		// Token: 0x040002BC RID: 700
		public int b_Height = 30;
	}
}
