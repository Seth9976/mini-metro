using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200019F RID: 415
	internal class PerfCounterSection : ConfigurationElement
	{
		// Token: 0x060009C5 RID: 2501 RVA: 0x00030C20 File Offset: 0x0002EE20
		static PerfCounterSection()
		{
			PerfCounterSection._properties.Add(PerfCounterSection._propFileMappingSize);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00030C5F File Offset: 0x0002EE5F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PerfCounterSection._properties;
			}
		}

		// Token: 0x0400072E RID: 1838
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400072F RID: 1839
		private static readonly ConfigurationProperty _propFileMappingSize = new ConfigurationProperty("filemappingsize", typeof(int), 524288, ConfigurationPropertyOptions.None);
	}
}
