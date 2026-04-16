using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002C RID: 44
	public class FindElementInArray : IComparer
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0003F574 File Offset: 0x0003D774
		int IComparer.Compare(object x, object y)
		{
			MasterElement3D masterElement3D = x as MasterElement3D;
			MasterElement3D masterElement3D2 = y as MasterElement3D;
			int result;
			if (masterElement3D.Id == masterElement3D2.Id)
			{
				result = 0;
			}
			else
			{
				for (int i = 0; i < masterElement3D2.SlaverElement.Count; i++)
				{
					if (masterElement3D.Id == ((SlaverElement3D)masterElement3D2.SlaverElement[i]).Id)
					{
						return 0;
					}
				}
				result = -1;
			}
			return result;
		}
	}
}
