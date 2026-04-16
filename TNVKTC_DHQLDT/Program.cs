using System;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000033 RID: 51
	internal static class Program
	{
		// Token: 0x06000368 RID: 872 RVA: 0x0004368C File Offset: 0x0004188C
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
