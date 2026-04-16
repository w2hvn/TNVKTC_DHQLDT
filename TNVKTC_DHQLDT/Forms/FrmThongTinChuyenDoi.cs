using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NumberBusiness;
using Objects;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000021 RID: 33
	public partial class FrmThongTinChuyenDoi : Form
	{
		// Token: 0x0600025B RID: 603 RVA: 0x00002517 File Offset: 0x00000717
		public FrmThongTinChuyenDoi()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x000021C2 File Offset: 0x000003C2
		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0003AE8C File Offset: 0x0003908C
		private void b_ThucHien_Click(object sender, EventArgs e)
		{
			try
			{
				CheckData checkData = new CheckData();
				if (this.tb_TyLeBD.Text.Trim() == "" || this.tb_KinhTuyen.Text.Trim() == "" || this.tb_LechX.Text.Trim() == "" || this.tb_LechY.Text.Trim() == "")
				{
					MessageBox.Show("Chưa nhập đúng các thông số", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!checkData.CheckNumberDouble(this.tb_KinhTuyen.Text.Trim()) || !checkData.CheckNumberDouble(this.tb_TyLeBD.Text.Trim()) || !checkData.CheckNumberDouble(this.tb_LechX.Text.Trim()) || !checkData.CheckNumberDouble(this.tb_LechY.Text.Trim()))
				{
					MessageBox.Show("Chưa nhập đúng các thông số", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (ConvertNumber.ConvertToDouble(this.tb_TyLeBD.Text) >= 25000.0)
					{
						this.Zone = 6;
						if (ConvertNumber.ConvertToDouble(this.tb_KinhTuyen.Text) >= 108.0)
						{
							this.kinhtuyentruc = 111.0;
						}
						else
						{
							this.kinhtuyentruc = 105.0;
						}
					}
					else
					{
						this.Zone = 3;
						if (ConvertNumber.ConvertToDouble(this.tb_KinhTuyen.Text) <= 106.5)
						{
							this.kinhtuyentruc = 105.0;
						}
						else if (ConvertNumber.ConvertToDouble(this.tb_KinhTuyen.Text) >= 106.5 && ConvertNumber.ConvertToDouble(this.tb_KinhTuyen.Text) < 109.5)
						{
							this.kinhtuyentruc = 108.0;
						}
						else
						{
							this.kinhtuyentruc = 111.0;
						}
					}
					 StaticObjects.DefineObject.KinhTuyenTruc = this.kinhtuyentruc;
					 StaticObjects.DefineObject.Zone = this.Zone;
					 StaticObjects.DefineObject.TrungBinhLechX = ConvertNumber.ConvertToDouble(this.tb_LechX.Text.Trim());
					 StaticObjects.DefineObject.TrungBinhLechY = ConvertNumber.ConvertToDouble(this.tb_LechY.Text.Trim());
					string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
					char[] separator = new char[]
					{
						'.'
					};
					string[] array = text.Split(separator);
					if (array.Length >= 2)
					{
						text = "";
						for (int i = 0; i < array.Length - 1; i++)
						{
							if (text == "")
							{
								text = array[i];
							}
							else
							{
								text = text + "." + array[i];
							}
						}
					}
					string text2 = string.Concat(new string[]
					{
						 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
						"\\",
						text,
						"\\",
						 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
						".Zone"
					});
					text2 = text2.Replace("\\\\", "\\");
					StreamWriter streamWriter = new StreamWriter(text2);
					string text3 = "<LechToaDo>";
					text3 = text3 + "<KinhTuyenTruc>" +  StaticObjects.DefineObject.KinhTuyenTruc.ToString() + "</KinhTuyenTruc>";
					text3 = text3 + "<Zone>" +  StaticObjects.DefineObject.Zone.ToString() + "</Zone>";
					text3 = text3 + "<TrungBinhLechX>" +  StaticObjects.DefineObject.TrungBinhLechX.ToString() + "</TrungBinhLechX>";
					text3 = text3 + "<TrungBinhLechY>" +  StaticObjects.DefineObject.TrungBinhLechY.ToString() + "</TrungBinhLechY>";
					text3 += "</LechToaDo>";
					streamWriter.Write(text3);
					streamWriter.Close();
					streamWriter.Dispose();
					this.isCancel = false;
					this.DestroyHandle();
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0003B2DC File Offset: 0x000394DC
		private void FrmThongTinChuyenDoi_Load(object sender, EventArgs e)
		{
			try
			{
				this.tb_LechY.Text =  StaticObjects.DefineObject.TrungBinhLechY.ToString();
				this.tb_LechX.Text =  StaticObjects.DefineObject.TrungBinhLechX.ToString();
				if ( StaticObjects.DefineObject.Zone == 6)
				{
					this.tb_TyLeBD.Text = "25.000";
				}
				else
				{
					this.tb_TyLeBD.Text = "10.000";
				}
				this.tb_KinhTuyen.Text =  StaticObjects.DefineObject.KinhTuyenTruc.ToString();
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0400023F RID: 575
		public bool isCancel = true;

		// Token: 0x04000240 RID: 576
		public double kinhtuyentruc;

		// Token: 0x04000241 RID: 577
		public int Zone;
	}
}
