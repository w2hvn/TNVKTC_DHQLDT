using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using GoToPosition;

namespace TNVKTC_DHQLDT
{
	public partial class FrmGoToXY : Form
	{
		public FrmGoToXY()
		{
			this.InitializeComponent();
			base.FormClosed += this.FrmGoToXY_FormClosed;
		}

		private void FrmGoToXY_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		private void b_ThucHien_Click(object sender, EventArgs e)
		{
			GoToPosition.GoToPosition goToPosition = new GoToPosition.GoToPosition();
			goToPosition.GoToXY(this.tb_ToaDo.Text);
		}

		private void FrmGoToXY_Load(object sender, EventArgs e)
		{
			this.isShow = true;
		}

		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		public bool isShow = false;
	}
}
