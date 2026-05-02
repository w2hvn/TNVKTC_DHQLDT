using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	public partial class FrmKinhTuyenTruc : Form
	{
		public FrmKinhTuyenTruc()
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
				if (this.tb_TyLeBD.Text.Trim() == "" || this.tb_KinhTuyen.Text.Trim() == "" || !checkData.CheckNumberDouble(this.tb_KinhTuyen.Text) || !checkData.CheckNumberDouble(this.tb_TyLeBD.Text))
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
					this.isCancel = false;
					this.DestroyHandle();
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		public bool isCancel = true;

		public double kinhtuyentruc;

		public int Zone;
	}
}
