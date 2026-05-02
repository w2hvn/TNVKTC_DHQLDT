using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	public class SortMasterElement3D : IComparer
	{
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
