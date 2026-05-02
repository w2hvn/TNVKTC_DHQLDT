using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	public partial class FrmChonLucNet : Form
	{
		public FrmChonLucNet()
		{
			this.InitializeComponent();
		}

		private void FrmChonLucNet_Load(object sender, EventArgs e)
		{
		}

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

		public double Result = 20.0;

		public bool isCancel = true;

		public double ThamSo = 5.0;
	}
}
