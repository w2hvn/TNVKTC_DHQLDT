using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CellBusiness;
using DrawCells;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000022 RID: 34
	public partial class FrmViewCell : Form
	{
		// Token: 0x06000261 RID: 609 RVA: 0x0003BC54 File Offset: 0x00039E54
		public FrmViewCell()
		{
			this.InitializeComponent();
			this.width = (this.height = 16);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0003BCA8 File Offset: 0x00039EA8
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
						if (!DefineObject.dlgDatCell.isShow)
						{
							DefineObject.dlgDatCell = new FrmDatCell();
							DefineObject.dlgDatCell.Init(cellInfo);
							DefineObject.dlgDatCell.Show(this);
							DefineObject.dlgDatCell.isShow = true;
						}
						else
						{
							DefineObject.dlgDatCell.CellActive = cellInfo;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Button_Click is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0003BFA0 File Offset: 0x0003A1A0
		private void Form1_Load(object sender, EventArgs e)
		{
			this.listview.ItemSelectionChanged += this.listview_ItemSelectionChanged;
			this.listview.ColumnClick += this.listview_ColumnClick;
			this.show = true;
			this.listview.ItemCheck += this.listview_ItemCheck;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002537 File Offset: 0x00000737
		private void listview_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			MessageBox.Show("afasdfasdfas");
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0003C000 File Offset: 0x0003A200
		private void listview_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			MessageBox.Show(e.Column.ToString());
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002545 File Offset: 0x00000745
		private void listview_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
		{
			MessageBox.Show(e.Item.Name);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0003C024 File Offset: 0x0003A224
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
				this.listview.SelectedIndexChanged += this.listview_SelectedIndexChanged;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002069 File Offset: 0x00000269
		private void listView1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002559 File Offset: 0x00000759
		private void FrmViewCell_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.show = false;
		}

		// Token: 0x0400024F RID: 591
		private ImageList imagelist = new ImageList();

		// Token: 0x04000251 RID: 593
		public string ThuMuc = "";

		// Token: 0x04000252 RID: 594
		public int width;

		// Token: 0x04000253 RID: 595
		public int height;
	}
}
