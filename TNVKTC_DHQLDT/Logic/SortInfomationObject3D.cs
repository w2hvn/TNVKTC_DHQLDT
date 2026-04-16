using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000029 RID: 41
	public class SortInfomationObject3D : IComparer
	{
		// Token: 0x060002CD RID: 717 RVA: 0x0003F0F8 File Offset: 0x0003D2F8
		int IComparer.Compare(object x, object y)
		{
			InfomationObject3D infomationObject3D = x as InfomationObject3D;
			InfomationObject3D infomationObject3D2 = y as InfomationObject3D;
			int result;
			if (infomationObject3D.IdMasterElement > infomationObject3D2.IdMasterElement)
			{
				result = 1;
			}
			else if (infomationObject3D.IdMasterElement < infomationObject3D2.IdMasterElement)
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
