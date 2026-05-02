using System;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class LechToaDo
	{
		public long Id { get; set; }

		public BoundObject bound { get; set; }

		public double deltax { get; set; }

		public double deltay { get; set; }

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

		public LechToaDo(long _id, BoundObject _bound, double _deltax, double _deltay)
		{
			this.Id = _id;
			this.bound = _bound;
			this.deltax = _deltax;
			this.deltay = _deltay;
		}

		public LechToaDo(double _centerx, double _centery, double _deltax, double _deltay)
		{
			this.CenterX = _centerx;
			this.CenterY = _centery;
			this.deltax = _deltax;
			this.deltay = _deltay;
		}

		protected double _CenterX;

		protected double _CenterY;
	}
}
