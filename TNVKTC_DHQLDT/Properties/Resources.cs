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
	// Token: 0x02000039 RID: 57
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000390 RID: 912 RVA: 0x0000214D File Offset: 0x0000034D
		internal Resources()
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0004481C File Offset: 0x00042A1C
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00044868 File Offset: 0x00042A68
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00002A1A File Offset: 0x00000C1A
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00044880 File Offset: 0x00042A80
		internal static Bitmap DoiMauDem
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("DoiMauDem", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000395 RID: 917 RVA: 0x000448B0 File Offset: 0x00042AB0
		internal static Bitmap DoiMauDem1
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("DoiMauDem1", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000396 RID: 918 RVA: 0x000448E0 File Offset: 0x00042AE0
		internal static Bitmap Search
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Search", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x040002D7 RID: 727
		private static ResourceManager resourceMan;

		// Token: 0x040002D8 RID: 728
		private static CultureInfo resourceCulture;
	}
}
