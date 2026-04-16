using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace TNVKTC_DHQLDT.Properties
{
	// Token: 0x0200003A RID: 58
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00044910 File Offset: 0x00042B10
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x040002D9 RID: 729
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
