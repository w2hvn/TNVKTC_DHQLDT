using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	public partial class FrmWait : Form
	{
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

		private void FrmWait_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!this.Exit)
			{
				e.Cancel = true;
			}
		}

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

		public void SetValue(int value)
		{
			try
			{
				this.progressBar1.Value = value;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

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

		private void FrmWait_Load(object sender, EventArgs e)
		{
		}

		public bool Exit = false;
	}
}
