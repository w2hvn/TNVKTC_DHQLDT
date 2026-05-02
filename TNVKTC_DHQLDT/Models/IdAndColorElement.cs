using System;
using System.Drawing;

namespace TNVKTC_DHQLDT
{
	public class IdAndColorElement
	{
		public long Id { get; set; }

		public Color color { get; set; }

		public IdAndColorElement()
		{
		}

		public IdAndColorElement(long _id, Color _color)
		{
			this.Id = _id;
			this.color = _color;
		}
	}
}
