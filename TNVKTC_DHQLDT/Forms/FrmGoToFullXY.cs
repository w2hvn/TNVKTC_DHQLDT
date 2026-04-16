using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using NumberBusiness;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000017 RID: 23
	public partial class FrmGoToFullXY : Form
	{
		// Token: 0x06000140 RID: 320 RVA: 0x000022A8 File Offset: 0x000004A8
		public FrmGoToFullXY()
		{
			this.InitializeComponent();
			base.FormClosed += this.FrmGoToFullXY_FormClosed;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000022DB File Offset: 0x000004DB
		private void FrmGoToFullXY_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000022E5 File Offset: 0x000004E5
		private void FrmDatVungTacChien_Load(object sender, EventArgs e)
		{
			this.isShow = true;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00025CF4 File Offset: 0x00023EF4
		private void b_Scan_Click(object sender, EventArgs e)
		{
			ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
			if (selectedElements == null)
			{
				MessageBox.Show("Không tìm thấy vùng tác nghiệp", "Thông báo lỗi tìm vùng tác nghiệp", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				bool flag = false;
				ShapeElement shapeElement = null;
				while (selectedElements.MoveNext())
				{
					if (selectedElements.Current.IsShapeElement())
					{
						shapeElement = (ShapeElement)selectedElements.Current;
						flag = true;
						break;
					}
				}
				if (!flag || shapeElement == null)
				{
					MessageBox.Show("Không tìm thấy vùng tác nghiệp", "Thông báo lỗi tìm vùng tác nghiệp", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					Point3d[] vertices = shapeElement.GetVertices();
					if (vertices.Length < 4)
					{
						MessageBox.Show("Không tìm thấy vùng tác nghiệp", "Thông báo lỗi tìm vùng tác nghiệp", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						double x = vertices[0].X;
						double x2 = vertices[0].X;
						double y = vertices[0].Y;
						double y2 = vertices[0].Y;
						for (int i = 0; i < vertices.Length; i++)
						{
							if (x > vertices[i].X)
							{
								x = vertices[i].X;
							}
							if (x2 < vertices[i].X)
							{
								x2 = vertices[i].X;
							}
							if (y < vertices[i].Y)
							{
								y = vertices[i].Y;
							}
							if (y2 > vertices[i].Y)
							{
								y2 = vertices[i].Y;
							}
						}
						string[] array = x.ToString().Split(new char[]
						{
							'.'
						});
						this.t_XLeft.Text = array[0];
						string[] array2 = y.ToString().Split(new char[]
						{
							'.'
						});
						this.t_YLeft.Text = array2[0];
						string[] array3 = x2.ToString().Split(new char[]
						{
							'.'
						});
					}
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00025F84 File Offset: 0x00024184
		private void TinhToan(Point3d tempextents, Point3d centerpoint, ref Point3d Origin, ref Point3d Extents)
		{
			try
			{
				Extents = default(Point3d);
				Extents.Y = 3000.0;
				Extents.X = tempextents.X * 3000.0 / tempextents.Y;
				Extents.Z = 0.0;
				Origin = default(Point3d);
				Origin.Y = centerpoint.Y - 1000.0;
				double num = Extents.X - 1000.0;
				num /= 2.0;
				Origin.X = centerpoint.X - num;
				Origin.Z = 0.0;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00026050 File Offset: 0x00024250
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			if (this.t_XLeft.Text.Trim() == "" || this.t_YLeft.Text.Trim() == "")
			{
				MessageBox.Show("Chưa nhập đầy đủ thông tin tọa độ muốn nhảy đến", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (this.t_XLeft.Text.Trim().Length < 3 || this.t_YLeft.Text.Trim().Length < 3 || this.t_XLeft.Text.Trim().Length > 4 || this.t_YLeft.Text.Trim().Length > 4)
			{
				MessageBox.Show("Chưa nhập đầy đủ thông tin tọa độ muốn nhảy đến", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				CheckData checkData = new CheckData();
				if (!checkData.CheckNumber(this.t_XLeft.Text) || !checkData.CheckNumber(this.t_YLeft.Text))
				{
					MessageBox.Show("Thông tin chưa chính xác", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					Point3d centerpoint = default(Point3d);
					centerpoint.X = ConvertNumber.ConvertToDouble(this.t_XLeft.Text + "000");
					centerpoint.Y = ConvertNumber.ConvertToDouble(this.t_YLeft.Text + "000");
					centerpoint.Z = 0.0;
					for (int i = 1; i <= 8; i++)
					{
						try
						{
							Point3d tempextents = default(Point3d);
							tempextents =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].get_Extents();

							Point3d point3d = default(Point3d);
							Point3d point3d2 = default(Point3d);
							this.TinhToan(tempextents, centerpoint, ref point3d, ref point3d2);
							Matrix3d rotation = StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].get_Rotation();

							StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].SetArea(ref point3d, ref point3d2, ref rotation, 0.0);
							 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Views[i].Redraw();
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
					}
				}
			}
		}

		// Token: 0x040000E4 RID: 228
		public bool isShow = false;
	}
}
