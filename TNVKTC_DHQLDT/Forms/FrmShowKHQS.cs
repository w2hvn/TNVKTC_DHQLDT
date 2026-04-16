using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using CellBusiness;
using DrawCells;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001F RID: 31
	public partial class FrmShowKHQS : Form
	{
		// Token: 0x0600021A RID: 538 RVA: 0x00034398 File Offset: 0x00032598
		public FrmShowKHQS()
		{
			this.InitializeComponent();
			this.width = (this.height = 16);
			base.FormClosed += this.FrmShowKHQS_FormClosed;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00034408 File Offset: 0x00032608
		private void FrmShowKHQS_FormClosed(object sender, FormClosedEventArgs e)
		{
			try
			{
				DefineObject.dlgShowCell.show = false;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0003443C File Offset: 0x0003263C
		private void FrmShowKHQS_Load(object sender, EventArgs e)
		{
			this.listview.ItemSelectionChanged += this.listview_ItemSelectionChanged;
			this.listview.ColumnClick += this.listview_ColumnClick;
			this.show = true;
			this.listview.ItemCheck += this.listview_ItemCheck;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0003449C File Offset: 0x0003269C
		private ArrayList LayTyLe(string cellname)
		{
			ArrayList result;
			try
			{
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				elementScanCriteria.IncludeType(MsdElementType.CellHeader);
				elementScanCriteria.IncludeOnlyCell(cellname);
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
				ArrayList arrayList = new ArrayList();
				while (elementEnumerator.MoveNext())
				{
					if (elementEnumerator.Current.Type == MsdElementType.CellHeader)
					{
						if (elementEnumerator.Current.AsCellElement().Name == cellname)
						{
							arrayList.Add(elementEnumerator.Current.AsCellElement().Scale.X);
						}
					}
				}
				if (arrayList != null && arrayList.Count > 0)
				{
					result = arrayList;
				}
				else
				{
					ElementScanCriteria elementScanCriteria2 = new ElementScanCriteriaClass();
					elementScanCriteria2.IncludeType(MsdElementType.CellHeader);
					ElementEnumerator elementEnumerator2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria2);
					while (elementEnumerator2.MoveNext())
					{
						if (elementEnumerator2.Current.Type == MsdElementType.CellHeader)
						{
							if (elementEnumerator2.Current.AsCellElement().Name == cellname)
							{
								arrayList.Add(elementEnumerator2.Current.AsCellElement().Scale.X);
							}
							else
							{
								ElementEnumerator subElements = elementEnumerator2.Current.AsCellElement().GetSubElements();
								while (subElements.MoveNext())
								{
									if (subElements.Current.Type == MsdElementType.CellHeader)
									{
										if (subElements.Current.AsCellElement().Name == cellname)
										{
											arrayList.Add(subElements.Current.AsCellElement().Scale.X);
										}
									}
								}
							}
						}
					}
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000346B0 File Offset: 0x000328B0
		private void listview_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.listview.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo cellInfo = (CellInfo)listViewItem.Tag;
					LoadCell loadCell = new LoadCell();
					loadCell.LoadThuVienCell(cellInfo);
					DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
					if (cellInfo == null)
					{
						MessageBox.Show("Không tìm thấy cell", "Lỗi khi chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 1)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 3)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 2)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 4)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauDem_Dich;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 5)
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
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 6)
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
						 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
						 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin(string.Concat(new string[]
						{
							"ac=",
							cellInfo.TenCellChinh,
							";set item toolsettings actvxscale=",
							cellInfo.TyLe,
							"; set item toolsettings celltruescaletoggle=1; aa=0"
						}));
						this.listview.Items[0].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002069 File Offset: 0x00000269
		private void listview_ItemCheck(object sender, ItemCheckEventArgs e)
		{
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002069 File Offset: 0x00000269
		private void listview_ColumnClick(object sender, ColumnClickEventArgs e)
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000349C0 File Offset: 0x00032BC0
		private void listview_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.listview.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo cellInfo = (CellInfo)listViewItem.Tag;
					LoadCell loadCell = new LoadCell();
					loadCell.LoadThuVienCell(cellInfo);
					DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
					if (cellInfo == null)
					{
						MessageBox.Show("Không tìm thấy cell", "Lỗi khi chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						if (StaticObjects.DefineObject.ScallCell == null)
						{
							StaticObjects.DefineObject.ScallCell = new ArrayList();
							ArrayList arrayList = this.LayTyLe(cellInfo.TenCellChinh);
							if (arrayList == null || arrayList.Count <= 1)
							{
								if (arrayList != null && arrayList.Count == 1)
								{
									((CellInfo)this.listview.SelectedItems[0].Tag).TyLe = ((AddValueStr)arrayList[0]).Value.Replace(",", ".");
									cellInfo.TyLe = ((AddValueStr)arrayList[0]).Value.Replace(",", ".");
								}
							}
						}
						if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 1)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 3)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 2)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 4)
						{
							 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauDem_Dich;
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 5)
						{
							if (StaticObjects.DefineObject.DichTa == 2)
							{
								 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color =  StaticObjects.DefineObject.MauChinh_Dich;
							}
							else if (StaticObjects.DefineObject.DichTa == 1)
							{
								 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
							}
							else if (StaticObjects.DefineObject.DichTa == 3)
							{
								 StaticObjects.DefineObject.MicroApp.ActiveSettings.Color = StaticObjects.DefineObject.MauChinh_Ta;
							}
						}
						else if (drawCells.LoaiCell(cellInfo.TenCellChinh) == 6)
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
						 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
						 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin(string.Concat(new string[]
						{
							"ac=",
							cellInfo.TenCellChinh,
							"; set item toolsettings celltruescaletoggle=1; aa=0"
						}));
						e.Item.Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00034DEC File Offset: 0x00032FEC
		public void LoadCell(bool create)
		{
			try
			{
				int num;
				int num2;
				if (!create)
				{
					num = this.width;
					num2 = this.height;
				}
				else
				{
					num2 = (num = 32);
				}
				CellBusiness.LoadCell loadCell = new CellBusiness.LoadCell();
				Size size = default(Size);
				this.listview = loadCell.ShowCell(this.ThuMuc, ref this.imagelist, num, num2, ref size);
				base.Controls.Add(this.listview);
				ListViewSpacing.SetListViewSpacing(this.listview, this.imagelist);
				base.Width = size.Width;
				base.Height = size.Height;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002069 File Offset: 0x00000269
		private void listView1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040001D0 RID: 464
		private ImageList imagelist = new ImageList();

		// Token: 0x040001D1 RID: 465
		private ListView listview = new ListView();

		// Token: 0x040001D2 RID: 466
		public bool show = false;

		// Token: 0x040001D3 RID: 467
		public string ThuMuc = "";

		// Token: 0x040001D4 RID: 468
		public int width;

		// Token: 0x040001D5 RID: 469
		public int height;
	}
}
