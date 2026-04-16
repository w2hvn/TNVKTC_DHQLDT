using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001E RID: 30
	public partial class FrmShowImage : Form
	{
		// Token: 0x06000214 RID: 532 RVA: 0x00002468 File Offset: 0x00000668
		public FrmShowImage()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002069 File Offset: 0x00000269
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmShowImage_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002481 File Offset: 0x00000681
		private void button1_Click(object sender, EventArgs e)
		{
			this.comboBox1.Items.Clear();
		}
	}
}
