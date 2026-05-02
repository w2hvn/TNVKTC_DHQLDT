using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace TNVKTC_DHQLDT.Properties
{
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		internal Resources()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("TNVKTC_DHQLDT.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		internal static Bitmap DoiMauDem
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("DoiMauDem", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		internal static Bitmap DoiMauDem1
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("DoiMauDem1", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		internal static Bitmap Search
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Search", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;
	}
}
