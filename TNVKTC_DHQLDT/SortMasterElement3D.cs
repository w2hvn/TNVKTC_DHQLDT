using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002B RID: 43
	public class SortMasterElement3D : IComparer
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x0003F520 File Offset: 0x0003D720
		int IComparer.Compare(object x, object y)
		{
			MasterElement3D masterElement3D = x as MasterElement3D;
			MasterElement3D masterElement3D2 = y as MasterElement3D;
			int result;
			if (masterElement3D.Id > masterElement3D2.Id)
			{
				result = 1;
			}
			else if (masterElement3D.Id < masterElement3D2.Id)
			{
				result = -1;
			}
			else
			{
				result = 0;
			}
			return result;
		}
	}
}
