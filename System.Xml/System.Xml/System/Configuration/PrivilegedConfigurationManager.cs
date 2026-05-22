using System;

namespace System.Configuration
{
	// Token: 0x02000006 RID: 6
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002126 File Offset: 0x00000326
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
