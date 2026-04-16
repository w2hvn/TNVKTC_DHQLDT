using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000023 RID: 35
	public partial class FrmWait : Form
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0003C26C File Offset: 0x0003A46C
		public FrmWait()
		{
			try
			{
				this.InitializeComponent();
				base.FormClosing += this.FrmWait_FormClosing;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function FrmWait is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0003C2E4 File Offset: 0x0003A4E4
		private void FrmWait_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!this.Exit)
			{
				e.Cancel = true;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0003C304 File Offset: 0x0003A504
		public void Init(int Max)
		{
			try
			{
				this.progressBar1.Maximum = Max;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Init is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0003C358 File Offset: 0x0003A558
		public void SetValue(int value)
		{
			try
			{
				this.progressBar1.Value = value;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0003C390 File Offset: 0x0003A590
		public void ExitProg()
		{
			try
			{
				this.Exit = true;
				this.DestroyHandle();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ExitProg is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmWait_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x04000256 RID: 598
		public bool Exit = false;
	}
}
