using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	public partial class FrmProgress : Form
	{
		public FrmProgress()
		{
			this.InitializeComponent();
		}

		public void Init(int max)
		{
			this.progressBar1.Maximum = max;
		}

		public void InsertTitle(string title)
		{
			this.l_Tite.Text = title;
		}

		public void InsertPost(int pos)
		{
			this.progressBar1.Value = pos;
		}

		private void FrmProgress_Load(object sender, EventArgs e)
		{
		}

		public void CloseFrom()
		{
			base.Dispose();
		}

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

		private bool exit = false;
	}
}
