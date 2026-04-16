using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002D RID: 45
	public partial class FrmKinhTuyenTruc : Form
	{
		// Token: 0x060002FC RID: 764 RVA: 0x00002778 File Offset: 0x00000978
		public FrmKinhTuyenTruc()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000021C2 File Offset: 0x000003C2
		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0003F5F8 File Offset: 0x0003D7F8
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

		// Token: 0x04000294 RID: 660
		public bool isCancel = true;

		// Token: 0x04000295 RID: 661
		public double kinhtuyentruc;

		// Token: 0x04000296 RID: 662
		public int Zone;
	}
}
