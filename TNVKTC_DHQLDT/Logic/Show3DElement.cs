using System;
using System.IO;
using Bentley.Interop.MicroStationDGN;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000036 RID: 54
	public class Show3DElement
	{
		// Token: 0x06000378 RID: 888 RVA: 0x00043B08 File Offset: 0x00041D08
		public void AllElementToImage()
		{
			try
			{
				string text = this.MicroApp.ActiveDesignFile.Path + "\\" + this.MicroApp.ActiveDesignFile.Name + ".inf";
				text = text.Replace("\\\\", "\\");
				if (File.Exists(text))
				{
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x040002CE RID: 718
		private Application MicroApp;
	}
}
