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
	public partial class FrmThongTinChuyenDoi : Form
	{
		public FrmThongTinChuyenDoi()
		{
			this.InitializeComponent();
		}

		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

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

		public bool isCancel = true;

		public double kinhtuyentruc;

		public int Zone;
	}
}
