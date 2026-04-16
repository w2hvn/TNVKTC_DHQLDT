using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using GoToPosition;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000018 RID: 24
	public partial class FrmGoToXY : Form
	{
		// Token: 0x06000148 RID: 328 RVA: 0x000022EF File Offset: 0x000004EF
		public FrmGoToXY()
		{
			this.InitializeComponent();
			base.FormClosed += this.FrmGoToXY_FormClosed;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002322 File Offset: 0x00000522
		private void FrmGoToXY_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000021C2 File Offset: 0x000003C2
		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000267A0 File Offset: 0x000249A0
		private void b_ThucHien_Click(object sender, EventArgs e)
		{
			GoToPosition.GoToPosition goToPosition = new GoToPosition.GoToPosition();
			goToPosition.GoToXY(this.tb_ToaDo.Text);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000232C File Offset: 0x0000052C
		private void FrmGoToXY_Load(object sender, EventArgs e)
		{
			this.isShow = true;
		}

		// Token: 0x040000EC RID: 236
		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		// Token: 0x040000ED RID: 237
		public bool isShow = false;
	}
}
