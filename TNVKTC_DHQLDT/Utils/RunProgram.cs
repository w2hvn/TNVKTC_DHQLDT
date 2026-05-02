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
	[AddIn(MdlTaskID = "AssemblyMgr", KeyinTree = "AssemblyDataManager.commands.xml")]
	public class RunProgram : AddIn
	{
		internal static RunProgram App { get; private set; }

		internal Bentley.Interop.MicroStationDGN.Application Context { get; private set; }

		private RunProgram(IntPtr mdlDescriptor) : base(mdlDescriptor)
		{
			RunProgram.App = this;
		}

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

		private void AssemblyDataManager_ReloadEvent(AddIn sender, AddIn.ReloadEventArgs eventArgs)
		{
		}

		protected void AssemblyDataManager_UnloadedEvent(AddIn sender, AddIn.UnloadedEventArgs eventArgs)
		{
		}

		private static WindowContent bwwc;

		private static WindowManager bwwm;

		public static FrmMain pr;
	}
}
