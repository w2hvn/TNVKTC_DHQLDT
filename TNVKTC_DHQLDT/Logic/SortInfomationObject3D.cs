using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	public class SortInfomationObject3D : IComparer
	{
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
