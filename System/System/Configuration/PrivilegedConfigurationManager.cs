using System;

namespace System.Configuration
{
	// Token: 0x02000126 RID: 294
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001D04B File Offset: 0x0001B24B
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001D052 File Offset: 0x0001B252
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
