using System;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using Bentley.MicroStation;
using Bentley.MicroStation.InteropServices;
using Bentley.Windowing;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000034 RID: 52
	[AddIn(MdlTaskID = "AssemblyMgr", KeyinTree = "AssemblyDataManager.commands.xml")]
	public class RunProgram : AddIn
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000436CC File Offset: 0x000418CC
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000295B File Offset: 0x00000B5B
		internal static RunProgram App { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600036B RID: 875 RVA: 0x000436E4 File Offset: 0x000418E4
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00002963 File Offset: 0x00000B63
		internal Bentley.Interop.MicroStationDGN.Application Context { get; private set; }

		// Token: 0x0600036D RID: 877 RVA: 0x0000296C File Offset: 0x00000B6C
		private RunProgram(IntPtr mdlDescriptor) : base(mdlDescriptor)
		{
			RunProgram.App = this;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000436FC File Offset: 0x000418FC
		protected override int Run(string[] commandLine)
		{
			int result;
			try
			{
				this.Context = Utilities.ComApp;
				base.ReloadEvent += this.AddInMain_ReloadEvent;
				base.UnloadedEvent += this.AssemblyDataManager_UnloadedEvent;
				if (RunProgram.pr == null || RunProgram.pr.IsDisposed)
				{
					RunProgram.pr = new FrmMain();
					 StaticObjects.DefineObject.MicroApp = this.Context;
					DefineObject.dlgMain = RunProgram.pr;
					RunProgram.bwwm = WindowManager.GetForMicroStation();
					Screen primaryScreen = Screen.PrimaryScreen;
					int width = primaryScreen.WorkingArea.Width;
					int height = primaryScreen.WorkingArea.Height;
					RunProgram.bwwc = RunProgram.bwwm.DockPanel(RunProgram.pr, RunProgram.pr, RunProgram.pr.Text, DockLocation.Top, new Size(width, 90), new Size(width, 90));
				}
				if (RunProgram.pr.WindowState != FormWindowState.Normal)
				{
					RunProgram.pr.WindowState = FormWindowState.Normal;
				}
				RunProgram.bwwc.Show();
				result = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Run is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00043858 File Offset: 0x00041A58
		private void AddInMain_ReloadEvent(AddIn sender, AddIn.ReloadEventArgs eventArgs)
		{
			try
			{
				if (RunProgram.pr == null || RunProgram.pr.IsDisposed)
				{
					this.Context = Utilities.ComApp;
					RunProgram.pr = new FrmMain();
					 StaticObjects.DefineObject.MicroApp = this.Context;
					DefineObject.dlgMain = RunProgram.pr;
					RunProgram.bwwm = WindowManager.GetForMicroStation();
					RunProgram.bwwc = RunProgram.bwwm.DockPanel(RunProgram.pr, RunProgram.pr, RunProgram.pr.Text, DockLocation.Floating);
				}
				if (RunProgram.pr.WindowState != FormWindowState.Normal)
				{
					RunProgram.pr.WindowState = FormWindowState.Normal;
				}
				RunProgram.bwwc.Show();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function AddInMain_ReloadEvent is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002069 File Offset: 0x00000269
		private void AssemblyDataManager_ReloadEvent(AddIn sender, AddIn.ReloadEventArgs eventArgs)
		{
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002069 File Offset: 0x00000269
		protected void AssemblyDataManager_UnloadedEvent(AddIn sender, AddIn.UnloadedEventArgs eventArgs)
		{
		}

		// Token: 0x040002C1 RID: 705
		private static WindowContent bwwc;

		// Token: 0x040002C2 RID: 706
		private static WindowManager bwwm;

		// Token: 0x040002C3 RID: 707
		public static FrmMain pr;
	}
}
