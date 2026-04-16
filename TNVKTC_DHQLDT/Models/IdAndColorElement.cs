using System;
using System.Drawing;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000025 RID: 37
	public class IdAndColorElement
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0003E000 File Offset: 0x0003C200
		// (set) Token: 0x06000286 RID: 646 RVA: 0x000025A9 File Offset: 0x000007A9
		public long Id { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0003E018 File Offset: 0x0003C218
		// (set) Token: 0x06000288 RID: 648 RVA: 0x000025B2 File Offset: 0x000007B2
		public Color color { get; set; }

		// Token: 0x06000289 RID: 649 RVA: 0x0000214D File Offset: 0x0000034D
		public IdAndColorElement()
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000025BB File Offset: 0x000007BB
		public IdAndColorElement(long _id, Color _color)
		{
			this.Id = _id;
			this.color = _color;
		}
	}
}
