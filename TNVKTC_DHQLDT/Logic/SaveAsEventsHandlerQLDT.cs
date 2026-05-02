using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;

namespace TNVKTC_DHQLDT
{
	[StructLayout(LayoutKind.Sequential)]
	public class SaveAsEventsHandlerQLDT : ISaveAsEvents
	{
		public SaveAsEventsHandlerQLDT(Bentley.Interop.MicroStationDGN.Application app, FrmMain MainForm, int mColor, int sColor, int mColorD, int sColorD, int mColorT, int sColorT)
		{
			this.MicroApp = app;
			this.MasterColor = mColor;
			this.SlaverColor = sColor;
			this.MasterColorD = mColorD;
			this.MasterColorT = mColorT;
			this.SlaverColorD = sColorD;
			this.SlaverColorT = sColorT;
			this.dlgMain = MainForm;
		}

		public SaveAsEventsHandlerQLDT()
		{
		}

		public string RemoveExternFile(string FileName)
		{
			string result;
			try
			{
				string[] array = FileName.Split(new char[]
				{
					'.'
				});
				string text = "";
				if (array.Length <= 0)
				{
					result = "";
				}
				else
				{
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
					result = text;
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		void ISaveAsEvents.AfterSaveAs()
		{
			try
			{
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		void ISaveAsEvents.AfterRemap(DesignFile TheDesignFile, MsdDesignFileFormat SavedFormat, string DestinationFilename)
		{
			try
			{
				File.Copy(this.RemoveExternFile(TheDesignFile.FullName) + ".xml", this.RemoveExternFile(DestinationFilename) + ".xml");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		void ISaveAsEvents.BeforeRemap(DesignFile TheDesignFile, MsdDesignFileFormat SavedFormat, string DestinationFilename)
		{
		}

		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		public int MasterColor = 1;

		public int SlaverColor = 2;

		public int MasterColorD = 1;

		public int SlaverColorD = 2;

		public int MasterColorT = 3;

		public int SlaverColorT = 4;

		public FrmMain dlgMain;
	}
}
