using System;

namespace Mono
{
	// Token: 0x02000021 RID: 33
	internal static class X509Pal
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002862 File Offset: 0x00000A62
		public static X509PalImpl Instance
		{
			get
			{
				return SystemDependencyProvider.Instance.X509Pal;
			}
		}
	}
}
