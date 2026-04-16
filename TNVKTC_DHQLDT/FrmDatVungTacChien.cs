using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using DataBase;
using Objects;
using TNVKTC_DHQLDT.Properties;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000013 RID: 19
	public partial class FrmDatVungTacChien : Form
	{
		// Token: 0x06000121 RID: 289 RVA: 0x0000226F File Offset: 0x0000046F
		public FrmDatVungTacChien()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmDatVungTacChien_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00023040 File Offset: 0x00021240
		private void b_Scan_Click(object sender, EventArgs e)
		{
			try
			{
				ElementEnumerator selectedElements = this.MicroApp.ActiveModelReference.GetSelectedElements();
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
							this.t_XRight.Text = array3[0];
							string[] array4 = y2.ToString().Split(new char[]
							{
								'.'
							});
							this.t_YRight.Text = array4[0];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00023354 File Offset: 0x00021554
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.t_XLeft.Text.Trim() == "" || this.t_XRight.Text.Trim() == "" || this.t_YLeft.Text.Trim() == "" || this.t_YRight.Text.Trim() == "")
				{
					MessageBox.Show("Chưa nhập đầy đủ thông tin vùng tác nghiệp", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					CheckData checkData = new CheckData();
					if (!checkData.CheckNumber(this.t_XLeft.Text) || !checkData.CheckNumber(this.t_XRight.Text) || !checkData.CheckNumber(this.t_YLeft.Text) || !checkData.CheckNumber(this.t_YRight.Text))
					{
						MessageBox.Show("Thông tin chưa chính xác", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (this.cVungTacNgiep.DatKhuVucTacNghiep(this.t_XLeft, this.t_YLeft, this.t_XRight, this.t_YRight))
					{
						MessageBox.Show("Đặt vùng tác nghiệp thành công");
						this.DestroyHandle();
					}
					else
					{
						MessageBox.Show("Đặt vùng tác nghiệp không thành công", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x040000B2 RID: 178
		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		// Token: 0x040000B3 RID: 179
		public KhuVucTacNghiep cVungTacNgiep;
	}
}
