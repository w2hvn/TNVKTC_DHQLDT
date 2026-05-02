using System;
using System.IO;
using Bentley.Interop.MicroStationDGN;

namespace TNVKTC_DHQLDT
{
	public class Show3DElement
	{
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

		private Application MicroApp;
	}
}
