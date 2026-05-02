using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	public partial class FrmShowImage : Form
	{
		public FrmShowImage()
		{
			this.InitializeComponent();
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void FrmShowImage_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.comboBox1.Items.Clear();
		}
	}
}
