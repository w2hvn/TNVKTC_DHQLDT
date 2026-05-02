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
	public partial class FrmViewCell : Form
	{
		public FrmViewCell()
		{
			this.InitializeComponent();
			this.width = (this.height = 16);
		}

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

		private void Form1_Load(object sender, EventArgs e)
		{
			this.listview.ItemSelectionChanged += this.listview_ItemSelectionChanged;
			this.listview.ColumnClick += this.listview_ColumnClick;
			this.show = true;
			this.listview.ItemCheck += this.listview_ItemCheck;
		}

		private void listview_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			MessageBox.Show("afasdfasdfas");
		}

		private void listview_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			MessageBox.Show(e.Column.ToString());
		}

		private void listview_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
		{
			MessageBox.Show(e.Item.Name);
		}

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

		private void listView1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void FrmViewCell_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.show = false;
		}

		private ImageList imagelist = new ImageList();

		public string ThuMuc = "";

		public int width;

		public int height;
	}
}
