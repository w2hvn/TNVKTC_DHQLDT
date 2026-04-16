using System;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000032 RID: 50
	public class ObjectSkyLine
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0004365C File Offset: 0x0004185C
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000292E File Offset: 0x00000B2E
		public string Name { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00043674 File Offset: 0x00041874
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00002937 File Offset: 0x00000B37
		public BoundObject bound { get; set; }

		// Token: 0x06000367 RID: 871 RVA: 0x00002940 File Offset: 0x00000B40
		public ObjectSkyLine(string _name, BoundObject _bound)
		{
			this.Name = _name;
			this.bound = _bound;
		}
	}
}
