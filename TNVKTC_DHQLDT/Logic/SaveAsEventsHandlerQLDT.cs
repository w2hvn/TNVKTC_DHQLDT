using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000035 RID: 53
	[StructLayout(LayoutKind.Sequential)]
	public class SaveAsEventsHandlerQLDT : ISaveAsEvents
	{
		// Token: 0x06000372 RID: 882 RVA: 0x00043940 File Offset: 0x00041B40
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

		// Token: 0x06000373 RID: 883 RVA: 0x0000297F File Offset: 0x00000B7F
		public SaveAsEventsHandlerQLDT()
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000439C0 File Offset: 0x00041BC0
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

		// Token: 0x06000375 RID: 885 RVA: 0x00043A60 File Offset: 0x00041C60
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

		// Token: 0x06000376 RID: 886 RVA: 0x00043A9C File Offset: 0x00041C9C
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

		// Token: 0x06000377 RID: 887 RVA: 0x00002069 File Offset: 0x00000269
		void ISaveAsEvents.BeforeRemap(DesignFile TheDesignFile, MsdDesignFileFormat SavedFormat, string DestinationFilename)
		{
		}

		// Token: 0x040002C6 RID: 710
		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		// Token: 0x040002C7 RID: 711
		public int MasterColor = 1;

		// Token: 0x040002C8 RID: 712
		public int SlaverColor = 2;

		// Token: 0x040002C9 RID: 713
		public int MasterColorD = 1;

		// Token: 0x040002CA RID: 714
		public int SlaverColorD = 2;

		// Token: 0x040002CB RID: 715
		public int MasterColorT = 3;

		// Token: 0x040002CC RID: 716
		public int SlaverColorT = 4;

		// Token: 0x040002CD RID: 717
		public FrmMain dlgMain;
	}
}
