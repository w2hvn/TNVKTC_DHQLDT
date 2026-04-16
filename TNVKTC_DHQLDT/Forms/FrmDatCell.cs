using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using DrawCells;
using GoToPosition;
using NumberBusiness;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000010 RID: 16
	public partial class FrmDatCell : Form
	{
		// Token: 0x06000107 RID: 263 RVA: 0x000021E5 File Offset: 0x000003E5
		public FrmDatCell()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002205 File Offset: 0x00000405
		public void Init(CellInfo _CellActive)
		{
			this.CellActive = _CellActive;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmDatCell_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000200A0 File Offset: 0x0001E2A0
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				CheckData checkData = new CheckData();
				if (this.tb_ToaDo.Text.Trim() == "")
				{
					MessageBox.Show("Chưa nhập tọa độ để đặt ký hiệu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!checkData.CheckNumber(this.tb_ToaDo.Text))
				{
					MessageBox.Show("Thông số về tọa độ không chính xác", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string number2;
					string number = number2 = "0";
					if (! StaticObjects.DefineObject.cVungTacNgiep.LayToaDoDayDuTrongKhuVucTacNghiep(this.tb_ToaDo, ref number2, ref number))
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
						point3d2.X = ConvertNumber.ConvertToDouble(this.CellActive.TyLe);
						point3d2.Y = ConvertNumber.ConvertToDouble(this.CellActive.TyLe);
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
						 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
						 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("set item toolsettings actvxscale=" + this.CellActive.TyLe.Replace(",", "."));
						CellElement cellElement =  StaticObjects.DefineObject.MicroApp.CreateCellElement2(this.CellActive.TenCellChinh, ref point3d, ref point3d2, true, ref matrix3d);
						DrawCells.DrawCells drawCells = new DrawCells.DrawCells();
						if (drawCells.LoaiCell(cellElement.Name) == 1)
						{
							cellElement.Color = StaticObjects.DefineObject.MauChinh_Ta;
						}
						else if (drawCells.LoaiCell(cellElement.Name) == 3)
						{
							cellElement.Color =  StaticObjects.DefineObject.MauChinh_Dich;
						}
						else if (drawCells.LoaiCell(cellElement.Name) == 2)
						{
							cellElement.Color = StaticObjects.DefineObject.MauDem_Ta;
						}
						else if (drawCells.LoaiCell(cellElement.Name) == 4)
						{
							cellElement.Color =  StaticObjects.DefineObject.MauDem_Dich;
						}
						else if (drawCells.LoaiCell(cellElement.Name) == 5)
						{
							if (StaticObjects.DefineObject.DichTa == 2)
							{
								cellElement.Color =  StaticObjects.DefineObject.MauChinh_Dich;
							}
							else
							{
								cellElement.Color = StaticObjects.DefineObject.MauChinh_Ta;
							}
						}
						else if (drawCells.LoaiCell(cellElement.Name) == 6)
						{
							if (StaticObjects.DefineObject.DichTa == 2)
							{
								cellElement.Color =  StaticObjects.DefineObject.MauDem_Dich;
							}
							else
							{
								cellElement.Color = StaticObjects.DefineObject.MauDem_Ta;
							}
						}
						 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(cellElement);
						cellElement.Redraw(MsdDrawingMode.Normal);
						GoToPosition.GoToPosition goToPosition = new GoToPosition.GoToPosition();
						goToPosition.GoToXY(this.tb_ToaDo.Text);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Đặt ký hiệu gặp sự cố", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002069 File Offset: 0x00000269
		private void tb_ToaDo_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000204F0 File Offset: 0x0001E6F0
		private void tb_ToaDo_KeyUp(object sender, KeyEventArgs e)
		{
			try
			{
				if ((e.KeyValue < 48 || e.KeyValue > 57) && e.KeyData != Keys.Return)
				{
					char c = (char)e.KeyValue;
					string text = this.tb_ToaDo.Text.ToLower();
					text = text.Replace(c.ToString().ToLower(), "");
					this.tb_ToaDo.Text = text;
				}
				else if (e.KeyData != Keys.Return)
				{
					if (this.tb_ToaDo.Text.Length > 5)
					{
						string text = this.tb_ToaDo.Text.ToLower();
						text = text.Substring(0, 5);
						this.tb_ToaDo.Text = text;
					}
				}
				else if (e.KeyData == Keys.Return)
				{
					this.button1_Click(null, null);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000220F File Offset: 0x0000040F
		private void FrmDatCell_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		// Token: 0x04000096 RID: 150
		public CellInfo CellActive;
	}
}
