using System;

namespace Mono.Net.Security
{
	// Token: 0x02000089 RID: 137
	internal static class NoReflectionHelper
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00008016 File Offset: 0x00006216
		internal static object GetProvider()
		{
			return MonoTlsProviderFactory.GetProvider();
		}
	}
}
