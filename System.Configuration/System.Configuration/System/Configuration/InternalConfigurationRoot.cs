using System;
using System.Configuration.Internal;

namespace System.Configuration
{
	// Token: 0x02000036 RID: 54
	internal class InternalConfigurationRoot : IInternalConfigRoot
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00006A1C File Offset: 0x00004C1C
		public void Init(IInternalConfigHost host, bool isDesignTime)
		{
			this.host = host;
			this.isDesignTime = isDesignTime;
		}

		// Token: 0x040000B2 RID: 178
		private IInternalConfigHost host;

		// Token: 0x040000B3 RID: 179
		private bool isDesignTime;
	}
}
