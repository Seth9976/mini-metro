using System;
using Mono.Net.Security;

namespace Mono.Security.Interface
{
	// Token: 0x02000056 RID: 86
	public static class MonoTlsProviderFactory
	{
		// Token: 0x0600022D RID: 557 RVA: 0x0000D992 File Offset: 0x0000BB92
		public static MonoTlsProvider GetProvider()
		{
			return (MonoTlsProvider)NoReflectionHelper.GetProvider();
		}
	}
}
