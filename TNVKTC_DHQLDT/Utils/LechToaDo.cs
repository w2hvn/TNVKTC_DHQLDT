using System;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002F RID: 47
	public class LechToaDo
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00040488 File Offset: 0x0003E688
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000283B File Offset: 0x00000A3B
		public long Id { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600032E RID: 814 RVA: 0x000404A0 File Offset: 0x0003E6A0
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00002844 File Offset: 0x00000A44
		public BoundObject bound { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000330 RID: 816 RVA: 0x000404B8 File Offset: 0x0003E6B8
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000284D File Offset: 0x00000A4D
		public double deltax { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000332 RID: 818 RVA: 0x000404D0 File Offset: 0x0003E6D0
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00002856 File Offset: 0x00000A56
		public double deltay { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000334 RID: 820 RVA: 0x000404E8 File Offset: 0x0003E6E8
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000285F File Offset: 0x00000A5F
		public double CenterX
		{
			get
			{
				return this._CenterX;
			}
			set
			{
				this._CenterX = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00040500 File Offset: 0x0003E700
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00002869 File Offset: 0x00000A69
		public double CenterY
		{
			get
			{
				return this._CenterY;
			}
			set
			{
				this._CenterY = value;
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00002873 File Offset: 0x00000A73
		public LechToaDo(long _id, BoundObject _bound, double _deltax, double _deltay)
		{
			this.Id = _id;
			this.bound = _bound;
			this.deltax = _deltax;
			this.deltay = _deltay;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000289F File Offset: 0x00000A9F
		public LechToaDo(double _centerx, double _centery, double _deltax, double _deltay)
		{
			this.CenterX = _centerx;
			this.CenterY = _centery;
			this.deltax = _deltax;
			this.deltay = _deltay;
		}

		// Token: 0x040002B0 RID: 688
		protected double _CenterX;

		// Token: 0x040002B1 RID: 689
		protected double _CenterY;
	}
}
