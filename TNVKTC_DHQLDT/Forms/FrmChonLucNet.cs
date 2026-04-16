using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000C RID: 12
	public partial class FrmChonLucNet : Form
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00002158 File Offset: 0x00000358
		public FrmChonLucNet()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmChonLucNet_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0001EA1C File Offset: 0x0001CC1C
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				CheckData checkData = new CheckData();
				if (this.tb_BeRong.Text.Trim() == "" || this.tb_ThamSo.Text.Trim() == "")
				{
					MessageBox.Show("Chưa nhập khoảng cách hoặc tham số loại bỏ các điểm", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (!checkData.CheckNumberDouble(this.tb_BeRong.Text) || !checkData.CheckNumberDouble(this.tb_BeRong.Text))
					{
						if (!checkData.CheckNumber(this.tb_BeRong.Text))
						{
							MessageBox.Show("Nhập khoảng cách hoặc tham số loại bỏ các điểm không đúng", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return;
						}
					}
					this.Result = ConvertNumber.ConvertToDouble(this.tb_BeRong.Text);
					this.ThamSo = ConvertNumber.ConvertToDouble(this.tb_ThamSo.Text);
					this.isCancel = false;
					this.DestroyHandle();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0400007A RID: 122
		public double Result = 20.0;

		// Token: 0x0400007B RID: 123
		public bool isCancel = true;

		// Token: 0x0400007C RID: 124
		public double ThamSo = 5.0;
	}
}
