using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000012 RID: 18
	public partial class FrmDatKhoGiay : Form
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00002239 File Offset: 0x00000439
		public FrmDatKhoGiay()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002252 File Offset: 0x00000452
		private void FrmDatKhoGiay_Load(object sender, EventArgs e)
		{
			this.cb_KhoGiay.SelectedIndex = 0;
			this.cb_NgangDoc.SelectedIndex = 0;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00021C30 File Offset: 0x0001FE30
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cb_NgangDoc.Text.Trim() == "" || this.cb_KhoGiay.Text.Trim() == "" || this.tb_LeDuoi.Text.Trim() == "" || this.tb_LePhai.Text.Trim() == "" || this.tb_LeTrai.Text.Trim() == "" || this.tb_LeTren.Text.Trim() == "")
				{
					MessageBox.Show("Chưa nhập đầy đủ thông tin", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					CheckData checkData = new CheckData();
					if (!checkData.CheckNumber(this.tb_LeTren.Text) || !checkData.CheckNumber(this.tb_LeTrai.Text) || !checkData.CheckNumber(this.tb_LePhai.Text) || !checkData.CheckNumber(this.tb_LeDuoi.Text))
					{
						MessageBox.Show("Thông tin các lề không đúng", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						int num = 0;
						string text = this.cb_NgangDoc.Text;
						if (text != null)
						{
							if (!(text == "Đặt nằm ngang"))
							{
								if (text == "Đặt nằm dọc")
								{
									num = 2;
								}
							}
							else
							{
								num = 1;
							}
						}
						if (num == 0)
						{
							MessageBox.Show("Thông tin đặt khổ giấy ngang/dọc không đúng", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							double num3;
							double num2 = num3 = 0.0;
							double num4 = 2.0;
							text = this.cb_KhoGiay.Text;
							if (text != null)
							{
								if (!(text == "A0"))
								{
									if (!(text == "A1"))
									{
										if (!(text == "A2"))
										{
											if (!(text == "A3"))
											{
												if (text == "A4")
												{
													if (num == 1)
													{
														num3 = 297.0;
														num2 = 210.0;
													}
													else
													{
														num2 = 297.0;
														num3 = 210.0;
													}
													num4 = 2.0;
												}
											}
											else
											{
												if (num == 1)
												{
													num3 = 420.0;
													num2 = 297.0;
												}
												else
												{
													num2 = 420.0;
													num3 = 297.0;
												}
												num4 = 3.0;
											}
										}
										else
										{
											if (num == 1)
											{
												num3 = 594.0;
												num2 = 420.0;
											}
											else
											{
												num3 = 420.0;
												num2 = 594.0;
											}
											num4 = 4.0;
										}
									}
									else
									{
										if (num == 1)
										{
											num3 = 841.0;
											num2 = 594.0;
										}
										else
										{
											num2 = 841.0;
											num3 = 594.0;
										}
										num4 = 4.5;
									}
								}
								else
								{
									if (num == 1)
									{
										num3 = 1189.0;
										num2 = 841.0;
									}
									else
									{
										num2 = 1189.0;
										num3 = 841.0;
									}
									num4 = 5.5;
								}
							}
							if (num2 == 0.0 || num3 == 0.0)
							{
								MessageBox.Show("Thông tin khổ giấy không đúng", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							else
							{
								double num5 = (double)Convert.ToInt32(this.tb_LeTrai.Text);
								double num6 = (double)Convert.ToInt32(this.tb_LePhai.Text);
								double num7 = (double)Convert.ToInt32(this.tb_LeTren.Text);
								double num8 = (double)Convert.ToInt32(this.tb_LeDuoi.Text);
								num3 += 2.0;
								num2 += 2.0;
								Point3d[] array = new Point3d[5];
								array[0] = default(Point3d);
								array[0].X = 0.0;
								array[0].Y = 0.0;
								array[1].X = num3 / num4 * 100.0;
								array[1].Y = 0.0;
								array[2].X = array[1].X;
								array[2].Y = num2 / num4 * 100.0;
								array[3].X = 0.0;
								array[3].Y = array[2].Y;
								array[4].X = 0.0;
								array[4].Y = 0.0;
								Element element =  StaticObjects.DefineObject.MicroApp.CreateShapeElement1(null, ref array, MsdFillMode.NotFilled);
								 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(element);
								array[0] = default(Point3d);
								array[0].X = 100.0 * (num5 / num4);
								array[0].Y = 100.0 * (num7 / num4);
								array[1].X = array[1].X - num6 / num4 * 100.0;
								array[1].Y = array[0].Y;
								array[2].X = array[1].X;
								array[2].Y = array[2].Y - num8 / num4 * 100.0;
								array[3].X = array[0].X;
								array[3].Y = array[2].Y;
								array[4].X = array[0].X;
								array[4].Y = array[0].Y;
								Element element2 =  StaticObjects.DefineObject.MicroApp.CreateShapeElement1(null, ref array, MsdFillMode.NotFilled);
								 StaticObjects.DefineObject.MicroApp.ActiveModelReference.AddElement(element2);
								this.DestroyHandle();
							}
						}
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}
	}
}
