using System;
using System.Windows.Forms;
using ChangeTrackEvents;
using MicroStationEvents;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000006 RID: 6
	public static class DefineObject
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00016A00 File Offset: 0x00014C00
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

		// Token: 0x04000051 RID: 81
		public static ChangeTrackEvents.ChangeTrackEvents ChangeTracker = new ChangeTrackEvents.ChangeTrackEvents();

		// Token: 0x04000052 RID: 82
		public static ApplicationEvents MicroAppEvents = new ApplicationEvents();

		// Token: 0x04000053 RID: 83
		public static FrmMain dlgMain = new FrmMain();

		// Token: 0x04000054 RID: 84
		public static FrmDatCell dlgDatCell = new FrmDatCell();

		// Token: 0x04000055 RID: 85
		public static FrmShowKHQS dlgShowCell = new FrmShowKHQS();

		// Token: 0x04000056 RID: 86
		public static FrmListObjects dlgListObjects = new FrmListObjects();

		// Token: 0x04000057 RID: 87
		public static FrmProgress dlgProgress;

		// Token: 0x04000058 RID: 88
		public static LoadCell CellObjects = new LoadCell();

		// Token: 0x04000059 RID: 89
		public static FrmTabCell frmTabCell;

		// Token: 0x0400005A RID: 90
		public static FrmViewCell frmViewCell = new FrmViewCell();

		// Token: 0x0400005B RID: 91
		public static FrmGoToXY frmGoToXY = new FrmGoToXY();

		// Token: 0x0400005C RID: 92
		public static FrmGoToFullXY frmGoToFullXY = new FrmGoToFullXY();

		// Token: 0x0400005D RID: 93
		public static FrmDatCellBangLenh dlgDatCellBangLenh = new FrmDatCellBangLenh();

		// Token: 0x0400005E RID: 94
		public static ConvertElementTo3DObject convert = new ConvertElementTo3DObject();

		// Token: 0x0400005F RID: 95
		public static ConvertTo3D dlgConvert;

		// Token: 0x04000060 RID: 96
		public static FrmHieuUng dlgHieuUng;

		// Token: 0x04000061 RID: 97
		public static FrmDSDoiTuongAn dlgDSDoiTuongAn;
	}
}
