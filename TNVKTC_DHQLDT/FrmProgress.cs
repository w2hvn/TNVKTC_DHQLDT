using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001B RID: 27
	public partial class FrmProgress : Form
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x000023BD File Offset: 0x000005BD
		public FrmProgress()
		{
			this.InitializeComponent();
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000023DD File Offset: 0x000005DD
		public void Init(int max)
		{
			this.progressBar1.Maximum = max;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000023ED File Offset: 0x000005ED
		public void InsertTitle(string title)
		{
			this.l_Tite.Text = title;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000023FD File Offset: 0x000005FD
		public void InsertPost(int pos)
		{
			this.progressBar1.Value = pos;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmProgress_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000240D File Offset: 0x0000060D
		public void CloseFrom()
		{
			base.Dispose();
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000305F4 File Offset: 0x0002E7F4
		private void FrmProgress_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!this.exit)
			{
				e.Cancel = true;
			}
			else
			{
				e.Cancel = false;
			}
		}

		// Token: 0x04000195 RID: 405
		private bool exit = false;
	}
}
