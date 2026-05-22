using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x02000196 RID: 406
	internal class AssertSection : ConfigurationElement
	{
		// Token: 0x06000994 RID: 2452 RVA: 0x00030338 File Offset: 0x0002E538
		static AssertSection()
		{
			AssertSection._properties.Add(AssertSection._propAssertUIEnabled);
			AssertSection._properties.Add(AssertSection._propLogFile);
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x000303AC File Offset: 0x0002E5AC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssertSection._properties;
			}
		}

		// Token: 0x0400071E RID: 1822
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400071F RID: 1823
		private static readonly ConfigurationProperty _propAssertUIEnabled = new ConfigurationProperty("assertuienabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04000720 RID: 1824
		private static readonly ConfigurationProperty _propLogFile = new ConfigurationProperty("logfilename", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
