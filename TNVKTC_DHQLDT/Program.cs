using System;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new FrmMain());
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}
	}
}
