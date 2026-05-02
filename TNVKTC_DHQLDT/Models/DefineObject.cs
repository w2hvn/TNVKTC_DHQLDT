using System;
using System.Windows.Forms;
using ChangeTrackEvents;
using MicroStationEvents;

namespace TNVKTC_DHQLDT
{
	public static class DefineObject
	{
		public static Form GetForm(IntPtr handle)
		{
			Form result;
			try
			{
				result = ((handle == IntPtr.Zero) ? null : (Control.FromHandle(handle) as Form));
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetForm is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = null;
			}
			return result;
		}

		public static ChangeTrackEvents.ChangeTrackEvents ChangeTracker = new ChangeTrackEvents.ChangeTrackEvents();

		public static ApplicationEvents MicroAppEvents = new ApplicationEvents();

		public static FrmMain dlgMain = new FrmMain();

		public static FrmDatCell dlgDatCell = new FrmDatCell();

		public static FrmShowKHQS dlgShowCell = new FrmShowKHQS();

		public static FrmListObjects dlgListObjects = new FrmListObjects();

		public static FrmProgress dlgProgress;

		public static LoadCell CellObjects = new LoadCell();

		public static FrmTabCell frmTabCell;

		public static FrmViewCell frmViewCell = new FrmViewCell();

		public static FrmGoToXY frmGoToXY = new FrmGoToXY();

		public static FrmGoToFullXY frmGoToFullXY = new FrmGoToFullXY();

		public static FrmDatCellBangLenh dlgDatCellBangLenh = new FrmDatCellBangLenh();

		public static ConvertElementTo3DObject convert = new ConvertElementTo3DObject();

		public static ConvertTo3D dlgConvert;

		public static FrmHieuUng dlgHieuUng;

		public static FrmDSDoiTuongAn dlgDSDoiTuongAn;
	}
}
