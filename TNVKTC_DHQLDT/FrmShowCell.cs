using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using DrawCells;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001D RID: 29
	public partial class FrmShowCell : Form
	{
		// Token: 0x060001FB RID: 507 RVA: 0x00002417 File Offset: 0x00000617
		public void Init(string _ThuMuc, string _FileCell)
		{
			this.ThuMuc = _ThuMuc;
			this.FileCell = _FileCell;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002428 File Offset: 0x00000628
		public void Init(int _ButtonSize, string _ThuMuc)
		{
			this.ButtonSize = _ButtonSize;
			this.ThuMuc = _ThuMuc;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002439 File Offset: 0x00000639
		public FrmShowCell()
		{
			this.InitializeComponent();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00032DD4 File Offset: 0x00030FD4
		protected bool LoadCellAttach()
		{
			bool result;
			try
			{
				 StaticObjects.DefineObject.MicroApp.AttachCellLibrary(this.FileCell, MsdConversionMode.Always);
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

		// Token: 0x060001FF RID: 511 RVA: 0x00032E3C File Offset: 0x0003103C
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
				MessageBox.Show(ex.Message, "Lỗi khi tính tổng số cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00032EBC File Offset: 0x000310BC
		protected bool InsertControl(int obj)
		{
			bool result;
			try
			{
				DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
				double num = Convert.ToDouble(Convert.ToDouble(3) / Convert.ToDouble(4));
				num *= Math.Sqrt(Convert.ToDouble(obj));
				double num2 = Convert.ToDouble(Convert.ToDouble(4) / Convert.ToDouble(3));
				num2 *= Math.Sqrt(Convert.ToDouble(obj));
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
				TableLayoutPanel tableLayoutPanel = new TableLayoutPanel();
				tableLayoutPanel.Dock = DockStyle.Fill;
				tableLayoutPanel.ColumnCount = num4;
				for (int i = 0; i < num4; i++)
				{
					tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (float)(100 / num4)));
				}
				tableLayoutPanel.RowCount = num3;
				for (int i = 0; i < num3; i++)
				{
					tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, (float)(100 / num3)));
				}
				this.button = new Button[obj];
				CellElement[] array = new CellElement[obj];
				this.GetCell(ref array, obj);
				if (array.Length == 0)
				{
					result = false;
				}
				else
				{
					int num7 = 0;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							if (drawCells.LoaiCell(array[i].Name) == 1 || drawCells.LoaiCell(array[i].Name) == 3 || drawCells.LoaiCell(array[i].Name) == 5)
							{
								this.button[num7] = new Button();
								this.button[num7].Dock = DockStyle.Fill;
								this.button[num7].Name = "b_" + i.ToString();
								this.button[num7].Tag = array[i];
								this.button[num7].Text = "";
								this.button[num7].Size = new Size(65, 65);
								this.button[num7].BackgroundImageLayout = ImageLayout.Center;
								this.button[num7].ImageAlign = ContentAlignment.MiddleCenter;
								this.DrawCell(this.button[num7], array[i], array);
								this.button[num7].Click += this.Button_Click;
								num7++;
							}
						}
					}
					for (int i = 0; i < num3; i++)
					{
						for (int j = 0; j < num4; j++)
						{
							if (i * num4 + j < this.button.Length && this.button[i * num4 + j] != null)
							{
								tableLayoutPanel.Controls.Add(this.button[i * num4 + j], j, i);
							}
						}
					}
					base.Controls.Add(tableLayoutPanel);
					base.Size = new Size(num4 * 65, num3 * 65);
					this.MaximumSize = new Size(num4 * 75, num3 * 75);
					base.MaximizeBox = false;
					base.MinimizeBox = false;
					result = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi khi thêm các control", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000332E8 File Offset: 0x000314E8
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
				else
				{
					 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
					 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("ac=" + ((CellElement)cellInfo).Name + ";set item toolsettings actvxscale=0.07");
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
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000333EC File Offset: 0x000315EC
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
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0003347C File Offset: 0x0003167C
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
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00033528 File Offset: 0x00031728
		protected void DrawCell(Button button, CellElement ocell, CellElement[] allcell)
		{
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
					if (StaticObjects.DefineObject.DichTa == 2)
					{
						element2.Color =  StaticObjects.DefineObject.MauChinh_Dich;
					}
				}
				else if (drawCells.LoaiCell(ocell.Name) == 1)
				{
					element2.Color = StaticObjects.DefineObject.MauChinh_Ta;
				}
				else if (drawCells.LoaiCell(ocell.Name) == 3)
				{
					element2.Color =  StaticObjects.DefineObject.MauDem_Dich;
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
					this.DrawToFile(element2, tempEnhMetafile, 60L, 60L, false);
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
						if (StaticObjects.DefineObject.DichTa == 2)
						{
							element3.Color =  StaticObjects.DefineObject.MauDem_Dich;
						}
						else if (StaticObjects.DefineObject.DichTa == 1)
						{
							element3.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 2)
					{
						element3.Color = StaticObjects.DefineObject.MauDem_Ta;
					}
					else if (drawCells.LoaiCell(cellElement.Name) == 4)
					{
						element3.Color =  StaticObjects.DefineObject.MauDem_Dich;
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
					this.DrawToFile(element4, tempEnhMetafile, 60L, 60L, false);
					button.Image = Image.FromFile(tempEnhMetafile);
					button.Tag = element4;
				}
			}
			catch (Exception ex)
			{
				try
				{
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.Message, "DrawCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00033A34 File Offset: 0x00031C34
		private void Form1_Load(object sender, EventArgs e)
		{
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00033A58 File Offset: 0x00031C58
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
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = "";
			}
			return result;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00033AFC File Offset: 0x00031CFC
		protected void DrawToFile(Element ele, string strEnhMetafileName, long Width, long Height, bool drawBG)
		{
			try
			{
				ele.DrawToFile(strEnhMetafileName, Convert.ToInt32(Width), Convert.ToInt32(Height), drawBG);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Load cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00033B50 File Offset: 0x00031D50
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
				MessageBox.Show(ex.Message, "Close from is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00033BB4 File Offset: 0x00031DB4
		public ArrayList GetTempFile()
		{
			ArrayList result;
			try
			{
				result = this.ArrFileName;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Close from is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = null;
			}
			return result;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00033BF8 File Offset: 0x00031DF8
		private void mnu_25_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 25;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00033C30 File Offset: 0x00031E30
		private void mnu_30_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 30;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00033C68 File Offset: 0x00031E68
		private void mnu_35_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 35;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00033CA0 File Offset: 0x00031EA0
		private void mnu_40_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 40;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00033CD8 File Offset: 0x00031ED8
		private void mnu_45_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 45;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00033D10 File Offset: 0x00031F10
		private void mnu_50_Click(object sender, EventArgs e)
		{
			base.Controls.Clear();
			this.ButtonSize = 50;
			LoadCell loadCell = new LoadCell();
			loadCell.ShowCell(this, this.ThuMuc);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmShowCell_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmShowCell_FormClosed(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x040001BF RID: 447
		private string ThuMuc;

		// Token: 0x040001C0 RID: 448
		private Button[] button;

		// Token: 0x040001C1 RID: 449
		public string FileCell = "";

		// Token: 0x040001C2 RID: 450
		private ArrayList ArrFileName = new ArrayList();

		// Token: 0x040001C3 RID: 451
		public int ButtonSize;
	}
}
