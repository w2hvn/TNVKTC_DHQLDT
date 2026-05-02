using System;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class ObjectSkyLine
	{
		public string Name { get; set; }

		public BoundObject bound { get; set; }

		public ObjectSkyLine(string _name, BoundObject _bound)
		{
			this.Name = _name;
			this.bound = _bound;
		}
	}
}
